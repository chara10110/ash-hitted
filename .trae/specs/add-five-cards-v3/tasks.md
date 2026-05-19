# Tasks

## Phase 1: 数据模型扩展（可并行）

- [x] Task 1: PlayerBuff 新增字段 + BuffDefs 新工厂方法
  - [x] 在 `PlayerBuff` 中添加 `public int healBonus;` 和 `public bool hpLossImmune;`
  - [x] 在 `BuffDefs` 中添加 `CreateNature()` 工厂方法

- [x] Task 2: GameState 新增字段 + InitializeGame / ClearField 修改
  - [x] `GameState` 添加 `public int turnNumber;` 和 `public int fieldChoiceIndex = -1;`
  - [x] `InitializeGame` 中设置 `state.turnNumber = 1`
  - [x] `ClearField` 中增加 `state.fieldChoiceIndex = -1`

- [x] Task 3: 在 CardLibrary 中新增五张卡牌配置（ID:17~21）
  - [x] 九日凌空（ID:17）：Skill / Choice / unresponsive / 2 选 / deckCount=2
  - [x] 烈阳之子（ID:18）：Skill / Choice / set_field_effect 2 选 / deckCount=1
  - [x] 肃穆（ID:19）：Action / heal 1 + shield 1 / deckCount=2
  - [x] 挥舞自然（ID:20）：Spell / Instant / Nature buff / deckCount=2
  - [x] 日升之屋（ID:21）：Action / rising_sun / deckCount=2

## Phase 2: 核心逻辑实现（依赖 Phase 1）

- [x] Task 4: 实现 unresponsive 逻辑
  - [x] `HasResponseInHand`：检查 pendingCard 是否有 `"unresponsive"` 效果 → 返回 false
  - [x] `RequestRespondPlay`：检查 pendingCard 是否有 `"unresponsive"` 效果 → error

- [x] Task 5: 实现场地持续效果（烈阳之子）
  - [x] `ResolveChoice` 新增 `"set_field_effect"` case → 设置 fieldCardId 和 fieldChoiceIndex
  - [x] `StartTurn` 末尾：检查 fieldCardId==18 && fieldChoiceIndex==0 → 当前玩家 score+1
  - [x] `EndTurn` 伤害转移前：检查 fieldCardId==18 && fieldChoiceIndex==1 → 当前玩家 score-1

- [x] Task 6: 实现 healBonus / hpLossImmune
  - [x] `CalculateCardEffects`：ApplyFromCard 后检查 healBonus → stats.AddHeal
  - [x] `CalculateCardEffects`：Buff 效果后检查 hpLossImmune → stats.SetHpLoss(0)

- [x] Task 7: 实现 rising_sun 效果
  - [x] `ExecuteCardResolution` 中新增 `"rising_sun"` 处理块
  - [x] 公式：dmg=state.turnNumber, selfLoss=dmg/2, draw=dmg

- [x] Task 8: 实现回合计数递增
  - [x] `EndTurn` 尾部（unresponsive 重置之后、游戏结束检查之前）`state.turnNumber++`

# Task Dependencies
- Phase 1 全部可并行（Task 1/2/3）
- Task 4/5/6/7/8 依赖 Phase 1，相互独立可并行
