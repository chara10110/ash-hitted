# Tasks

- [x] Task 1: 新增客户端 `CanEndTurn()` 判定方法
  - 在 `GameController.cs` 中添加 `private bool CanEndTurn()` 方法
  - 实现判定逻辑：`_currentState != null`、`phase == Playing`、`IsMyTurn(_myPlayerId)`、`playCount <= 0 || handCardIds.Count <= 0`
  - 放置于 `RefreshTurnIndicator()` 之前

- [x] Task 2: 修改 `RefreshTurnIndicator()` 使用 `CanEndTurn()` 控制按钮
  - 用 `CanEndTurn()` 替代 `isMyTurn` 作为按钮 `interactable` 的判定
  - `CanEndTurn()` true → `interactable = true`、`isPrimary: true`
  - `CanEndTurn()` false → `interactable = false`、`isPrimary: false`

- [x] Task 3: 验证 `RefreshTurnIndicator()` 调用时机
  - 确认 `ShowGamePanel` 中调用 `RefreshTurnIndicator()`（L527）
  - 确认 `HandleTurnStart` 中调用 `RefreshTurnIndicator()`（L459）
  - 确认 `HandleStateUpdate` 中调用 `RefreshTurnIndicator()`（L473）
  - 确认结算后 `HandleResolve` → `ShowGamePanel` → `RefreshTurnIndicator` 链路正确更新按钮状态

# Task Dependencies
- Task 2 depends on Task 1
- Task 3 is independent
