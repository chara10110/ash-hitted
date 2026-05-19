# 新增打断施法 & 修改欧拉 Spec

## Why
1. 新增一张"打断施法"卡牌：法术类型、带 Response(spell) 词条的响应牌，丰富法术反制玩法
2. 修改欧拉卡牌：从白板物理 2 改为带有成长增强词条，打出次数越多伤害越高

## What Changes
- **ADDED** 新卡牌"打断施法"（ID:11），Spell 类型，法术伤害 1，Response(spell) 词条，deckCount=4
- **MODIFIED** 欧拉（ID:1）从普通行动改为 Enhance 词条，增强条件 `"each_played"`：每打出过一次+1物理伤害
- **ADDED** 新增强条件 `"each_played"` 到 EnhanceSystem
- **ADDED** `cardPlayCounts` 字段到 GamePlayerState，追踪每张卡的累计打出次数
- **MODIFIED** `EnhanceSystem.ApplyEnhanceEffects` 支持动态倍率
- **MODIFIED** `ResolveCard` / `ResolveChoice` 流程：在效果计算前递增打出计数

## Impact
- Affected specs: document-card-logic（卡牌库列表需更新，增强条件需补充）
- Affected code:
  - `CardLibrary.cs` — 修改卡牌 1 配置，新增卡牌 11
  - `EnhanceSystem.cs` — 新增 `"each_played"` 条件分支，`ApplyEnhanceEffects` 支持倍率
  - `GameLogic.cs` — GamePlayerState 新增 `cardPlayCounts` 字段，ResolveCard/ResolveChoice 中递增计数

---

## ADDED Requirements

### Requirement: 新卡牌"打断施法"

系统 SHALL 提供一张 ID 为 11、名称为"打断施法"的 Spell 类型卡牌。

| 字段 | 值 |
|---|---|
| cardId | 11 |
| cardName | 打断施法 |
| cardType | Spell |
| effects | `[{ key: "magic_damage", value: 1 }]` |
| keyword | Response |
| keywordParam | "spell" |
| deckCount | 4 |

#### Scenario: 对手使用法术牌时响应打断
- **WHEN** 对手打出一张 Spell 类型卡牌进入 WaitingConfirm 阶段
- **AND** 当前玩家手中有"打断施法"且未被场地无效化
- **THEN** 当前玩家可选择"打断施法"作为响应卡打出
- **AND** 响应结算后对手的法术牌被标记为 nullified（无效化）

#### Scenario: 对手使用非法术牌时不可响应
- **WHEN** 对手打出一张非 Spell 类型卡牌（如 Action、Skill）
- **THEN** "打断施法"不可作为响应打出

### Requirement: 新增强条件 "each_played"

系统 SHALL 支持增强条件 `"each_played"`，判定逻辑为：该卡牌本局已被打出过（次数 ≥ 1 即满足）。

- 增强条件字符串：`"each_played"`
- 判定方式：检查 `attacker.cardPlayCounts` 中该 `cardId` 的打出次数是否 ≥ 2（即之前已打出过）
- 增强效果应用时：倍率 = 打出次数 − 1（即之前已打出的次数）
  - 第一次打出：计数从 0→1，count−1=0，不满足条件，无增强，总结算 = 基础 2
  - 第二次打出：计数从 1→2，count−1=1，满足条件，额外伤害 = 1 × 1 = 1，总结算 = 基础 2 + 1 = 3
  - 第三次打出：计数从 2→3，count−1=2，额外伤害 = 1 × 2 = 2，总结算 = 基础 2 + 2 = 4
  - 以此类推

### Requirement: cardPlayCounts 打出次数追踪

GamePlayerState SHALL 新增 `cardPlayCounts` 字典（`Dictionary<int, int>`），追踪该玩家本局每张卡牌的累计打出次数。

- 初始化：首次使用时创建空字典
- 递增时机：在 `ResolveCard` 和 `ResolveChoice` 流程中，效果计算（`CalculateCardEffects`）之前，且在未被 nullified / 未被场地无效化的前提下执行
- 递增逻辑：`cardPlayCounts[cardId] = (cardPlayCounts.ContainsKey(cardId) ? cardPlayCounts[cardId] : 0) + 1`

---

## MODIFIED Requirements

### Requirement: 欧拉（ID:1）变更为增强卡牌

欧拉 SHALL 从原先的白板行动卡牌变更为拥有 Enhance 词条的行动卡牌。

| 字段 | 旧值 | 新值 |
|---|---|---|
| cardName | 欧拉 | 欧拉（不变） |
| cardType | Action | Action（不变） |
| effects | `[{ physical_damage, 2 }]` | `[{ physical_damage, 2 }]`（不变） |
| keyword | None | Enhance |
| enhanceCondition | - | "each_played" |
| enhanceEffects | - | `[{ physical_damage, 1 }]` |
| deckCount | 6 | 6（不变） |

#### Scenario: 第一次打出欧拉
- **WHEN** 欧拉本局首次被打出
- **THEN** `cardPlayCounts[1]` 递增为 1
- **AND** 增强条件不满足（count=1 < 2）
- **AND** 无增强效果
- **AND** 总结算 = 基础 2 点物理伤害

#### Scenario: 第二次打出欧拉
- **WHEN** 欧拉本局第二次被打出
- **THEN** `cardPlayCounts[1]` 递增为 2
- **AND** 增强条件满足（count=2 ≥ 2）
- **AND** 增强效果 = 1 × (2−1) = 1 点物理伤害
- **AND** 总结算 = 基础 2 + 增强 1 = 3 点物理伤害

#### Scenario: 第三次打出欧拉
- **WHEN** 欧拉本局第三次被打出
- **THEN** `cardPlayCounts[1]` 递增为 3
- **AND** 增强效果 = 1 × (3−1) = 2 点物理伤害
- **AND** 总结算 = 基础 2 + 增强 2 = 4 点物理伤害

### Requirement: EnhanceSystem.ApplyEnhanceEffects 支持动态倍率

`EnhanceSystem.ApplyEnhanceEffects` SHALL 接受一个可选的 `multiplier` 参数（默认值 1），将每个 `enhanceEffect.value` 乘以该倍率后应用到 stats。

- 新签名：`ApplyEnhanceEffects(GameStats stats, GameCard card, int multiplier = 1)`
- 对该方法的所有现有调用保持兼容（默认 multiplier=1）
- 当增强条件为 `"each_played"` 时，调用方传入 `cardPlayCounts[cardId]` 作为倍率

### Requirement: ResolveCard 流程中插入打出计数递增

在 [ResolveCard](file:///d:/ugame/b001/Assets/Scripts/Server/GameLogic.cs#L334) 方法中，SHALL 在 `CalculateCardEffects` 调用之前插入打出计数递增逻辑：

```
if (!nullified && card.keyword == CardKeyword.Enhance)
{
    IncrementCardPlayCount(attacker, card.cardId);
}
```

其中 `IncrementCardPlayCount` 执行字典的递增/初始化操作。

### Requirement: ResolveChoice 流程中插入打出计数递增

在 [ResolveChoice](file:///d:/ugame/b001/Assets/Scripts/Server/GameLogic.cs#L375) 方法中，SHALL 在效果计算前插入同样的打出计数递增逻辑。
