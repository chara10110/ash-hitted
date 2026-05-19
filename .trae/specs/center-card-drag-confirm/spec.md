# 游戏面板 UI 重构与交互改进 Spec

## Why
当前游戏的确认阶段使用独立弹窗式确认面板，出牌通过点击触发，卡牌实体在中心区域不可见，交互体验不够直观。需要进行以下改进：
1. 中心区域缺乏可视化的卡牌实体展示
2. 确认面板是独立弹窗，不够直观
3. 缺少拖拽出牌的交互方式
4. 响应功能的服务端已实现但客户端交互需要与新 UI 整合

## What Changes
- **新增**：游戏面板中央新增卡牌展示区（`_centerCardArea`），用预制体实时显示当前打出/响应的卡牌实体
- **修改**：取消独立确认面板（`_confirmPanel`），确认按钮移植到游戏面板手牌区上方
- **新增**：完整拖拽系统 — 手牌可拖到中央区域打出（正常出牌和响应牌均支持拖拽）
- **修改**：确认阶段逻辑 — 打出卡牌后卡牌实体显示在中央区域，双方可见，确认/回应按钮显示在手牌区上方
- **新增**：响应功能客户端完整集成 — 对手出牌后中央展示卡牌，回应按钮出现，拖拽手牌到中央区域触发响应

## Impact
- Affected specs: 无
- Affected code:
  - `Assets/Scripts/Client/GameController.cs` — 主要变更（新增拖拽系统、新增中央展示区、移除确认面板、调整确认流程）
  - `Assets/Scripts/Network/Client.cs` — 无变更（PlayCard、PlayRespond、ConfirmPlay 已存在）
  - `Assets/Scripts/Server/GameLogic.cs` — 无变更（响应逻辑已完善）
  - `Assets/Scripts/Server/GameManager.cs` — 无变更（消息处理已完善）
  - 可能需要新建 `Assets/Scripts/Client/DraggableCard.cs` — 卡牌拖拽组件

## ADDED Requirements

### Requirement: 中央卡牌展示区
游戏面板中央 SHALL 存在一个卡牌展示区域，用于在确认阶段可视化显示当前打出的卡牌实体。

#### Scenario: 玩家出牌后卡牌显示在中央
- **WHEN** 玩家 A 打出一张牌进入 WaitingConfirm 阶段
- **THEN** 该卡牌的实体（使用手牌预制体或类似视觉组件）在中央展示区显示
- **AND** 双方玩家都能看到该卡牌实体

#### Scenario: 结算后中央卡牌清除
- **WHEN** 卡牌结算完成（ResolveCard / ResolveRespondCard）
- **THEN** 中央展示区的卡牌实体被清除

### Requirement: 确认按钮移植到手牌区上方
确认阶段的确认按钮和回应按钮 SHALL 位于游戏面板手牌区上方，而非使用独立弹窗。

#### Scenario: 确认操作
- **WHEN** 对手出牌进入 WaitingConfirm 阶段（且我方没有响应牌）
- **THEN** 手牌区上方显示"确认"按钮
- **AND** 点击确认按钮发送 ConfirmPlay

#### Scenario: 回应操作
- **WHEN** 对手出牌进入 WaitingConfirm 阶段（且我方手牌中有响应牌）
- **THEN** 手牌区上方同时显示"确认"按钮和"回应"按钮
- **AND** 点击回应按钮使用已选择的响应牌发送 PlayRespond

### Requirement: 手牌拖拽出牌
玩家 SHALL 能通过拖拽手牌到中央展示区来打出卡牌，替代纯点击出牌。

#### Scenario: 拖拽正常出牌
- **WHEN** 当前是玩家回合（Playing 阶段）
- **AND** 玩家从手牌区拖拽一张卡牌到中央展示区
- **THEN** 系统调用 `PlayCard(handIndex)` 打出该卡牌

#### Scenario: 拖拽回应牌
- **WHEN** 当前处于 WaitingConfirm 阶段（对手出的牌，我方有响应牌）
- **AND** 玩家从手牌区拖拽一张含 Response 词条的卡牌到中央展示区
- **THEN** 系统调用 `PlayRespond(handIndex)` 打出回应牌

#### Scenario: 拖拽非响应牌到中央（回应阶段）
- **WHEN** 当前处于 WaitingConfirm 阶段且需要回应
- **AND** 玩家拖拽的手牌不含 Response 词条
- **THEN** 卡牌弹回手牌区，不出牌

### Requirement: 确认阶段全流程
确认阶段 SHALL 以中央展示区显示卡牌 + 手牌区上方按钮的方式运作。

#### Scenario: 我方出牌 — 自动确认
- **WHEN** 我方打出卡牌（WaitingConfirm 阶段，我方为出牌方）
- **THEN** 卡牌显示在中央展示区
- **AND** 系统自动发送 ConfirmPlay
- **AND** 手牌区上方不显示按钮（因为已自动确认）

#### Scenario: 对手出牌 — 等待确认
- **WHEN** 对手打出卡牌（WaitingConfirm 阶段，对手为出牌方）
- **THEN** 卡牌显示在中央展示区
- **AND** 手牌区上方显示"确认"按钮（如有响应牌则同时显示"回应"按钮）
- **AND** 点击确认后隐藏按钮和中央卡牌

## MODIFIED Requirements

### Requirement: 确认面板移除
原有的独立确认面板（`_confirmPanel`）SHALL 被移除，其功能由中央展示区和手牌区上方按钮替代。

**Migration**: 旧的 `_confirmPanel`、`_confirmCardNameText`、`_confirmPlayerText` 字段可保留为未使用或逐步移除。确认逻辑从 `HandleConfirmRequest` 转移到新的 UI 流程中。

## REMOVED Requirements

### Requirement: 点击手牌直接出牌
**Reason**: 拖拽出牌替代点击出牌作为主要出牌方式。
**Migration**: `OnHandCardClicked` 方法可保留作为辅助出牌方式，但主要交互改为拖拽。
