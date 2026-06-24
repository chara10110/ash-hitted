# 修复 AI DecidePlayCard 缺少 playCount 过滤导致卡死 Spec

## Why
`DecidePlayCard` 仅用 `IsCardLevelPlayable` 过滤可打出的手牌，未检查 `playCount` 约束。当 playCount=0 时，非 Instant/Cancel 的卡牌会被选中，但 `AIPlayCard` → `RequestPlayCard` → `CanPlayCard` 因 playCount 不足返回 null，`AIPlayCard` 静默 return，AI 不换牌也不结束回合，游戏永久卡死。

## What Changes
- `DecidePlayCard`：新增 playCount 过滤——playCount≤0 时仅考虑 Instant/Cancel 卡牌（复刻 CanPlayCard 的约束）
- `AIPlayCard`：`RequestPlayCard` 失败后调用 `AIEndTurn` 兜底，防止静默卡死

## Impact
- Affected specs: 无（新 bug 修复）
- Affected code: `AIPlayer.cs`（DecidePlayCard）、`GameManager.cs`（AIPlayCard）

## ADDED Requirements

### Requirement: DecidePlayCard 必须匹配 playCount 约束
系统 SHALL 在 `DecidePlayCard` 中复刻 `CanPlayCard` 的 playCount 约束：playCount≤0 时仅 Instant/Cancel 卡牌可被打出。

#### Scenario: playCount=0 时过滤非 Instant 卡牌
- **WHEN** playCount≤0 且手牌包含普通卡牌和 Instant 卡牌
- **THEN** AI 仅评估 Instant 和 Cancel 卡牌作为可打出手牌
- **AND** 若无可打出的 Instant/Cancel 卡牌，AI 正常结束回合

#### Scenario: playCount>0 时正常评估所有卡牌
- **WHEN** playCount>0
- **THEN** 保持原有评估逻辑不变

### Requirement: AIPlayCard 失败兜底
系统 SHALL 在 `AIPlayCard` 中 RequestPlayCard 返回 null 时，调用 `AIEndTurn` 兜底结束回合，防止静默卡死。

#### Scenario: AI 选中的卡牌被 CanPlayCard 拒绝
- **WHEN** `DecidePlayCard` 选中了一张卡牌，但 `AIPlayCard` 中 `RequestPlayCard` 返回 null
- **THEN** 调用 `AIEndTurn` 结束回合，而非静默 return
