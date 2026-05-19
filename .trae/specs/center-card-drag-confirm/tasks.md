# Tasks

- [x] Task 1: 新增序列化字段 — 中央展示区与确认/回应按钮
  - [x] 在 `GameController.cs` 的 Header region 中新增 `[Header("中央展示区")]`：`_centerCardArea`（Transform）、`_centerCardPrefab`（GameObject）
  - [x] 新增 `[Header("确认/回应按钮")]`：`_confirmButton`（Button）、`_respondButton`（Button），放置于游戏面板手牌区上方
  - [x] 标记旧的 `_confirmPanel` 相关字段为废弃（保留但不使用）

- [x] Task 2: 实现 DraggableCard 拖拽组件
  - [x] 新建 `Assets/Scripts/Client/DraggableCard.cs`，实现 `IBeginDragHandler`、`IDragHandler`、`IEndDragHandler`
  - [x] 拖拽开始时记录原始位置；拖拽中跟随鼠标；松开时检测是否落在中央展示区
  - [x] 拖拽到中央区域时通过回调/事件通知 GameController 出牌（`OnCardDroppedToCenter(int handIndex)`）
  - [x] 未拖到中央区域则卡牌弹回原位
  - [x] 在 `BuildHandCards` 中为每张手牌添加 `DraggableCard` 组件

- [x] Task 3: 实现中央展示区卡牌显示/清除
  - [x] 在 `GameController` 中新增方法 `ShowCardInCenter(int cardId)`：用 `_centerCardPrefab` 在 `_centerCardArea` 下实例化卡牌实体
  - [x] 新增方法 `ClearCenterCard()`：销毁中央展示区内的卡牌实例
  - [x] 在 `HandleConfirmRequest`（对手出牌时）调用 `ShowCardInCenter`
  - [x] 在 `HandleResolve` 中调用 `ClearCenterCard`
  - [x] 我方出牌时也需要 `ShowCardInCenter`（从 `HandleConfirmRequest` 的 isMyPlay 分支）

- [x] Task 4: 重写确认流程 — 使用手牌区上方按钮
  - [x] 修改 `HandleConfirmRequest`：移除 `_confirmPanel` 的引用，改为控制 `_confirmButton` / `_respondButton` 的显示
  - [x] 我方出牌时：显示中央卡牌 -> 自动确认（发送 ConfirmPlay）-> 隐藏按钮
  - [x] 对手出牌时：显示中央卡牌 -> 显示 `_confirmButton`（有响应则同时显示 `_respondButton`）
  - [x] 确认按钮点击发送 `ConfirmPlay` 并隐藏按钮
  - [x] 回应按钮点击时检查 `_selectedHandIndex >= 0`，发送 `PlayRespond`

- [x] Task 5: 集成拖拽出牌与响应
  - [x] 在 GameController 中实现 `OnCardDroppedToCenter(int handIndex)`：
    - Playing 阶段：调用 `_client?.PlayCard(handIndex)`
    - WaitingConfirm 阶段（回应模式）：检查手牌是否有 Response 词条，有则调用 `_client?.PlayRespond(handIndex)`
  - [x] 在确认/回应阶段，拖拽手牌（含 Response 词条）到中央区触发回应
  - [x] 保留 `OnHandCardClicked` 作为辅助出牌方式（点击手牌选中，再点确认/回应按钮）

- [x] Task 6: 清理旧确认面板的引用
  - [x] 从 `HideAllPanels` 移除 `_confirmPanel`
  - [x] `_pendingCardText` 的文本显示逻辑改为中央展示区可视化
  - [x] 确保 `_confirmPanel` 相关组件在 Unity Inspector 中可安全设为 null 而不报错

# Task Dependencies
- Task 3 依赖 Task 1（需要 `_centerCardArea` 和 `_centerCardPrefab` 字段）
- Task 4 依赖 Task 1、Task 3（需要按钮字段和中央展示区）
- Task 5 依赖 Task 1、Task 2、Task 4（需要拖拽组件和确认流程）
- Task 6 依赖 Task 4、Task 5（旧面板在新流程稳定后可清理）
- Task 1 和 Task 2 可并行执行
