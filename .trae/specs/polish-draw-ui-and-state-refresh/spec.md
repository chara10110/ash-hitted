# 选牌 UI 调整与全程流畅动画 Spec

## Why
1. 选牌页面的卡牌（2.2x 缩放）与容器尺寸不匹配，溢出区域遮盖确认按钮
2. 每次状态刷新（`HandleStateUpdate` / `HandleResolve` / `HandleTurnStart`）都走 `ShowGamePanel` → `BuildHandCards`，后者即使已有 diff 检测也**无条件全量 Destroy + Instantiate 重建所有手牌**，导致视觉闪烁。用户要求：**整局游戏手牌不重建，卡数变化走独立增删动画，不依赖任何刷新路径修复**
3. `DrawCardSequence` 先创建临时卡做飞行动画，动画结束后 `Destroy(tempCard)` 再调 `BuildHandCards` 全量重建——临时卡动画白白浪费
4. 中央展示区卡牌过大
5. 回合结束按钮可点击时无高亮区分

## What Changes
- 选牌面板卡牌缩放从 2.2x → 0.85x
- `BuildHandCards` 重命名为 `InitializeHandCards`，**仅在游戏开始时调用一次**；内部仅保留 Instantiate 逻辑（无销毁、无 diff）
- `ShowGamePanel` **不再调用任何手牌构建方法**，仅更新文本/状态
- 新方法 `AddCardToHand(int cardId)` — 实例化单张卡到 `_handCardContainer`，设置组件，缓存追踪 ID
- 新方法 `RemoveCardFromHand(int handIndex)` — 销毁指定手牌 GameObject，清理追踪
- `DrawCardSequence` — 临时卡动画结束后：`Destroy(tempCard)` → `AddCardToHand(cardId)` → `ArrangeCards()`
- `HandleStateUpdate` / `HandleResolve` / `HandleTurnStart` — 移除 `ShowGamePanel` 的全量刷新，仅调用轻量文本刷新
- `ShowCardInCenter` 缩放从 1.0x → 0.75x
- `RefreshTurnIndicator` 对回合结束按钮调用 `UIStyleConfig.ApplyButtonStyle` highlighltog切换

## Impact
- Affected specs: 无
- Affected code:
  - `Assets/Scripts/Client/GameController.cs` — 多处重构

## ADDED Requirements

### Requirement: 选牌卡牌适配容器
选牌卡牌大小 SHALL 与容器匹配不溢出，确认按钮可正常点击。

#### Scenario: 选牌面板显示
- **WHEN** 游戏开始时显示 8 张选牌
- **THEN** 卡牌在容器内排列，确认按钮不被遮挡

### Requirement: 手牌仅初始化构建，后续走增删动画
系统 SHALL 在游戏开始时调用 `InitializeHandCards` 构建初始手牌，之后再也不调用该方法。后续卡牌增减全部通过 `AddCardToHand` / `RemoveCardFromHand` 配合 `HandCardArranger.ArrangeCards` 完成，不触发任何 Destroy+Instantiate 重建。

#### Scenario: 游戏开始初始化手牌
- **WHEN** 选牌确认后收到 `HandleTurnStart`（首次）
- **THEN** `InitializeHandCards` 被调用，创建所有手牌 GameObject
- **AND** 之后再收到任何状态刷新，不再调用 `InitializeHandCards`

#### Scenario: 打出手牌
- **WHEN** 玩家拖拽卡牌到中央区域打出
- **THEN** `LandingSequence` 将卡牌飞中央 + Destroy
- **AND** 之后 `ArrangeCards` 让剩余牌重排
- **AND** 服务器返回的状态刷新不再触发手牌重建

#### Scenario: 抽到新手牌
- **WHEN** 玩家回合开始抽到牌
- **THEN** `DrawCardSequence` 飞行动画结束后调用 `AddCardToHand` 创建真卡
- **AND** `ArrangeCards` 让手牌重排
- **AND** 不触发全量重建

### Requirement: DrawCardSequence 动画后创建真卡
`DrawCardSequence` SHALL 在临时卡飞行动画结束后销毁临时卡，并调用 `AddCardToHand` 创建真正的永久手牌 GameObject，而非走 `BuildHandCards` 全量重建。

#### Scenario: 抽牌动画完整流程
- **WHEN** 触发 `AnimateDrawCard`
- **THEN** 一张临时卡从牌库飞到手上方
- **AND** 临时卡销毁
- **AND** `AddCardToHand` 在 `_handCardContainer` 创建真卡
- **AND** `ArrangeCards` 重排

### Requirement: 状态刷新仅更新文本
`HandleStateUpdate` / `HandleResolve` / `HandleTurnStart` SHALL 仅更新文本和按钮状态，不触碰手牌 GameObject。

#### Scenario: 对手出牌后收到结算
- **WHEN** 对手出牌，服务器返回 `HandleResolve`
- **THEN** 更新计分板文本、抽牌堆计数、中央展示牌
- **AND** 我方手牌保持不变（无闪烁、无重建）

### Requirement: 中央展示卡牌缩小
中央展示区卡牌缩放 SHALL 为 0.75x。

### Requirement: 回合结束按钮可点击时高亮
回合结束按钮 SHALL 在可交互时呈现高亮样式，不可交互时呈现默认样式。

## MODIFIED Requirements

无

## REMOVED Requirements

无
