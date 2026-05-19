# Checklist

## CardLibrary 配置
- [x] 九日凌空（ID:17）：cardName="九日凌空", cardType=Skill, keyword=Choice, deckCount=2
- [x] 九日凌空 effects 含 `{ "unresponsive", 1 }`
- [x] 九日凌空 choiceOptions[0]：description="对对手造成2点真伤", effects=[{ true_damage, 2 }]
- [x] 九日凌空 choiceOptions[1]：description="自身回复2点生命", effects=[{ heal, 2 }]
- [x] 烈阳之子（ID:18）：cardName="烈阳之子", cardType=Skill, keyword=Choice, deckCount=1
- [x] 烈阳之子 choiceOptions[0]：description="回合开始时，自身回复1点生命", effects=[{ set_field_effect, 0 }]
- [x] 烈阳之子 choiceOptions[1]：description="回合结束时，自身扣除1点生命", effects=[{ set_field_effect, 1 }]
- [x] 肃穆（ID:19）：cardName="肃穆", cardType=Action, effects=[{ heal, 1 }], grantBuffs 含 shield(1)
- [x] 肃穆 deckCount=2
- [x] 挥舞自然（ID:20）：cardName="挥舞自然", cardType=Spell, keyword=Instant, grantBuffs 含 CreateNature()
- [x] 挥舞自然 deckCount=2
- [x] 日升之屋（ID:21）：cardName="日升之屋", cardType=Action, effects=[{ rising_sun, 1 }]
- [x] 日升之屋 deckCount=2

## PlayerBuff / BuffDefs
- [x] PlayerBuff 含 `healBonus: int`
- [x] PlayerBuff 含 `hpLossImmune: bool`
- [x] BuffDefs.CreateNature()：buffName="自然", healBonus=1, hpLossImmune=true

## GameState
- [x] GameState 含 `turnNumber: int`
- [x] GameState 含 `fieldChoiceIndex: int = -1`
- [x] InitializeGame 设置 turnNumber = 1
- [x] ClearField 设置 fieldChoiceIndex = -1

## unresponsive
- [x] HasResponseInHand：pendingCard 有 unresponsive → 返回 false
- [x] RequestRespondPlay：pendingCard 有 unresponsive → error

## 烈阳之子场地效果
- [x] ResolveChoice 处理 `"set_field_effect"` → 设置 fieldCardId + fieldChoiceIndex
- [x] StartTurn 末尾：fieldCardId==18 && fieldChoiceIndex==0 → 当前玩家 score+1
- [x] EndTurn 伤害转移前：fieldCardId==18 && fieldChoiceIndex==1 → 当前玩家 score-1（≥0）

## 自然 Buff
- [x] CalculateCardEffects：attacker 有 healBonus && stats.heal>0 → stats.heal += healBonus
- [x] CalculateCardEffects：defender 有 hpLossImmune → stats.hpLoss = 0
- [x] 肃穆（heal=1）+ 自然 → 实际回复 2

## 日升之屋
- [x] ExecuteCardResolution 处理 rising_sun
- [x] dmg = state.turnNumber
- [x] 对手 damageTakenThisTurn += dmg, attacker.score += dmg
- [x] selfLoss = dmg/2（整数除法取整）
- [x] attacker.score -= selfLoss（≥0）
- [x] 抽 dmg 张牌

## 回合计数
- [x] EndTurn 尾部 turnNumber++
- [x] turnNumber 初始值为 1

## 向后兼容
- [x] 现有 Buff（战鼓/淬毒/盾/白金/消音）不受新字段影响
- [x] 现有游戏流程不受新字段影响
