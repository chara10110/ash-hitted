# Tasks

- [x] Task 1: 修复 `HandleConfirmRequest` 中 `_canRespond` 赋值 — 仅防守方为 true
  - 修改 `GameController.cs` L710：`_canRespond = info.canRespond && !isMyPlay;`
  - 出牌方（`isMyPlay=true`）的 `_canRespond` 强制为 false

- [x] Task 2: 在 `DraggableCard` 中新增卡片级拖拽回调 `CanDragCard`
  - 添加 `public static Func<int, bool> CanDragCard;` 静态字段
  - 在 `OnBeginDrag` 最开头（`if (_isDragging) return` 之后）增加权限检查：
    - `if (!DropAllowed) return;`
    - `if (CanDragCard != null && !CanDragCard(HandIndex)) { ... return; }`
    - 注意：需要保留 hover 退出逻辑（如果之前已触发 hover），否则 hover 状态会残留
  - 如果被阻止，恢复 `HoverableCard` 的拖拽状态（如果已调用 `OnDragBegin`）

- [x] Task 3: 在 `GameController` 中注入卡片级回调
  - 在 `Awake()` 或 `Start()` 中设置 `DraggableCard.CanDragCard = CardCanBeDragged;`
  - 新增 `private bool CardCanBeDragged(int handIndex)` 方法：
    - Playing 阶段 → 始终 true（DropAllowed 已做全局检查）
    - WaitingConfirm + `_canRespond` → 检查手牌 `handIndex` 对应 cardId 的 keyword 是否为 Response
    - 其他 → false
  - 在 `OnDisable` 中清除回调：`DraggableCard.CanDragCard = null;`

- [x] Task 4: 调整 `OnBeginDrag` 中 hover 与权限检查的顺序
  - 当前 `OnBeginDrag` 开头就调用 `_hoverableCard.OnDragBegin()`，暂停浮动并改变状态
  - 将 hover/drag 状态修改移到权限检查通过之后执行
  - 确保权限被拒的卡牌仍可正常 hover（不改变状态）

# Task Dependencies
- Task 2 和 Task 3 可并行
- Task 4 依赖于 Task 2
- Task 1 独立
