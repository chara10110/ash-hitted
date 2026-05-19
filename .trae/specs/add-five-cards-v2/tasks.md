# Tasks

## Phase 1: 数据模型扩展（可并行）

- [x] Task 1: PlayerBuff 新增字段 + BuffDefs 新工厂方法
  - [x] 在 `PlayerBuff` 中添加 `public bool oraHasInstant;` 和 `public bool oraGrantsShield;`
  - [x] 在 `BuffDefs` 中添加 `CreatePlatinum()` 和 `CreateSilencer()` 工厂方法

- [x] Task 2: GameState / GamePhase 新增字段和枚举值
  - [x] `GameState` 添加 `public int fieldDamageBonus;`
  - [x] `GameState` 添加 `public bool currentTurnUnresponsive;`
  - [x] `GameState` 添加 `public int pendingDiscardCardId;` 和 `public int pendingDiscardByPlayerId;`
  - [x] `GamePhase` 枚举添加 `DiscardSelect`

- [x] Task 3: 在 CardLibrary 中新增五张卡牌配置（ID:12~16）
  - [x] UT（ID:12）：Skill / Choice / 2 项场地抉择 / deckCount=1
  - [x] 白金之星（ID:13）：Action / draw 1 / Platinum buff / deckCount=2
  - [x] 轻装上阵（ID:14）：Skill / discard_and_add_ora 2 / deckCount=2
  - [x] 流醉拳（ID:15）：Action / Instant / reveal_and_filter 3 / deckCount=2
  - [x] 枪口消音器（ID:16）：Skill / Silencer buff / deckCount=2

## Phase 2: 核心逻辑实现

- [x] Task 4: 实现「白金」Buff 和「消音」Buff 机制
  - [x] 修改 `GetEffectiveKeyword`：检查白金 Buff → 欧拉返回 Instant
  - [x] 修改 `ExecuteCardResolution`：消音 Buff → 打出欧拉后 +1 盾

- [x] Task 5: 实现场地全局伤害修正
  - [x] 在 `ResolveChoice` 中处理 `"set_field_damage"` 效果键 → `state.fieldDamageBonus = value`
  - [x] 在 `CalculateCardEffects` 中应用 `fieldDamageBonus`（物理和法术伤害各加/减，下限 0）
  - [x] 在 `ResolveChoice` 的同一伤害修正处也应用

- [x] Task 6: 实现回合响应禁止
  - [x] 修改 `HasResponseInHand`：开头检查 `currentTurnUnresponsive`
  - [x] 修改 `RequestRespondPlay`：增加 `currentTurnUnresponsive` 检查
  - [x] 修改 `EndTurn`：重置 `currentTurnUnresponsive = false`

- [x] Task 7: 实现「轻装上阵」弃牌选择流程（服务端）
  - [x] 在 `ResolveCard` 中检测 `"discard_and_add_ora"` 效果 → 进入 `DiscardSelect` 阶段
  - [x] 实现 `HandleDiscardSelect` 消息处理方法
  - [x] 移除选中卡 → 加入弃牌堆
  - [x] 添加 N 张 cardId=1 到手牌
  - [x] playCount-- 并清理 pending 状态

- [x] Task 8: 实现「流醉拳」展示过滤逻辑
  - [x] 在 `ExecuteCardResolution` 中处理 `"reveal_and_filter"` 效果键
  - [x] 从牌堆顶取 N 张卡，cardId==1 加入手牌，其余放回牌堆顶（保持原顺序）

- [x] Task 9: 实现 `"draw"` 效果键通用处理
  - [x] 在 `ExecuteCardResolution` 中处理 `"draw"` 效果键
  - [x] 从共享牌堆顶抽 N 张加入出牌方手牌

## Phase 3: 客户端适配

- [x] Task 10: 客户端「轻装上阵」弃牌选择 UI
  - [x] 在 `Client.cs` 添加 `SendDiscardSelect` 方法
  - [x] 在 `NetworkMessage.cs` 添加 `TYPE_GAME_DISCARD_SELECT` 常量
  - [x] 在 `GameController.cs` 的 `OnHandCardClicked` 中处理 `DiscardSelect` 阶段

# Task Dependencies
- Phase 1 全部可并行（Task 1/2/3）
- Task 4/5/6/8/9 依赖 Phase 1，相互独立可并行
- Task 7 依赖 Task 2（DiscardSelect 阶段定义）
- Task 10 依赖 Task 7
