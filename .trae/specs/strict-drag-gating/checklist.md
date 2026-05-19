# Checklist

- [x] `HandleConfirmRequest` 中出牌方 `_canRespond` 强制为 false
- [x] `DraggableCard.CanDragCard` 静态回调字段存在
- [x] `OnBeginDrag` 开头检查 `DropAllowed` 和 `CanDragCard`
- [x] 权限被拒时 `OnBeginDrag` 直接 return，不改变 hover/浮动/拖拽状态
- [x] `GameController.CardCanBeDragged(handIndex)` 方法存在且逻辑正确
- [x] WaitingConfirm 阶段仅 Response 手牌可通过卡片级检查
- [x] Playing 阶段所有手牌可通过卡片级检查
- [x] `OnDisable` 中清除 `CanDragCard` 回调
- [x] 拖拽被拒的卡牌仍可正常 hover 上移查看
- [x] `OnCardDroppedToCenter` 的 Respond 分支仅在 `_canRespond` 且 keyword=Response 时执行（已有此防护，确认未被破坏）
