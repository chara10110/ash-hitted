# Checklist

## CardLibrary 配置
- [x] 今晚的康桥（ID:29）：cardName="今晚的康桥", cardType=Skill, keyword=Field, keywordParam="skill", effects=[]
- [x] 今晚的康桥 deckCount=1
- [x] 哲学六边形（ID:30）：cardName="哲学六边形", cardType=Action, keyword=Field, keywordParam="action", effects=[]
- [x] 哲学六边形 deckCount=1
- [x] 鲁莽（ID:31）：cardName="鲁莽", cardType=Action, keyword=None, effects=[{ physical_damage, 4 }], mustPlayFirst=true
- [x] 鲁莽 deckCount=2
- [x] 我这把刀可是涂了毒的（ID:32）：cardName="我这把刀可是涂了毒的", cardType=Spell, effects=[{ self_hp_loss, 1 }], grantBuffs=[CreatePoison(4)], grantBuffsToOpponent=true
- [x] 我这把刀可是涂了毒的 deckCount=2
- [x] 让我看看（ID:33）：cardName="让我看看", cardType=Skill, grantBuffs=[CreateWeakness()], grantBuffsToOpponent=true
- [x] 让我看看 deckCount=2

## PlayerBuff / BuffDefs
- [x] PlayerBuff 含 physicalDamageDealtReduction: int（默认 0）
- [x] PlayerBuff 含 magicDamageDealtReduction: int（默认 0）
- [x] BuffDefs.CreateWeakness()：buffName="虚弱", physicalDamageDealtReduction=1, magicDamageDealtReduction=1

## GameCard
- [x] GameCard 含 mustPlayFirst: bool（默认 false）

## 鲁莽优先打出
- [x] CanPlayCard：若手牌中有 mustPlayFirst=true 且当前出牌不是该卡牌 → 禁止出牌
- [x] 错误信息清晰（"必须优先打出鲁莽"）
- [x] Response 出牌（RequestRespondPlay）不受 mustPlayFirst 约束

## 虚弱减伤
- [x] BuffSystem.ApplyBuffEffects：攻击方有 physicalDamageDealtReduction > 0 时物伤减少（不低于 0）
- [x] BuffSystem.ApplyBuffEffects：攻击方有 magicDamageDealtReduction > 0 时法伤减少（不低于 0）
- [x] 真实伤害不受虚弱影响
- [x] 虚弱与战鼓并存时计算正确（物伤+1 然后 -1 = 净变动 0）

## 序列化同步
- [x] GameManager.SerializeGameState：PlayerBuff 序列化包含 physicalDamageDealtReduction（Unity JsonUtility 自动序列化 public 字段）
- [x] GameManager.SerializeGameState：PlayerBuff 序列化包含 magicDamageDealtReduction
- [x] GameLogic.ProcessGrantBuffs：复制 buff 时同步 physicalDamageDealtReduction 和 magicDamageDealtReduction

## 场地无效化
- [x] ParseCardTypeFromKeyword 支持 "skill" → CardType.Skill
- [x] ParseCardTypeFromKeyword 支持 "action" → CardType.Action
- [x] 今晚的康桥 (ID:29) 为场地时，Skill 类型卡牌被无效化
- [x] 哲学六边形 (ID:30) 为场地时，Action 类型卡牌被无效化
- [x] 场地卡自身打出时不被自身无效化（ResolveCard 先检查 fieldCardId 再 SetField）

## 向后兼容
- [x] 现有 Buff 不受新字段影响（默认值为 0/false）
- [x] 现有游戏流程不受新效果键影响
- [x] 现有场地卡（唯物之光 ID:8）不受新扩展影响
