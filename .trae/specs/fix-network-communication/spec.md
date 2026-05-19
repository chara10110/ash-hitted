# 修复网络通信核心问题 Spec

## Why
当前的 TCP 网络通信层存在 5 个核心缺陷：多线程并发写入 `NetworkStream` 会导致 JSON 数据混叠，对手手牌 ID 全部泄露到客户端（作弊漏洞），缺少心跳检测导致僵尸连接无法清理，以及缺少 ACK 机制导致关键消息不可靠。

## What Changes
- 为 `ClientConnection.Send()` 和 `Client.Send()` 添加线程安全锁，防止并发写入 `NetworkStream` 导致数据混叠
- 在 `GameManager.PlayerStateToData()` 中过滤对手手牌 ID，客户端 `ClientGameState.GetOpponent()` 返回的对手数据中保持 `handCardIds` 为空
- 新增 Ping/Pong 心跳机制：服务端每 5 秒发送 Ping，客户端回复 Pong，15 秒超时断开
- 为游戏关键消息（`game_play_card`, `game_confirm_play`, `game_end_turn`, `game_initial_select`, `game_respond`）添加消息序号 + 服务端 ACK，超时 3 秒自动重试
- **BREAKING**: `NetworkMessage` 新增 `seq` 字段（消息序号）；新增 `ping`、`pong`、`ack` 三种消息类型

## Impact
- Affected specs: 新增
- Affected code: `Network/ClientConnection.cs`, `Network/Client.cs`, `Server/GameManager.cs`, `Client/GameClientData.cs`, `Network/NetworkMessage.cs`, `Common/NetworkStreamReader.cs`

## ADDED Requirements

### Requirement: 线程安全的 Send
系统 SHALL 确保对 `NetworkStream.Write()` 的所有调用都在线程安全的上下文中执行。

#### Scenario: 服务端并发广播
- **WHEN** 服务端同时在多个线程中向同一客户端连接发送消息（如 `Broadcast()` 和 `HandleClientMessage()` 回复）
- **THEN** `NetworkStream` 的写入操作互斥，数据不会交错混叠

#### Scenario: 客户端并发发送
- **WHEN** 客户端在接收线程处理回复的同时，主线程触发发送操作
- **THEN** 两次发送操作序列化执行，消息边界完整

### Requirement: 对手手牌隐藏
系统 SHALL NOT 向客户端传输对手的手牌 ID 列表，仅传输手牌数量。

#### Scenario: 序列化游戏状态
- **WHEN** 服务端序列化 `GameState` 发送给玩家 A
- **THEN** 玩家 A 的 `PlayerStateData` 包含完整的 `handCardIds`，对手的 `PlayerStateData` 中 `handCardIds` 为空列表，仅 `handCardCount` 有效

#### Scenario: 客户端访问对手数据
- **WHEN** 客户端调用 `ClientGameState.GetOpponent(myPlayerId)`
- **THEN** 返回的对手 `ClientPlayerState.handCardIds` 为空列表

### Requirement: 心跳检测
系统 SHALL 通过 Ping/Pong 机制检测死连接。

#### Scenario: 服务端发送 Ping
- **WHEN** 服务端每 5 秒对每个已连接的客户端发送 `ping` 消息
- **THEN** 客户端收到 `ping` 后自动回复 `pong`

#### Scenario: 心跳超时断线
- **WHEN** 服务端 15 秒内未收到某客户端的 `pong` 回复
- **THEN** 服务端主动断开该客户端连接，执行断线清理流程

### Requirement: 关键消息 ACK 与重试
系统 SHALL 为游戏操作类消息提供确认与重试机制。

#### Scenario: 正常 ACK
- **WHEN** 客户端发送携带 `seq` 的 `game_play_card` 消息
- **THEN** 服务端处理成功后回复 `ack` 消息（含相同 `seq`），客户端收到后清除重试定时器

#### Scenario: 超时重试
- **WHEN** 客户端发送关键消息后 3 秒未收到 `ack`
- **THEN** 客户端使用相同 `seq` 重发该消息，最多重试 2 次

#### Scenario: 服务端去重
- **WHEN** 服务端收到 `seq` 重复的消息
- **THEN** 服务端忽略重复请求，但仍回复 `ack`

#### Scenario: 重试耗尽
- **WHEN** 客户端重试 2 次后仍未收到 `ack`
- **THEN** 客户端主动断线，视为连接异常

## MODIFIED Requirements
无

## REMOVED Requirements
无
