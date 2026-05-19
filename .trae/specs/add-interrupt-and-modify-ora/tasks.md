# Tasks

- [x] Task 1: 修改 CardLibrary 中欧拉（ID:1）的卡牌配置
  - [x] 将 `keyword` 设为 `CardKeyword.Enhance`
  - [x] 设置 `enhanceCondition = "each_played"`
  - [x] 设置 `enhanceEffects = new List<CardEffect> { new CardEffect { key = KEY_PHYSICAL_DAMAGE, value = 1 } }`

- [x] Task 2: 在 CardLibrary 中新增"打断施法"卡牌（ID:11）
  - [x] cardId=11, cardName="打断施法", cardType=Spell
  - [x] effects: magic_damage=1
  - [x] keyword=Response, keywordParam="spell"
  - [x] deckCount=4

- [x] Task 3: 在 GamePlayerState 中新增 cardPlayCounts 字段并初始化
  - [x] 添加 `public Dictionary<int, int> cardPlayCounts` 字段
  - [x] 在构造函数中初始化为空字典

- [x] Task 4: 增强 EnhanceSystem 支持 each_played 条件和动态倍率
  - [x] 在 `EvaluateEnhanceCondition` 的 switch 中添加 `"each_played"` 分支，调用 `CheckEachPlayed`
  - [x] 新增 `CheckEachPlayed(GamePlayerState player, GameCard card)` 检查 `cardPlayCounts[cardId] >= 2`
  - [x] 修改 `ApplyEnhanceEffects` 签名为 `(GameStats stats, GameCard card, int multiplier = 1)`
  - [x] 实现内部：`CardEffectHelper.ApplyEffect(e.key, e.value * multiplier, stats)`

- [x] Task 5: 在 GameLogic.ResolveCard 中插入打出计数递增
  - [x] 在 `CalculateCardEffects` 调用之前，当 `!nullified && card.keyword == CardKeyword.Enhance` 时调用递增逻辑
  - [x] 实现辅助方法 `IncrementCardPlayCount(GamePlayerState player, int cardId)`
  - [x] 修改 `CalculateCardEffects` 内对 `ApplyEnhanceEffects` 的调用，传入正确的 multiplier

- [x] Task 6: 在 GameLogic.ResolveChoice 中插入打出计数递增
  - [x] 在效果计算前加入同样的 `IncrementCardPlayCount` 调用（当卡牌有 Enhance 词条时）
  - [x] 修改 `ApplyEnhanceEffects` 调用传入 multiplier

# Task Dependencies
- Task 3 独立，可并行
- Task 1、Task 2 独立，可并行
- Task 4 依赖 Task 3（需要 cardPlayCounts 定义）
- Task 5 依赖 Task 4（需要新的 ApplyEnhanceEffects 签名）
- Task 6 依赖 Task 4（同上）
