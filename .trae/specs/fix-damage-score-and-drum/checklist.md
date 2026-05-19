# Checklist

- [x] ResolveCard 中不再有 `opponent.score -= scoreLoss`
- [x] ResolveChoice 中不再有 `opponent.score -= scoreLoss`
- [x] ApplyScoreAndCleanup 中不再有 `opponent.score -= scoreLoss`
- [x] ResolveRespondCard 中不再有 `opponent.score -= scoreLoss`
- [x] 所有四处均保留 `opponent.damageTakenThisTurn += scoreLoss`
- [x] ApplyBuffEffects 中 `physicalDamageDealtBonus` 仅在 `stats.physicalDamage > 0` 时生效
