# Serialize Resolve Animations Spec

## Why
目前 HandleResolve 可以连续收到多个 RESOLVE 消息（如回应卡 + 原出牌先后结算），但客户端没有排队机制，导致动画可能重叠或跳过。中心卡牌溶解时无视归属地同时销毁双方卡牌，且结算动画开头缺乏视觉反馈。

## What Changes
- 结算动画串行化：添加 `_isResolving` 守卫防止并行处理，已到达的 ResolveDTO 入队等待
- 中心卡牌溶解只销毁己方卡牌（`_myDisplayArea` 子节点），对手卡牌留在原地
- HandleResolveSequence 开头加入淡青色光效（所有中心卡牌短暂闪烁），动画完成后再继续后续流程

## Impact
- Affected specs: None (new feature)
- Affected code: `GameController.cs` — `HandleResolve`, `HandleResolveSequence`, `AnimateAllCenterCards`, 新增 `AnimateResolveGlow`

## ADDED Requirements

### Requirement: Resolve Animation Serialization
系统 SHALL 确保每次只有一个 HandleResolveSequence 执行。当 _isResolving 为 true 时新到达的 RESOLVE 入队，当前动画完成后依次取出执行。

#### Scenario: 多卡连续结算
- **WHEN** 服务端先后发送两次 RESOLVE（回应卡→原出牌）
- **THEN** 客户端先完整播放第一次结算动画（含淡青光效、弹幕、伤害数字、溶解），然后才播放第二次

#### Scenario: 单次结算
- **WHEN** 服务端发送一次 RESOLVE
- **THEN** _isResolving 守卫正常设置和清除，不影响现有动画流程

### Requirement: Own-Card-Only Center Dissolve
系统 SHALL 在结算末尾的中心卡牌溶解动画中仅销毁 `_myDisplayArea` 下的卡牌。对手展示区的卡牌不被溶解特效移除。

#### Scenario: 我方攻击结算
- **WHEN** 我方打出卡牌并结算完毕
- **THEN** `_myDisplayArea` 下的卡牌播放溶解特效后销毁，`_opponentDisplayArea` 下的卡牌保持不动

#### Scenario: 对手攻击结算
- **WHEN** 对手打出卡牌并结算完毕（我方客户端视角）
- **THEN** 我方展示区卡牌播放溶解特效后销毁，对手展示区卡牌保持不动

### Requirement: Resolve Glow Effect
系统 SHALL 在 HandleResolveSequence 开头播放淡青色卡牌发光效果（所有中心卡牌短暂闪烁），此动画阻塞后续流程。

#### Scenario: 发光效果播放
- **WHEN** HandleResolveSequence 开始
- **THEN** 所有中心卡牌在约 0.25s 内闪烁淡青色光效（alpha 先升后降），动画完成后继续姿态触发、弃牌、弹幕等后续流程
