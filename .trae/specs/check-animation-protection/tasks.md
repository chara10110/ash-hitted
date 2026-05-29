# Tasks

本任务为纯分析审查任务，不涉及代码修改。以下为分析审查步骤：

- [x] Task 1: 审查 UIAnimationHelper.cs 全部动画
  - [x] SubTask 1.1: 审查 FadeIn / FadeOut / ScalePopIn / ScalePopOut / ExpandPanel 的参数 null 检查
  - [x] SubTask 1.2: 审查 FadeInPanel / FadeOutPanel / SwitchPanel / DelayedAction / ShowTempText / FadePageIn / ScoreBounce 的保护
  - [x] SubTask 1.3: 统计各静态方法在 GameController/StartPage/Lobby 中的调用点，交叉验证调用方是否已做保护

- [x] Task 2: 审查 GameController.cs 全部动画协程
  - [x] SubTask 2.1: 逐一审查所有 22 个 IEnumerator 方法的参数 null 检查、状态守卫、生命周期清理
  - [x] SubTask 2.2: 统计所有 StartCoroutine 调用点，标记哪些保存了协程引用、哪些未保存
  - [x] SubTask 2.3: 审查 StopCoroutine 和 OnDestroy/OnDisable 清理的完整性
  - [x] SubTask 2.4: 识别可并行重复触发的风险点（如 TryAutoPlayChaos、ShowTurnBanner）

- [x] Task 3: 审查组件级动画保护（DraggableCard / HoverableCard / FloatingCard / HandCardArranger）
  - [x] SubTask 3.1: 审查 DraggableCard 的 _isReturning / _returnCoroutine / _dragGlowCoroutine 管理
  - [x] SubTask 3.2: 审查 HoverableCard 的 _hoverCoroutine / HoverPaused / _isDragging 管理
  - [x] SubTask 3.3: 审查 FloatingCard 的 Paused / Enabled / _borderGlowCoroutine 管理
  - [x] SubTask 3.4: 审查 HandCardArranger 的 _arrangeCoroutine / _moveCoroutines 列表管理

- [x] Task 4: 审查 UI 辅助类动画（UIButtonFeedback / TransitionOverlay / AudioManager）
  - [x] SubTask 4.1: 审查 UIButtonFeedback.ScaleAnimation 的 _scaleCoroutine 引用和 OnDisable 清理
  - [x] SubTask 4.2: 审查 TransitionOverlay 的 StopAllCoroutines 使用方式和 SlideTo 保护
  - [x] SubTask 4.3: 审查 AudioManager 的 _crossfadeCoroutine 管理和 FadeMusicInRoutine 静态启动

- [x] Task 5: 审查页面级动画（StartPageController / LobbyController）
  - [x] SubTask 5.1: 审查 StartPageController 的 StartupSequenceRoutine / WaitForConnection / AutoLoginRoutine 保护
  - [x] SubTask 5.2: 审查 LobbyController 的 RequestRoomListRoutine / ToggleSettings 保护

- [x] Task 6: 风险分级和总结
  - [x] SubTask 6.1: 按风险等级（高/中/低）对所有动画分类
  - [x] SubTask 6.2: 输出保护完善动画的表彰清单
  - [x] SubTask 6.3: 输出无保护动画及修复建议清单

# Task Dependencies
- 所有 Task 可并行执行（均为独立的代码审查任务，不涉及代码修改）
