# Tasks

## Phase 1: 数据模型扩展（可并行）

- [x] Task 1: PlayerBuff 新增字段 + BuffDefs 新工厂方法
  - [x] `PlayerBuff` 添加 `convertToTrueDamage: bool`, `bonusDamage: int`, `selfDamageDrawOne: bool`
  - [x] `BuffDefs` 添加 `CreateScorchedEarth()`, `CreateSteadfast()`

- [x] Task 2: GamePlayerState 新增字段 + EndTurn 重置
  - [x] `GamePlayerState` 添加 `physicalDamageBonusThisTurn: int`
  - [x] `EndTurn` 中重置双方 `physicalDamageBonusThisTurn = 0`

- [x] Task 3: 在 CardLibrary 中新增七张卡牌配置（ID:22~28）
  - [x] 焦土郑策（ID:22）：Skill / self_hp_loss 2 + ScorchedEarth buff / deckCount=2
  - [x] 燃烧契约（ID:23）：Skill / self_hp_loss 4 + draw 2 / deckCount=2
  - [x] 舍吾皮肉（ID:24）：Action / Instant + unresponsive / self_hp_loss 2 / deckCount=2
  - [x] 断汝筋骨（ID:25）：Action / Instant / discard_and_check_instant 1 / deckCount=2
  - [x] 枪火击溃（ID:26）：Action / Return / physical_damage 2 / deckCount=2
  - [x] 抵近射击（ID:27）：Action / Instant / self_hp_loss 1 + physical_damage 3 / deckCount=2
  - [x] 坚毅不倒（ID:28）：Skill / self_hp_loss 5 + Steadfast buff / deckCount=2

## Phase 2: 核心逻辑实现

- [x] Task 4: 实现 self_hp_loss 处理 + 坚毅抽牌
  - [x] `ExecuteCardResolution`：rising_sun 后新增 self_hp_loss 处理（score -= value, min 0）
  - [x] 若 attacker 有 selfDamageDrawOne buff → 抽 1 张

- [x] Task 5: 实现物理伤害本回合加成（舍 Buff）+ 焦土转换
  - [x] `CalculateCardEffects`：ApplyBuffEffects 前累加 physicalDamageBonusThisTurn
  - [x] `CalculateCardEffects`：fieldDamageBonus 后新增焦土转换（phys+magic → true, +bonus）

- [x] Task 6: 实现断汝筋骨弃牌增强流程
  - [x] `ResolveCard`：检测 discard_and_check_instant → 进入 DiscardSelect
  - [x] `GameManager.HandleDiscardSelect`：断汝筋骨分支 → 弃牌 + 检测 Instant 词条 + ClearPlayerBuffs(opponent) + 结算物伤 3

- [x] Task 7: 实现自伤 + 坚毅在 ResolveChoice 中的支持
  - [x] `ResolveChoice`：标准效果中处理 self_hp_loss
  - [x] 若 attacker 有 selfDamageDrawOne → 抽牌

# Task Dependencies
- Phase 1 全部可并行（Task 1/2/3）
- Task 4/5 依赖 Phase 1，可并行
- Task 6 依赖 Task 2（DiscardSelect + GamePlayerState）
- Task 7 依赖 Task 4
