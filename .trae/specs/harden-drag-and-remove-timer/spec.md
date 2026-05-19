# 去除倒计时 & 加固拖拽限制 & 回合流程审查 Spec

## Why
1. 倒计时机制不应存在，其代码散落多处（字段、协程、8 处调用点），需彻底清除
2. 需审查完整回合流程确认无法卡死，且拖拽出牌时机必须严格限定在仅两个合法窗口
3. 现有 `UpdateDropAllowed` 逻辑已正确但不够显式，需加固

## 回合流程审查结论

```
Playing ──出牌──> WaitingConfirm ──双方确认──> resolve
   ↑                                                  │
   └────────── SendStateUpdate ───────────────────────┘
   │ (playCount>0 && handCards>0)
   │
   └── 不能出牌时点「结束回合」──> 对手 Playing
                                       │
                                  最终双方手牌空 ──> Ended
```

**不存在卡死路径**：
- 出牌后进入 `WaitingConfirm`，自己自动确认 + 对手必须点确认按钮（`HandleConfirmRequest` 中 `isMyPlay=false` 时 `_confirmButton.SetActive(true)`），双方都确认后 resolve
- resolve 后 phase 回到 `Playing`：若 `playCount>0 && handCards>0`，`SendStateUpdate` 刷新客户端；若 `playCount==0`，回合结束按钮可点击
- 对手回合中，玩家只能看不能操作，对手操作完后轮到玩家
- `ChoicePending` 分支有独立的选择面板，选择后 resolve → 继续
- 移除倒计时不影响流程：所有状态转换均由玩家主动点击触发，无需倒计时兜底

## What Changes

### 1. 移除倒计时
- 删除字段：`_turnTimerText`、`_turnDuration`、`_turnTimerCoroutine`、`_turnTimeRemaining`
- 删除方法：`StartTurnTimer()`、`StopTurnTimer()`、`TurnTimerCountdown()`
- 删除 8 处调用点（见 tasks）

### 2. 拖拽时机显式加固
- `UpdateDropAllowed` 改为显式双条件：
  ```csharp
  DraggableCard.DropAllowed =
      (phase == GamePhase.Playing && isMyTurn)
      || (phase == GamePhase.WaitingConfirm && _canRespond);
  ```
- 语义：**仅**在自身 Playing 阶段主动出牌，或 WaitingConfirm 阶段 _canRespond=true（即对手出牌、自己有反制牌）时可拖拽
- `_canRespond` 在 `HandleResolve` 后清零，确保下一轮 Playing 阶段不受残留影响
- `_canRespond` 也在 `ReturnToLobby`、`HandleInitialDraw` 时清零

### 3. 回合结束按钮补充
- `RefreshTurnIndicator` 中回合结束按钮的可交互条件不变（`isMyTurn`），但同时调用 `UIStyleConfig.ApplyButtonStyle` 高亮已在上次完成

## Impact
- Affected specs: `smooth-game-flow`（移除了 `StopTurnTimer` 调用点）
- Affected code:
  - `Assets/Scripts/Client/GameController.cs` — 计时器移除 + `UpdateDropAllowed` 加固 + `HandleTurnStart`、`HandleConfirmRequest`、`HandleResolve`、`HandleGameEnd`、`OnEndTurnClicked`、`ReturnToLobby`

## ADDED Requirements

### Requirement: 无倒计时机制
系统 SHALL 不包含任何回合倒计时相关代码（字段、方法、调用点、UI 元素）。

#### Scenario: 新回合开始
- **WHEN** `HandleTurnStart` 被调用
- **THEN** 不启动任何计时器
- **AND** 回合横幅动画正常播放

#### Scenario: 对手出牌确认阶段
- **WHEN** `HandleConfirmRequest` 被调用且 `isMyPlay == true`（自己出的牌）
- **THEN** 不停止任何计时器（已无计时器可停）
- **AND** 自动确认逻辑不变

### Requirement: 拖拽严格限定两个合法时机
系统 SHALL 仅在以下两种时机允许拖拽卡牌：
1. `phase == Playing && isMyTurn` — 自身回合主动出牌
2. `phase == WaitingConfirm && _canRespond` — 对手出牌后，自己有反制牌可响应

其他所有时机拖拽不可用（不影响 hover、排列、抽牌动画）。

#### Scenario: 自身回合 Playing 阶段
- **WHEN** 当前 phase 为 Playing，是玩家自己回合
- **THEN** `DraggableCard.DropAllowed = true`
- **AND** 手牌可被拖到中央区域打出

#### Scenario: 对手出牌，自己有反制牌
- **WHEN** 对手出牌进入 WaitingConfirm，服务器回复 `_canRespond = true`
- **THEN** `DraggableCard.DropAllowed = true`
- **AND** 有反制标签的卡牌可拖到中央区域响应

#### Scenario: 对手出牌，自己无反制牌
- **WHEN** 对手出牌进入 WaitingConfirm，服务器回复 `_canRespond = false`
- **THEN** `DraggableCard.DropAllowed = false`
- **AND** 只能点确认按钮通过

#### Scenario: 结算阶段
- **WHEN** 进入 resolve / resolve panel 展示
- **THEN** `DraggableCard.DropAllowed = false`

#### Scenario: 对手回合
- **WHEN** 当前是对手的 Playing 阶段
- **THEN** `DraggableCard.DropAllowed = false`

### Requirement: 回合流程无卡死
系统 SHALL 在完整回合流程中不存在需超时机制才能恢复的无响应状态。

#### Scenario: 对手不确认
- **WHEN** 自己出牌后进入 WaitingConfirm，对手不操作
- **THEN** 游戏在该状态等待对手确认（不自动推进）
- **AND** 不因缺少倒计时而卡死（用户可等对手手动确认）

## MODIFIED Requirements

无

## REMOVED Requirements

### Requirement: 回合计时
**Reason**: 不需要
**Migration**: 直接删除
