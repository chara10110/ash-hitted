# Tasks

## 一、低风险保护缺口修复（承接 check-animation-protection）

- [x] Task 1: TryAutoPlayChaos 添加防重复标记
  - [x] 1.1 在 GameController 中新增 `private bool _isChaosPlaying` 字段（L183）
  - [x] 1.2 TryAutoPlayChaos 入口检查 `_isChaosPlaying`，若为 true 则 yield break
  - [x] 1.3 每个 yield break 前置 `_isChaosPlaying = false`，方法末尾重置

- [x] Task 2: ShowTurnBanner 添加协程引用防并行
  - [x] 2.1 新增 `private Coroutine _showTurnBannerCoroutine` 字段（L184）
  - [x] 2.2 ShowTurnBanner 两处调用（HandleTurnStart L997、ShowTurnBannerAndSendEndTurn L2355）均先停后启
  - [x] 2.3 StartCoroutine 返回值赋值给 `_showTurnBannerCoroutine`

- [x] Task 3: ShakeScreen 调用方添加 StopCoroutine 保护
  - [x] 3.1 新增 `private Coroutine _shakeScreenCoroutine` 字段（L185）
  - [x] 3.2 两处 ShakeScreen 调用（L1979、L1985）均先停后启
  - [x] 3.3 StartCoroutine 返回值赋值给 `_shakeScreenCoroutine`

- [x] Task 4: AudioManager.FadeMusicIn 添加协程引用保护
  - [x] 4.1 在 AudioManager 中新增 `private Coroutine _fadeMusicInCoroutine` 字段（L45）
  - [x] 4.2 FadeMusicIn 中先 StopCoroutine(_fadeMusicInCoroutine) 再 StartCoroutine
  - [x] 4.3 FadeMusicInRoutine 已是实例方法，无需修改

## 二、边缘动画行为加固

- [x] Task 5: TransitionOverlay 精确协程停止
  - [x] 5.1 删除 ShowTransition 中的 `StopAllCoroutines()` 调用
  - [x] 5.2 使用 StopCoroutine(_transitionRoutine) + 保存引用
  - [x] 5.3 OnDestroy 同样替换为精确停止

- [x] Task 6: 飞行类动画调用方添加 StopCoroutine
  - [x] 6.1 `_opponentDrawAnimCoroutine` + AnimateOpponentDrawBatch 先停后启（L1180-1181）
  - [x] 6.2 `_flyOpponentCardCoroutine` + FlyOpponentCardAndReveal 先停后启（L2885-2886）
  - [x] 6.3 `_playDiscardAnimCoroutine` + PlayDiscardAnimationAndSend 先停后启（L3686-3687）

## 三、全流程联调测试（承接 fix-game-animation-flow / polish-animation-system）

- [ ] Task 7: 无反制全流程测试（需 Unity 运行）
  - [ ] 7.1 自身出牌→展示区显示→对手动画→确认跳过→结算→回合结束→回合切换
  - [ ] 7.2 验证动画衔接流畅、无卡牌残留、无异常闪烁

- [ ] Task 8: 有反制全流程测试（需 Unity 运行）
  - [ ] 8.1 自身出牌→展示区显示→对手动画→对手反制→反制动画→结算→继续出牌
  - [ ] 8.2 验证展示区卡牌正确切换、发光特效正确开关、按钮状态正确

- [ ] Task 9: 抉择牌出牌流程测试（需 Unity 运行）
  - [ ] 9.1 打出抉择牌→抉择面板弹出→抉择完成→对手动画→确认跳过→结算
  - [ ] 9.2 验证抉择面板动画正常、后续流程衔接正常

- [ ] Task 10: 多轮出牌后回合切换测试（需 Unity 运行）
  - [ ] 10.1 出牌后还有剩余出牌次数→继续出牌→playCount 耗尽→回合结束→回合切换
  - [ ] 10.2 验证每轮状态正确重置、回合切换横幅正常播放

# Task Dependencies

| 任务 | 依赖 |
|------|------|
| Task 1-6 | 全部完成 ✅ |
| Task 7-10（联调测试） | 依赖 Task 1-6 全部完成（保证测试环境稳定） |

**并行执行建议：**
- Task 1-6 已并行完成
- Task 7-10 需在 Unity Editor 中启动客户端和服务器进行手动联调，4 条路径可依次验证
