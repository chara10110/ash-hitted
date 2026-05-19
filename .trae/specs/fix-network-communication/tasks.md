# Tasks

- [x] Task 1: 线程安全化 Send 方法
  - [x] 1.1 为 `ClientConnection` 添加 `private readonly object _sendLock = new object()` 并在 `Send()` 方法中用 `lock (_sendLock)` 包裹 `NetworkStream.Write/Flush`
  - [x] 1.2 为 `Client` 添加 `private readonly object _sendLock = new object()` 并在 `Send()` 方法中用 `lock (_sendLock)` 包裹 `NetworkStream.Write/Flush`

- [x] Task 2: 修复对手手牌 ID 泄露
  - [x] 2.1 修改 `GameManager.PlayerStateToData()`，接收目标玩家 ID 参数，对非目标玩家将 `handCardIds` 设为空列表
  - [x] 2.2 修改 `GameManager.SerializeGameState()` 接收目标玩家 ID，透传给 `PlayerStateToData()`
  - [x] 2.3 修改所有调用 `SerializeGameState()` 的地方（`SendGameStart`, `SendTurnStart`, `SendResolveResult`, `SendStateUpdate`）传入当前广播的目标玩家 ID
  - [x] 2.4 更新客户端 `ClientGameState.GetOpponent()` 的注释，明确对手 `handCardIds` 始终为空

- [x] Task 3: 实现 Ping/Pong 心跳
  - [x] 3.1 在 `NetworkMessage` 中新增 `TYPE_PING = "ping"` 和 `TYPE_PONG = "pong"` 常量，添加 `seq` 字段
  - [x] 3.2 在 `Client` 的消息处理器字典中添加 `TYPE_PING` 处理：收到 ping 自动回复 pong
  - [x] 3.3 在 `ClientConnection` 中添加 `LastActivityTime` 属性，收到任何消息时更新该时间戳
  - [x] 3.4 在 `Server` 中启动心跳协程（`StartCoroutine`），每 5 秒遍历客户端广播 `ping`，检测 `LastActivityTime` 超过 15 秒的客户端并断开
  - [x] 3.5 在 `Client` 中添加自动回复 pong 的逻辑（收到 ping 时回复 `{"type":"pong"}`）

- [x] Task 4: 实现关键消息 ACK 与重试
  - [x] 4.1 在 `NetworkMessage` 中新增 `TYPE_ACK = "ack"` 常量
  - [x] 4.2 在 `Client` 中添加 `_nextSendSeq` 计数器、`_pendingAcks` 字典（seq → 待确认消息信息及重试计数）
  - [x] 4.3 添加 `SendTracked(NetworkMessage msg)` 方法，对关键消息自动分配 `seq` 并注册 ACK 超时
  - [x] 4.4 在 `Client._messageHandlers` 中添加 `TYPE_ACK` 处理：收到 ack 后从 `_pendingAcks` 移除对应条目
  - [x] 4.5 实现 ACK 超时重试：在 `Client.Update()` 中检查 `_pendingAcks` 中超过 3 秒的条目，重发消息（最多 2 次），超过则断线
  - [x] 4.6 在 `GameManager` 各 handler 的所有 return 路径中，对 `seq > 0` 的消息回复 ack
  - [x] 4.7 在 `GameManager` 中添加 `_processedSeqs` 字典去重：若收到的 seq 已处理过，只回复 ack 不执行逻辑
  - [x] 4.8 将 `Client` 的关键消息发送方法（`PlayCard`, `ConfirmPlay`, `EndTurn`, `SelectInitialHand`, `PlayRespond`）改为调用 `SendTracked`

- [x] Task 5: 集成验证
  - [x] 5.1 验证 `ClientConnection.Send()` 加锁后服务端多线程广播不再出现数据混叠
  - [x] 5.2 验证客户端收到的对手 `handCardIds` 始终为空
  - [x] 5.3 验证心跳机制：服务端断线 15 秒内检测并清理
  - [x] 5.4 验证 ACK 流程：正常收发、超时重试、重试耗尽断线

# Task Dependencies
- Task 3, Task 4 均依赖 Task 1 的 `NetworkMessage.seq` 字段变更
- Task 4 依赖 Task 1 的 `Client` 修改完成
- Task 2 独立，可并行
- Task 5 依赖所有前序任务
