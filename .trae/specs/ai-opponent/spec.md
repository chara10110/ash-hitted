# AI 对战系统 Spec

## Why

当前游戏必须两名真人玩家同时在线才能开始对战。新注册玩家进入后找不到对手，会立刻流失。加入 AI 对手让单人也能随时开始一局游戏，是吸引和留存新玩家的第一优先级功能。

## What Changes

- 新增 `AIPlayer.cs`（服务端）：AI 决策引擎，根据游戏状态选择最优动作
- 修改 `GameManager.cs`：支持 AI 玩家的消息路由（不走 TCP，直接调用 AI 决策）
- 修改 `LobbyController.cs`：大厅入口面板新增"AI 对战"按钮（与"创建房间""加入房间"并列）
- 新增网络消息类型 `TYPE_AI_GAME_START`：客户端请求开始 AI 对战
- 新增 `GameDataTransferObjects.cs` 中的 AI 相关 DTO

## Impact

- Affected specs: 无直接冲突的已有 spec
- Affected code:
  - `Assets/Scripts/Server/GameManager.cs` — AI 消息路由、AI 游戏创建
  - `Assets/Scripts/Server/AIPlayer.cs` — 新文件，AI 决策引擎
  - `Assets/Scripts/Network/LobbyController.cs` — 入口面板新增 AI 对战按钮 + AI 对战进入游戏流程
  - `Assets/Scripts/Network/NetworkMessage.cs` — 新增消息类型
  - `Assets/Scripts/Common/GameDataTransferObjects.cs` — 新增 DTO

## ADDED Requirements

### Requirement: AI 对战入口

系统 SHALL 在大厅入口面板提供"AI 对战"按钮（与"创建房间""加入房间"并列），玩家点击后无需建房/等待，直接进入对战。

#### Scenario: 点击 AI 对战按钮
- **WHEN** 玩家在大厅入口面板点击"AI 对战"
- **THEN** 客户端发送 `TYPE_AI_GAME_START` 消息到服务端
- **AND** 服务端创建一个 AI 玩家作为对手
- **AND** 双方进入标准游戏流程（初始抽牌 → 选牌 → 对战）

#### Scenario: AI 对战使用玩家当前配置
- **WHEN** 服务端创建 AI 对战
- **THEN** 人类玩家使用其 `lastSelectedConfigIndex` 对应的 IronConfig
- **AND** AI 随机选择一个角色和配置（或使用预设配置）

### Requirement: AI 决策引擎

AI SHALL 能在每个需要玩家操作的节点做出合理决策。

#### Scenario: 初始选牌
- **WHEN** 游戏开始，AI 收到 8 张初始牌
- **THEN** AI 选择 5 张牌保留（优先选择高等级、高伤害、有增强条件的牌）

#### Scenario: 出牌决策
- **WHEN** 轮到 AI 的回合，AI 需要决定出牌或结束回合
- **THEN** 如果有可出的牌，AI 选择一张打出
- **AND** 如果无牌可出或出牌次数为 0，AI 结束回合

#### Scenario: 响应决策
- **WHEN** 人类玩家出牌后，AI 收到 ConfirmRequest
- **THEN** AI 评估是否使用 Response 关键字的牌进行响应
- **AND** 如果有高价值响应牌且条件匹配，则响应；否则确认（不响应）

#### Scenario: 抉择选择
- **WHEN** AI 打出 Choice 卡牌
- **THEN** AI 根据当前局势选择最优选项

#### Scenario: 弃牌选择
- **WHEN** 结算后 AI 需要弃牌
- **THEN** AI 优先弃掉价值最低的牌

#### Scenario: 局势抽牌 / 占卜选择
- **WHEN** AI 需要从抽到的牌中选择保留
- **THEN** AI 选择价值最高的牌保留

### Requirement: AI 消息路由

GameManager SHALL 检测 AI 玩家并将消息直接路由到 AI 决策引擎，不走 TCP 网络层。

#### Scenario: 向 AI 发送消息
- **WHEN** GameManager 需要向 AI 玩家发送消息（如 ConfirmRequest、ChoiceRequest 等）
- **THEN** 检测目标玩家是否为 AI
- **AND** 如果是 AI，直接调用 `AIPlayer.HandleMessage()` 而非 `_server.SendToClientById()`

#### Scenario: AI 执行动作
- **WHEN** AI 做出决策并执行动作
- **THEN** 直接调用 GameManager 中对应的处理方法（如 `HandlePlayCard`、`HandleConfirmPlay` 等）
- **AND** 人类玩家通过正常网络消息接收游戏状态更新

### Requirement: AI 游戏结束与重玩

#### Scenario: AI 对战结束
- **WHEN** AI 对战游戏结束（HP 归零或投降）
- **THEN** 显示与正常对战相同的结算面板
- **AND** "再来一局"按钮可直接开始新的 AI 对战
- **AND** "返回大厅"按钮回到大厅入口面板

## MODIFIED Requirements

### Requirement: HandleGameStartRequest 扩展

`GameManager.HandleGameStartRequest` 需要支持 AI 对战模式：当收到 `TYPE_AI_GAME_START` 时，不检查房间人数，直接创建 AI 对手并开始游戏。

### Requirement: LobbyController 入口面板

大厅入口面板（`_entryPanel`）新增第三个按钮"AI 对战"，与"创建房间""加入房间"并列。点击后直接发送 `TYPE_AI_GAME_START` 到服务端，不经过建房流程。

## REMOVED Requirements

无
