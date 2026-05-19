# Checklist

## CardLibrary 配置
- [x] 焦土郑策（ID:22）：cardName="焦土郑策", cardType=Skill, effects=[{ self_hp_loss, 2 }], grantBuffs 含 ScorchedEarth
- [x] 焦土郑策 deckCount=2
- [x] 燃烧契约（ID:23）：cardName="燃烧契约", cardType=Skill, effects=[{ self_hp_loss, 4 }, { draw, 2 }]
- [x] 燃烧契约 deckCount=2
- [x] 舍吾皮肉（ID:24）：cardName="舍吾皮肉", cardType=Action, keyword=Instant, effects=[{ unresponsive, 1 }, { self_hp_loss, 2 }]
- [x] 舍吾皮肉 deckCount=2
- [x] 断汝筋骨（ID:25）：cardName="断汝筋骨", cardType=Action, keyword=Instant, effects=[{ discard_and_check_instant, 1 }]
- [x] 断汝筋骨 deckCount=2
- [x] 枪火击溃（ID:26）：cardName="枪火击溃", cardType=Action, keyword=Return, effects=[{ physical_damage, 2 }]
- [x] 枪火击溃 deckCount=2
- [x] 抵近射击（ID:27）：cardName="抵近射击", cardType=Action, keyword=Instant, effects=[{ self_hp_loss, 1 }, { physical_damage, 3 }]
- [x] 抵近射击 deckCount=2
- [x] 坚毅不倒（ID:28）：cardName="坚毅不倒", cardType=Skill, effects=[{ self_hp_loss, 5 }], grantBuffs 含 Steadfast
- [x] 坚毅不倒 deckCount=2

## PlayerBuff / BuffDefs
- [x] PlayerBuff 含 convertToTrueDamage: bool
- [x] PlayerBuff 含 bonusDamage: int
- [x] PlayerBuff 含 selfDamageDrawOne: bool
- [x] BuffDefs.CreateScorchedEarth()：buffName="焦土", convertToTrueDamage=true, bonusDamage=1
- [x] BuffDefs.CreateSteadfast()：buffName="坚毅", selfDamageDrawOne=true

## GamePlayerState / EndTurn
- [x] GamePlayerState 含 physicalDamageBonusThisTurn: int
- [x] EndTurn 重置双方 physicalDamageBonusThisTurn = 0

## self_hp_loss 处理
- [x] ExecuteCardResolution：处理 self_hp_loss → score -= value（≥0）
- [x] self_hp_loss 触发时若有 selfDamageDrawOne → 抽 1 张牌
- [x] 舍吾皮肉（ID:24）触发时同时设置 physicalDamageBonusThisTurn += 2

## 舍 Buff（physicalDamageBonusThisTurn）
- [x] CalculateCardEffects 中累加 physicalDamageBonusThisTurn 到物理伤害
- [x] EndTurn 重置 physicalDamageBonusThisTurn = 0

## 焦土 Buff
- [x] CalculateCardEffects：焦土转换 phys+magic → trueDamage + bonus
- [x] 焦土转换后 phys=0, magic=0
- [x] 焦土 Buff 存在时：欧拉基础 2 + 焦土 bonus 1 = 3 真伤

## 断汝筋骨
- [x] ResolveCard 检测 discard_and_check_instant → 进入 DiscardSelect
- [x] DiscardSelect 处理：弃牌 → 加入弃牌堆
- [x] 若弃掉卡牌为 Instant → ClearPlayerBuffs(opponent)
- [x] 断汝筋骨物理伤害 3 正常结算
- [x] Instant 效果正常触发（抽牌+行动+1）

## ResolveChoice
- [x] ResolveChoice 含 "self_hp_loss" case
- [x] self_hp_loss 带坚毅时触发抽牌

## 向后兼容
- [x] 现有 Buff 不受新字段影响
- [x] 现有游戏流程不受新效果键影响
