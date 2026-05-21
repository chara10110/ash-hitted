# Tasks

- [x] Task 1: 优化 CardLibrary.GetCardById 为字典查找
  - [x] Task 1.1: 在 CardLibrary 中创建静态字典 `_cardById`，在 `GetDefaultCards()` 首次初始化时同步填充
  - [x] Task 1.2: 将 `GetCardById` 方法改为从字典取值

- [x] Task 2: 清理 processedSeqs 无限膨胀问题
  - [x] Task 2.1: 在 `EndTurn` 方法中，回合切换时清理当前玩家的 `processedSeqs` 保留最近 100 条
  - [x] Task 2.2: 添加清理方法到 GameManager

- [x] Task 3: 精简 SerializeGameState 序列化数据
  - [x] Task 3.1: 修改 `PlayerStateData` 类，弃牌堆改为只传 `discardPileCount` 已满足（已确认：当 targetPlayerId 不匹配时传空列表），需要进一步确认当前逻辑已正确
  - [x] Task 3.2: 减少 JSON 序列化中的临时对象分配，复用静态空列表代替每次 new List()

- [x] Task 4: 客户端 PendingAck 不再存储完整 JSON
  - [x] Task 4.1: 修改 `PendingAck` 类，存储 `seq`、`retryCount`、`sendTime`，以及重试所需的最小参数（消息类型等），移除 `json` 字段
  - [x] Task 4.2: 修改 `SendTracked` 和 `Update` 中的重试逻辑，重试时重新构造和序列化消息

# Task Dependencies
- Task 2 依赖 Task 1（无强依赖，但建议先做查找优化）
- Task 3 和 Task 4 相互独立，可并行进行
