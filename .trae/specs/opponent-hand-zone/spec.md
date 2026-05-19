# 对手手牌区 Spec

## Why
当前只看对手手牌数量文本，无法直观感知对手手牌规模和打出动作。需要可视化对手手牌区（卡背），并在对手出牌/反制时播放从手牌区飞出到中央的动画，提升对局沉浸感。服务器保证信息同步安全（仅发送手牌数量，不泄露对手具体卡牌）。

## What Changes
- 新增对手手牌区容器 + 卡背预制体绑定
- `ShowGamePanel` 中根据 `opponent.handCardCount` 刷新对手手牌的卡背显示
- `HandleConfirmRequest` 对手出牌时：对手手牌区减少一张 + 卡牌从对手区飞入中央的动画
- `HandleResolve` 后刷新对手手牌区
- 反制出牌时：同样减少对手手牌区 + 飞入动画
- `ReconcileHandWithServer` 不再影响对手手牌区（仅管理自己手牌）

## Impact
- Affected specs: 无
- Affected code:
  - `GameController.cs` — 新增对手手牌区字段、刷新方法、动画协程
  - `ConfirmRequestDTO.cs` — 不修改（已有 `playedByPlayerId` 和 `card` 信息）
  - `ClientPlayerState` — 不修改（已有 `handCardCount`）

## ADDED Requirements

### Requirement: 对手手牌区实时显示
系统 SHALL 在游戏面板上方展示对手手牌区，根据服务器下发的对手手牌数量 `handCardCount` 渲染对应的卡背预制体。

#### Scenario: 初始化对手手牌区
- **WHEN** `ShowGamePanel` 被调用
- **THEN** 对手手牌区清空并根据 `opponent.handCardCount` 实例化对应数量的卡背
- **AND** 卡背以水平居中排列

#### Scenario: 对手手牌数量变化
- **WHEN** 服务器下发状态更新 `HandleStateUpdate` 且对手 `handCardCount` 变化
- **THEN** 对手手牌区刷新，增减卡背至新数量
- **AND** 已有卡背复用（不销毁重建）

### Requirement: 对手出牌飞入动画
系统 SHALL 在对手打出卡牌时播放从对手手牌区飞入中央展示区的动画。

#### Scenario: 对手正常出牌
- **WHEN** `HandleConfirmRequest` 中 `!isMyPlay` 且 `info.card != null`
- **THEN** 对手手牌区减少一张卡背，从该卡背位置创建动画对象飞向中央
- **AND** 动画结束后在中央显示卡牌（通过 `ShowCardInCenter`）

#### Scenario: 对手反制出牌
- **WHEN** 在 WaitingConfirm 阶段收到新的 `HandleConfirmRequest` 且 `playedByPlayerId` 是对手
- **THEN** 同样播放对手手牌区飞入动画

### Requirement: 结算后刷新对手手牌区
系统 SHALL 在收到 `HandleResolve` 结算后通过 `ShowGamePanel → RefreshOpponentHand` 链路刷新对手手牌区，修正因反制等操作可能导致的数量偏差。

## UI 绑定清单

请在 Unity Editor 中为 `GameController` 脚本绑定以下字段：

| 字段名 | 类型 | 说明 |
|--------|------|------|
| `_opponentHandContainer` | `RectTransform` | 对手手牌区容器，放置卡背的父节点 |
| `_opponentCardBackPrefab` | `GameObject` | 对手卡背预制体，需包含 `Image` 组件显示卡背图 |
| `_opponentHandSpacing` | `float` | 对手手牌间距（默认 3f） |
