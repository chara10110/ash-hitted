# Tasks

- [x] Task 1: 在 DraggableCard 中新增 `_isReturning` 字段，并修改 `ReturnToOriginalPosition` 设置/清除该标记
  - [x] 添加 `private bool _isReturning;` 字段
  - [x] 在 `ReturnToOriginalPosition` 协程开头设置 `_isReturning = true`
  - [x] 在 `ReturnToOriginalPosition` 协程末尾（after setting parent/sibling/etc）设置 `_isReturning = false`
  - [x] 在 `OnDestroy` 中清理 `_isReturning = false`

- [x] Task 2: 修改 `OnBeginDrag` — 检测返回动画进行中时，先瞬移回原位再开始新拖拽
  - [x] 在 `OnBeginDrag` 开头（停止 `_returnCoroutine` 之后），检测 `_isReturning` 是否为 true
  - [x] 若为 true：立即瞬移卡牌到 `_originalCanvasPosition`，恢复 `_originalParent`、`_originalSiblingIndex`、`_originalScale`、`rotation`、`color`
  - [x] 若为 true：恢复 `_floatingCard` 和 `_hoverableCard` 状态（调用 `_hoverableCard.OnDragEnd()`）
  - [x] 清除 `_isReturning = false`

- [x] Task 3: 修改 `HoverableCard.OnDragBegin` — 确保取消 hover 后将卡牌位置瞬间归零到静止位置
  - [x] 在 `HoverableCard.OnDragBegin` 中停止 hover 协程后，将 `_rectTransform.anchoredPosition` 立即设回 `_restPosition`
  - [x] 将 `transform.localScale` 立即设回 `_restScale`

- [x] Task 4: 修改 `DraggableCard.OnEndDrag` — 清理残留的 drag 状态
  - [x] 移除 `OnEndDrag` 中过早的 `_canvasGroup.blocksRaycasts = true`，将其移至 `ReturnToOriginalPosition` 末尾
  - [x] `_isReturning` 在 `ReturnToOriginalPosition` 开头设为 true（Task 1）

# Task Dependencies
- Task 1 是基础设施，Task 2 依赖 Task 1
- Task 3 独立，可与 Task 1/2 并行
- Task 4 依赖 Task 1
