# 动画保护机制审查 Spec

## Why
客户端使用大量 Unity 原生 Coroutine + Lerp 动画（无 DOTween），覆盖抽牌、出牌、归位、悬停、浮动、结算、面板淡入淡出、血量条过渡、屏幕震动等场景。部分动画缺乏状态守卫、协程引用管理或参数 null 检查，可能在 GameObject 销毁/禁用时引发异常或并行重复播放。需要全面审查所有动画的保护完备性。

## What Changes
- 审查全部 11 个文件中的 40+ 个 IEnumerator/Routine/Lerp 动画
- 按保护维度（协程引用管理、状态守卫、参数 null 检查、生命周期清理）逐项打分
- 标记缺乏保护的动画及其风险等级
- 输出审查结论（不修改代码，仅审查）

## Impact
- Affected specs: `analyze-client-protection-mechanisms`（其第五层已覆盖 Floating/Hover/Arranger，本次扩展至全部动画）、`smooth-game-flow`、`fix-game-animation-flow`
- Affected code:
  - `Assets/Scripts/Common/UIAnimationHelper.cs` — 11 个动画协程（工具类）
  - `Assets/Scripts/Client/GameController.cs` — 22 个 IEnumerator + N 个 StartCoroutine 调用点
  - `Assets/Scripts/Client/DraggableCard.cs` — 拾取/归位/光晕 3 个动画
  - `Assets/Scripts/Client/HoverableCard.cs` — 悬停抬升/下落 2 个动画
  - `Assets/Scripts/Client/FloatingCard.cs` — 浮动循环 + 边界光晕 2 个动画
  - `Assets/Scripts/Client/HandCardArranger.cs` — 排列序列 + 单牌移动 2 个动画
  - `Assets/Scripts/Common/TransitionOverlay.cs` — 过渡滑动 1 个动画
  - `Assets/Scripts/Common/UIButtonFeedback.cs` — 按钮缩放 1 个动画
  - `Assets/Scripts/Common/AudioManager.cs` — 交叉淡入淡出 2 个动画
  - `Assets/Scripts/Network/StartPageController.cs` — 启动序列 + 等待连接 + 面板展开 3+ 动画
  - `Assets/Scripts/Network/LobbyController.cs` — 面板展开 1 个动画

---

## 动画保护维度定义

每个动画按以下 4 个维度评估：

| 维度 | 含义 | 满分 |
|------|------|------|
| **A. 协程引用管理** | 是否保存 `Coroutine` 引用，启动前先停止旧协程 | ★★★ |
| **B. 状态守卫** | 是否有 `_isAnimating` / `_isReturning` / `Paused` 等标志防止并行/重叠 | ★★★ |
| **C. 参数 null 检查** | 接入参数或依赖的组件是否在动画开始前检查 null | ★★★ |
| **D. 生命周期清理** | OnDestroy/OnDisable 中是否停止协程、重置标志 | ★★★ |

---

## 逐文件动画审查

### 文件 1：UIAnimationHelper.cs（动画工具类）

| 动画 | 行号 | A.引用管理 | B.状态守卫 | C.null检查 | D.清理 | 结论 |
|------|------|:---:|:---:|:---:|:---:|------|
| `ExpandPanel` | L33-L47 | ☆☆☆ 静态方法无引用 | ☆☆☆ 无状态守卫 | ☆☆☆ 参数 panel 未检查 | ☆☆☆ 静态方法无人管理 | ⚠️ 风险：调用方传 null 直接抛异常 |
| `FadeIn` | L49-L65 | ☆☆☆ 静态方法无引用 | ☆☆☆ 无状态守卫 | ☆☆☆ cg 参数未检查 | ☆☆☆ 无人管理 | ⚠️ 风险：传 null CanvasGroup 抛异常 |
| `FadeOut` | L67-L83 | ☆☆☆ 同上 | ☆☆☆ 无状态守卫 | ☆☆☆ cg 参数未检查 | ☆☆☆ 同上 | ⚠️ 风险：同上 |
| `ScalePopIn` | L85-L101 | ☆☆☆ 同上 | ☆☆☆ 无状态守卫 | ☆☆☆ target 参数未检查 | ☆☆☆ 同上 | ⚠️ 风险：传 null RectTransform 抛异常 |
| `ScalePopOut` | L103-L119 | ☆☆☆ 同上 | ☆☆☆ 无状态守卫 | ☆☆☆ target 参数未检查 | ☆☆☆ 同上 | ⚠️ 风险：同上 |
| `FadeInPanel` | L121-L125 | ☆☆☆ 同上 | ☆☆☆ 无状态守卫 | ★☆☆ GetOrAddCanvasGroup 无 null 保护 | ☆☆☆ 同上 | ⚠️ 传入 null GameObject 会抛异常 |
| `FadeOutPanel` | L127-L131 | ☆☆☆ 同上 | ☆☆☆ 无状态守卫 | ★☆☆ 同上 | ☆☆☆ 同上 | ⚠️ 同上 |
| `SwitchPanel` | L133-L140 | ☆☆☆ 同上 | ☆☆☆ 无状态守卫 | ★☆☆ from 有 null 检查，to 无 | ☆☆☆ 同上 | ⚠️ to 参数无保护 |
| `DelayedAction` | L142-L146 | ☆☆☆ 同上 | ☆☆☆ 无状态守卫 | ★★☆ action?.Invoke() | ☆☆☆ 同上 | ✅ 可接受 |
| `ShowTempText` | L148-L155 | ☆☆☆ 同上 | ☆☆☆ 无状态守卫 | ★★★ text == null yield break | ☆☆☆ 同上 | ✅ 完善 |
| `FadePageIn` | L157-L172 | ☆☆☆ 同上 | ☆☆☆ 无状态守卫 | ★★☆ 懒加载 CanvasGroup | ☆☆☆ 同上 | ✅ 可接受 |
| `ScoreBounce` | L174-L216 | ☆☆☆ 同上 | ☆☆☆ 无状态守卫 | ★★★ text == null yield break | ☆☆☆ 同上 | ✅ 完善 |

---

### 文件 2：GameController.cs（核心控制器，动画最密集）

#### 有协程引用保护（优秀）：

| 动画 | 行号 | 引用变量 | 停旧启新模式 | 结论 |
|------|------|----------|:---:|------|
| `AnimateHealthBars` | L1217-L1263 | `_healthBarCoroutine` | ✅ 先停后启 L1213-1214 | ✅ 完善 |
| `HideResolvePanelAfterDelay` | L1976-L1981 | 不需要 | 内部只调 SetActive | ✅ 可接受 |
| `ShowTurnBanner` | L1983-L1991 | 调用方不存引用 | ⚠️ 可能并行触发 | ⚠️ 无防重复 |
| `ShowTurnBannerAndSendEndTurn` | L2007-L2014 | 调用方不存引用 | ⚠️ 同上 | ⚠️ 同上 |
| `AnimateDrawBatch` | L1419-L1428 | `_drawAnimCoroutine` | ✅ 先停后启 L1866-1869 | ✅ 完善 |
| `AnimateOpponentDrawBatch` | L1430-L1436 | 调用方不存引用 | ⚠️ 未停旧协程 L1165 | ⚠️ 可能重叠 |
| `TheWorldOverlayRoutine` | L3416-L3469 | `_theWorldOverlayCoroutine` | ✅ 先停后启 L3333-3334 | ✅ 完善 |
| `ShakeScreen` | L3471-L3488 | 调用方不存引用 | ⚠️ 未停旧协程 L1769 | ⚠️ 可能重叠 |
| `RefreshDiscardButtonState` | L2891-L2903 | `_discardUIUpdateCoroutine` | ✅ 停止 L2939 | ✅ 完善 |
| `HandleOpponentConfirmCoroutine` | L1681-L1701 | 调用方不存引用 | ⚠️ 未停旧协程 L1678 | ⚠️ 但业务上不会重复触发 |
| `HandleResolveSequence` | L1773-L1823 | 调用方不存引用 | ⚠️ 未停旧协程 L1732 | ⚠️ 同上 |
| `ReconcileHandCoroutine` | L1825-L1884 | 调用方不存引用 | ⚠️ 未停旧协程 | ⚠️ 多次触发可能重叠 |
| `PlayDiscardAnimationAndSend` | L2955-L2976 | 调用方不存引用 | ⚠️ 未停旧协程 L2952 | ⚠️ 可能重叠 |
| `FlyOpponentCardAndReveal` | L2358-L2389 | 调用方不存引用 | ⚠️ 未停旧协程 L2350 | ⚠️ 可能重叠 |
| `AnimateResolveCard` | L2459-L2522 | `_centerFadeCoroutine` | ✅ 先停后启 L2415-2416 | ✅ 完善 |
| `AnimateSelfDraw` | L2564-L2598 | 通过 AnimateDrawBatch 间接管理 | ✅ `_drawAnimCoroutine` | ✅ 完善 |
| `AnimateOpponentDraw` | L2600-L2641 | 通过 AnimateOpponentDrawBatch 间接 | ⚠️ 无保护 | ⚠️ 同上 |

#### 无保护的 StartCoroutine 调用（面向用户动画）：

| 调用位置 | 行号 | 启动的动画 | 风险 |
|----------|------|----------|------|
| L510 | `FadeInPanel(_drawPanel)` | 选牌面板淡入 | 面板销毁时协程继续 → 异常 |
| L672 | `TryAutoPlayChaos()` | 混沌自动出牌 | 缺少防重复标记，可并行 |
| L672 | `DelayedInitHand()` | 延迟初始化手牌 | 同上 |
| L746 | `ScalePopIn(...)` | 抉择面板弹出 | 面板销毁时异常 |
| L892 | `HideChoiceModal()` | 选择弹窗消失 | 同上 |
| L998 | `ShowTurnBanner(...)` | 回合横幅 | 可能并行 |
| L1678 | `HandleOpponentConfirmCoroutine` | 对手确认等待 | 业务上不会重复 |
| L1732 | `HandleResolveSequence` | 结算序列 | 同上 |
| L1769 | `ShakeScreen(...)` | 屏幕震动 | 可能重叠 |
| L2022 | `FadeInPanel(_endPanel)` | 结束面板淡入 | 面板销毁时异常 |
| L2350 | `FlyOpponentCardAndReveal` | 对手牌飞行 | 可能重叠 |
| L2844 | `SendResponseAckAfterDelay` | 延迟发送回执 | 无引用，无法取消 |

**汇总**：GameController 中有 **12+ 个 StartCoroutine 调用未保存引用**，其中 **6 个有游戏性风险**（重叠播放/对象销毁时继续运行）。

---

### 文件 3：DraggableCard.cs（拖拽卡牌）

| 动画 | 行号 | A.引用管理 | B.状态守卫 | C.null检查 | D.清理 | 结论 |
|------|------|:---:|:---:|:---:|:---:|------|
| `PickupAnimation` | L185-L218 | ★★☆ 无专用引用 | ★★☆ 依赖 `_isReturning` 但不直接守卫拾取 | ★★☆ `_floatingCard != null` 三元保护 | ☆☆☆ 无 OnDestroy 停止 | ✅ 可接受 |
| `ReturnToOriginalPosition` | L255-L303 | ★★★ `_returnCoroutine` 先停后启 | ★★★ `_isReturning` 状态守卫 | ★★★ `_floatingCard`/`_cardImage` null 保护 | ★★★ OnDestroy 停止 | ✅ 优秀 |
| `AnimateDragGlow` | L446-L464 | ★★☆ `_dragGlowCoroutine` 引用 | ☆☆☆ 无防重复（while 循环中检查） | ★★☆ 循环中检查 `_dragGlowGo`/`_dragGlowImage` | ★★☆ DestroyDragGlow 在 OnEndDrag 调用 | ✅ 可接受 |

---

### 文件 4：HoverableCard.cs（悬停效果）

| 动画 | 行号 | A.引用管理 | B.状态守卫 | C.null检查 | D.清理 | 结论 |
|------|------|:---:|:---:|:---:|:---:|------|
| `HoverUp` | L220-L251 | ★★★ `_hoverCoroutine` 先停后启 | ★★☆ 无显式 `_isAnimating` 但通过 OnDragBegin 间接保护 | ★★☆ `_floatingCard != null` 三元 | ★★★ OnDestroy 停止 | ✅ 优秀 |
| `HoverDown` | L253-L295 | ★★★ 同上 | ★★☆ 同上 | ★★☆ 同上 | ★★★ 同上 | ✅ 优秀 |

---

### 文件 5：FloatingCard.cs（浮动效果）

| 动画 | 行号 | A.引用管理 | B.状态守卫 | C.null检查 | D.清理 | 结论 |
|------|------|:---:|:---:|:---:|:---:|------|
| 浮动 Update 循环 | L129-L141 | N/A (Update) | ★★★ `Enabled && !Paused` 双重守卫 | ★☆☆ 无 null 检查 | N/A | ✅ 优秀 |
| `AnimateBorderGlow` | L371-L428 | ★★☆ `_borderGlowCoroutine` | ☆☆☆ 无防重复（while 循环中检查） | ★★☆ `_borderGlowGo`/`_borderGlowImage`/`_glowParticles` null 检查 | ★★★ OnDestroy 调用 DestroyBorderGlow | ✅ 可接受 |

---

### 文件 6：HandCardArranger.cs（手牌排列）

| 动画 | 行号 | A.引用管理 | B.状态守卫 | C.null检查 | D.清理 | 结论 |
|------|------|:---:|:---:|:---:|:---:|------|
| `ArrangeSequence` | L91-L158 | ★★★ `_arrangeCoroutine` 先停后启 | ★★★ PauseAllFloating+Hover 保护 | ★★☆ cards.Count==0 yield break | ★★★ CancelArrange+OnDestroy | ✅ 优秀 |
| `MoveCardTo` | L160-L186 | ★★★ `_moveCoroutines` List 跟踪 | ★★★ 序列受 ArrangeSequence 驱动 | ★★★ card == null 二次检查 | ★★★ 遍历停止所有 | ✅ 优秀 |

---

### 文件 7：TransitionOverlay.cs（场景过渡）

| 动画 | 行号 | A.引用管理 | B.状态守卫 | C.null检查 | D.清理 | 结论 |
|------|------|:---:|:---:|:---:|:---:|------|
| `TransitionRoutine` | L107-L114 | ★★☆ ShowTransition 用 `StopAllCoroutines` 粗粒度 | ☆☆☆ 无状态守卫 | ★★☆ onComplete?.Invoke() | ☆☆☆ 无 OnDestroy | ⚠️ StopAllCoroutines 可能误杀 |
| `SlideTo` | L116-L129 | ☆☆☆ 无引用 | ☆☆☆ 无守卫 | ☆☆☆ 参数未检查 | ☆☆☆ 同上 | ⚠️ 无保护 |

---

### 文件 8：UIButtonFeedback.cs（按钮反馈）

| 动画 | 行号 | A.引用管理 | B.状态守卫 | C.null检查 | D.清理 | 结论 |
|------|------|:---:|:---:|:---:|:---:|------|
| `ScaleAnimation` | L59-L72 | ★★★ `_scaleCoroutine` 先停后启 | ★★☆ 间接通过 `_isHovered`/`_isPressed` | ☆☆☆ 无 null 检查 | ★★★ OnDisable 停止+重置 scale | ✅ 优秀 |

---

### 文件 9：AudioManager.cs（音频交叉淡入淡出）

| 动画 | 行号 | A.引用管理 | B.状态守卫 | C.null检查 | D.清理 | 结论 |
|------|------|:---:|:---:|:---:|:---:|------|
| `CrossfadeRoutine` | L106-L130 | ★★★ `_crossfadeCoroutine` 先停后启 | ☆☆☆ 无状态守卫 | ★★☆ 调用方已检查 clip == null | ☆☆☆ 无 OnDestroy | ✅ 可接受 |
| `DelayedCrossfadeRoutine` | L100-L104 | ★☆☆ 同上引用 | ☆☆☆ 无守卫 | ☆☆☆ 无 null 检查 | ☆☆☆ 同上 | ⚠️ 延迟期间对象可能销毁 |
| `FadeMusicInRoutine` | L200-L215 | ☆☆☆ 无引用（静态方法启动） | ☆☆☆ 无守卫 | ☆☆☆ active 可能 null | ☆☆☆ 同上 | ⚠️ 静态方法无法停止 |

---

### 文件 10：StartPageController.cs（启动页）

| 动画 | 行号 | A.引用管理 | B.状态守卫 | C.null检查 | D.清理 | 结论 |
|------|------|:---:|:---:|:---:|:---:|------|
| `StartupSequenceRoutine` | L158-L182 | ☆☆☆ 无引用 | ☆☆☆ 无守卫 | ★★☆ 部分组件 null 保护 | ☆☆☆ 无 OnDestroy | ⚠️ 重复调用可能重叠 |
| `FadeInGraphic` | L184-L192 | ☆☆☆ 无引用 | ☆☆☆ 无守卫 | ☆☆☆ graphic 未检查 | ☆☆☆ 同上 | ⚠️ null 风险 |
| `WaitForConnection` | L296-L317 | ☆☆☆ 无引用 | ☆☆☆ 无守卫 | ☆☆☆ 无 null 检查 | ☆☆☆ 同上 | ⚠️ 5 秒超时内无法取消 |
| `AutoLoginRoutine` | L569-L591 | ☆☆☆ 无引用 | ☆☆☆ 无守卫 | ★☆☆ 部分 if 守卫 | ☆☆☆ 同上 | ⚠️ 同上 |
| `ShowPopupAnimated` | L687 | ☆☆☆ 无引用 | ☆☆☆ 无守卫 | ☆☆☆ 未检查 | ☆☆☆ 同上 | ⚠️ null 风险 |
| `HidePopupAnimated` | L692 | ☆☆☆ 同上 | ☆☆☆ 同上 | ☆☆☆ 同上 | ☆☆☆ 同上 | ⚠️ 同上 |
| `ToggleSettings` | L211-L236 | ★★★ `_settingsCoroutine` 先停后启 | ★★☆ 通过 `_settingsOpen` 布尔守卫 | ☆☆☆ 未检查 ExpandPanel target | ★☆☆ 无 OnDestroy 清理 | ✅ 可接受 |
| `ToggleMoreOptions` | L238-L263 | ★★★ `_moreOptionsCoroutine` 同上 | ★★☆ 通过 `_moreOptionsOpen` 布尔守卫 | ☆☆☆ 同上 | ★☆☆ 同上 | ✅ 可接受 |

---

### 文件 11：LobbyController.cs（大厅）

| 动画 | 行号 | A.引用管理 | B.状态守卫 | C.null检查 | D.清理 | 结论 |
|------|------|:---:|:---:|:---:|:---:|------|
| `RequestRoomListRoutine` | L292-L300 | ☆☆☆ 无引用 | ☆☆☆ 无守卫 | ☆☆☆ 无 null 检查 | ☆☆☆ 无 OnDestroy | ⚠️ 对象销毁时协程继续 |
| `ToggleSettings` | L418-L437 | ★★★ `_settingsCoroutine` 先停后启 | ★★☆ `_settingsOpen` 布尔守卫 | ☆☆☆ ExpandPanel target 未检查 | ★☆☆ 无 OnDestroy 清理 | ✅ 可接受 |

---

## 风险分级汇总

### 🔴 高风险（需修复）

| # | 动画 | 文件 | 问题 | 触发场景 |
|---|------|------|------|----------|
| 1 | `FadeIn` / `FadeOut` / `ScalePopIn` / `ScalePopOut` / `ExpandPanel` | UIAnimationHelper.cs | 参数无 null 检查 | 调用方传入已销毁的 CanvasGroup/RectTransform → NullReferenceException |
| 2 | GameController 中 6+ 个无引用 `StartCoroutine` | GameController.cs | 如果在协程运行期间 GameObject 被禁用/销毁，协程继续访问已销毁对象 | 断线重连、退出游戏、快速切换面板 |
| 3 | `TryAutoPlayChaos` | GameController.cs | 无防重复标记，可并行多次运行 | 混沌 buff 触发时 |

### 🟡 中风险（建议修复）

| # | 动画 | 文件 | 问题 |
|---|------|------|------|
| 4 | `ShowTurnBanner` | GameController.cs | 无防重复，连续触发会重叠 |
| 5 | `AnimateOpponentDrawBatch` | GameController.cs | 调用方未先停旧协程 |
| 6 | `ShakeScreen` | GameController.cs | 调用方未先停旧协程 |
| 7 | `FlyOpponentCardAndReveal` | GameController.cs | 同上 |
| 8 | `PlayDiscardAnimationAndSend` | GameController.cs | 同上 |
| 9 | `ReconcileHandCoroutine` | GameController.cs | 未先停旧协程 |
| 10 | `TransitionOverlay.SlideTo` | TransitionOverlay.cs | 无任何保护，StopAllCoroutines 粗粒度 |
| 11 | `AudioManager.FadeMusicInRoutine` | AudioManager.cs | 静态方法启动无法停止 |

### 🟢 低风险（可接受）

| # | 动画 | 理由 |
|---|------|------|
| 12 | `StartPageController` 各动画 | 仅在启动阶段使用，生命周期短 |
| 13 | `LobbyController` RequestRoomListRoutine | 协程已结束才可能销毁对象 |
| 14 | `HandleOpponentConfirmCoroutine` | 业务逻辑上不会重复触发 |
| 15 | `HandleResolveSequence` | 同上 |

---

## 已有保护完善的动画（表彰）

| 动画 | 保护亮点 |
|------|----------|
| `DraggableCard.ReturnToOriginalPosition` | `_returnCoroutine` 引用 + `_isReturning` 状态守卫 + OnDestroy 清理，三重保护 |
| `HoverableCard.HoverUp` / `HoverDown` | `_hoverCoroutine` 先停后启 + OnDestroy 停止 |
| `HandCardArranger.ArrangeSequence` | `_arrangeCoroutine` + `List<Coroutine>` 全量管理 + CancelArrange + OnDestroy |
| `FloatingCard.Update` 浮动循环 | `Enabled && !Paused` 双重守卫 |
| `UIButtonFeedback.ScaleAnimation` | `_scaleCoroutine` 先停后启 + OnDisable 重置 |
| `GameController.AnimateHealthBars` | `_healthBarCoroutine` 先停后启 |
| `GameController.TheWorldOverlayRoutine` | `_theWorldOverlayCoroutine` 先停后启 |
| `GameController.AnimateResolveCard` | `_centerFadeCoroutine` 先停后启 |
| `GameController.AnimateDrawBatch` | `_drawAnimCoroutine` 先停后启 |

---

## 使用动画的完整清单（按类型）

### 协程引用管理优秀（先停后启模式）：10/40
- DraggableCard.ReturnToOriginalPosition
- HoverableCard.HoverUp / HoverDown
- HandCardArranger.ArrangeSequence / MoveCardTo
- FloatingCard.AnimateBorderGlow
- UIButtonFeedback.ScaleAnimation
- AudioManager.CrossfadeRoutine
- GameController.AnimateHealthBars / AnimateResolveCard / AnimateDrawBatch / TheWorldOverlayRoutine / RefreshDiscardButtonState
- StartPageController.ToggleSettings / ToggleMoreOptions
- LobbyController.ToggleSettings

### 状态守卫良好（有 bool 标志）：8/40
- DraggableCard._isReturning + _floatingCard.Paused
- HoverableCard.HoverPaused + _isDragging
- FloatingCard.Enabled + Paused
- HandCardArranger.PauseAllFloating / PauseAllHover
- UIButtonFeedback._isHovered / _isPressed

### 无任何保护（最薄弱）：12/40
- UIAnimationHelper: FadeIn, FadeOut, ScalePopIn, ScalePopOut, ExpandPanel, SwitchPanel(to)
- GameController: TryAutoPlayChaos, DelayedInitHand, ShowTurnBanner 等无引用调用
- TransitionOverlay.SlideTo
- AudioManager.DelayedCrossfadeRoutine, FadeMusicInRoutine
- StartPageController: StartupSequenceRoutine, WaitForConnection, AutoLoginRoutine, Show/HidePopupAnimated
- LobbyController.RequestRoomListRoutine

## 总结

客户端动画保护整体呈 **两极分化**：`DraggableCard`、`HoverableCard`、`HandCardArranger`、`UIButtonFeedback` 等组件级动画保护完善，但 `UIAnimationHelper` 工具类的 **6 个静态方法无参数 null 检查** 和 `GameController` 中 **12+ 个无引用的 StartCoroutine 调用** 是最大的风险敞口。建议优先为高频调用的工具类方法增加参数校验，为游戏流程关键协程增加引用管理和防重复守卫。
