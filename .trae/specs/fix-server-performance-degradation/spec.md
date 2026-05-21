# 局内服务器响应渐慢问题 Spec

## Why
局内游戏越进行到后面服务器响应越慢。经代码分析发现，服务端和客户端都存在随时间增长的数据累积问题：序列号去重集合无限膨胀、玩家状态集合（弃牌堆、buff、玩牌计数等）持续增长、每次 JSON 序列化都生成新字符串产生 GC 压力。这些因素叠加导致随着回合数增加，每轮操作的响应延迟逐步上升。

## What Changes
- 清理 `processedSeqs` 中不再需要的旧序号，防止 HashSet 无限膨胀
- 将 `CardLibrary.GetCardById` 从线性查找优化为字典查找，减少单次操作开销
- 精简 `SerializeGameState` 序列化内容，对非当前玩家的弃牌堆只传计数不传 ID 列表
- 减少 `SerializeGameState` 中的内存分配（复用对象、预分配容量）
- 客户端的 `PendingAck` 不再存储完整 JSON 字符串（仅重试时重新序列化），减少内存占用

## Impact
- Affected specs: 无直接依赖
- Affected code: `GameManager.cs`, `CardLibrary.cs`, `GameState.cs`, `Client.cs`

## ADDED Requirements

### Requirement: 服务端序列号去重集合定期清理
系统 SHALL 在每个玩家的回合切换时，清理该玩家旧的 `processedSeqs` 条目，只保留最近 100 个序号。

#### Scenario: 游戏进行到第 10 回合
- **WHEN** 玩家结束当前回合
- **THEN** 该玩家的 `processedSeqs` 中超过最近 100 条的旧序号被移除

### Requirement: 卡牌查找优化
系统 SHALL 使用字典代替线性遍历来查找卡牌，使得 `GetCardById` 为 O(1) 时间复杂度。

#### Scenario: 出牌计算
- **WHEN** 服务器需要查询某张卡牌的信息
- **THEN** 查找时间为 O(1)，不受卡牌总数影响

### Requirement: 游戏状态序列化精简
系统 SHALL 在序列化游戏状态时，对非当前玩家的手牌只传数量不传 ID 列表（已有），对非当前玩家的弃牌堆也只传计数不传 ID 列表。

#### Scenario: 游戏结算后推送状态
- **WHEN** 服务器调用 `SerializeGameState` 为某个玩家构建状态数据
- **THEN** 对方的弃牌堆数据只包含计数，不包含完整 ID 列表

### Requirement: 客户端 PendingAck 优化
系统 SHALL 不在 `PendingAck` 中缓存完整 JSON 字符串，而是在重试时重新生成 JSON。

#### Scenario: 客户端发送追踪消息
- **WHEN** 客户端调用 `SendTracked` 发送需要 ACK 确认的消息
- **THEN** `PendingAck` 对象只存储必要的参数，不存储完整 JSON 字符串
