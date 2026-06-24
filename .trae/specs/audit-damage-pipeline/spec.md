# 物理/法术伤害管线审计 Spec

## Why
护盾效果曾存在 bug：`effects: [{key:"shield"}]` 设置的 `stats.shield` 无人消费，护盾从未生效。需排查物理伤害和法术伤害是否存在同类问题——即 effects 路径设置的值是否被正确消费到最终扣血。

## What Changes
- 审计结论：**物理伤害和法术伤害管线不存在同类 bug**，无需修改代码
- 将审计结论写入 `project_rules.md`，防止未来多路径混淆

## Impact
- Affected specs: 无（审计，非修复）
- Affected code: 无代码变更；仅 `project_rules.md` 新增规则条目

## ADDED Requirements
无（审计确认无需新增功能）

## Investigation Results

### 护盾 bug 回顾
`stats.shield` 被 `ApplyFromCard` 设置但从未被消费——因为护盾的实际生效路径是 `grantBuffs: [CreateShield(N)]` → `ProcessGrantBuffs` → `AddShieldToPlayer` → player buffs，而 `stats.shield` 只在 DTO 序列化时发给客户端显示，服务端从未将其转入 buff 系统。

### 伤害管线的完整路径（正常工作）

```
ResolveCard
  └─ CalculateCardEffects
       ├─ stats.ApplyFromCard(card)           ← effects 路径：SetPhysicalDamage / SetMagicDamage
       ├─ 特殊 effect key 处理                ← 如 damage_doubles_on_stance
       ├─ physicalDamageBonusThisTurn          ← 回合加成
       ├─ permanentPhysicalDamageBonus        ← 永久加成
       └─ BuffSystem.ApplyBuffEffects(stats)  ← grantBuffs 路径：AddPhysicalDamage / AddMagicDamage
  └─ ExecuteCardResolution
       ├─ scoreGain = stats.TotalOffensiveValue()  ← 聚合 physicalDamage + magicDamage + trueDamage + hpLoss
       ├─ [stance 伤害倍率修改 scoreGain]
       └─ opponent.hp -= scoreGain            ← 最终扣血
```

### 对比

| 维度 | shield | physical/magic damage | true_damage | heal | hp_loss |
|------|--------|----------------------|-------------|------|---------|
| effects 路径 | `stats.shield` | `stats.physicalDamage` | `stats.trueDamage` | `stats.heal` | `stats.hpLoss` |
| 聚合方法 | 无 | `TotalOffensiveValue()` | `TotalOffensiveValue()` | 直接读取 | `TotalOffensiveValue()` |
| 消费方式 | **无人消费**（已修） | `opponent.hp -= scoreGain` | `opponent.hp -= scoreGain` | `HealPlayer(attacker, stats.heal)` | `opponent.hp -= scoreGain` |
| 是否正常 | ✅（已修复） | ✅ | ✅ | ✅ | ✅ |

### 涉及卡牌统计

| 类型 | effects 路径卡数 | 备注 |
|------|-----------------|------|
| `KEY_PHYSICAL_DAMAGE` | 21 张 | 全部正常，通过 `TotalOffensiveValue()` 消费 |
| `KEY_MAGIC_DAMAGE` | 10 张 | 全部正常，同上 |
| 混伤（物+法） | 1 张 (cardId=123) | 正常 |
| Choice 追加伤害 | 若干 | 通过 `AddPhysicalDamage` 追加，正常 |
| Enhance 追加伤害 | 若干 | 通过 `ApplyEnhanceEffects` 追加，正常 |
