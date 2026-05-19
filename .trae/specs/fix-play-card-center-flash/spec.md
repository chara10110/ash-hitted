# 修复打出卡牌白色方框及确认问题 Spec

## Why
玩家拖拽卡牌打出后，中央展示区出现白色方框闪烁（alpha 被重置为 0），且对面玩家无法收到确认选项。根因是 `ShowCardInCenter()` 在 `OnCardDroppedToCenter` 和 `HandleConfirmRequest` 中被重复调用，导致 CanvasGroup alpha 被第二次调用重置、两个 FadePageIn 协程并发竞争 alpha 值。

## What Changes
- `OnCardDroppedToCenter` 的 Playing 路径中删除 `ShowCardInCenter` 调用，改为仅由 `HandleConfirmRequest` 负责中央展示
- `OnCardDroppedToCenter` 的 Respond 路径保留 `ShowCardInCenter`（响应卡直接走 Resolve 流程，不会重复调用）
- `ShowCardInCenter` 中增加协程保护：启动新 fade-in 前停止旧的，防止并发
- `HandleConfirmRequest` 中 `ShowCardInCenter` 移到 `_confirmButton` 逻辑之前，确保总是先展示卡牌再设置按钮

## Impact
- Affected specs: 无
- Affected code: `GameController.cs`

## MODIFIED Requirements
### Requirement: 出牌中央展示
玩家拖拽卡牌打出时，系统 SHALL 仅在一次流程中展示中央卡牌：拖出时立即从手牌销毁该卡牌的 GameObject 并重新排列手牌（立即视觉反馈），但仅在收到服务器的 ConfirmRequest 后才在中央展示区显示卡牌并启动淡入动画。响应卡（Respond）路径保持不变，因为响应卡直接走 Resolve 无二次调用。

#### Scenario: 正常打出卡牌
- **WHEN** 玩家拖拽卡牌到出牌区松手
- **THEN** 手牌立即移除该卡牌并重新排列，但中央展示区暂不显示
- **AND** 收到服务器 ConfirmRequest 后，中央展示区淡入显示卡牌

#### Scenario: 打出响应卡
- **WHEN** 玩家在 WaitingConfirm 阶段拖拽响应卡到出牌区松手
- **THEN** 手牌立即移除该卡牌，中央展示区立即淡入显示卡牌
- **AND** 服务器立即处理 Resolve，中央展示区随后被清理

#### Scenario: 多次 ShowCardInCenter 调用
- **WHEN** `ShowCardInCenter` 被调用且上一次的 fade-in 协程仍在运行
- **THEN** 系统 SHALL 停止旧协程后再启动新的淡入，避免并发冲突
