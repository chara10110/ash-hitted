# 修复伤害计分与战鼓 Buff 逻辑 Spec

## Why
当前存在两个 bug：
1. 造成伤害时会同时增加攻击方得分 **并** 减少对手得分，但正确逻辑应为只增加攻击方得分，不减对手得分。
2. 擂响战鼓的 Buff 会在任意类型伤害（物理/法术/真实伤害）打出时都附加 +1 物理伤害，而非仅在打出物理伤害时生效。

## What Changes
- 移除所有 `ResolveCard`、`ResolveChoice`、`ApplyScoreAndCleanup`、`ResolveRespondCard` 中的对手扣分逻辑（`opponent.score -= scoreLoss`）
- 保留 `opponent.damageTakenThisTurn += scoreLoss`（用于强化条件判定）
- `ApplyBuffEffects` 中，战鼓的 `physicalDamageDealtBonus` 仅在卡牌本身有物理伤害时（`stats.physicalDamage > 0`）才附加

## Impact
- Affected specs: 无
- Affected code:
  - `Assets/Scripts/Server/GameLogic.cs` — ResolveCard、ResolveChoice、ApplyScoreAndCleanup、ResolveRespondCard
  - `Assets/Scripts/Server/BuffSystem.cs` — ApplyBuffEffects

## MODIFIED Requirements

### Requirement: 伤害计分规则
系统在结算伤害时 SHALL 只增加攻击方的得分，不再减少对手的得分。

#### Scenario: 攻击方造成伤害，仅攻击方得分增加
- **WHEN** 玩家 A 打出一张造成 5 点总攻击值的卡牌
- **THEN** 玩家 A 的分数增加 5
- **AND** 玩家 B 的分数不减少

#### Scenario: 攻击方造成伤害，对面 damageTakenThisTurn 仍记录
- **WHEN** 玩家 A 打出一张造成 5 点总攻击值的卡牌
- **THEN** 玩家 B 的 `damageTakenThisTurn` 增加 5（用于强化条件判定）

### Requirement: 战鼓 Buff 仅修正物理伤害
擂响战鼓的 `physicalDamageDealtBonus` SHALL 仅在卡牌本身造成物理伤害（`stats.physicalDamage > 0`）时才附加到物理伤害上。

#### Scenario: 纯物理伤害卡牌 + 战鼓
- **WHEN** 拥有战鼓 Buff 的玩家打出一张仅造成 3 物理伤害的卡牌
- **THEN** 最终物理伤害为 4（3 + 1 战鼓加成）

#### Scenario: 纯法术伤害卡牌 + 战鼓
- **WHEN** 拥有战鼓 Buff 的玩家打出一张仅造成 3 法术伤害的卡牌
- **THEN** 物理伤害保持为 0，法术伤害仍为 3，总攻击值 = 3

#### Scenario: 纯真实伤害卡牌 + 战鼓
- **WHEN** 拥有战鼓 Buff 的玩家打出一张仅造成 3 真实伤害的卡牌
- **THEN** 物理伤害保持为 0，真实伤害仍为 3，总攻击值 = 3
