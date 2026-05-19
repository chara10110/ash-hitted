# Tasks

- [x] Task 1: 在 DraggableCard 中新增 `HomePosition` 公共字段，并在 Awake 中初始化
  - [x] 添加 `public Vector2 HomePosition;` 字段
  - [x] 在 `Awake` 中将 `HomePosition` 初始化为 `_rectTransform.anchoredPosition`

- [x] Task 2: 修改 HandCardArranger 在排列完成后设置 HomePosition
  - [x] 在 `ArrangeSequence` 末尾为每张卡设置 `drag.HomePosition = targetPositions[i]`
  - [x] 在 `MoveCardTo` 末尾设置 `drag.HomePosition = targetPos`
  - [x] 排列时跳过 parent 不在容器内的卡牌（`child.parent != _containerRect`）

- [x] Task 3: 修改 FloatingCard，使其基准位置从 HomePosition 读取
  - [x] 在 `ResetBasePosition` 中改为读取 `DraggableCard.HomePosition` 赋值给 `_baseAnchoredPosition`
  - [x] 在 `OnEnable` 中改为读取 `DraggableCard.HomePosition` 作为初始 `_baseAnchoredPosition`

- [x] Task 4: 修改 HoverableCard，使其静止位置从 HomePosition 读取
  - [x] 新增 `_draggableCard` 引用，在 `Awake` 中获取
  - [x] 在 `OnPointerEnter` 中将 `_restPosition` 赋值改为 `_draggableCard.HomePosition`
  - [x] 在 `OnDragEnd` 中先设 `_rectTransform.anchoredPosition = _draggableCard.HomePosition` 再调用 `ResetBasePosition`

- [x] Task 5: 修改 DraggableCard.OnBeginDrag，从 HomePosition 计算 _originalCanvasPosition
  - [x] `_originalCanvasPosition` 通过 `parentRect.TransformPoint(HomePosition)` 转换计算，而非 `_rectTransform.position`
  - [x] `_isReturning` snap-back 中将 `_rectTransform.anchoredPosition` 设为 `HomePosition` 而非 `_originalCanvasPosition`

- [x] Task 6: 修改 DraggableCard.ReturnToOriginalPosition，归位后覆盖 anchoredPosition 为 HomePosition
  - [x] 在 `SetParent(_originalParent, true)` 之后，执行 `_rectTransform.anchoredPosition = HomePosition`
  - [x] 之后调用 `_floatingCard.ResetBasePosition()` 确保 FloatingCard 以 HomePosition 为基准

- [x] Task 7: 修复选牌区错位 — 在 ShowDrawPanel 中销毁 HoverableCard 和 DraggableCard
  - [x] 在 `ShowDrawPanel` 中新增销毁 `HoverableCard` 和 `DraggableCard` 组件的逻辑

- [x] Task 8: 修复手牌区卡牌大小变大 — 新增 RestingScale 作为权威静止缩放值
  - [x] DraggableCard 新增 `public Vector3 RestingScale` 属性，在 Awake 中初始化为 `transform.localScale`
  - [x] HoverableCard._restScale 在 Awake 中初始化为 `Vector3.one`（避免 Vector3.zero 默认值风险）
  - [x] HoverableCard.OnDragBegin / OnDragEnd / HoverDown 中使用 `_draggableCard.RestingScale` 替代 `_restScale`
  - [x] DraggableCard.ReturnToOriginalPosition 中使用 `RestingScale` 替代 `_originalScale` 作为最终缩放值

# Task Dependencies
- Task 1 是所有 Task 的基础
- Task 7、Task 8 独立，可与其他 Task 并行
