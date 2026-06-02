# Checklist

## 一、低风险保护缺口修复

- [x] TryAutoPlayChaos 有防重复标记 `_isChaosPlaying`，入口检查 true→yield break
- [x] TryAutoPlayChaos 所有 yield break 出口和末尾重置 `_isChaosPlaying = false`
- [x] ShowTurnBanner 有 `_showTurnBannerCoroutine` 引用，先停后启
- [x] ShakeScreen 有 `_shakeScreenCoroutine` 引用，先停后启
- [x] AudioManager.FadeMusicIn 启动前 StopCoroutine(_fadeMusicInCoroutine)
- [x] FadeMusicInRoutine 已是实例方法，FadeMusicIn 使用 Instance 调用

## 二、边缘动画行为加固

- [x] TransitionOverlay.ShowTransition 不再调用 StopAllCoroutines()
- [x] TransitionOverlay.ShowTransition 使用 StopCoroutine(_transitionRoutine) 精确停止
- [x] TransitionOverlay.OnDestroy 使用 StopCoroutine(_transitionRoutine) 精确停止
- [x] AnimateOpponentDrawBatch 调用前 StopCoroutine(_opponentDrawAnimCoroutine)
- [x] FlyOpponentCardAndReveal 调用前 StopCoroutine(_flyOpponentCardCoroutine)
- [x] PlayDiscardAnimationAndSend 调用前 StopCoroutine(_playDiscardAnimCoroutine)

## 三、全流程联调测试

- [ ] 无反制全流程：自身出牌→对手动画→确认跳过→结算→回合结束→回合切换，动画流畅无残留
- [ ] 有反制全流程：自身出牌→对手动画→对手反制→反制动画→结算→继续出牌，卡牌/发光/按钮状态正确
- [ ] 抉择牌流程：抉择面板弹出→抉择→对手动画→确认跳过→结算，衔接正常
- [ ] 多轮出牌：多轮→playCount 耗尽→回合结束→回合切换，状态正确重置
