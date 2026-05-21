# 新增五张卡牌（v5）Spec

## Why
引入五张新卡牌（今晚的康桥、哲学六边形、鲁莽、我这把刀可是涂了毒的、让我看看），引入新场地禁用（技能/行动）、优先出牌约束、淬毒结附、虚弱削弱等新能力。

## What Changes

### 新增卡牌
- **ADDED** 今晚的康桥（ID:29）：Skill / Field / 使双方技能牌无效
- **ADDED** 哲学六边形（ID:30）：Action / Field / 使双方行动牌无效
- **ADDED** 鲁莽（ID:31）：Action / 对对手造成 4 点物理伤害 / 在手牌时必须优先打出
- **ADDED** 我这把刀可是涂了毒的（ID:32）：Spell / 自身扣除 1 点生命 / 为对方结附 4 层淬毒
- **ADDED** 让我看看（ID:33）：Skill / 为对方结附"虚弱"Buff：造成的物理和法术伤害 -1

### 新系统机制
- **ADDED** `mustPlayFirst` 到 `GameCard`：优先出牌约束
- **ADDED** `CanPlayCard` 优先出牌检查：若手牌有 mustPlayFirst 卡牌，禁止打出其他卡牌
- **ADDED** `physicalDamageDealtReduction` / `magicDamageDealtReduction` 到 `PlayerBuff`：虚弱 Buff 字段
- **ADDED** 新 BuffDefs 工厂方法：`CreateWeakness()`

## Impact
- Affected code:
  - `GameCard.cs` — 新增 `mustPlayFirst` 字段
  - `CardLibrary.cs` — 新增卡牌 ID 29~33
  - `BuffSystem.cs` / `PlayerBuff` / `BuffDefs` — 新增虚弱字段和工厂方法
  - `GameLogic.cs` — `CanPlayCard` 优先出牌检查、`CalculateCardEffects`/`ApplyBuffEffects` 虚弱减伤

---

## ADDED Requirements

---

### Requirement: 今晚的康桥（ID:29）

今晚的康桥是一张 Skill 卡牌，Field 词条，使双方所有 Skill 类型卡牌无效化。

| 字段 | 值 |
|---|---|
| cardId | 29 |
| cardName | 今晚的康桥 |
| cardType | Skill |
| keyword | Field |
| keywordParam | "skill" |
| effects | `[]` （无直接效果，仅场地） |
| deckCount | 1 |

#### 效果
打出后设置 `state.fieldCardId = 29`。后续任意玩家打出 Skill 类型卡牌时，`IsCardDisabledByField` 检查 `cardType == CardType.Skill` 匹配 → 该牌被无效化。

> 复用现有 `IsCardDisabledByField` 逻辑，无需修改。

#### Scenario: 场地存在时打出技能牌
- **WHEN** 场地为今晚的康桥（fieldCardId=29）
- **AND** 任意玩家打出一张 Skill 类型卡牌（如擂响战鼓）
- **THEN** 该技能牌被无效化（nullified=true）
- **AND** 卡牌仍正常弃入弃牌堆
- **AND** 不产生任何效果、Buff、伤害

#### Scenario: 场地存在时打出非技能牌
- **WHEN** 场地为今晚的康桥（fieldCardId=29）
- **AND** 任意玩家打出一张 Action 类型卡牌（如欧拉）
- **THEN** 该行动牌正常生效

---

### Requirement: 哲学六边形（ID:30）

哲学六边形是一张 Action 卡牌，Field 词条，使双方所有 Action 类型卡牌无效化。

| 字段 | 值 |
|---|---|
| cardId | 30 |
| cardName | 哲学六边形 |
| cardType | Action |
| keyword | Field |
| keywordParam | "action" |
| effects | `[]` |
| deckCount | 1 |

#### 效果
打出后设置 `state.fieldCardId = 30`。后续任意玩家打出 Action 类型卡牌时，`IsCardDisabledByField` 检查 `cardType == CardType.Action` 匹配 → 该牌被无效化。

#### Scenario: 场地存在时打出行动牌
- **WHEN** 场地为哲学六边形（fieldCardId=30）
- **AND** 任意玩家打出一张 Action 类型卡牌（如欧拉）
- **THEN** 该行动牌被无效化

---

### Requirement: 鲁莽（ID:31）

鲁莽是一张 Action 卡牌，对对手造成 4 点物理伤害。此牌在手牌时需优先打出（不能先打其他手牌）。

| 字段 | 值 |
|---|---|
| cardId | 31 |
| cardName | 鲁莽 |
| cardType | Action |
| keyword | None |
| effects | `[{ key: "physical_damage", value: 4 }]` |
| mustPlayFirst | true |
| deckCount | 2 |

#### 优先打出机制
新增 `GameCard.mustPlayFirst` 字段（bool，默认 false）。当玩家手牌中存在 `mustPlayFirst = true` 的卡牌时，禁止打出其他卡牌。玩家必须先打出鲁莽（将其从手牌移除后，约束自然解除）。

实现方式：
- 在 `CanPlayCard` 中新增检查：
  ```
  if (handCardIds contains any card with mustPlayFirst AND currentCardId is NOT mustPlayFirst)
      -> 返回 false，提示"必须优先打出鲁莽"
  ```
- 客户端 `OnHandCardClicked` 中也需同步此检查（若服务器已校验则客户端仅做 UI 提示即可）

#### Scenario: 手牌有鲁莽时尝试打其他牌
- **WHEN** 玩家手牌中包含鲁莽（ID:31）
- **AND** 玩家尝试打出其他卡牌（如欧拉 ID:1）
- **THEN** 出牌被拒绝
- **AND** 提示"必须优先打出鲁莽"

#### Scenario: 打出鲁莽
- **WHEN** 玩家手牌中包含鲁莽
- **AND** 玩家打出鲁莽
- **THEN** 对手受到 4 点物理伤害
- **AND** 鲁莽正常进入弃牌堆
- **AND** 约束解除，后续可正常出牌

#### Scenario: 手牌有鲁莽 + 响应触发
- **WHEN** 对手出 Action 牌
- **AND** 玩家手牌有鲁莽和木大（Response）
- **THEN** 响应出牌（Response）不受 mustPlayFirst 约束（仅主动出牌阶段受限）

---

### Requirement: 我这把刀可是涂了毒的（ID:32）

我这把刀可是涂了毒的是一张 Spell 卡牌，自身扣除 1 点生命，为对方结附 4 层淬毒。

| 字段 | 值 |
|---|---|
| cardId | 32 |
| cardName | 我这把刀可是涂了毒的 |
| cardType | Spell |
| keyword | None |
| effects | `[{ key: "self_hp_loss", value: 1 }]` |
| grantBuffs | `[BuffDefs.CreatePoison(4)]` |
| grantBuffsToOpponent | true |
| deckCount | 2 |

#### 效果
复用现有的 `self_hp_loss` 效果处理和 `CreatePoison` 工厂方法：
1. 打出后自身 score -= 1（通过 self_hp_loss 处理）
2. 对手 buffs 中添加 4 层淬毒（通过 ProcessGrantBuffs + grantBuffsToOpponent 处理）
3. 淬毒在游戏结束时结算伤害

#### Scenario: 打出我这把刀可是涂了毒的
- **WHEN** 玩家打出 ID:32
- **THEN** 出牌方 score -1（不低于 0）
- **AND** 对手获得 4 层淬毒 Buff
- **AND** 游戏结束时对手受到 4 点淬毒伤害

---

### Requirement: 让我看看（ID:33）

让我看看是一张 Skill 卡牌，为对方结附"虚弱"Buff：造成的物理伤害 -1，造成的法术伤害 -1。

| 字段 | 值 |
|---|---|
| cardId | 33 |
| cardName | 让我看看 |
| cardType | Skill |
| keyword | None |
| effects | `[]` |
| grantBuffs | `[BuffDefs.CreateWeakness()]` |
| grantBuffsToOpponent | true |
| deckCount | 2 |

#### Buff「虚弱」定义
- `buffName = "虚弱"`
- `physicalDamageDealtReduction = 1`（造成的物理伤害 -1）
- `magicDamageDealtReduction = 1`（造成的法术伤害 -1）

#### 效果：伤害削弱
拥有「虚弱」Buff 的玩家，其造成的物理伤害和法术伤害各减少 1（不低于 0）。

实现：在 `CalculateCardEffects` 的 `ApplyBuffEffects` 中，遍历攻击方 buffs 时处理：
- 若攻击方有 `physicalDamageDealtReduction > 0`，则 `stats.AddPhysicalDamage(-physicalDamageDealtReduction)`
- 若攻击方有 `magicDamageDealtReduction > 0`，则 `stats.AddMagicDamage(-magicDamageDealtReduction)`

> 注意：真实伤害不受虚弱影响，淬毒和 hpLoss 也不受影响。

#### Scenario: 对手有虚弱时打出欧拉
- **WHEN** 对手拥有「虚弱」Buff
- **AND** 对手打出欧拉（基础物理 2）
- **THEN** 欧拉物理伤害减少 1 → 实际物理伤害为 1

#### Scenario: 对手有虚弱时打出奥术飞弹
- **WHEN** 对手拥有「虚弱」Buff
- **AND** 对手打出奥术飞弹（基础法术 2）
- **THEN** 奥术飞弹法术伤害减少 1 → 实际法术伤害为 1

#### Scenario: 有虚弱 + 战鼓时打出欧拉
- **WHEN** 玩家拥有「虚弱」Buff 和「战鼓」Buff（物伤+1）
- **AND** 玩家打出欧拉（基础物理 2）
- **THEN** 物理伤害 = 2 + 1（战鼓）- 1（虚弱）= 2

---

## MODIFIED Requirements

### Requirement: GameCard 新增字段

| 字段 | 类型 | 默认值 | 说明 |
|---|---|---|---|
| mustPlayFirst | bool | false | 手牌中存在时必须优先打出 |

### Requirement: PlayerBuff 新增字段

| 字段 | 类型 | 默认值 | 说明 |
|---|---|---|---|
| physicalDamageDealtReduction | int | 0 | 造成的物理伤害减少量（虚弱） |
| magicDamageDealtReduction | int | 0 | 造成的法术伤害减少量（虚弱） |

### Requirement: BuffDefs 新增工厂方法

```csharp
public static PlayerBuff CreateWeakness()
{
    return new PlayerBuff
    {
        buffName = "虚弱",
        physicalDamageDealtReduction = 1,
        magicDamageDealtReduction = 1
    };
}
```

### Requirement: CanPlayCard — 优先出牌检查

在 `CanPlayCard` 中新增 mustPlayFirst 检查（在 playCount 检查之后、handCardIds 为空检查之前）：

```
// 若手牌中有 mustPlayFirst 卡牌，且当前打出的不是该卡牌，禁止
var player = state.GetPlayer(playerId);
if (player != null)
{
    foreach (int cid in player.handCardIds)
    {
        var c = CardLibrary.GetCardById(cid);
        if (c != null && c.mustPlayFirst && cid != cardId)
            return ("必须优先打出鲁莽", false);
    }
}
```

> 注意：此检查仅在主动出牌阶段（`RequestPlayCard`）生效。Response 出牌不受限制。

### Requirement: ApplyBuffEffects — 处理虚弱减伤

在 `BuffSystem.ApplyBuffEffects` 中，处理攻击方 buffs 时，新增对 `physicalDamageDealtReduction` 和 `magicDamageDealtReduction` 的处理：

```
foreach (var buff in attacker.buffs)
{
    if (buff.physicalDamageDealtReduction > 0 && stats.physicalDamage > 0)
    {
        stats.AddPhysicalDamage(-buff.physicalDamageDealtReduction);
        if (stats.physicalDamage < 0) stats.SetPhysicalDamage(0);
    }
    if (buff.magicDamageDealtReduction > 0 && stats.magicDamage > 0)
    {
        stats.AddMagicDamage(-buff.magicDamageDealtReduction);
        if (stats.magicDamage < 0) stats.SetMagicDamage(0);
    }
}
```

### Requirement: ProcessGrantBuffs — 同步新字段

`ProcessGrantBuffs` 在序列化复制 Buff 时，需新增对 `physicalDamageDealtReduction` 和 `magicDamageDealtReduction` 的复制。

### Requirement: SerializeGameState — 序列化新字段

PlayerBuff 网络序列化时需包含新增的两个字段：`physicalDamageDealtReduction` 和 `magicDamageDealtReduction`。

### Requirement: IsCardDisabledByField — 扩展类型匹配

`ParseCardTypeFromKeyword` 需确认覆盖 "skill" → CardType.Skill 和 "action" → CardType.Action。检查现有实现，缺少则补充。

