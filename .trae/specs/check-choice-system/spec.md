# 抉择系统检查 Spec

## Why
抉择（Choice）系统是游戏中「净化」卡牌（cardId=9）的核心机制，允许玩家在打出卡牌后从多个选项中选取一个执行。当前系统已完整实现了从服务端逻辑到客户端 UI 的完整链路，需进行系统性审查以确认功能正确性、健壮性和完备性。

## What Changes
- 审查现有抉择系统的完整代码链路（数据结构 → 服务端逻辑 → 网络协议 → 客户端 UI）
- 识别潜在 bug 和边界条件问题
- 确认无遗漏的功能点

## Impact
- Affected specs: N/A（新审查任务）
- Affected code:
  - [GameCard.cs](file:///d:/ugame/b001/Assets/Scripts/Server/GameCard.cs) — ChoiceOption / CardKeyword.Choice 定义
  - [CardLibrary.cs](file:///d:/ugame/b001/Assets/Scripts/Server/CardLibrary.cs) — 净化卡牌定义
  - [GameLogic.cs](file:///d:/ugame/b001/Assets/Scripts/Server/GameLogic.cs) — ResolveCard / ResolveChoice 逻辑
  - [GameManager.cs](file:///d:/ugame/b001/Assets/Scripts/Server/GameManager.cs) — SendChoiceRequest / HandleChoiceSelect
  - [NetworkMessage.cs](file:///d:/ugame/b001/Assets/Scripts/Network/NetworkMessage.cs) — 消息类型定义
  - [Client.cs](file:///d:/ugame/b001/Assets/Scripts/Network/Client.cs) — OnChoiceRequest / SelectChoice
  - [GameClientData.cs](file:///d:/ugame/b001/Assets/Scripts/Client/GameClientData.cs) — ClientChoiceOption / ChoiceRequestInfo
  - [GameController.cs](file:///d:/ugame/b001/Assets/Scripts/Client/GameController.cs) — HandleChoiceRequest / OnChoiceOptionClicked

## 当前架构总结

### 数据流
```
玩家打出 Choice 卡牌 → ResolveCard 检测 Choice 关键字
→ 设置 GamePhase.ChoicePending
→ GameManager.SendChoiceRequest 发送选项到客户端
→ Client.OnChoiceRequest 触发事件
→ GameController.HandleChoiceRequest 显示抉择面板
→ 玩家点击选项 → SelectChoice(index)
→ GameManager.HandleChoiceSelect → GameLogic.ResolveChoice
→ 执行选项效果 → ExecuteCardResolution → 发送结果
```

### 唯一 Choice 卡牌
| cardId | 卡名 | 选项 |
|--------|------|------|
| 9 | 净化 | 1. 消除自身所有效果 (clear_self_buffs) |
|   |      | 2. 消除对方所有效果 (clear_opponent_buffs) |
|   |      | 3. 消除场地 (clear_field) |

## 审查发现

### ✅ 确认正确的部分
1. **数据结构完整**: `ChoiceOption` 包含 `description` 和 `effects`，支持任意效果的选项
2. **阶段管理正确**: `ChoicePending` 作为独立游戏阶段，阻止其他操作介入
3. **输入校验充分**: `ResolveChoice` 校验了 phase、card 存在性、选项索引范围
4. **网络协议清晰**: `game_choice_request` / `game_choice_select` 双向消息
5. **UI 动态生成**: 客户端根据选项列表动态创建按钮，适配任意数量的选项
6. **效果应用完整**: `ResolveChoice` 支持 damage/heal/shield/poison 以及特殊动作
7. **Buff 和 Enhance 处理**: 选项效果后正确调用了 BuffSystem 和 EnhanceSystem
8. **Shield 阻挡**: 选项效果后正确调用了 ApplyShieldBlock
9. **权限校验**: `HandleChoiceSelect` 校验了玩家身份和游戏阶段

### ⚠️ 潜在问题

#### 问题 1: 抉择阶段无超时处理
- **描述**: 如果玩家进入抉择后断线或长时间不操作，游戏会永久卡在 `ChoicePending` 阶段
- **影响**: 中等 — 需要手动干预或双方退出
- **位置**: [GameLogic.cs L354-L360](file:///d:/ugame/b001/Assets/Scripts/Server/GameLogic.cs#L354-L360), [GameManager.cs L564-L568](file:///d:/ugame/b001/Assets/Scripts/Server/GameManager.cs#L564-L568)

#### 问题 2: 抉择面板无关闭/取消按钮
- **描述**: 客户端抉择面板打开后，玩家无法关闭或取消，必须选择一个选项
- **影响**: 低 — 体验问题，但游戏规则上抉择应该是强制性的
- **位置**: [GameController.cs L398-L453](file:///d:/ugame/b001/Assets/Scripts/Client/GameController.cs#L398-L453)

#### 问题 3: 抉择面板事件监听器无清理
- **描述**: `HandleChoiceRequest` 中先 Destroy 子对象，然后为每个按钮添加 `onClick.AddListener`，但未先 `RemoveAllListeners`
- **影响**: 低 — 由于先 Destroy 了子对象，旧的监听器随对象一起销毁，不会泄漏
- **位置**: [GameController.cs L443-L448](file:///d:/ugame/b001/Assets/Scripts/Client/GameController.cs#L443-L448)

#### 问题 4: 服务端 nullified 状态不一致
- **描述**: `ResolveCard` 在处理 Choice 前会检查 `IsCardDisabledByField` 并设置 `nullified`，但当进入 ChoicePending 时直接返回，未保存 nullified 状态到 state。而 `ResolveChoice` 内重新调用了 `IsCardDisabledByField`，因此行为一致
- **影响**: 无 — 当前行为正确，但逻辑分散在两处
- **位置**: [GameLogic.cs L343-L360](file:///d:/ugame/b001/Assets/Scripts/Server/GameLogic.cs#L343-L360), [GameLogic.cs L395](file:///d:/ugame/b001/Assets/Scripts/Server/GameLogic.cs#L395)

#### 问题 5: 客户端 UI 空安全保护不足
- **描述**: `HandleChoiceRequest` 中对多个序列化字段（`_choicePanel`、`_choiceCardNameText`、`_choiceOptionsContainer`、`_choiceOptionPrefab`）做了 null 检查并提前返回或跳过，但 `_client` 在 `OnChoiceOptionClicked` 中使用 `?.` 操作符，如果 `_client` 为 null 则静默失败
- **影响**: 低 — 正常流程中 `_client` 不应为 null
- **位置**: [GameController.cs L455-L459](file:///d:/ugame/b001/Assets/Scripts/Client/GameController.cs#L455-L459)

#### 问题 6: 仅有一张 Choice 卡牌 — 无法很好测试多选项场景
- **描述**: 当前仅净化（cardId=9）使用了 Choice 关键字，选项固定为 3 个特殊动作，无法测试通用效果选项（如 damage、heal 等）
- **影响**: 低 — 功能代码已覆盖通用效果路径，只是缺乏实际数据测试

## ADDED Requirements
（无新增需求 — 本次为审查任务）

## MODIFIED Requirements
（无修改需求 — 本次为审查任务）

## REMOVED Requirements
（无移除需求 — 本次为审查任务）
