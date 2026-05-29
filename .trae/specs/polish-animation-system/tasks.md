# Tasks

## 一、动画保护加固

- [x] Task 1: UIAnimationHelper 添加 null 参数守卫
  - [x] 1.1 FadeIn / FadeOut 在入口检查 canvasGroup == null → yield break
  - [x] 1.2 FadeInPanel / FadeOutPanel 在入口检查 panel == null → yield break
  - [x] 1.3 ScalePopIn / ScalePopOut 在入口检查 target == null → yield break
  - [x] 1.4 ExpandPanel 在入口检查 panel == null → yield break
  - [x] 1.5 FadePageIn 在入口检查 go == null → yield break

- [x] Task 2: GameController.OnDisable 补全协程清理
  - [x] 2.1 停止 _healthBarCoroutine、_centerFadeCoroutine、_gamePanelFadeCoroutine、_drawAnimCoroutine、_discardUIUpdateCoroutine、_theWorldOverlayCoroutine 并置 null
  - [x] 2.2 若 _theWorldOverlayGo 存在则 Destroy

- [x] Task 3: HoverableCard 新增 OnDisable 状态重置
  - [x] 3.1 新增 OnDisable 方法，重置 _isHovered=false、_previewShown=false、_previewTimer=-1f、HoverPaused=false
  - [x] 3.2 停止 _hoverCoroutine（如有）

- [x] Task 4: HandCardArranger.CancelArrange 强化状态恢复
  - [x] 4.1 在停止 _arrangeCoroutine 后，遍历所有卡牌恢复 floating/hover 状态
  - [x] 4.2 对未完成移动的卡牌重置 anchoredPosition 到 HomePosition

- [x] Task 5: DraggableCard 动画存活检查与超时保护
  - [x] 5.1 PickupAnimation 每帧检查 `this == null` 或 `gameObject == null`，无效则 yield break
  - [x] 5.2 ReturnToOriginalPosition 同上，并增加最多 3 秒超时保护
  - [x] 5.3 ReturnToOriginalPosition 在 SetParent 前检查 `_originalParent` 是否有效，无效则 Destroy 自身

- [x] Task 6: TransitionOverlay / StartPageController / LobbyController 生命周期清理
  - [x] 6.1 TransitionOverlay 新增 OnDestroy，停止 TransitionRoutine
  - [x] 6.2 StartPageController OnDestroy 停止 _settingsCoroutine、_moreOptionsCoroutine
  - [x] 6.3 LobbyController OnDisable 停止 _settingsCoroutine、_statusCoroutine

## 二、缺失体验动画

- [x] Task 7: 普通可出牌卡牌视觉发光
  - [x] 7.1 在 FloatingCard 中新增通用可打出发光方法 `SetPlayableGlow(bool)`，使用柔金色边框呼吸灯（区别于 Cancel 的绿色/Instant 的蓝色）
  - [x] 7.2 在 GameController.UpdateDropAllowed 中为所有可出牌卡牌调用 SetPlayableGlow(true)
  - [x] 7.3 在不可出牌时（phase 切换 / playCount 耗尽）调用 SetPlayableGlow(false)

- [x] Task 8: 初始手牌入场动画
  - [x] 8.1 新增 `AnimateInitialHandDraw(List<int> cardIds)` 协程，逐张从 _drawPileArea 飞入手牌容器
  - [x] 8.2 修改 HandleGameStart / ReconcileHandWithServer：首次初始化手牌时调用入场动画，非首次直接实例化
  - [x] 8.3 使用 _handCardsInitialized 标记区分首次与后续同步

- [x] Task 9: 卡牌翻面动画
  - [x] 9.1 新增 `FlipCardReveal(GameObject backCard, Sprite frontSprite)` 协程：Y 轴 0.25s 旋转缩窄→切换图片→展开
  - [x] 9.2 在 FlyOpponentCardAndReveal 中卡背到达后调用翻面动画替代直接 ShowCardInCenter
  - [x] 9.3 Reveal 公开手牌时对目标卡牌播放翻面动画

- [x] Task 10: 高伤害加重屏幕震动 + 红色闪屏
  - [x] 10.1 修改 ShakeScreen：当 damage>=5 时强度 12f/0.3s
  - [x] 10.2 新增 FlashScreenRed 协程：0.2s 半透明红色覆盖层 alpha 0→0.3→0
  - [x] 10.3 在 HandleResolve 中 maxDamage>=5 时同时触发 ShakeScreen 和 FlashScreenRed

- [x] Task 11: 抽牌堆与弃牌堆视觉区分
  - [x] 11.1 新增 `[SerializeField] Transform _discardPileArea` 字段（弃牌堆区域）
  - [x] 11.2 修改 AnimateCardToDiscardPile：飞向 _discardPileArea 而非 _drawPileArea
  - [x] 11.3 新增弃牌堆计数字段 `_myDiscardPileCountText` 和 `_opponentDiscardPileCountText`（或复用已有计数）

## 三、动画风格统一

- [x] Task 12: AnimateCardToDiscardPile 风格统一
  - [x] 12.1 将 Mathf.Lerp 线性插值替换为 UIAnimationHelper.EaseOutCubic 缓动
  - [x] 12.2 移除未使用的 handIndex 参数，调整调用方（PlayDiscardAnimationAndSend）

## 四、全流程联调测试

- [ ] Task 13: 全流程联调测试（承接 fix-game-animation-flow Task 12）
  - [ ] 13.1 无反制全流程：自身出牌→对手动画→确认跳过→结算→回合结束→回合切换
  - [ ] 13.2 有反制全流程：自身出牌→对手动画→反制→反制动画→结算→继续出牌
  - [ ] 13.3 抉择牌出牌流程：抉择牌→抉择面板→对手动画→确认跳过→结算
  - [ ] 13.4 多轮出牌后回合切换正常

# Task Dependencies

| 任务 | 依赖 |
|------|------|
| Task 2-6（保护加固） | 互相独立，可并行 |
| Task 7（可出牌发光） | 依赖 Task 3（FloatingCard 状态稳定） |
| Task 8（入场动画） | 独立 |
| Task 9（翻面动画） | 独立 |
| Task 10（高伤害特效） | 独立 |
| Task 11（弃牌堆区域） | 依赖 Task 12（风格统一） |
| Task 12（风格统一） | 独立 |
| Task 13（联调测试） | 依赖所有 Task 完成后执行 |

**并行分组建议：**
- 组 A（并行）：Task 1, Task 3, Task 6
- 组 B（并行）：Task 2, Task 4, Task 5
- 组 C（并行）：Task 8, Task 9, Task 10, Task 12
- 组 D：Task 7（需组 A/B 完成后）
- 组 E：Task 11
- 组 F：Task 13（所有完成后）
