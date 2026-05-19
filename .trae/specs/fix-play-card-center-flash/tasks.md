# Tasks

- [x] Task 1: 删除 OnCardDroppedToCenter Playing 路径中的 `ShowCardInCenter` 调用
  - 在 `GameController.cs` 的 `OnCardDroppedToCenter()` 方法中，Playing 分支（`GamePhase.Playing && IsMyTurn`）内移除 `ShowCardInCenter(cardId);` 一行（当前在 L1117）
  - 保留 Destroy + ArrangeCards 提供即时视觉反馈

- [x] Task 2: 在 ShowCardInCenter 中添加协程保护
  - 新增 `private Coroutine _centerFadeCoroutine;` 字段
  - 在 `ShowCardInCenter` 方法中，设置 alpha 和启动新 fade-in 之前先 `StopCoroutine(_centerFadeCoroutine)` 
  - 将 `StartCoroutine(UIAnimationHelper.FadePageIn(...))` 的返回值赋给 `_centerFadeCoroutine`

- [x] Task 3: 验证 HandleConfirmRequest 中按钮逻辑的正确性
  - 确认 `ShowCardInCenter` 调用在 `_confirmButton` 操作之前
  - 确认对手端（`!isMyPlay`）正确显示确认按钮

# Task Dependencies
- Task 1 和 Task 2 相互独立，可并行执行
- Task 3 在 Task 1 完成后验证
