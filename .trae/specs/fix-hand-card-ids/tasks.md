# Tasks

- [x] Task 1: 重构 `_handCardIds` 从 HashSet 为 List，修复同 ID 多卡显示
  - [x] 1.1 将 `_handCardIds` 声明从 `new HashSet<int>()` 改为 `new List<int>()`
  - [x] 1.2 修改 `AddCardToHand()`：`_handCardIds.Add(cardId)`（List.Add 允许重复值，自动正确）
  - [x] 1.3 修改 `ReconcileHandWithServer()`：改用清空容器 + 按服务器序逐张添加方式，不再基于 HashSet 去重
  - [x] 1.4 修改 `DeleteCardFromHand()`：改为 `_handCardIds.RemoveAt(idx)` 按位置索引删除
  - [x] 1.5 检查所有 `_handCardIds` 引用（Clear×4, Add×2, Remove×1, RemoveAt×1）均正确适配 `List<int>`
  - [x] 1.6 `_handCardIds.Clear()` 在 `HandleGameStart` 和 `ReturnToLobby` 中正确工作

- [x] Task 2: 验证修复
  - [x] 2.1 确认 `_handCardIds` 类型改为 `List<int>`
  - [x] 2.2 确认 `AddCardToHand()` 正确添加同 ID 多张卡牌
  - [x] 2.3 确认 `ReconcileHandWithServer()` 正确处理同 ID 多卡场景，开局完整显示 5 张手牌
  - [x] 2.4 确认 `DeleteCardFromHand()` 只删除目标位置的卡牌，不误删同 ID 的其余卡牌

# Task Dependencies
- 无（单文件修改，一个 task 足矣）
