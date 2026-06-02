# 动画剩余完善点 Spec

## Why
动画系统经过 `smooth-game-flow`（实体复用/归位/横幅）、`fix-game-animation-flow`（出牌→反制→结算流程）、`polish-animation-system`（保护加固+体验动画）、`check-animation-protection`（全面审查）四轮迭代后，代码层面的动画功能已全部实现且保护完备。但仍有以下几点未收尾：

1. **全流程联调测试未执行** — `fix-game-animation-flow` Task 12 和 `polish-animation-system` Task 13 均标注为未完成
2. **低风险保护缺口未修复** — `check-animation-protection` 审查发现的 4 个低/中风险点未曾处理
3. **个别边缘动画行为待优化** — 部分动画缺少防并行守卫，在极端场景下可能产生重叠

## What Changes

### 一、全流程联调测试（承接 fix-game-animation-flow / polish-animation-system）
对照已完成的 22 步出牌→反制→结算→回合切换逻辑，端到端验证 4 条路径。

### 二、低风险保护缺口修复（承接 check-animation-protection）
- TryAutoPlayChaos 添加防重复标记（中风险）
- ShowTurnBanner 添加协程引用防并行（低风险）
- ShakeScreen 调用方添加 StopCoroutine 保护（低风险）
- AudioManager.FadeMusicInRoutine 改为实例方法（低风险）

### 三、边缘动画行为加固
- TransitionOverlay 从 StopAllCoroutines 改为精确停止 TransitionRoutine
- AnimateOpponentDrawBatch 调用方添加 StopCoroutine
- FlyOpponentCardAndReveal 调用方添加 StopCoroutine
- PlayDiscardAnimationAndSend 调用方添加 StopCoroutine

## Impact
- Affected specs: `check-animation-protection`（执行其建议但未修复的低风险项）、`fix-game-animation-flow`（执行 Task 12 联调）、`polish-animation-system`（执行 Task 13 联调）
- Affected code:
  - `Assets/Scripts/Client/GameController.cs` — TryAutoPlayChaos 防重复、ShowTurnBanner/ShakeScreen 引用管理、多处 StopCoroutine
  - `Assets/Scripts/Common/AudioManager.cs` — FadeMusicInRoutine 实例化
  - `Assets/Scripts/Common/TransitionOverlay.cs` — 精确停止

## ADDED Requirements

### Requirement: TryAutoPlayChaos 防重复执行
系统 SHALL 在 TryAutoPlayChaos 中添加布尔标记防止并行触发。

#### Scenario: 多次快速调用
- **GIVEN** TryAutoPlayChaos 已在执行中
- **WHEN** 再次被调用（如网络消息乱序到达）
- **THEN** 第二次调用直接 return，不启动第二个协程

### Requirement: ShowTurnBanner 防并行
ShowTurnBanner SHALL 在启动新横幅前停止正在播放的旧横幅动画。

#### Scenario: 快速连续回合切换
- **GIVEN** 回合横幅动画正在播放（淡入→停留→淡出）
- **WHEN** 新的回合开始触发 ShowTurnBanner
- **THEN** 旧横幅动画被停止，新横幅从干净状态开始

### Requirement: ShakeScreen 防重叠
调用 ShakeScreen 的方法 SHALL 在启动前停止已存在的震动协程。

#### Scenario: 连续高伤害结算
- **GIVEN** 第一次震屏仍在播放
- **WHEN** 第二次结算触发新震屏
- **THEN** 旧震屏被停止，新震屏以正确强度播放

### Requirement: 飞行类动画调用方 StopCoroutine 保护
AnimateOpponentDrawBatch、FlyOpponentCardAndReveal、PlayDiscardAnimationAndSend 的调用方 SHALL 在 StartCoroutine 前先停止旧协程。

#### Scenario: 快速连续对手操作
- **GIVEN** 对手上一张牌的飞行/揭示动画仍在播放
- **WHEN** 对手再次出牌
- **THEN** 旧动画被停止，新动画从正确位置开始

### Requirement: TransitionOverlay 精确协程停止
TransitionOverlay.SlideTo SHALL 使用精确的协程引用停止，而非 StopAllCoroutines。

#### Scenario: 场景过渡对象上挂载了其他协程
- **GIVEN** TransitionOverlay 的 GameObject 上可能运行非动画协程
- **WHEN** 需要中断当前过渡动画
- **THEN** 只停止 TransitionRoutine，不影响其他协程

### Requirement: AudioManager.FadeMusicInRoutine 实例化
FadeMusicInRoutine SHALL 改为实例方法，允许先停后启防止重叠淡入淡出。

#### Scenario: 快速场景切换触发多次淡入
- **GIVEN** 第一次音乐淡入仍在播放
- **WHEN** 场景切换触发第二次淡入
- **THEN** 第一次淡入被停止，新淡入从正确音量开始

### Requirement: 全流程联调测试
系统 SHALL 通过以下 4 条端到端流程测试。

#### Scenario: 无反制全流程
- **WHEN** 自身出牌→对手动画→确认跳过→结算→回合结束→回合切换
- **THEN** 动画衔接流畅、无卡牌残留、无异常闪烁

#### Scenario: 有反制全流程
- **WHEN** 自身出牌→对手动画→对手反制→反制动画→结算→继续出牌
- **THEN** 展示区卡牌正确切换、发光特效正确开关、按钮状态正确

#### Scenario: 抉择牌流程
- **WHEN** 打出抉择牌→抉择面板弹出→抉择完成→对手动画→确认跳过→结算
- **THEN** 抉择面板动画正常、后续流程衔接正常

#### Scenario: 多轮出牌后回合切换
- **WHEN** 出牌后还有剩余出牌次数→继续出牌→playCount 耗尽→回合结束→回合切换
- **THEN** 每轮状态正确重置、回合切换横幅正常播放

## MODIFIED Requirements

无

## REMOVED Requirements

无
