# 卡牌逻辑系统 Spec

## Why
全面梳理和记录当前项目中卡牌系统的完整逻辑，包括卡牌数据模型、效果结算流程、词条能力、Buff 系统和增强系统，为后续开发和维护提供准确的参考文档。

## What Changes
- 记录卡牌数据模型（GameCard、CardEffect、GameStats 等）
- 记录卡牌库定义（10 张基础卡牌的完整配置）
- 记录出牌与结算的完整生命周期流程
- 记录六大词条（Response / Enhance / Instant / Return / Choice / Field）的机制细节
- 记录 Buff 系统（战鼓 / 淬毒 / 盾）的结算逻辑
- 记录增强系统的条件判定规则

## Impact
- Affected specs: 无（纯文档记录，不影响现有功能）
- Affected code: 无代码变更

---

## 卡牌数据模型

### 1. GameCard — 卡牌定义

卡牌的核心定义类，包含一张卡牌的所有静态配置数据：

| 字段 | 类型 | 说明 |
|---|---|---|
| cardId | int | 唯一标识（1~10） |
| cardName | string | 卡牌名称 |
| cardType | CardType | 卡牌类型枚举 |
| effects | List\<CardEffect\> | 基础效果列表 |
| keyword | CardKeyword | 词条（特殊能力） |
| keywordParam | string | 词条参数（如 "action"、"spell"） |
| choiceOptions | List\<ChoiceOption\> | 抉择选项列表 |
| deckCount | int | 牌库中该卡的数量（1~6） |
| grantBuffs | List\<PlayerBuff\> | 打出时授予的 Buff |
| grantBuffsToOpponent | bool | Buff 是否授予对手 |
| enhanceEffects | List\<CardEffect\> | 增强效果（满足条件时附加） |
| enhanceCondition | string | 增强条件标识 |

提供 `Clone()` 方法用于洗牌时复制，`GetEffectValue(key)` 和 `HasEffect(key)` 用于按效果键取值和判断。

### 2. CardType — 卡牌类型枚举

| 值 | 含义 |
|---|---|
| Action | 行动 |
| Spell | 法术 |
| Skill | 技能 |
| Special | 特殊 |

### 3. CardKeyword — 卡牌词条枚举

| 值 | 含义 |
|---|---|
| None | 无词条 |
| Response | 响应：在对方出特定类型牌时可反制打出 |
| Enhance | 增强：满足条件时叠加额外效果 |
| Instant | 即时：打出后双方各抽 1 牌 + 行动次数 +1 |
| Return | 归还：打出后回到手牌（一次性，消费后标记） |
| Choice | 抉择：从多个选项中选一执行 |
| Field | 场地：设置场地效果，无效化特定类型卡牌 |

### 4. CardEffect — 效果条目

| 字段 | 类型 | 说明 |
|---|---|---|
| key | string | 效果键名 |
| value | int | 效果数值 |

支持的效果键：
- `physical_damage` — 物理伤害
- `magic_damage` — 法术伤害
- `true_damage` — 真实伤害（无视护盾）
- `poison` — 淬毒（游戏结束时扣分）
- `shield` — 护盾（吸收物理+法术伤害）
- `heal` — 回复（增加自身分数）
- `hp_loss` — 生命损失（直接扣对手分数）

（抉择特殊键：`clear_self_buffs` / `clear_opponent_buffs` / `clear_field`）

### 5. ChoiceOption — 抉择选项

| 字段 | 类型 | 说明 |
|---|---|---|
| description | string | 选项描述文本 |
| effects | List\<CardEffect\> | 选中后执行的效果列表 |

### 6. GameStats — 结算统计（运行时）

在每次卡牌结算时创建，用于累加计算本轮效果：

| 字段 | 类型 | 说明 |
|---|---|---|
| physicalDamage | int | 物理伤害累计 |
| magicDamage | int | 法术伤害累计 |
| trueDamage | int | 真实伤害累计 |
| poison | int | 中毒层数 |
| shield | int | 护盾层数 |
| heal | int | 回复量 |
| hpLoss | int | 生命损失量 |

关键方法：
- `ApplyFromCard(card)` — 从卡牌效果初始化各项数值
- `TotalOffensiveValue()` — 总进攻值 = physical + magic + true + hpLoss
- `Reset()` — 清零所有字段

### 7. GamePlayerState — 玩家状态

| 字段 | 类型 | 说明 |
|---|---|---|
| playerId | int | 玩家 ID |
| playerName | string | 玩家名称 |
| score | int | 分数 |
| handCardIds | List\<int\> | 手牌（cardId 列表） |
| discardPileCardIds | List\<int\> | 弃牌堆 |
| initialDrawCardIds | List\<int\> | 初始 8 选 5 候选牌 |
| spentKeywordCardIds | List\<int\> | 已消耗词条的卡 ID（如 Return 一次性标记） |
| playCount | int | 当前回合可出牌次数 |
| buffs | List\<PlayerBuff\> | 玩家身上的持续性 Buff 列表 |
| damageTakenLastTurn | int | 上回合受到的总伤害 |
| damageTakenThisTurn | int | 本回合受到的总伤害 |
| confirmedCurrentPlay | bool | 是否已确认当前出牌 |
| hasSelectedInitialHand | bool | 是否已完成初始选牌 |

### 8. GameState — 全局游戏状态

| 字段 | 类型 | 说明 |
|---|---|---|
| gameId / roomId | int | 游戏/房间 ID |
| phase | GamePhase | 当前游戏阶段 |
| currentTurnPlayerId | int | 当前回合玩家 ID |
| firstPlayerId | int | 先手玩家 ID |
| sharedDrawPileCardIds | List\<int\> | 共享抽牌堆（双方共用） |
| playerA / playerB | GamePlayerState | 双方玩家状态 |
| pendingCardId | int | 当前待确认的卡牌 ID |
| pendingPlayedByPlayerId | int | 出牌方玩家 ID |
| pendingHandIndex | int | 待出牌在手牌中的索引 |
| pendingChoiceCardId | int | 待抉择的卡牌 ID |
| pendingChoiceByPlayerId | int | 抉择方玩家 ID |
| pendingCardNullified | bool | 原始卡牌是否被响应无效化 |
| fieldCardId | int | 当前场上的场地卡 ID（0 = 无场地） |

关键方法：
- `GetPlayer(playerId)` / `GetOpponent(playerId)` — 按 ID 获取玩家/对手状态
- `BothPlayersJoined()` — 双方是否均已加入
- `BothHandsEmpty()` — 双方手牌是否均为空
- `BothInitialSelected()` — 双方是否均已完成初始选牌

### 9. GamePhase — 游戏阶段枚举

| 值 | 含义 |
|---|---|
| WaitingForPlayers | 等待玩家加入 |
| InitialDraw | 初始抽牌阶段（各抽 8 张） |
| InitialSelect | 初始选牌阶段（8 选 5） |
| Playing | 正常出牌阶段 |
| WaitingConfirm | 等待双方确认出牌 |
| ChoicePending | 等待抉择 |
| Ended | 游戏结束 |

---

## 卡牌库（CardLibrary）

### Requirement: 卡牌库定义

系统 SHALL 提供 10 张基础卡牌配置，并支持按 ID 查询和洗牌。

#### 10 张卡牌一览

| ID | 名称 | 类型 | 基础效果 | 词条 | 词条参数 | 牌库数量 |
|---|---|---|---|---|---|---|
| 1 | 欧拉 | 行动(Action) | 物理2 | None | - | 6 |
| 2 | 奥术飞弹 | 法术(Spell) | 法术2 | None | - | 6 |
| 3 | 木大 | 行动(Action) | 物理1 | Response | action | 4 |
| 4 | 一闪 | 行动(Action) | 物理2 | Instant | - | 4 |
| 5 | 擂响战鼓 | 技能(Skill) | (Buff:战鼓给自身) | None | - | 2 |
| 6 | 悬壶 | 法术(Spell) | (Buff:淬毒2给对手) | None | - | 2 |
| 7 | 不动如山 | 行动(Action) | (Buff:盾2给自身) | None | - | 2 |
| 8 | 唯物之光 | 法术(Spell) | 无 | Field | spell | 1 |
| 9 | 净化 | 行动(Action) | 无 | Choice | - | 2 |
| 10 | 偷袭 | 行动(Action) | 物理1 | Enhance | - | 2 |

增强效果：物理+2（条件 `no_damage_last_turn`）

- **牌库总计 31 张**：6+6+4+4+2+2+2+1+2+2 = 31

#### 洗牌逻辑（CreateShuffledDeck）

1. 遍历 10 种基础卡牌，按 `deckCount` 克隆 `count` 份
2. 使用 Fisher-Yates 算法随机打乱
3. 返回打乱后的 `List<GameCard>`
4. 游戏开始时提取 cardId 存入 `sharedDrawPileCardIds`

#### 关键词解析（ParseCardTypeFromKeyword）

将关键词参数字符串映射为 CardType 枚举：
- `"action"` → Action
- `"spell"` → Spell
- `"skill"` → Skill
- `"special"` → Special
- `null` / 空字符串 / 其他未知值 → Action（默认回退）

#### 效果键常量

CardLibrary 中定义了 7 个 `public static readonly string` 常量供代码引用：
- `KEY_PHYSICAL_DAMAGE` = `"physical_damage"`
- `KEY_MAGIC_DAMAGE` = `"magic_damage"`
- `KEY_TRUE_DAMAGE` = `"true_damage"`
- `KEY_POISON` = `"poison"`
- `KEY_SHIELD` = `"shield"`
- `KEY_HEAL` = `"heal"`
- `KEY_HP_LOSS` = `"hp_loss"`

---

## 出牌与结算生命周期

### Requirement: 完整出牌流程

系统 SHALL 遵循 "请求 → 确认 → 结算" 的三阶段出牌流程。

#### 阶段一：出牌请求（RequestPlayCard）

1. 验证：当前是否为 Playing 阶段、是否为当前回合玩家、playCount > 0、手牌不为空、handIndex 有效
2. 通过验证后：
   - 记录 `pendingCardId`、`pendingPlayedByPlayerId`、`pendingHandIndex`
   - 阶段切换为 `WaitingConfirm`
   - 出牌方自动确认（`confirmedCurrentPlay = true`）
   - 对手标记为未确认

#### 阶段二：等待确认（WaitingConfirm）

- 对手可以：
  - 直接确认（`ConfirmPlay`）→ 进入结算
  - 使用 **Response 响应卡** 反制 → 响应卡结算 → 原始卡被标记为 `nullified`
- 双方均确认后进入结算阶段

#### 阶段三：卡牌结算（ResolveCard）

```
1. 检查 pendingCardNullified（来自响应反制）
2. 检查场地无效化（IsCardDisabledByField）
3. 计算有效词条（GetEffectiveKeyword）
4. 词条分流：
   ├── Choice → 进入抉择阶段（ChoicePending）→ ResolveChoice
   ├── Field → 设置场地（SetField）
   └── 其他 → 继续
5. CalculateCardEffects（效果计算）
   ├── ApplyFromCard（基础效果）
   ├── EnhanceSystem（增强效果叠加）
   ├── BuffSystem.ApplyBuffEffects（Buff 加成）
   └── BuffSystem.ApplyShieldBlock（护盾抵消）
6. ExecuteCardResolution（执行结算）
   ├── 手牌移除 + 加入弃牌堆
   ├── Return 词条 → 回手 + 标记 spentKeywordCardIds
   ├── Instant 词条 → 双方各抽 1 + playCount++
   ├── GrantBuffs → 应用持续效果
   ├── 分数结算（score += TotalOffensiveValue + heal）
   └── 对手 damageTakenThisTurn 更新
7. 清理 pending 状态，阶段回到 Playing
```

---

## 词条（Keyword）系统

### Requirement: Response（响应）词条

具备 Response 词条的卡牌 SHALL 能够在对手出牌后的确认阶段作为反制打出。

#### 流程
1. 对手出牌进入 `WaitingConfirm` 阶段
2. 对手调用 `HasResponseInHand(player, state)` 检测手牌中是否有满足条件的响应卡：
   - 遍历手牌，找到 `GetEffectiveKeyword == Response` 的卡
   - 若 `keywordParam` 非空，要求待响应卡的类型与 `ParseCardTypeFromKeyword(keywordParam)` 匹配
3. 玩家选择响应卡，调用 `RequestRespondPlay(state, playerId, handIndex)` 验证：
   - 阶段必须为 `WaitingConfirm`
   - 不能响应自己的出牌
   - 手牌必须有 Response 词条（且未被 `spentKeywordCardIds` 标记为已消费）
   - 不能被场地无效化（`IsCardDisabledByField`）
   - 类型必须匹配（若有 `keywordParam`）
4. 验证通过后调用 `ResolveRespondCard` 结算响应卡：
   - `CalculateCardEffects` 计算效果（含 Buff / 护盾）
   - 响应卡从手牌移除进弃牌堆，`playCount--`
   - Instant 词条处理、GrantBuffs 应用
   - 攻击方加分、对手累计伤害
   - 设置 `pendingCardNullified = true` 使原始卡无效

#### 代表卡牌
- **木大**（ID:3）：响应 action 类型卡牌，物理伤害 1 点

### Requirement: Enhance（增强）词条

具备 Enhance 词条的卡牌 SHALL 在满足条件时叠加额外效果。

- 当前唯一增强条件：`"no_damage_last_turn"` — 上回合未受到任何伤害
- `EnhanceSystem.EvaluateEnhanceCondition` 判定条件
- `EnhanceSystem.ApplyEnhanceEffects` 叠加 `enhanceEffects` 到结算统计

#### 代表卡牌
- **偷袭**（ID:10）：基础物理 1，增强条件满足时 +2 = 物理 3

### Requirement: Instant（即时）词条

具备 Instant 词条的卡牌 SHALL 在打出后在 `ExecuteCardResolution` 中触发额外效果：

- 双方各从共享抽牌堆抽 1 张加入手牌
- 出牌方行动次数 `playCount + 1`

#### 代表卡牌
- **一闪**（ID:4）：物理伤害 2，附带抽牌 + 加行动

### Requirement: Return（归还）词条

具备 Return 词条的卡牌 SHALL 在打出后回到手牌而非弃牌堆（仅一次）。

- 首次打出后卡牌回手，cardId 加入 `spentKeywordCardIds`
- `GetEffectiveKeyword` 检测到已消费后返回 `CardKeyword.None`，后续打出正常进弃牌堆

### Requirement: Choice（抉择）词条

具备 Choice 词条的卡牌 SHALL 在结算时暂停并等待玩家从多个选项中选择一个执行。

#### 流程
1. `ResolveCard` 检测到 `card.keyword == CardKeyword.Choice` → 阶段切换到 `ChoicePending`，保存 `pendingChoiceCardId` 和 `pendingChoiceByPlayerId`
2. 客户端展示选项 UI，玩家选择后调用 `ResolveChoice(state, choiceIndex)`
3. `ResolveChoice` 执行选中选项的效果：
   - 检查场地无效化（`IsCardDisabledByField`）
   - 遍历选中选项的 `effects` 列表：
     - 标准效果键（`physical_damage` 等）→ 通过 `CardEffectHelper.ApplyEffect` 应用到 stats
     - `clear_self_buffs` → `BuffSystem.ClearPlayerBuffs(attacker)`
     - `clear_opponent_buffs` → `BuffSystem.ClearPlayerBuffs(opponent)`
     - `clear_field` → `ClearField(state)`
   - 若未被场地无效化，依次执行：
     - `BuffSystem.ApplyBuffEffects`（Buff 加成）
     - `EnhanceSystem.EvaluateEnhanceCondition` + `ApplyEnhanceEffects`（增强）
     - `BuffSystem.ApplyShieldBlock`（护盾抵消）
   - 调用 `ExecuteCardResolution` 完成最终结算

#### 代表卡牌
- **净化**（ID:9）：三选一
  1. 消除自身所有 Buff（`clear_self_buffs`）
  2. 消除对手所有 Buff（`clear_opponent_buffs`）
  3. 消除场地（`clear_field`）

### Requirement: Field（场地）词条

具备 Field 词条的卡牌 SHALL 设置场地效果，永久无效化 `keywordParam` 指定类型的所有卡牌。

- 结算时调用 `SetField(state, cardId)` 设置场上的场地卡
- `IsCardDisabledByField` 检查某张卡是否被当前场地无效化
- 场地卡可被抉择选项 `clear_field` 清除（`ClearField` 将 fieldCardId 设为 0）

#### 代表卡牌
- **唯物之光**（ID:8）：无效化所有法术（Spell）类型的卡牌

---

## Buff 系统

### Requirement: Buff 定义与工厂

Buff 通过静态工厂方法创建，定义三种基础 Buff：

| Buff 名称 | 效果 | 创建方法 |
|---|---|---|
| 战鼓 | 物理伤害 +1，受到物理伤害 -1 | `BuffDefs.CreateWarDrum()` |
| 淬毒 | 游戏结束时扣分（每层 1 点） | `BuffDefs.CreatePoison(stacks)` |
| 盾 | 吸收物理 + 法术伤害（消耗型） | `BuffDefs.CreateShield(stacks)` |

### Requirement: Buff 效果结算

`BuffSystem.ApplyBuffEffects(stats, attacker, defender)` 在每次卡牌结算时执行：
1. 攻击方 Buff：`physicalDamageDealtBonus` 叠加到物理伤害
2. 防御方 Buff：`physicalDamageTakenReduction` 减去物理伤害
3. 物理伤害不低于 0

### Requirement: 护盾结算

`BuffSystem.ApplyShieldBlock(stats, defender)` 在效果计算后执行：
1. 累计防御方所有 Buff 的 `shieldStacks`
2. 计算总物理 + 法术伤害
3. 护盾消耗（逐层扣除 `shieldStacks`）
4. 消耗后物理和法术伤害归零
5. 清除已耗尽且无其他属性的 Buff 条目

### Requirement: 中毒结算

`BuffSystem.ResolvePoisonDamage(state)` 在游戏结束（双方手牌均为空）时执行：
1. 遍历双方玩家，累计所有 Buff 的 `poisonStacks`
2. 从各自分数中扣除中毒层数
3. 分数不低于 0

### Requirement: Buff 清除

`BuffSystem.ClearPlayerBuffs(player)` 将玩家的 `buffs` 设为 null，用于抉择选项 `"clear_self_buffs"` / `"clear_opponent_buffs"`。

---

## 增强系统（EnhanceSystem）

### Requirement: 增强条件评估

`EnhanceSystem.EvaluateEnhanceCondition(state, attacker, card)` 评估卡牌的增强条件：

- 当前唯一条件 `"no_damage_last_turn"`：检查 `attacker.damageTakenLastTurn == 0`
- 条件字符串通过 switch 分发，便于扩展

### Requirement: 增强效果应用

`EnhanceSystem.ApplyEnhanceEffects(stats, card)` 遍历 `card.enhanceEffects`，通过 `CardEffectHelper.ApplyEffect` 叠加到结算统计上。

---

## 回合流转

### Requirement: 回合开始（StartTurn）

- 设置 `playCount = 1`
- 阶段设为 `Playing`

### Requirement: 回合结束（EndTurn）

1. 验证：当前回合玩家、阶段为 Playing、playCount 为 0 或手牌为空
2. 切换 `currentTurnPlayerId` 为对手
3. 调用 `StartTurn` 开启新回合
4. 转移伤害记录：`damageTakenLastTurn = damageTakenThisTurn`, `damageTakenThisTurn = 0`
5. 检查双方手牌均为空 → 游戏结束（`Ended`）→ 结算中毒伤害

### Requirement: 胜负判定（GetWinnerId）

- 仅在 `Ended` 阶段判定
- 比较双方分数，高分者获胜
- 分数相同返回 -1（平局）

---

## 效果工具（CardEffectHelper）

### 效果显示名映射

| 效果键 | 显示名 |
|---|---|
| `physical_damage` | 物理 |
| `magic_damage` | 法术 |
| `true_damage` | 真实 |
| `poison` | 淬毒 |
| `shield` | 护盾 |
| `heal` | 回复 |
| `hp_loss` | 生命损失 |

- `GetEffectDisplayName(key)` — 效果键 → 中文显示名映射
- `ApplyEffect(key, value, stats)` — 通过 switch 将效果分发到 `stats.Add*` 累加方法（AddPhysicalDamage / AddMagicDamage / AddTrueDamage / AddPoison / AddShield / AddHeal / AddHpLoss）
