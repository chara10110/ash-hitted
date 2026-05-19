# 新增五张卡牌 Spec

## Why
引入五张新卡牌（UT、白金之星、轻装上阵、流醉拳、枪口消音器），大幅扩展卡牌能力和交互深度。

## What Changes

### 新增卡牌
- **ADDED** UT（ID:12）：Skill / Choice，二选一场地效果（双方伤害+1 或 -1）
- **ADDED** 白金之星（ID:13）：Action，结附"白金"Buff（欧拉瞬发）、抽1牌、本回合不可响应
- **ADDED** 轻装上阵（ID:14）：Skill，弃1手牌 → 将2张欧拉置入手牌
- **ADDED** 流醉拳（ID:15）：Action / Instant，展示牌库顶3张，欧拉入手的入
- **ADDED** 枪口消音器（ID:16）：Skill，结附"消音"Buff（打出欧拉时+1盾）

### 新系统机制
- **ADDED** `fieldDamageBonus` 到 `GameState`：场地全局伤害修正（正值=加伤，负值=减伤）
- **ADDED** `oraHasInstant` / `oraGrantsShield` 字段到 `PlayerBuff`
- **ADDED** `currentTurnUnresponsive` 到 `GameState`：本回合禁止响应
- **ADDED** 新 GamePhase `DiscardSelect`：等待玩家选择弃置手牌
- **ADDED** 新特殊效果键 `"draw"`、`"reveal_and_filter"`
- **BREAKING** `GetEffectiveKeyword` 需要检查「白金」Buff

## Impact
- Affected code:
  - `CardLibrary.cs` — 新增卡牌 ID 12~16
  - `BuffSystem.cs` / `PlayerBuff` — 新增 oraHasInstant / oraGrantsShield 字段
  - `GameLogic.cs` — GameState/GamPlayerState 新字段、新阶段、新结算逻辑
  - `GameCard.cs` — 可能需要新效果键
  - `GameManager.cs` — 处理 DiscardSelect 消息
  - `Client/GameController.cs` — UI 适配（弃牌选择界面）

---

## ADDED Requirements

---

### Requirement: UT — 场地抉择卡（ID:12）

UT 是一张 Skill 类型的 Choice 卡，提供两个场地效果选项。

| 字段 | 值 |
|---|---|
| cardId | 12 |
| cardName | UT |
| cardType | Skill |
| keyword | Choice |
| choiceOptions | 2 个选项 |
| deckCount | 1 |

#### 选项 1：伤害+1 场地
- 描述：「双方造成的物理和法术伤害加一」
- 效果：`{ key: "set_field_damage", value: 1 }`（设置 fieldDamageBonus = +1）

#### 选项 2：伤害-1 场地
- 描述：「双方造成的物理和法术伤害减一」
- 效果：`{ key: "set_field_damage", value: -1 }`（设置 fieldDamageBonus = -1）

#### Scenario: 选择选项 1 后，双方伤害均+1
- **WHEN** UT 被打出并选择选项 1
- **THEN** `state.fieldDamageBonus = 1`
- **AND** 后续任何玩家的物理和法术伤害结算时，在基础/Buff/增强计算之后、护盾抵消之前，`physicalDamage += fieldDamageBonus`, `magicDamage += fieldDamageBonus`（不低于 0）

#### Scenario: 选择选项 2 后，双方伤害均-1
- **WHEN** UT 被打出并选择选项 2
- **THEN** `state.fieldDamageBonus = -1`
- **AND** 后续伤害结算时物理和法术伤害各减 1（不低于 0）

#### Scenario: 后续打出的 UT 覆盖前一个场地
- **WHEN** UT 再次被打出
- **THEN** `fieldDamageBonus` 被新选择的值覆盖（不叠加）

---

### Requirement: 白金之星（ID:13）

白金之星是一张 Action 类型卡牌，打出后：
1. 为自身结附 Buff「白金」
2. 抽 1 张牌
3. 本回合不可被响应

| 字段 | 值 |
|---|---|
| cardId | 13 |
| cardName | 白金之星 |
| cardType | Action |
| keyword | None（不使用标准词条） |
| effects | `[{ key: "draw", value: 1 }]` |
| grantBuffs | `[BuffDefs.CreatePlatinum()]` |
| deckCount | 2 |

#### Buff「白金」定义
- `buffName = "白金"`
- `oraHasInstant = true`

#### 效果「白金」：欧拉获得瞬发
当玩家拥有「白金」Buff 时，该玩家打出的 **欧拉（ID:1）** 视为拥有 Instant 词条。

具体实现：
- 在 `GetEffectiveKeyword(card, player)` 中，若卡牌是欧拉（cardId == 1）且玩家拥有 `oraHasInstant` 的 Buff，则返回 `CardKeyword.Instant`

#### 效果「抽 1 张牌」
- 在 `ExecuteCardResolution` 中，若卡牌 effects 包含 `"draw"` 键，从共享牌堆顶抽 N 张加入出牌方手牌

#### 效果「本回合不可被响应」
- 打出白金之星后，设置 `state.currentTurnUnresponsive = true`
- 在 `HasResponseInHand` 和 `RequestRespondPlay` 中检查此标志，若为 true 则阻止响应
- 在 `EndTurn` 中重置 `currentTurnUnresponsive = false`

#### Scenario: 打出白金之星后的完整效果
- **WHEN** 玩家打出白金之星
- **THEN** 该玩家获得「白金」Buff
- **AND** 从共享牌堆顶抽 1 张加入手牌
- **AND** `currentTurnUnresponsive` 设为 true
- **AND** 本回合对手不可使用 Response 卡响应任何出牌
- **AND** 该玩家后续打出的欧拉视为 Instant（抽牌+加行动次数）

---

### Requirement: 轻装上阵（ID:14）

轻装上阵是一张 Skill 类型卡牌，需要玩家选择弃置一张手牌，然后将两张欧拉置入手牌。

| 字段 | 值 |
|---|---|
| cardId | 14 |
| cardName | 轻装上阵 |
| cardType | Skill |
| keyword | None |
| effects | `[{ key: "discard_and_add_ora", value: 2 }]` |
| deckCount | 2 |

#### 弃牌选择流程
1. 玩家打出轻装上阵 → 进入 `DiscardSelect` 阶段
2. 服务端保存 pending 信息（pendingCardId / pendingPlayedByPlayerId 等）
3. 客户端展示手牌，允许玩家点击选择一张要弃置的卡牌
4. 玩家点击某张手牌 → 客户端发送 `DiscardSelect` 网络消息（携带 handIndex）
5. 服务端验证后执行：
   - 从手牌中移除选中的卡牌，加入弃牌堆
   - 将 2 张欧拉（cardId=1）添加到手牌
   - 清理 pending 状态，回到 Playing 阶段

#### Scenario: 成功弃牌并获得欧拉
- **WHEN** 玩家打出轻装上阵
- **AND** 手牌至少 1 张（不含轻装上阵本身）
- **AND** 玩家选择弃置手牌中的某张卡
- **THEN** 该卡从手牌移除
- **AND** 2 张欧拉（ID:1）加入手牌
- **AND** 打出轻装上阵的 playCount 被消耗

#### Scenario: 手牌为空时不可打出
- **WHEN** 玩家打出轻装上阵时手牌只有轻装上阵自身
- **THEN** 出牌被拒绝（无可弃置的牌）

---

### Requirement: 流醉拳（ID:15）

流醉拳是一张 Action 类型、Instant 词条的卡牌，展示牌库顶 3 张，将其中的欧拉置入手牌。

| 字段 | 值 |
|---|---|
| cardId | 15 |
| cardName | 流醉拳 |
| cardType | Action |
| keyword | Instant |
| effects | `[{ key: "reveal_and_filter", value: 3 }]` |
| deckCount | 2 |

#### 展示和过滤流程
在 `ExecuteCardResolution` 中 Instant 处理之后：
1. 从共享牌堆顶取出最多 3 张卡
2. 遍历取出的卡：所有 cardId == 1 的卡加入出牌方手牌
3. 其余非欧拉的卡放回牌堆顶（保持原顺序）
4. 展示信息通过结算 DTO 发送给双方客户端

#### Scenario: 牌库顶 3 张有 2 张欧拉
- **WHEN** 打出流醉拳
- **AND** 牌库顶 3 张为 [欧拉, 木大, 欧拉]
- **THEN** 2 张欧拉加入手牌
- **AND** 1 张木大放回牌堆顶

#### Scenario: Instant 效果同时触发
- **WHEN** 打出流醉拳
- **THEN** Instant 效果先触发（双方各抽 1，playCount++）
- **AND** 然后执行展示过滤（取牌堆顶 3 张筛选欧拉）

---

### Requirement: 枪口消音器（ID:16）

枪口消音器是一张 Skill 类型卡牌，为自身结附 Buff「消音」。

| 字段 | 值 |
|---|---|
| cardId | 16 |
| cardName | 枪口消音器 |
| cardType | Skill |
| keyword | None |
| grantBuffs | `[BuffDefs.CreateSilencer()]` |
| deckCount | 2 |

#### Buff「消音」定义
- `buffName = "消音"`
- `oraGrantsShield = true`

#### 效果「消音」：打出欧拉时获得 1 层盾
当玩家拥有「消音」Buff 时，每次该玩家打出欧拉（ID:1）并在结算完成后，自动获得 1 层盾。

具体实现：
- 在 `ExecuteCardResolution` 中，卡牌结算完成后（分数结算之后）
- 检查出牌方是否拥有 `oraGrantsShield` 的 Buff
- 若打出的是欧拉（cardId == 1），则调用 `BuffDefs.CreateShield(1)` 添加到出牌方 buffs

#### Scenario: 有消音时打出欧拉
- **WHEN** 玩家拥有「消音」Buff
- **AND** 该玩家打出欧拉
- **THEN** 欧拉正常结算（伤害等）
- **AND** 结算后该玩家获得 1 层盾

#### Scenario: 有消音时打出非欧拉卡牌
- **WHEN** 玩家拥有「消音」Buff
- **AND** 该玩家打出非欧拉卡牌（如木大）
- **THEN** 不触发消音效果
- **AND** 不获得盾

---

## MODIFIED Requirements

### Requirement: PlayerBuff 新增字段

`PlayerBuff` 类 SHALL 新增以下字段：

| 字段 | 类型 | 默认值 | 说明 |
|---|---|---|---|
| oraHasInstant | bool | false | 白金：欧拉获得瞬发 |
| oraGrantsShield | bool | false | 消音：打出欧拉时+1盾 |

### Requirement: BuffDefs 新增工厂方法

`BuffDefs` SHALL 新增以下静态工厂方法：

```csharp
public static PlayerBuff CreatePlatinum()
{
    return new PlayerBuff { buffName = "白金", oraHasInstant = true };
}

public static PlayerBuff CreateSilencer()
{
    return new PlayerBuff { buffName = "消音", oraGrantsShield = true };
}
```

### Requirement: GameState 新增字段

`GameState` SHALL 新增以下字段：

| 字段 | 类型 | 默认值 | 说明 |
|---|---|---|---|
| fieldDamageBonus | int | 0 | 场地全局伤害修正（+1 或 -1） |
| currentTurnUnresponsive | bool | false | 本回合禁止响应 |
| pendingDiscardCardId | int | 0 | DiscardSelect 阶段的卡牌 ID |
| pendingDiscardByPlayerId | int | 0 | DiscardSelect 阶段的玩家 ID |

### Requirement: GamePhase 新增 DiscardSelect

`GamePhase` 枚举 SHALL 新增 `DiscardSelect` 值，用于轻装上阵的弃牌选择等待。

### Requirement: 新效果键处理

#### "draw" 效果键
在 `ExecuteCardResolution` 中，SHALL 处理 `"draw"` 效果键：从共享牌堆顶抽 N 张加入出牌方手牌。

#### "set_field_damage" 效果键
在 `ResolveChoice` 的 switch 中新增 `"set_field_damage"` case：设置 `state.fieldDamageBonus = value`。

#### "reveal_and_filter" 效果键
在 `ExecuteCardResolution` 中，SHALL 处理 `"reveal_and_filter"` 效果键：从牌堆顶取 N 张，cardId==1 的加入手牌，其余放回牌堆顶。

#### "discard_and_add_ora" 效果键
该键触发特殊流程：进入 `DiscardSelect` 阶段，暂停等待客户端选择弃牌。

### Requirement: GetEffectiveKeyword 考虑白金 Buff

`GetEffectiveKeyword(card, player)` SHALL 在现有逻辑之后增加检查：
- 若 `player` 拥有 `oraHasInstant` 的 Buff 且 `card.cardId == 1`
- 则返回 `CardKeyword.Instant`

### Requirement: CalculateCardEffects 考虑场地伤害修正

在 `CalculateCardEffects` 中，Buff 效果计算之后、护盾抵消之前，SHALL 应用 `fieldDamageBonus`：
- `stats.AddPhysicalDamage(state.fieldDamageBonus)`
- `stats.AddMagicDamage(state.fieldDamageBonus)`
- 若物理或法术伤害 < 0，则设为 0

### Requirement: HasResponseInHand 考虑回合响应禁止

`HasResponseInHand` SHALL 在开头增加检查：若 `state.currentTurnUnresponsive` 为 true，直接返回 false。

`RequestRespondPlay` SHALL 同样增加此检查并返回错误。

### Requirement: EndTurn 重置回合标志

`EndTurn` 中 SHALL 重置 `state.currentTurnUnresponsive = false`。

### Requirement: ExecuteCardResolution 处理消音触发

在 `ExecuteCardResolution` 末尾（分数结算之后、清理 pending 之前），SHALL 检查：
- 若 `attacker` 拥有 `oraGrantsShield` 的 Buff
- 且结算的 `cardId == 1`（欧拉）
- 则添加 1 层盾 Buff 到 `attacker.buffs`
