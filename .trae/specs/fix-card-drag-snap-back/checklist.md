# Checklist

- [x] DraggableCard 新增 `_isReturning` 字段
- [x] `ReturnToOriginalPosition` 开头设置 `_isReturning = true`，末尾设置 `_isReturning = false`
- [x] `OnBeginDrag` 中检测到 `_isReturning == true` 时，先瞬移回原始位置再开始新拖拽
- [x] `OnBeginDrag` 中瞬移回位时正确恢复 parent、siblingIndex、scale、rotation、color
- [x] `OnBeginDrag` 中瞬移回位时正确恢复 `_floatingCard` 和 `_hoverableCard` 状态
- [x] `HoverableCard.OnDragBegin` 取消 hover 后立即将位置设回 `_restPosition`
- [x] `HoverableCard.OnDragBegin` 取消 hover 后立即将 scale 设回 `_restScale`
- [x] `_canvasGroup.blocksRaycasts` 在返回动画完成后才恢复（从 `OnEndDrag` 移到 `ReturnToOriginalPosition` 末尾）
- [x] 快速连续点击卡牌底部不会导致卡牌持续上移（返回期间 blocksRaycasts=false 阻止新拖拽；即使被触发，snap-back 也能正确处理）
- [x] 拖拽后不放入中央区域时卡牌正确归位到原始位置（`_originalCanvasPosition` 不再被动画中间状态污染）
- [x] 返回动画进行中再次拖拽，卡牌从正确原始位置开始新拖拽（`OnBeginDrag` 中的 snap-back 逻辑）
- [x] Hover 状态下开始拖拽，归位目标不含 hover 偏移（`OnDragBegin` 立即将位置/缩放归零）
