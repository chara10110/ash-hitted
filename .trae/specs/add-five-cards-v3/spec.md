# 新增五张卡牌（v3）Spec

## Why
引入五张新卡牌（九日凌空、烈阳之子、肃穆、挥舞自然、日升之屋），引入回合数机制、场地持续触发效果、回血加成和生命损失免疫等新能力。

## What Changes

### 新增卡牌
- **ADDED** 九日凌空（ID:17）：Skill / Choice / 不可被响应，2 真伤 或 自回 2
- **ADDED** 烈阳之子（ID:18）：Skill / Field / Choice，回合开始自回 1 或回合结束自扣 1
- **ADDED** 肃穆（ID:19）：Action，自回 1 + 结附 1 层盾
- **ADDED** 挥舞自然（ID:20）：Spell / Instant，结附"自然"Buff（回复+1，生命损失免疫）
- **ADDED** 日升之屋（ID:21）：Action，伤害=回合数，自扣一半，抽等量牌

### 新系统机制
- **ADDED** `turnNumber` 到 `GameState`：全局回合计数
- **ADDED** `fieldChoiceIndex` 到 `GameState`：场地抉择卡所选选项索引
- **ADDED** `healBonus` / `hpLossImmune` 字段到 `PlayerBuff`
- **ADDED** 新效果键 `"rising_sun"`：日升之屋综合结算
- **ADDED** 新效果键 `"unresponsive"`：该出牌不可被响应
- **ADDED** `StartTurn` / `EndTurn` 中的烈阳之子场地触发逻辑

## Impact
- Affected code:
  - `CardLibrary.cs` — 新增卡牌 ID 17~21
  - `BuffSystem.cs` / `PlayerBuff` — 新增 healBonus / hpLossImmune 字段
  - `GameLogic.cs` — GameState 新字段、StartTurn/EndTurn 新触发、HasResponseInHand/RequestRespondPlay 检查 unresponsive、CalculateCardEffects 应用 healBonus、ExecuteCardResolution 检查 hpLossImmune
  - `GameManager.cs` — 发送状态更新时包含新字段

---

## ADDED Requirements

---

### Requirement: 九日凌空（ID:17）

九日凌空是一张 Skill 类型的 Choice 卡牌，且该卡牌的打出不可被响应。

| 字段 | 值 |
|---|---|
| cardId | 17 |
| cardName | 九日凌空 |
| cardType | Skill |
| keyword | Choice |
| effects | `[{ key: "unresponsive", value: 1 }]` |
| choiceOptions | 2 个选项 |
| deckCount | 2 |

#### 选项 1：2 点真实伤害
- 描述：「对对手造成2点真伤」
- 效果：`[{ key: "true_damage", value: 2 }]`

#### 选项 2：自身回复 2 点生命
- 描述：「自身回复2点生命」
- 效果：`[{ key: "heal", value: 2 }]`

#### 效果「不可被响应」
该卡牌的 effects 中包含 `{ key: "unresponsive", value: 1 }`。
- 在 `ResolveCard` 入口处，若 card.effects 含有 `"unresponsive"` 键，则直接设置 `state.pendingCardNullified = false` 并**跳过 `WaitingConfirm` 阶段**——在 `RequestPlayCard` 中直接进入结算。
- 或者：出牌时正常进入 WaitingConfirm，但在 `HasResponseInHand` 中检查 pendingCard 是否含有 unresponsive 效果，若有则返回 false。

采用方案 B（出牌正常进入 WaitingConfirm，但禁止响应），因为改动最小：
- 在 `HasResponseInHand` 和 `RequestRespondPlay` 中增加检查：若 pendingCard 有 `"unresponsive"` 效果键，则禁止响应。

#### Scenario: 选择 2 点真伤
- **WHEN** 玩家打出九日凌空并选择选项 1
- **THEN** 对手受到 2 点真实伤害（无视护盾）
- **AND** 出牌方分数 +2

#### Scenario: 选择自回 2 点生命
- **WHEN** 玩家打出九日凌空并选择选项 2
- **THEN** 出牌方分数 +2（heal）

---

### Requirement: 烈阳之子（ID:18）

烈阳之子是一张 Skill 类型的 Field + Choice 卡牌，设置一个具有持续触发效果的场地。

| 字段 | 值 |
|---|---|
| cardId | 18 |
| cardName | 烈阳之子 |
| cardType | Skill |
| keyword | Choice（同时具有 Field 行为） |
| choiceOptions | 2 个选项 |
| deckCount | 1 |

> 注意：该卡牌 keyword 为 Choice（用于抉择 UI），但结算逻辑中额外设置场地效果。在 `ResolveCard` 中，Choice 优先级高于 Field；因此选用 Choice 作为 keyword，而场地相关逻辑在 `ResolveChoice` 中额外处理。

#### 选项 1：回合开始时自回 1
- 描述：「回合开始时，自身回复1点生命」
- 效果：`[{ key: "set_field_effect", value: 0 }]` —— value=0 表示「开始回复」模式

#### 选项 2：回合结束时自扣 1
- 描述：「回合结束时，自身扣除1点生命」
- 效果：`[{ key: "set_field_effect", value: 1 }]` —— value=1 表示「结束扣血」模式

#### 场地触发实现

在 `ResolveChoice` 中新增 `"set_field_effect"` case：
- `state.fieldCardId = state.pendingChoiceCardId`（将烈阳之子设为场上场地卡）
- `state.fieldChoiceIndex = e.value`（记录所选选项）

在 `StartTurn` 末尾（设置 playCount 之后）：
- 检查 `state.fieldCardId == 18 && state.fieldChoiceIndex == 0`
- 若为 true，当前回合玩家 `score += 1`

在 `EndTurn` 中，伤害转移之前：
- 检查 `state.fieldCardId == 18 && state.fieldChoiceIndex == 1`
- 若为 true，当前回合玩家 `score -= 1`（不低于 0）

#### Scenario: 选项 1 后每回合开始回血
- **WHEN** 烈阳之子选项 1 被选中
- **THEN** 烈阳之子（ID:18）成为场上场地卡
- **AND** 每个回合开始时，当前回合玩家分数 +1

#### Scenario: 选项 2 后每回合结束扣血
- **WHEN** 烈阳之子选项 2 被选中
- **THEN** 每个回合结束时，当前回合玩家分数 -1（不低于 0）

---

### Requirement: 肃穆（ID:19）

肃穆是一张简单的 Action 卡牌，回复 1 点生命并结附 1 层盾。

| 字段 | 值 |
|---|---|
| cardId | 19 |
| cardName | 肃穆 |
| cardType | Action |
| keyword | None |
| effects | `[{ key: "heal", value: 1 }]` |
| grantBuffs | `[BuffDefs.CreateShield(1)]` |
| deckCount | 2 |

#### Scenario: 打出肃穆
- **WHEN** 玩家打出肃穆
- **THEN** 出牌方 score +1（heal）
- **AND** 出牌方获得 1 层盾

---

### Requirement: 挥舞自然（ID:20）

挥舞自然是一张 Spell 类型的 Instant 卡牌，为自身结附 Buff「自然」。

| 字段 | 值 |
|---|---|
| cardId | 20 |
| cardName | 挥舞自然 |
| cardType | Spell |
| keyword | Instant |
| effects | `[]` |
| grantBuffs | `[BuffDefs.CreateNature()]` |
| deckCount | 2 |

#### Buff「自然」定义
- `buffName = "自然"`
- `healBonus = 1`
- `hpLossImmune = true`

#### 效果 1：回复 +1
拥有「自然」Buff 的玩家，所有回复效果数值 +1。

实现：在 `CalculateCardEffects` 的 `ApplyFromCard` 之后、Buff 效果之前，检查攻击方是否有 `healBonus`，若有，`stats.AddHeal(healBonus)`。

同样在 `ResolveChoice` 的效果应用后也需要检查。

#### 效果 2：生命损失免疫
拥有「自然」Buff 的玩家，受到的所有生命损失（`hp_loss`）效果变为 0。

实现：在 `CalculateCardEffects` 的 Buff 效果之后，检查防御方是否有 `hpLossImmune`，若有，`stats.SetHpLoss(0)`。

#### Scenario: 有「自然」时打出回复牌
- **WHEN** 玩家拥有「自然」Buff
- **AND** 打出肃穆（基础 heal=1）
- **THEN** 实际回复 = 1 + 1 = 2

#### Scenario: 有「自然」时对手打出 hp_loss 牌
- **WHEN** 玩家拥有「自然」Buff
- **AND** 对手打出含 hp_loss 效果的牌
- **THEN** hp_loss 被设为 0，玩家不受影响

#### Scenario: Instant 效果
- 打出后双方各抽 1 张，playCount +1

---

### Requirement: 日升之屋（ID:21）

日升之屋是一张 Action 卡牌，其效果基于当前回合数动态计算。

| 字段 | 值 |
|---|---|
| cardId | 21 |
| cardName | 日升之屋 |
| cardType | Action |
| keyword | None |
| effects | `[{ key: "rising_sun", value: 1 }]` |
| deckCount | 2 |

#### 效果「rising_sun」结算逻辑

在 `ExecuteCardResolution` 中处理 `"rising_sun"` 效果键：

```
int dmg = state.turnNumber;              // 伤害 = 当前回合数
// 对对手造成 dmg 点物理伤害
attacker.score += dmg;
opponent.damageTakenThisTurn += dmg;
int selfLoss = dmg / 2;                  // 自扣 = floor(dmg/2)
attacker.score -= selfLoss;
if (attacker.score < 0) attacker.score = 0;
for (int i = 0; i < dmg; i++)            // 抽 dmg 张牌
{
    if (state.sharedDrawPileCardIds.Count > 0)
    {
        attacker.handCardIds.Add(state.sharedDrawPileCardIds[0]);
        state.sharedDrawPileCardIds.RemoveAt(0);
    }
}
```

> 注意：`rising_sun` 效果在 `ExecuteCardResolution` 中作为一个整体处理（不走标准效果统计流程），直接操作分数和手牌。

#### Scenario: 第 3 回合打出日升之屋
- **WHEN** 当前 turnNumber = 3，玩家打出日升之屋
- **THEN** 对对手造成 3 点伤害（对手 damageTakenThisTurn +3）
- **AND** 出牌方 score +3（伤害加分）
- **AND** 出牌方自扣 floor(3/2) = 1 点生命
- **AND** 出牌方抽 3 张牌

#### Scenario: 第 4 回合打出日升之屋
- **WHEN** 当前 turnNumber = 4
- **THEN** 对对手造成 4 点伤害
- **AND** 自扣 floor(4/2) = 2 点生命
- **AND** 抽 4 张牌

---

## MODIFIED Requirements

### Requirement: GameState 新增字段

`GameState` SHALL 新增以下字段：

| 字段 | 类型 | 默认值 | 说明 |
|---|---|---|---|
| turnNumber | int | 1 | 全局回合计数（第几回合） |
| fieldChoiceIndex | int | -1 | 烈阳之子场地抉择选项索引（-1=无） |

### Requirement: PlayerBuff 新增字段

`PlayerBuff` SHALL 新增以下字段：

| 字段 | 类型 | 默认值 | 说明 |
|---|---|---|---|
| healBonus | int | 0 | 回复加成 |
| hpLossImmune | bool | false | 生命损失免疫 |

### Requirement: BuffDefs 新增工厂方法

```csharp
public static PlayerBuff CreateNature()
{
    return new PlayerBuff
    {
        buffName = "自然",
        healBonus = 1,
        hpLossImmune = true
    };
}
```

### Requirement: HasResponseInHand 检查 unresponsive 效果

在 `HasResponseInHand` 开头增加：
- 获取 pendingCard
- 若 pendingCard 的 effects 中含有 `{ key: "unresponsive" }`，直接返回 false

### Requirement: RequestRespondPlay 检查 unresponsive 效果

在 `RequestRespondPlay` 中增加：
- 检查 pendingCard 是否有 `"unresponsive"` 效果键
- 若有，error = "该卡牌不可被响应"，返回 null

### Requirement: CalculateCardEffects 应用 healBonus

在 `ApplyFromCard` 之后、Buff 效果之前：
- 若 `attacker.buffs` 中有 `healBonus > 0` 且 `stats.heal > 0`，则 `stats.AddHeal(healBonus)`

### Requirement: CalculateCardEffects 应用 hpLossImmune

在 Buff 效果计算之后、护盾之前：
- 若 `defender.buffs` 中有 `hpLossImmune == true`，则 `stats.SetHpLoss(0)`

### Requirement: StartTurn 触发烈阳之子场地效果

在 `StartTurn` 末尾（playCount 设置之后）：
- 若 `state.fieldCardId == 18 && state.fieldChoiceIndex == 0`：
  - `player.score += 1`

### Requirement: EndTurn 触发烈阳之子场地效果 + 回合计数

在 `EndTurn` 中，伤害转移之前：
- 若 `state.fieldCardId == 18 && state.fieldChoiceIndex == 1`：
  - `state.GetPlayer(state.currentTurnPlayerId).score -= 1`（不低于 0）

在 `EndTurn` 尾部（重置 unresponsive 之后、游戏结束检查之前）：
- `state.turnNumber++`

### Requirement: ExecuteCardResolution 处理 rising_sun 效果

在 `ExecuteCardResolution` 的效果处理部分（Instant / draw / reveal 之后、GrantBuffs 之前），新增 `"rising_sun"` 处理块，按上述公式直接操作分数和手牌。

### Requirement: InitializeGame 初始化 turnNumber

在 `InitializeGame` 中设置 `state.turnNumber = 1`。

### Requirement: ClearField 重置 fieldChoiceIndex

在 `ClearField(state)` 中增加 `state.fieldChoiceIndex = -1`。
