# Checklist

## CardLibrary 配置
- [x] UT（ID:12）：cardName="UT", cardType=Skill, keyword=Choice, deckCount=1
- [x] UT choiceOptions[0]：description 含"伤害加一", effects=[{ set_field_damage, 1 }]
- [x] UT choiceOptions[1]：description 含"伤害减一", effects=[{ set_field_damage, -1 }]
- [x] 白金之星（ID:13）：cardName="白金之星", cardType=Action, effects=[{ draw, 1 }]
- [x] 白金之星 grantBuffs 包含 BuffDefs.CreatePlatinum()
- [x] 白金之星 deckCount=2
- [x] 轻装上阵（ID:14）：cardName="轻装上阵", cardType=Skill, effects=[{ discard_and_add_ora, 2 }]
- [x] 轻装上阵 deckCount=2
- [x] 流醉拳（ID:15）：cardName="流醉拳", cardType=Action, keyword=Instant, effects=[{ reveal_and_filter, 3 }]
- [x] 流醉拳 deckCount=2
- [x] 枪口消音器（ID:16）：cardName="枪口消音器", cardType=Skill, grantBuffs 含 BuffDefs.CreateSilencer()
- [x] 枪口消音器 deckCount=2

## PlayerBuff / BuffDefs
- [x] PlayerBuff 含 `oraHasInstant: bool`
- [x] PlayerBuff 含 `oraGrantsShield: bool`
- [x] BuffDefs.CreatePlatinum() 返回 buffName="白金", oraHasInstant=true
- [x] BuffDefs.CreateSilencer() 返回 buffName="消音", oraGrantsShield=true

## GameState / GamePhase
- [x] GameState 含 `fieldDamageBonus: int`
- [x] GameState 含 `currentTurnUnresponsive: bool`
- [x] GameState 含 `pendingDiscardCardId: int` 和 `pendingDiscardByPlayerId: int`
- [x] GamePhase 包含 `DiscardSelect`

## 白金 Buff 机制
- [x] GetEffectiveKeyword：玩家有 oraHasInstant 且 cardId==1 时返回 Instant
- [x] 白金之星打出后玩家获得白金 Buff
- [x] 白金 Buff 存在时欧拉出牌触发 Instant（抽牌+行动+1）

## 消音 Buff 机制
- [x] ExecuteCardResolution：玩家有 oraGrantsShield 且 cardId==1 时添加 1 层盾
- [x] 有消音时打出非欧拉不触发
- [x] 无消音时打出欧拉不触发

## 场地伤害修正
- [x] UT 选项 1 设置 fieldDamageBonus = 1
- [x] UT 选项 2 设置 fieldDamageBonus = -1
- [x] CalculateCardEffects 中应用 fieldDamageBonus 到物理和法术伤害
- [x] 伤害下限为 0

## 回合响应禁止
- [x] HasResponseInHand：currentTurnUnresponsive=true 时返回 false
- [x] RequestRespondPlay：currentTurnUnresponsive=true 时拒绝
- [x] EndTurn 重置 currentTurnUnresponsive = false

## 轻装上阵
- [x] 进入 DiscardSelect 阶段
- [x] 客户端可选择手牌发送 DiscardSelect 消息
- [x] 选中卡被移除并加入弃牌堆
- [x] 2 张 cardId=1 加入手牌

## 流醉拳
- [x] Instant 效果先触发
- [x] 取牌堆顶 3 张
- [x] cardId==1 加入手牌
- [x] 非欧拉按原顺序放回牌堆顶

## draw 效果
- [x] 白金之星打出后抽 1 张牌
- [x] 抽牌空堆时不影响结算

## 向后兼容
- [x] 现有 Buff（战鼓/淬毒/盾）不受新字段影响
- [x] 现有游戏流程不受新阶段影响（不进入 DiscardSelect 则不触发）
