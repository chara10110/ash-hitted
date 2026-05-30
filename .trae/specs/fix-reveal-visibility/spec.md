# 修复揭示手牌可见性问题 Spec

## Why
玩家反馈两个揭示手牌相关的 bug：
1. 惊鸿之舞（cardId=70）触发的文字提示看不见
2. 睿见墟谋（cardId=61）猜对后公开的全部手牌没有真正公开，玩家只能在后续其他揭示卡的选择 UI 中才能看见已公开手牌。而绿宝石水花（cardId=49）的揭示效果能正常通过历史记录看到卡名，两者的可见性行为不一致。

## 根因分析

### 问题1: 惊鸿之舞文字提示不可见
服务端逻辑正确（`RollStartlingDanceEffect` 设置 `startlingDanceNotification`，`SendTurnStart` 通过 `SerializeGameState` 下发）。客户端 `HandleTurnStart` 也正确调用了 `ShowDanceNotification()` 协程。需要排查：
- `_rootCanvas` 是否为空（`GetComponentInParent<Canvas>()`）
- 新建的 `CanvasGroup.FadeIn` 动画是否正常执行
- 是否有其他 UI 遮挡（sortingOrder=900）

### 问题2: 已公开手牌在常规 UI 中不可见

**绿宝石水花"看似工作"的原因：**
- 揭示选择 UI（`ShowRevealChoiceUI`）中，`SendRevealChoiceRequest` 使用服务端原始 `opponent.handCardIds` 构建选项，已揭示卡直接显示正面 — **仅在揭示选择中可见**
- 历史记录显示 "公开对手手牌: {卡名}" — **可见**

**但以下两个 UI 组件对所有揭示卡都不工作：**

**根因A** — 预览按钮永远不显示（`GetRevealedCardCountInHand` 始终返回 0）：

[GameManager.cs:L658](file:///d:/ugame/b001/Assets/Scripts/Server/GameManager.cs#L658)：`PlayerStateToData` 中对手的 `handCardIds` 被设为 `_emptyCardIds`（空列表）。

[GameController.cs:L3690-L3692](file:///d:/ugame/b001/Assets/Scripts/Client/GameController.cs#L3690-L3692)：`GetRevealedCardCountInHand()` 做 `opp.handCardIds.Contains(cid)` 交集检查，空列表导致计数永远为 0，按钮永远隐藏。

**根因B** — 预览面板永远不渲染内容（`BuildAndShowRevealedCardsPreview` 遍历空列表）：

[GameController.cs:L3800-L3802](file:///d:/ugame/b001/Assets/Scripts/Client/GameController.cs#L3800-L3802)：遍历 `opp.handCardIds`（空列表）筛选已公开的卡牌，结果永远为空。

**根因C** — 对手手牌区全部显示牌背（`RefreshOpponentHand` 不使用 `revealedCardIds`）：

[GameController.cs:L1263-L1286](file:///d:/ugame/b001/Assets/Scripts/Client/GameController.cs#L1263-L1286)：所有对手卡牌统一显示牌背，不区分已公开/未公开。

## What Changes
- 修复惊鸿之舞的 `ShowDanceNotification` 文字提示不可见问题
- 服务端 `PlayerStateToData` 不再对对手隐藏手牌 ID（或至少为已公开手牌传递足量数据）
- 修复 `GetRevealedCardCountInHand()`、`BuildAndShowRevealedCardsPreview()`、`RefreshOpponentHand()` 使其正确显示已公开手牌
- 确保所有揭示卡（绿宝石水花、紫色隐者、睿见墟谋、计划妥当）的可见性行为一致

## Impact
- Affected specs: card-library
- Affected code:
  - `Assets/Scripts/Client/GameController.cs` — `ShowDanceNotification`, `GetRevealedCardCountInHand`, `BuildAndShowRevealedCardsPreview`, `RefreshOpponentHand`
  - `Assets/Scripts/Server/GameManager.cs` — `PlayerStateToData`
  - `Assets/Scripts/Client/GameClientData.cs` — `ClientPlayerState.revealedCardIds`

## ADDED Requirements

### Requirement: 惊鸿之舞文字提示可见
系统 SHALL 在惊鸿之舞 Buff 触发时，在屏幕上显示醒目的文字提示，告诉玩家触发了什么效果。

#### Scenario: 惊鸿之舞回合结束触发
- **WHEN** 拥有「惊鸿」Buff 的玩家回合结束
- **THEN** 服务端随机选择一种效果并设置 `startlingDanceNotification`
- **AND** 客户端在收到 turn_start 消息后，在屏幕上方显示 "惊鸿之舞: {效果描述}" 文字提示
- **AND** 提示文字清晰可见，带有淡入淡出动画（~0.3s 淡入，停留 1.5s，~0.3s 淡出）

### Requirement: 已公开对手手牌在常规 UI 中永久可见
系统 SHALL 在对手手牌被揭示后，让已公开的卡牌在常规游戏界面的两个位置永久可见：
1. 对手手牌区域中，已公开的卡牌显示为正面
2. 「已公开手牌」悬浮预览按钮，悬停可查看所有已公开且在对手手中的卡牌

#### Scenario: 绿宝石水花揭示后可见性
- **WHEN** 绿宝石水花（cardId=49）增强触发揭示对手一张手牌
- **THEN** 对手手牌区域中该卡牌显示为卡面正面
- **AND** 「已公开手牌」预览按钮出现，悬停可查看该卡牌正面
- **AND** 历史记录中显示 "公开对手手牌: {卡名}"（回归验证，当前已正确）

#### Scenario: 睿见墟谋猜对揭示全部
- **WHEN** 睿见墟谋（cardId=61）猜对卡牌类型
- **THEN** 对手手牌区域中所有已公开卡牌显示为卡面正面
- **AND** 「已公开手牌」预览按钮出现，悬停可查看全部已公开卡牌
- **AND** 历史记录中显示 "公开全部手牌(X张): ..."（回归验证，当前已正确）

#### Scenario: 紫色隐者揭示全部
- **WHEN** 紫色隐者（cardId=58）出牌
- **THEN** 对手手牌区域中所有卡牌显示为卡面正面
- **AND** 「已公开手牌」预览按钮出现

#### Scenario: 计划妥当揭示后可见性
- **WHEN** 计划妥当（cardId=62）揭示对手一张手牌
- **THEN** 对手手牌区域中该卡牌显示为卡面正面
- **AND** 「已公开手牌」预览按钮出现

#### Scenario: 揭示选择 UI 中的已公开卡牌（回归验证）
- **WHEN** 任何揭示选择 UI 打开时
- **THEN** 已公开的对手手牌显示为卡牌正面（当前已正确实现，保持不破坏）

### Requirement: 客户端可判断已公开卡牌是否仍在对手手中
系统 SHALL 使客户端能够基于已接收的数据，判断 `revealedCardIds` 中的哪些卡牌仍在对手手牌中（未被弃置/替换）。

#### Scenario: 客户端有足量数据做判断
- **WHEN** 服务端序列化游戏状态发送给客户端
- **THEN** 对手玩家的 `revealedCardIds` 完整发送（当前已正确）
- **AND** 对手玩家的手牌 ID（至少是已公开子集）可供客户端对照

## MODIFIED Requirements

### Requirement: 对手手牌区渲染（修正）
**旧行为**: `RefreshOpponentHand()` 只根据 `handCardCount` 渲染全部牌背。
**新行为**: `RefreshOpponentHand()` 对已公开的卡牌渲染正面，未公开的渲染牌背。
