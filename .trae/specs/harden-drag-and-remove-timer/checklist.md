# Checklist

- [x] `_turnTimerText` 字段已删除
- [x] `_turnDuration` 字段已删除
- [x] `_turnTimerCoroutine` 字段已删除
- [x] `_turnTimeRemaining` 字段已删除
- [x] `StartTurnTimer()` 方法已删除
- [x] `StopTurnTimer()` 方法已删除
- [x] `TurnTimerCountdown()` 协程已删除
- [x] `HandleTurnStart` 中无 `StartTurnTimer()` 调用
- [x] `HandleConfirmRequest` 中无 `StopTurnTimer()` 调用
- [x] `HandleResolve` 中无 `StopTurnTimer()` 调用
- [x] `OnEndTurnClicked` 中无 `StopTurnTimer()` 调用
- [x] `HandleGameEnd` 中无 `StopTurnTimer()` 调用
- [x] `UpdateDropAllowed` 条件包含 `phase == WaitingConfirm && _canRespond`
- [x] 不再有独立 `_canRespond` 分支（合并到 WaitingConfirm 条件中）
- [x] 全 Client 目录无残留计时器引用
