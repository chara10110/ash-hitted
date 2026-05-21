# Tasks

## Phase 1: 数据模型扩展（可并行）

- [x] Task 1: PlayerBuff 新增虚弱字段 + BuffDefs 新工厂方法
  - [x] `PlayerBuff` 添加 `physicalDamageDealtReduction: int`, `magicDamageDealtReduction: int`
  - [x] `BuffDefs` 添加 `CreateWeakness()`：buffName="虚弱", physicalDamageDealtReduction=1, magicDamageDealtReduction=1

- [x] Task 2: GameCard 新增 mustPlayFirst 字段
  - [x] `GameCard` 类添加 `public bool mustPlayFirst = false`

- [x] Task 3: 在 CardLibrary 中新增五张卡牌配置（ID:29~33）
  - [x] 今晚的康桥（ID:29）：Skill / Field / keywordParam="skill" / deckCount=1
  - [x] 哲学六边形（ID:30）：Action / Field / keywordParam="action" / deckCount=1
  - [x] 鲁莽（ID:31）：Action / None / physical_damage 4 / mustPlayFirst=true / deckCount=2
  - [x] 我这把刀可是涂了毒的（ID:32）：Spell / self_hp_loss 1 + CreatePoison(4) 给对方 / deckCount=2
  - [x] 让我看看（ID:33）：Skill / 给对方结附 CreateWeakness() / deckCount=2

## Phase 2: 核心逻辑实现

- [x] Task 4: CanPlayCard 优先出牌检查
  - [x] 在 `GameLogic.CanPlayCard` 中新增检查：若手牌中存在 mustPlayFirst=true 的卡牌且当前打出卡牌不是该卡牌，禁止出牌
  - [x] 返回有意义的错误信息（如"必须优先打出鲁莽"）

- [x] Task 5: ApplyBuffEffects 实现虚弱减伤
  - [x] 在 `BuffSystem.ApplyBuffEffects` 中，处理攻击方 buffs 时，对 physicalDamageDealtReduction / magicDamageDealtReduction 进行减伤

- [x] Task 6: Buff 序列化同步 + ProcessGrantBuffs 同步新字段
  - [x] `GameManager.SerializeGameState`：PlayerBuff 序列化时包含 physicalDamageDealtReduction 和 magicDamageDealtReduction（Unity JsonUtility 自动序列化所有 public 字段）
  - [x] `GameLogic.ProcessGrantBuffs`：复制 buff 时同步新字段

- [x] Task 7: 检查并确保 ParseCardTypeFromKeyword 覆盖 "skill" 和 "action"
  - [x] 确认 `CardLibrary.ParseCardTypeFromKeyword` 已覆盖 "skill"→CardType.Skill 和 "action"→CardType.Action
  - [x] 无需补充

# Task Dependencies
- Task 1/2/3 全部可并行（Phase 1 数据模型准备）
- Task 4 依赖 Task 2/3
- Task 5 依赖 Task 1
- Task 6 依赖 Task 1
- Task 7 无依赖（纯验证/补充）
- Task 4/5/6/7 全部可并行
