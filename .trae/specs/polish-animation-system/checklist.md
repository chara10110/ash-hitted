# Checklist

## 一、动画保护加固

### UIAnimationHelper null 参数保护
- [x] FadeIn 传入 null CanvasGroup 时 yield break，不抛异常
- [x] FadeOut 传入 null CanvasGroup 时 yield break，不抛异常
- [x] FadeInPanel 传入 null GameObject 时 yield break
- [x] FadeOutPanel 传入 null GameObject 时 yield break
- [x] ScalePopIn 传入 null RectTransform 时 yield break
- [x] ScalePopOut 传入 null RectTransform 时 yield break
- [x] ExpandPanel 传入 null RectTransform 时 yield break
- [x] FadePageIn 传入 null GameObject 时 yield break

### GameController.OnDisable 协程清理
- [x] OnDisable 中停止 _healthBarCoroutine 并置 null
- [x] OnDisable 中停止 _centerFadeCoroutine 并置 null
- [x] OnDisable 中停止 _gamePanelFadeCoroutine 并置 null
- [x] OnDisable 中停止 _drawAnimCoroutine 并置 null
- [x] OnDisable 中停止 _discardUIUpdateCoroutine 并置 null
- [x] OnDisable 中停止 _theWorldOverlayCoroutine 并置 null
- [x] OnDisable 中销毁 _theWorldOverlayGo（如有）

### HoverableCard.OnDisable 状态重置
- [x] OnDisable 重置 _isHovered = false
- [x] OnDisable 重置 _previewShown = false
- [x] OnDisable 重置 _previewTimer = -1f
- [x] OnDisable 重置 HoverPaused = false
- [x] OnDisable 停止 _hoverCoroutine（如有）

### HandCardArranger 取消时状态恢复
- [x] CancelArrange 恢复所有卡牌的 floating 状态
- [x] CancelArrange 恢复所有卡牌的 hover 状态
- [x] CancelArrange 将未完成移动的卡牌位置重置到 HomePosition

### DraggableCard 动画存活检查
- [x] PickupAnimation 每帧检查 this/gameObject，无效时 yield break
- [x] ReturnToOriginalPosition 每帧检查 this/gameObject，无效时 yield break
- [x] ReturnToOriginalPosition 有最多 3 秒超时保护
- [x] ReturnToOriginalPosition SetParent 前检查 _originalParent 有效性

### 其他组件生命周期清理
- [x] TransitionOverlay 有 OnDestroy 停止 TransitionRoutine
- [x] StartPageController OnDestroy 停止 _settingsCoroutine / _moreOptionsCoroutine
- [x] LobbyController OnDisable 停止 _settingsCoroutine / _statusCoroutine

## 二、缺失体验动画

### 普通可出牌卡牌视觉发光
- [x] FloatingCard 有 SetPlayableGlow(bool) 方法
- [x] 通用发光为柔金色边框呼吸灯（区别于绿色 Cancel 和蓝色 Instant）
- [x] 自身回合 playCount>0 时所有可出牌点亮
- [x] phase 切换或 playCount 耗尽时熄灭

### 初始手牌入场动画
- [x] 首次手牌初始化时逐张从 _drawPileArea 飞入
- [x] 每张卡牌之间有 0.1 秒间隔
- [x] 非首次同步手牌时不播放入场动画
- [x] 入场动画不阻塞后续游戏流程

### 卡牌翻面动画
- [x] FlyOpponentCardAndReveal 卡背到达后播放 Y 轴翻面
- [x] 翻面动画时长约 0.25 秒
- [x] 翻面中途切换为正面图片
- [x] Reveal 公开手牌时对目标卡播放翻面

### 高伤害特效
- [x] 单次 maxDamage >= 5 时 ShakeScreen 使用强度 12f / 0.3s
- [x] 红色闪屏覆盖层 alpha 0→0.3→0，0.2 秒
- [x] 闪屏动画正确清理，不残留

### 抽牌堆与弃牌堆视觉区分
- [x] _discardPileArea 独立于 _drawPileArea
- [x] AnimateCardToDiscardPile 飞向 _discardPileArea
- [x] 弃牌堆有独立的计数显示或视觉区分

## 三、动画风格统一

### AnimateCardToDiscardPile
- [x] 使用 UIAnimationHelper.EaseOutCubic 缓动
- [x] handIndex 参数已移除
- [x] PlayDiscardAnimationAndSend 调用处已同步更新

## 四、全流程联调

- [ ] 无反制全流程测试通过：自身出牌→对手动画→确认跳过→结算→回合结束→回合切换
- [ ] 有反制全流程测试通过：自身出牌→对手动画→对手反制→反制动画→结算→继续出牌
- [ ] 抉择牌出牌流程测试通过：打出抉择牌→抉择面板→对手动画→确认跳过→结算
- [ ] 多轮出牌后回合切换正常
