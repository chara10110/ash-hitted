# 修复三张卡牌 Bug Spec

## Why
三张卡牌存在游戏逻辑 bug：预见未来在空手牌时打出会导致游戏卡死；预谋的揭示效果是全量而非随机两张；听风之盾的护盾效果从未实际结附到玩家身上。

## What Changes
- 修复预见未来空手牌路径：手牌为空时跳过弃牌阶段，直接进入占卜流程，抽 1 张牌（无类型匹配加成）
- 修复预谋揭示逻辑：将 `reveal_all_opponent_cards` 改为随机揭示对手 2 张手牌
- 修复听风之盾护盾结附：在 `ExecuteCardResolution` 中消费 `stats.shield`，调用 `AddShieldToPlayer` 实际附加护盾

## Impact
- Affected specs: 无（新 bug 修复）
- Affected code: `GameLogic.cs`（ResolveCard 预见未来分支、CalculateCardEffects reveal 分支、ExecuteCardResolution shield 消费）、`GameManager.cs`（预见未来空手牌后续流程）

## ADDED Requirements

### Requirement: 预见未来空手牌正常结算
系统 SHALL 在打出预见未来时，若出牌方手牌为空，跳过弃牌选择阶段，直接进入占卜并结算。

#### Scenario: 手牌为空打出预见未来
- **WHEN** 玩家手牌为空时打出预见未来（cardId=109）
- **THEN** 系统跳过 `DiscardSelect` 阶段，直接进入 `Divination` 流程：占卜牌库顶最多 5 张牌
- **AND** 占卜完成后抽 1 张牌（无类型匹配加成，因为没有弃牌可比较类型）
- **AND** 游戏正常流转至下一行动

#### Scenario: 手牌非空打出预见未来
- **WHEN** 玩家手牌非空时打出预见未来
- **THEN** 保持现有流程不变：进入 `DiscardSelect` → 弃一张手牌 → 占卜 → 抽 1 张 → 若牌库顶类型与弃牌匹配则再抽 1 张

### Requirement: 预谋随机揭示对手两张手牌
系统 SHALL 在预谋（cardId=145）作为响应打出时，随机揭示对手最多 2 张手牌（若对手手牌少于 2 张则全部揭示）。

#### Scenario: 对手手牌 >= 2 张
- **WHEN** 预谋作为响应打出，对手手牌 ≥ 2 张
- **THEN** 系统从对手手牌中随机选择 2 张不同的手牌索引加入 `revealedCardIds`
- **AND** 这些被揭示的手牌对攻击方可见

#### Scenario: 对手手牌 < 2 张
- **WHEN** 预谋作为响应打出，对手手牌 < 2 张
- **THEN** 系统揭示对手所有手牌
- **AND** 若对手手牌为空则无手牌被揭示

### Requirement: 听风之盾护盾正确结附
系统 SHALL 在结算带 `effect { key: "shield" }` 的卡牌时，将 `stats.shield` 值实际附加到出牌方的 Buff 系统中。

#### Scenario: 打出听风之盾
- **WHEN** 玩家打出听风之盾（cardId=131）
- **THEN** 系统为出牌方附加 1 层护盾 buff（通过 `BuffSystem.AddShieldToPlayer`）
- **AND** 抽 1 张牌效果正常生效

#### Scenario: 其他带 shield effect 的卡牌
- **WHEN** 任意卡牌结算后 `stats.shield > 0`
- **THEN** 系统将 `stats.shield` 值附加到出牌方的护盾 buff 上
