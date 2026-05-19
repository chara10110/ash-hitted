# Tasks

- [x] Task 1: 缩小选牌卡牌缩放 + 清理 RectMask2D
  - [x] 在 `ShowDrawPanel` 中将 `go.transform.localScale` 从 `2.2f` 改为 `0.85f`
  - [x] 移除 `SetupDrawContainerMask` 方法及其调用（卡牌不再溢出，无需裁剪）

- [x] Task 2: 重构 `BuildHandCards` → `InitializeHandCards`（仅初始化用）
  - [x] 将 `BuildHandCards` 重命名为 `InitializeHandCards`
  - [x] 移除 diff 检测逻辑（`_previousHandCardIds`、`removedIds`、`addedIds` 等）
  - [x] 内部简化为纯 Instantiate 循环
  - [x] 新增字段 `private HashSet<int> _handCardIds = new HashSet<int>()`
  - [x] `InitializeHandCards` 末尾填充 `_handCardIds`

- [x] Task 3: 新增 `AddCardToHand(int cardId)` 方法
  - [x] Instantiate + scale + sprite + Button + DraggableCard
  - [x] 将 `cardId` 加入 `_handCardIds`，调用 `ArrangeCards`

- [x] Task 4: 新增 `RemoveCardFromHand(int cardId)` 方法
  - [x] 查找匹配子节点并 Destroy
  - [x] 从 `_handCardIds` 移除，调用 `ArrangeCards`

- [x] Task 5: 修改 `DrawCardSequence` — 临时卡动画后调用 `AddCardToHand`
  - [x] `Destroy(tempCard)` 后用 `AddCardToHand(cardId)` 替代 `BuildHandCards(me)`

- [x] Task 6: 拆分 `ShowGamePanel` — 纯文本/状态刷新
  - [x] 移除 `BuildHandCards(me)` 调用
  - [x] 首次显示时（`childCount == 0`）才调用 `InitializeHandCards`

- [x] Task 7: 缩小中央展示卡牌
  - [x] `ShowCardInCenter` 缩放从 `1.0f` 改为 `0.75f`

- [x] Task 8: 回合结束按钮高亮
  - [x] `RefreshTurnIndicator` 中 `ApplyButtonStyle(_endTurnButton, isPrimary: isMyTurn)`

# Task Dependencies
- Task 1、Task 7、Task 8 并行完成
- Task 2 是基础，已完成
- Task 3、Task 4 依赖 Task 2，已完成
- Task 5 依赖 Task 3，已完成
- Task 6 依赖 Task 2，已完成
