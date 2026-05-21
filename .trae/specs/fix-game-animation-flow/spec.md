# 修复局内动画逻辑 Spec

## Why
当前游戏的出牌→反制→结算→回合切换整个流程与预期的局内动画逻辑存在多处偏差。主要体现在：出牌后卡牌未即时显示在展示区、反制响应流程跳过动画确认阶段、服务器缺少客户端结算完毕的回执等待、回合结束按钮缺少服务器驱动的请求机制。需要让整个流程严格遵循用户描述的 20 步逻辑。

## What Changes
- 出牌方拖拽出牌后，被拖卡牌实体立刻停留在中央展示区（不再等待服务器回复）
- 抉择阶段在发送出牌信息之前执行（而非在确认阶段之后）
- 对手客户端出牌动画播完后才进入确认阶段（发光特效+确认按钮+可拖拽反制）
- 对手检测到反制拖拽时，清除展示区原有牌实体，显示反制牌实体
- 新增消息类型实现：反制通知/无响应通知 → 原出牌方播放动画 → 确认回执的完整流程
- 新增结算完毕回执消息，服务器等待双方客户端结算播放完成后才继续
- 服务器主动检测出牌次数为 0 时发送回合结束请求，不为 0 时发送再次出牌请求
- 客户端回合结束按钮受服务器驱动高亮/可点击，点击后播放结束动画再发送回执
- **BREAKING**: 新增消息类型 `game_response_info`、`game_no_response`、`game_response_ack`、`game_resolve_complete`、`game_end_turn_request`、`game_play_card_request`

## Impact
- Affected specs: 无（新增规范）
- Affected code:
  - `Assets/Scripts/Network/NetworkMessage.cs` — 新增消息类型常量
  - `Assets/Scripts/Server/GameManager.cs` — 重构 HandlePlayCard/HandleRespond/HandleConfirmPlay 流程，新增回合结束请求逻辑
  - `Assets/Scripts/Server/GameLogic.cs` — 可能需要调整状态机或确认逻辑
  - `Assets/Scripts/Client/GameController.cs` — 重构出牌/反制/确认/结算/回合结束的动画和交互逻辑
  - `Assets/Scripts/Network/Client.cs` — 新增消息处理路由和发送方法
  - `Assets/Scripts/Common/GameDataTransferObjects.cs` — 可能新增 DTO

## ADDED Requirements

### Requirement: 出牌即时展示
自身客户端拖拽出牌后，系统 SHALL 立即将被拖卡牌实体显示在中央展示区停留，且剩余手牌自动排列，不必等待服务器回复。

#### Scenario: 自身回合出牌
- **GIVEN** 当前是自身回合，phase=Playing，playCount>0
- **WHEN** 自身拖拽一张手牌到中央展示区
- **THEN** 该卡牌实体停留在展示区，其余手牌自动排列，拖拽功能立刻关闭

### Requirement: 抉择阶段前置
如果打出的牌有 Choice(抉择) 关键词，系统 SHALL 在向服务器发送出牌信息之前执行抉择进程，抉择完成后才发送出牌消息。

#### Scenario: 打出抉择牌
- **GIVEN** 自身拖拽打出一张有 Choice 关键词的牌到展示区
- **WHEN** 牌进入展示区
- **THEN** 先弹出抉择面板让玩家选择，选择完成后才向服务器发送出牌信息（含 choiceIndex）

### Requirement: 对手出牌动画→确认阶段衔接
对手客户端收到服务器发来的出牌确认请求后，系统 SHALL 先完整播放出牌动画（卡背飞到展示区翻面），动画结束后才进入确认阶段（显示发光特效、确认按钮、可拖拽反制牌）。

#### Scenario: 对手客户端看到出牌并进入确认
- **GIVEN** 对手客户端收到 TYPE_GAME_CONFIRM_REQUEST
- **WHEN** 消息中包含出牌信息
- **THEN** 先播放对手出牌动画（卡背从对手手牌区飞到展示区→翻面显示牌面→停留），动画结束后才显示确认按钮和可拖拽反制牌的发光特效

### Requirement: 反制拖拽清除原展示牌
对手拖拽反制牌到展示区时，系统 SHALL 清除展示区中原出牌方的牌实体，换为反制牌的牌面实体停留，其余手牌自动排列，并立刻关闭拖拽和发光特效、隐藏确认按钮。

#### Scenario: 对手打出反制
- **GIVEN** 对手客户端处于确认阶段，手中存在可反制牌且发光特效开启
- **WHEN** 对手拖拽一张可反制牌到展示区
- **THEN** 展示区原有牌实体被清除，反制牌实体显示在展示区，手牌自动排列，拖拽功能和发光特效关闭，确认按钮隐藏

### Requirement: 服务器反制通知流程
当对手打出反制牌后，服务器 SHALL 向原出牌方发送反制通知（含反制牌信息），等待原出牌方客户端播放完反制动画并回执确认后，再统一进行结算。

#### Scenario: 服务器收到反制后通知原出牌方
- **GIVEN** 服务器收到对手的 game_respond 消息
- **WHEN** 反制牌验证通过
- **THEN** 向原出牌方发送 TYPE_GAME_RESPONSE_INFO（含被反制牌和反制牌信息），向对手发送 TYPE_GAME_RESPOND_ACK 确认反制已受理，等待双方回执

### Requirement: 无响应通知流程
当对手选择跳过响应时，服务器 SHALL 向原出牌方发送无响应通知，等待原出牌方回执确认后统一结算。

#### Scenario: 服务器收到跳过响应
- **GIVEN** 服务器收到对手的 game_confirm_play（确认跳过）
- **WHEN** 双方均已确认（出牌方自动确认+对手确认跳过）
- **THEN** 向原出牌方发送 TYPE_GAME_NO_RESPONSE，等待其回执后统一结算

### Requirement: 反制动画播放
原出牌方收到被反制通知后，系统 SHALL 清除展示区打的牌实体，播放对手反制动画（卡背飞到展示区翻面显示反制牌面），动画播完后向服务器发送动画完毕回执。

#### Scenario: 原出牌方看到对手反制
- **GIVEN** 原出牌方收到 TYPE_GAME_RESPONSE_INFO
- **WHEN** 消息中包含反制牌信息
- **THEN** 清除展示区原有牌实体，播放反制动画（卡背飞来翻面），动画结束后向服务器发送 TYPE_GAME_RESPONSE_ACK

### Requirement: 结算完毕回执
两个客户端收到结算信息后，系统 SHALL 清除展示区牌实体，依次播放卡牌效果，结算播放完毕后向服务器发送结算完毕回执。服务器 SHALL 等待双方回执都收到后才继续下一步。

#### Scenario: 结算流程
- **GIVEN** 服务器发送 TYPE_GAME_RESOLVE 给双方
- **WHEN** 客户端收到结算消息
- **THEN** 清除展示区实体，播放结算面板和效果，播放完毕后向服务器发送 TYPE_GAME_RESOLVE_COMPLETE
- **AND** 服务器等待双方都发送 TYPE_GAME_RESOLVE_COMPLETE 后才继续

### Requirement: 服务器驱动回合结束请求
结算完毕后，服务器 SHALL 检查当前出牌方的 playCount。若 playCount 为 0 则向出牌方发送回合结束请求；若不为 0 则向出牌方发送再次出牌请求，从第 1 条重复。

#### Scenario: playCount 为 0 时请求结束回合
- **GIVEN** 服务器收到双方结算完毕回执，当前出牌方 playCount 为 0
- **WHEN** 服务器检测 playCount
- **THEN** 向出牌方发送 TYPE_GAME_END_TURN_REQUEST

#### Scenario: playCount 不为 0 时继续出牌
- **GIVEN** 服务器收到双方结算完毕回执，当前出牌方 playCount > 0
- **WHEN** 服务器检测 playCount
- **THEN** 向出牌方发送 TYPE_GAME_PLAY_CARD_REQUEST，循环回到第 1 条逻辑

### Requirement: 客户端回合结束流程
自身客户端收到回合结束请求后，系统 SHALL 高亮回合结束按钮并使其可点击。玩家点击后按钮立刻回到不可点击状态并失去高亮，播放回合结束动画，之后向服务器发送回合结束回执。

#### Scenario: 点击回合结束按钮
- **GIVEN** 自身客户端收到 TYPE_GAME_END_TURN_REQUEST，按钮高亮可点击
- **WHEN** 玩家点击回合结束按钮
- **THEN** 按钮变为不可点击且失去高亮，播放回合结束动画，动画结束后向服务器发送 TYPE_GAME_END_TURN（携带回合结束回执）

### Requirement: 服务器等待双方回执后切换回合
服务器收到回合结束回执后，SHALL 进行回合交换逻辑，轮换到另一方回合开始，向新回合方发送回合开始信息，并从第 1 条重复。

#### Scenario: 回合切换
- **GIVEN** 服务器收到 TYPE_GAME_END_TURN 回执
- **WHEN** 服务器处理回合交换
- **THEN** 切换 currentTurnPlayerId，向新的回合方发送 TYPE_GAME_TURN_START

### Requirement: 新增消息类型定义
系统 SHALL 在 NetworkMessage.cs 中新增以下消息类型常量：
- `TYPE_GAME_RESPONSE_INFO` — 服务器通知原出牌方被反制（含反制牌信息）
- `TYPE_GAME_NO_RESPONSE` — 服务器通知原出牌方对手无响应
- `TYPE_GAME_RESPONSE_ACK` — 客户端向服务器回执动画完成
- `TYPE_GAME_RESOLVE_COMPLETE` — 客户端结算动画播放完毕回执
- `TYPE_GAME_END_TURN_REQUEST` — 服务器请求玩家结束回合
- `TYPE_GAME_PLAY_CARD_REQUEST` — 服务器请求玩家继续出牌

## MODIFIED Requirements

### Requirement: HandlePlayCard 流程
服务器 HandlePlayCard 处理出牌后，SHALL 先不向对手广播确认请求。取而代之的是：只向出牌方回执确认（让出牌方知道服务器已受理），然后交由后续抉择/确认流程驱动。

#### Scenario: 出牌流程重构
- **GIVEN** 服务器收到出牌消息
- **WHEN** 出牌验证通过
- **THEN** 记录 pending 状态，向出牌方发送确认受理回执
- **AND** 若牌有 Choice 则等待抉择，否则由后续流程向对手发送确认请求

### Requirement: HandleRespond 流程
服务器收到响应反制后，SHALL 不再直接结算发送 Resolve，而是记录被反制状态，向双方发送反制通知流程（见 ADDED Requirements）。

### Requirement: HandleConfirmPlay 流程
服务器处理确认时，当双方均确认（出牌方自动+对手确认跳过），SHALL 进入无响应通知流程（见 ADDED Requirements）。

### Requirement: 回合开始动画
自身客户端收到回合开始信息时，SHALL 显示回合开始提示横幅动画，暂时开启可拖拽出牌功能。

## REMOVED Requirements
无移除项。
