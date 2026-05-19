# Checklist

- [x] ClientConnection.Send() 方法使用 `lock (_sendLock)` 保护 `NetworkStream.Write/Flush`
- [x] Client.Send() 方法使用 `lock (_sendLock)` 保护 `NetworkStream.Write/Flush`
- [x] GameManager.PlayerStateToData() 对非目标玩家的 handCardIds 返回空列表
- [x] GameManager.SerializeGameState() 按目标玩家 ID 区分序列化内容
- [x] 所有 SerializeGameState 调用点传入了正确的目标玩家 ID
- [x] NetworkMessage 中新增 `ping`、`pong`、`ack` 类型常量，新增 `seq` 字段
- [x] Client 收到 `ping` 后自动回复 `pong`
- [x] Server 中有定期发送 ping 的协程（5 秒间隔）
- [x] Server 中检测 pong 超时（15 秒）并断线
- [x] Client 发送关键消息（game_play_card/confirm_play/end_turn/initial_select/respond）前分配 seq 并注册 ACK 等待
- [x] Client 收到 ack 后清除对应待确认记录
- [x] Client.Update() 中检查 ACK 超时（3 秒）并重试（最多 2 次），重试耗尽断线
- [x] Server 收到带 seq 的关键消息后回复 ack
- [x] Server 对重复 seq 不重复执行逻辑但仍回复 ack
- [x] 客户端离开房间 / 断线时清理 _pendingAcks 和心跳相关状态
- [x] 编译通过无语法错误
