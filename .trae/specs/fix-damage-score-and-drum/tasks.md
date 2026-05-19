# Tasks

- [x] Task 1: 修复伤害计分逻辑 — 移除 ResolveCard 中的对手扣分
  - [x] 在 `ResolveCard` 中移除 `opponent.score -= scoreLoss` 及 `if (opponent.score < 0)` 行
  - [x] 保留 `opponent.damageTakenThisTurn += scoreLoss`

- [x] Task 2: 修复伤害计分逻辑 — 移除 ResolveChoice 中的对手扣分
  - [x] 在 `ResolveChoice` 中移除 `opponent.score -= scoreLoss` 及 `if (opponent.score < 0)` 行
  - [x] 保留 `opponent.damageTakenThisTurn += scoreLoss`

- [x] Task 3: 修复伤害计分逻辑 — 移除 ApplyScoreAndCleanup 中的对手扣分
  - [x] 在 `ApplyScoreAndCleanup` 中移除 `opponent.score -= scoreLoss` 及 `if (opponent.score < 0)` 行
  - [x] 保留 `opponent.damageTakenThisTurn += scoreLoss`

- [x] Task 4: 修复伤害计分逻辑 — 移除 ResolveRespondCard 中的对手扣分
  - [x] 在 `ResolveRespondCard` 中移除 `opponent.score -= scoreLoss` 及 `if (opponent.score < 0)` 行
  - [x] 保留 `opponent.damageTakenThisTurn += scoreLoss`

- [x] Task 5: 修复战鼓 Buff — 仅在卡牌有物理伤害时附加 bonus
  - [x] 在 `BuffSystem.ApplyBuffEffects` 中，攻击方 Buff 遍历时，仅当 `stats.physicalDamage > 0` 时才累加 `physicalDamageDealtBonus`

# Task Dependencies
- Task 1、2、3、4、5 互不依赖，可并行执行
