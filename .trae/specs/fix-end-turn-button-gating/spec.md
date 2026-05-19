# 回合结束按钮条件门控 Spec

## Why
回合结束按钮当前仅在"我的回合"时就可交互，未检查 `playCount` 和手牌数量。在仍有出牌次数且手牌不为空时点击，服务端会拒绝并返回错误，但客户端已提前显示回合结束横幅，导致视觉混乱、玩家以为卡死。

## What Changes
- 新增客户端 `CanEndTurn()` 方法，复刻服务端判定条件：`phase == Playing`、`isMyTurn`、`playCount <= 0 || handCount <= 0`
- `RefreshTurnIndicator()` 中用 `CanEndTurn()` 决定按钮状态：
  - `CanEndTurn()` true → `interactable = true`、isPrimary 高亮样式
  - `CanEndTurn()` false 但 `isMyTurn` → `interactable = false`、普通样式
  - 非我的回合 → `interactable = false`、普通样式
- 确保 `RefreshTurnIndicator()` 在 `HandleResolve` 后生效（已存在，需验证）

## Impact
- Affected specs: `fix-turn-stall`（相关但不同 — 该 spec 处理出牌拖拽禁用）
- Affected code: `GameController.cs`

## MODIFIED Requirements
### Requirement: 回合结束按钮激活条件
玩家回合结束按钮 SHALL 仅在同时满足以下所有条件时方可交互并高亮显示：
- 当前阶段为 Playing
- 是当前玩家的回合
- 出牌次数已用完（playCount <= 0）或手牌为空（handCardIds.Count <= 0）

其他情况下按钮 SHALL 显示为禁用状态。

#### Scenario: 有出牌次数且手牌不为空
- **WHEN** 当前是玩家回合，phase=Playing，playCount>0 且手牌不为空
- **THEN** 回合结束按钮不可交互，普通样式

#### Scenario: 出牌次数用完
- **WHEN** 当前是玩家回合，phase=Playing，playCount=0
- **THEN** 回合结束按钮可交互，高亮主按钮样式

#### Scenario: 手牌为空
- **WHEN** 当前是玩家回合，phase=Playing，手牌为空
- **THEN** 回合结束按钮可交互，高亮主按钮样式

#### Scenario: 非回合玩家
- **WHEN** 当前不是玩家回合
- **THEN** 回合结束按钮不可交互，普通样式

#### Scenario: 非 Playing 阶段
- **WHEN** phase != Playing（如 WaitingConfirm）
- **THEN** 回合结束按钮不可交互，普通样式
