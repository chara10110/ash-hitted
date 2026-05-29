# Tasks

本任务为纯分析审查任务，不涉及代码修改。以下为分析审查步骤：

- [x] Task 1: 审查网络层操作保护（网络层分析）
  - [x] SubTask 1.1: 审查 `Client.cs` 中 `SendTracked` / `SendJson` 的连接状态守卫（`IsConnected`、`IsLoggedIn`）
  - [x] SubTask 1.2: 审查 `Client.cs` 中 `_pendingAcks` 确认-重试机制（超时、重试次数、断线逻辑）
  - [x] SubTask 1.3: 确认所有游戏操作（出牌、确认、回合结束等）均使用 `SendTracked`

- [x] Task 2: 审查阶段状态保护（GameController 核心状态分析）
  - [x] SubTask 2.1: 审查 `UpdateDropAllowed()` 中的 `DropAllowed` 赋值逻辑
  - [x] SubTask 2.2: 审查 `_canRespond` 的赋值点和消费点，确认权限隔离正确
  - [x] SubTask 2.3: 审查 `_playRequestPending` 的设置/重置时机，确认无遗漏
  - [x] SubTask 2.4: 审查 `CanEndTurn()` 条件与服务端判定的一致性

- [x] Task 3: 审查卡片级拖拽权限（DraggableCard 及 CardCanBeDragged 分析）
  - [x] SubTask 3.1: 审查 `DraggableCard.OnBeginDrag` 中 `DropAllowed` 和 `CanDragCard` 的双层检查
  - [x] SubTask 3.2: 审查 `CardCanBeDragged()` 各分支逻辑（chaosBuff、mustPlayFirst、playCount、_respondableHandIndices）

- [x] Task 4: 审查拖拽生命周期保护（归还动画中断、中心碰撞检测）
  - [x] SubTask 4.1: 审查 `OnBeginDrag` 中 `_isReturning` 中断处理
  - [x] SubTask 4.2: 审查 `OnEndDrag` 中 `CardOverlapsCenterZone` 碰撞检测与分支逻辑

- [x] Task 5: 审查UI动画状态保护（FloatingCard、HoverableCard、HandCardArranger）
  - [x] SubTask 5.1: 审查 `FloatingCard.Paused` 在拖拽/排列中的设置时机
  - [x] SubTask 5.2: 审查 `HoverableCard.HoverPaused` / `_isDragging` 的状态管理
  - [x] SubTask 5.3: 审查 `GameController.OnEnable/OnDisable` 中事件订阅/取消和静态状态清理

- [x] Task 6: 审查UI面板和按钮交互保护（DrawConfirm、DiscardSelect、ChoicePanel、EndTurnButton）
  - [x] SubTask 6.1: 审查 `DrawConfirmButton` 的 `interactable` 与 `_selectedIndices.Count` 绑定
  - [x] SubTask 6.2: 审查 `DiscardSelect` 面板的确认按钮门控和动画序列
  - [x] SubTask 6.3: 审查 `ChoicePanel` 无取消按钮的设计合理性
  - [x] SubTask 6.4: 审查 `EndTurnButton` 的 `interactable` 在 `RefreshTurnIndicator` 中正确更新

- [x] Task 7: 审查数据一致性保护（ReconcileHandWithServer、_handCardIds）
  - [x] SubTask 7.1: 审查 `ReconcileHandWithServer()` 以服务端数据为准的逻辑
  - [x] SubTask 7.2: 审查 `_handCardIds` 在 `AddCardToHand`、`DeleteCardFromHand`、`ReindexHandCards` 中的同步

# Task Dependencies
- 所有 Task 可并行执行（均为独立的代码审查任务，不涉及代码修改）
