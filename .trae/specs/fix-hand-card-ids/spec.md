# 手牌重复 ID 导致开局少牌 Bug Spec

## Why
`_handCardIds` 定义为 `HashSet<int>`，但手牌中可能出现多张相同 ID 的卡牌（例如牌库有 6 张 "欧拉" cardId=1）。HashSet 自动去重后，实际手牌数量与视觉展示不一致，表现为开局时明明选了 5 张牌却只显示了 4 张或更少。

## What Changes
- 将 `_handCardIds` 从 `HashSet<int>` 改为 `List<int>`，允许重复 cardId
- 将 `ReconcileHandWithServer()` 中的手牌比对逻辑从基于 HashSet 的集合运算改为基于位置索引的逐位比对
- 将 `DeleteCardFromHand()` 的删除方式从按 cardId 删除改为按位置索引删除（避免删除同 ID 的错卡）
- **BREAKING**: `_handCardIds` 类型从 `HashSet<int>` 变为 `List<int>`，所有涉及的方法需同步适配

## Impact
- Affected specs: 无
- Affected code: `Client/GameController.cs`（`_handCardIds` 定义、`ReconcileHandWithServer`、`DeleteCardFromHand`、`AddCardToHand`、`ReindexHandCards`、`InitializeHandCards` 以及其他引用 `_handCardIds` 的方法）

## ADDED Requirements
无

## MODIFIED Requirements
### Requirement: 手牌数量与视觉一致
系统 SHALL 允许客户端同时持有多张相同 cardId 的卡牌，且视觉数量与服务端数据一致。

#### Scenario: 同 ID 多张手牌
- **WHEN** 玩家手牌包含多张相同 cardId 的卡牌（如 [1, 1, 2, 3, 4]）
- **THEN** 客户端显示 5 张卡牌，而不是 4 张

#### Scenario: 同步服务端手牌
- **WHEN** `ReconcileHandWithServer()` 被调用
- **THEN** 按服务端 `handCardIds` 列表的顺序和数量精确重建本地手牌，不因 ID 去重导致丢失

#### Scenario: 删除单张同 ID 卡牌
- **WHEN** 玩家手牌中有 2 张 cardId=1 的卡牌，删除其中一张
- **THEN** 仅删除对应位置的卡牌，保留另一张 cardId=1 的卡牌

## REMOVED Requirements
无
