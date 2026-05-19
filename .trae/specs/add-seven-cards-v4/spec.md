# 新增七张卡牌（v4）Spec

## Why
引入七张新卡牌（焦土郑策、燃烧契约、舍吾皮肉、断汝筋骨、枪火击溃、抵近射击、坚毅不倒），引入自伤机制、伤害类型转换、本回合限时 Buff、弃牌增强和坚毅抽牌等新能力。

## What Changes

### 新增卡牌
- **ADDED** 焦土郑策（ID:22）：Skill / 自伤 2 / 结附"焦土"Buff（物法→真伤，伤害+1）
- **ADDED** 燃烧契约（ID:23）：Skill / 自伤 4 / 抽 2 张牌
- **ADDED** 舍吾皮肉（ID:24）：Action / 不可响应+瞬发 / 自伤 2 / "舍"Buff（本回合物伤+2）
- **ADDED** 断汝筋骨（ID:25）：Action / 瞬发 / 物伤 3 / 弃 1 手牌 / 弃掉瞬发则清除对手 Buff
- **ADDED** 枪火击溃（ID:26）：Action / 回手 / 物伤 2
- **ADDED** 抵近射击（ID:27）：Action / 瞬发 / 自伤 1 / 物伤 3
- **ADDED** 坚毅不倒（ID:28）：Skill / 结附"坚毅"Buff（自伤时抽 1）/ 自伤 5

### 新系统机制
- **ADDED** `selfDamageDrawOne` 到 `PlayerBuff`：坚毅 Buff 标志
- **ADDED** `convertToTrueDamage` / `bonusDamage` 到 `PlayerBuff`：焦土 Buff
- **ADDED** `physicalDamageBonusThisTurn` 到 `GamePlayerState`：舍 Buff（每回合重置）
- **ADDED** 新效果键 `"self_hp_loss"`：自伤效果
- **ADDED** 新效果键 `"discard_and_check_instant"`：弃牌 + 检测瞬发增强
- **ADDED** 新 BuffDefs 工厂方法：CreateScorchedEarth / CreateSacrifice / CreateSteadfast
- **ADDED** 断汝筋骨弃牌选择流程（复用 DiscardSelect）

## Impact
- Affected code:
  - `CardLibrary.cs` — 新增卡牌 ID 22~28
  - `BuffSystem.cs` / `PlayerBuff` / `BuffDefs` — 新增字段和工厂方法
  - `GameLogic.cs` — GamePlayerState 新字段、CalculateCardEffects 焦土转换、ExecuteCardResolution 自伤处理、ResolveCard 断汝筋骨入口、EndTurn 舍 Buff 重置
  - `GameManager.cs` — HandleDiscardSelect 增加断汝筋骨分支
  - `Client/GameController.cs` — OnHandCardClicked 适配新的 DiscardSelect 场景

---

## ADDED Requirements

---

### Requirement: 焦土郑策（ID:22）

焦土郑策是一张 Skill 卡牌，扣除自身 2 点生命，为自身结附"焦土"Buff。

| 字段 | 值 |
|---|---|
| cardId | 22 |
| cardName | 焦土郑策 |
| cardType | Skill |
| keyword | None |
| effects | `[{ key: "self_hp_loss", value: 2 }]` |
| grantBuffs | `[BuffDefs.CreateScorchedEarth()]` |
| deckCount | 2 |

#### Buff「焦土」定义
- `buffName = "焦土"`
- `convertToTrueDamage = true`（物理和法术伤害转为真实伤害）
- `bonusDamage = 1`（伤害 +1）

#### 效果：伤害类型转换
拥有「焦土」Buff 的玩家，其造成的物理和法术伤害全部转为真实伤害，且伤害 +1。

实现：在 `CalculateCardEffects` 中，fieldDamageBonus 处理之后、hpLossImmune 检查之前，检查攻击方是否有焦土 Buff：
```
if (attacker has 焦土 buff) {
    int totalPhysAndMagic = stats.physicalDamage + stats.magicDamage;
    stats.SetPhysicalDamage(0);
    stats.SetMagicDamage(0);
    stats.AddTrueDamage(totalPhysAndMagic + bonusDamage);
}
```

> 注意：转换后不再受护盾影响（真实伤害不参与 `ApplyShieldBlock`）。

#### Scenario: 有焦土时打出物理牌
- **WHEN** 玩家拥有焦土 Buff
- **AND** 打出欧拉（基础物理 2）
- **THEN** 物理 2 转为真实伤害，+1 bonus → 总计 3 点真实伤害
- **AND** 对手护盾不吸收此伤害

---

### Requirement: 燃烧契约（ID:23）

燃烧契约是一张 Skill 卡牌，扣除自身 4 点生命，抽 2 张牌。

| 字段 | 值 |
|---|---|
| cardId | 23 |
| cardName | 燃烧契约 |
| cardType | Skill |
| keyword | None |
| effects | `[{ key: "self_hp_loss", value: 4 }, { key: "draw", value: 2 }]` |
| deckCount | 2 |

#### Scenario: 打出燃烧契约
- **WHEN** 玩家打出燃烧契约
- **THEN** 出牌方 score -4（不低于 0）
- **AND** 从牌堆顶抽 2 张加入手牌

---

### Requirement: 舍吾皮肉（ID:24）

舍吾皮肉是一张 Action 卡牌，不可被响应，具有 Instant 词条，扣除自身 2 点生命，本回合物理伤害 +2。

| 字段 | 值 |
|---|---|
| cardId | 24 |
| cardName | 舍吾皮肉 |
| cardType | Action |
| keyword | Instant |
| effects | `[{ key: "unresponsive", value: 1 }, { key: "self_hp_loss", value: 2 }]` |
| deckCount | 2 |

#### 效果「本回合物伤+2」
打出后设置 `attacker.physicalDamageBonusThisTurn += 2`。

实现：在 `CalculateCardEffects` 的 `ApplyBuffEffects` 之前，累加 `attacker.physicalDamageBonusThisTurn` 到 `stats.AddPhysicalDamage(...)`。

在 `EndTurn` 中重置双方 `physicalDamageBonusThisTurn = 0`。

#### Scenario: 打出舍吾皮肉后接着打欧拉
- **WHEN** 玩家打出舍吾皮肉（Instant 触发：双方抽 1，playCount +1）
- **AND** 同回合接着打出欧拉
- **THEN** 欧拉基础物伤 2 + 舍 2 = 4 点物理伤害

---

### Requirement: 断汝筋骨（ID:25）

断汝筋骨是一张 Action 卡牌，瞬发，造成 3 点物理伤害，弃置自身一张手牌。增强：若弃掉的牌具有 Instant 词条，则清除对手所有效果（Buff）。

| 字段 | 值 |
|---|---|
| cardId | 25 |
| cardName | 断汝筋骨 |
| cardType | Action |
| keyword | Instant |
| effects | `[{ key: "discard_and_check_instant", value: 1 }]` |
| deckCount | 2 |

> 基础 3 点物理伤害通过 GameStats 的正常流程结算（不进 effects，而是直接走 `ApplyFromCard` + CalculateCardEffects）。由于没有物理伤害 effect 键，改为在 ResolveCard 中直接设置 stats.physicalDamage = 3 再走标准流程。

#### 弃牌增强流程

在 `ResolveCard` 中检测 `"discard_and_check_instant"` 效果 → 进入 `DiscardSelect` 阶段：

1. 保存 `pendingDiscardCardId`、`pendingDiscardByPlayerId`
2. 客户端选择弃置手牌
3. `HandleDiscardSelect` 中处理（与轻装上阵共用 handler，分支逻辑）：
   - 从手牌移除选中卡 → 加入弃牌堆
   - 获取被弃卡牌的完整信息（`CardLibrary.GetCardById`）
   - 若被弃卡牌 `GetEffectiveKeyword == Instant`：
     - `BuffSystem.ClearPlayerBuffs(opponent)`（清除对手 Buff）
   - 继续结算断汝筋骨：`CalculateCardEffects`（物理 3）+ `ExecuteCardResolution`（含 Instant 抽牌）

#### Scenario: 弃掉瞬发牌
- **WHEN** 玩家打出断汝筋骨
- **AND** 选择弃置手牌中的一闪（Instant 词条）
- **THEN** 对手 Buff 全部清除
- **AND** 对手受到 3 点物理伤害
- **AND** Instant 效果触发（双方抽 1，playCount +1）

#### Scenario: 弃掉非瞬发牌
- **WHEN** 玩家打出断汝筋骨
- **AND** 选择弃置手牌中的欧拉（无 Instant 词条）
- **THEN** 对手 Buff 不变
- **AND** 对手受到 3 点物理伤害

---

### Requirement: 枪火击溃（ID:26）

枪火击溃是一张 Action 卡牌，回手词条，造成 2 点物理伤害。

| 字段 | 值 |
|---|---|
| cardId | 26 |
| cardName | 枪火击溃 |
| cardType | Action |
| keyword | Return |
| effects | `[{ key: "physical_damage", value: 2 }]` |
| deckCount | 2 |

- 首次打出：回手 + spentKeywordCardIds 标记
- 再次打出：正常进弃牌堆

---

### Requirement: 抵近射击（ID:27）

抵近射击是一张 Action 卡牌，瞬发，扣除自身 1 点生命，造成 3 点物理伤害。

| 字段 | 值 |
|---|---|
| cardId | 27 |
| cardName | 抵近射击 |
| cardType | Action |
| keyword | Instant |
| effects | `[{ key: "self_hp_loss", value: 1 }, { key: "physical_damage", value: 3 }]` |
| deckCount | 2 |

#### Scenario: 打出抵近射击
- **WHEN** 玩家打出抵近射击
- **THEN** Instant 效果触发（双方抽 1，playCount +1）
- **AND** 对手受到 3 点物理伤害
- **AND** 出牌方 score -1（自伤）

---

### Requirement: 坚毅不倒（ID:28）

坚毅不倒是一张 Skill 卡牌，为自身结附"坚毅"Buff，并扣除自身 5 点生命。

| 字段 | 值 |
|---|---|
| cardId | 28 |
| cardName | 坚毅不倒 |
| cardType | Skill |
| keyword | None |
| effects | `[{ key: "self_hp_loss", value: 5 }]` |
| grantBuffs | `[BuffDefs.CreateSteadfast()]` |
| deckCount | 2 |

#### Buff「坚毅」定义
- `buffName = "坚毅"`
- `selfDamageDrawOne = true`

#### 效果：自伤时抽牌
拥有「坚毅」Buff 后，每次受到自伤效果（self_hp_loss）时，从牌堆顶抽 1 张牌。

> 注意：坚毅不倒打出时自伤 5，此时「坚毅」Buff 已结附（`ProcessGrantBuffs` 在效果结算之前调用），所以这 5 点自伤会触发抽 1 张牌（共 1 张，不是 5 张——每道自伤效果触发 1 次）。

实现：在 `ExecuteCardResolution` 处理 `"self_hp_loss"` 时，执行 score -= value 后，检查 attacker 是否有 `selfDamageDrawOne` 的 Buff，若有则抽 1 张。

#### Scenario: 有坚毅时自伤
- **WHEN** 玩家拥有坚毅 Buff
- **AND** 受到自伤效果（如抵近射击的 self_hp_loss 1）
- **THEN** 从牌堆顶抽 1 张加入手牌

---

## MODIFIED Requirements

### Requirement: PlayerBuff 新增字段

| 字段 | 类型 | 默认值 | 说明 |
|---|---|---|---|
| convertToTrueDamage | bool | false | 焦土：物理法术转为真实伤害 |
| bonusDamage | int | 0 | 焦土：伤害 +1 |
| selfDamageDrawOne | bool | false | 坚毅：自伤时抽 1 张 |

### Requirement: BuffDefs 新增工厂方法

```csharp
public static PlayerBuff CreateScorchedEarth()
{
    return new PlayerBuff { buffName = "焦土", convertToTrueDamage = true, bonusDamage = 1 };
}

public static PlayerBuff CreateSteadfast()
{
    return new PlayerBuff { buffName = "坚毅", selfDamageDrawOne = true };
}
```

### Requirement: GamePlayerState 新增字段

| 字段 | 类型 | 默认值 | 说明 |
|---|---|---|---|
| physicalDamageBonusThisTurn | int | 0 | 本回合物理伤害加成（舍 Buff） |

### Requirement: CalculateCardEffects — 应用 physicalDamageBonusThisTurn

在 `ApplyBuffEffects` 之前、healBonus 之后：
- 若 `attacker.physicalDamageBonusThisTurn > 0` 且 `stats.physicalDamage > 0`：
  - `stats.AddPhysicalDamage(attacker.physicalDamageBonusThisTurn)`

### Requirement: CalculateCardEffects — 应用焦土转换

在 fieldDamageBonus 之后、hpLossImmune 之前新增焦土转换逻辑：

```
if (attacker has buff with convertToTrueDamage) {
    int bonus = sum of bonusDamage from attacker buffs;
    stats.AddTrueDamage(stats.physicalDamage + stats.magicDamage + bonus);
    stats.SetPhysicalDamage(0);
    stats.SetMagicDamage(0);
}
```

### Requirement: ExecuteCardResolution — 处理 self_hp_loss

在 rising_sun 处理块之后、ProcessGrantBuffs 之前新增 self_hp_loss 处理：

```
foreach (effect in card.effects):
  if key == "self_hp_loss":
    attacker.score -= value (min 0)
    if attacker has selfDamageDrawOne buff → draw 1 card
```

### Requirement: ExecuteCardResolution — 特殊处理 self_hp_loss 在分数字段

在标准分数结算（`attacker.score += scoreGain` 等）之前，先应用 self_hp_loss（因为 GrantBuffs 在 self_hp_loss 之后执行，而 scoreGain 来自 stats）。

> 流程顺序：Instant → draw/reveal → rising_sun → **self_hp_loss** → ProcessGrantBuffs → scoreGain(+heal) → 消音盾

### Requirement: ResolveCard — 检测 discard_and_check_instant

在 `HandleDiscardAndAddOra` 检查之后、`CalculateCardEffects` 之前新增 `"discard_and_check_instant"` 检测：

```
if (HasEffect(card, "discard_and_check_instant")) {
    HandleDiscardAndCheckInstant(state, attacker, card);
    return stats;
}
```

`HandleDiscardAndCheckInstant`：设置 DiscardSelect 阶段 + 保存 pending 信息。

### Requirement: HandleDiscardSelect — 新增断汝筋骨分支

`GameManager.HandleDiscardSelect` 中，在轻装上阵处理之后新增分支：
- 若 `pendingCardId` 对应的卡牌 effects 含有 `"discard_and_check_instant"`：
  1. 正常弃牌
  2. 获取被弃卡牌：`CardLibrary.GetCardById(removedCardId)`
  3. 获取其有效词条：若 `GetEffectiveKeyword(discardedCard, player) == Instant`：
     - `BuffSystem.ClearPlayerBuffs(opponent)`
  4. 不添加 ora，直接 `CalculateCardEffects(3物理) + ExecuteCardResolution`

> 注意：断汝筋骨的物理 3 不在 effects 中，在 handler 中直接将 `stats.SetPhysicalDamage(3)` 后走标准结算流程。

### Requirement: EndTurn — 重置 physicalDamageBonusThisTurn

在 `EndTurn` 中 reset unresponsive 之后（伤害转移前）：
```
state.playerA.physicalDamageBonusThisTurn = 0;
state.playerB.physicalDamageBonusThisTurn = 0;
```
