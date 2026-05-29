# Tasks

- [x] Task 1: 提取客户端清理方法 `ResetAllGameState`
  - [x] 在 GameController.cs 中创建 `private void ResetAllGameState()` 方法
  - [x] 将以下清理逻辑放入该方法：
    - `_currentState = null`
    - `_initialDrawCards = null`
    - `_selectedIndices.Clear()`
    - `_canRespond = false`
    - `_respondableHandIndices = null`
    - `_playRequestPending = false`
    - `_handCardIds.Clear()`
    - 销毁手牌区所有子 GameObject（hand area children）
    - `HideAllPanels()`
  - [x] 确保方法不发送网络请求（不调用 LeaveRoom）

- [x] Task 2: OnPlayAgainClicked 调用清理
  - [x] 在 `OnPlayAgainClicked` 中，发送 `RequestGameStart` 之前调用 `ResetAllGameState()`

- [x] Task 3: ReturnToLobby 复用清理方法
  - [x] 将 `ReturnToLobby` 中的重复清理代码替换为调用 `ResetAllGameState()`
  - [x] 保留 ReturnToLobby 特有的逻辑（LeaveRoom、Lobby 音乐等）

# Task Dependencies
- Task 2 依赖 Task 1
- Task 3 依赖 Task 1
