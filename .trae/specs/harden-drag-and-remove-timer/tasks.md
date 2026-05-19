# Tasks

- [x] Task 1: 移除倒计时字段
  - [x] 删除 `[Header("回合计时")]` 区块及 `_turnTimerText`、`_turnDuration`
  - [x] 删除 `_turnTimerCoroutine`、`_turnTimeRemaining`

- [x] Task 2: 移除倒计时方法
  - [x] 删除 `StartTurnTimer()`
  - [x] 删除 `StopTurnTimer()`
  - [x] 删除 `TurnTimerCountdown()` 协程

- [x] Task 3: 移除所有调用点
  - [x] `HandleTurnStart`: 删除 `StartTurnTimer()`
  - [x] `HandleConfirmRequest`: 删除 `StopTurnTimer()`
  - [x] `HandleResolve`: 删除 `StopTurnTimer()`
  - [x] `OnEndTurnClicked`: 删除 `StopTurnTimer()`
  - [x] `HandleGameEnd`: 删除 `StopTurnTimer()`
  - [x] `StyleGamePanel`: 删除 `_turnTimerText` 的 `ApplyTextStyle` 调用

- [x] Task 4: UpdateDropAllowed 加固
  - [x] 将条件改为 `(phase == Playing && isMyTurn) || (phase == WaitingConfirm && _canRespond)`

# Task Dependencies
- 全部完成
