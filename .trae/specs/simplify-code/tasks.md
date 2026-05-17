# Tasks

- [x] Task 1: 创建 UI 工具类（UIHelper / UIAnimationHelper）
  - [x] 创建 `Assets/Scripts/Common/UIHelper.cs`，包含 `EnsureCanvasScaler(Canvas)` 静态方法
  - [x] 创建 `Assets/Scripts/Common/UIAnimationHelper.cs`，包含 `ExpandPanel()` 缓动动画协程
  - [x] 修改 StartPageController.cs，替换内联的 EnsureCanvasScaler 和 ExpandPanel 为调用公共方法
  - [x] 修改 LobbyController.cs，替换内联的 EnsureCanvasScaler 和 ExpandPanel 为调用公共方法
  - [x] 修改 GameController.cs，替换内联的 EnsureCanvasScaler 为调用公共方法
  - [x] 验证：确保所有 Canvas Scaler 行为和面板动画与原代码一致

- [x] Task 2: 创建统一的 CardEffectHelper（效果 key 映射字典）
  - [x] 创建 `Assets/Scripts/Common/CardEffectHelper.cs`
  - [x] 定义静态字典 `EffectDisplayNames`（key → 中文名）
  - [x] 实现 `GetEffectDisplayName(string key)` 方法
  - [x] 修改 GameController.cs 中的 `FormatCardEffects`（两个重载），使用 `CardEffectHelper.GetEffectDisplayName`
  - [x] 修改 GameController.cs 中 `HandleChoiceRequest` 内的效果中文名 switch，使用 `CardEffectHelper.GetEffectDisplayName`
  - [x] 修改 GameLogic.cs 中 `ResolveChoice` 的效果应用 switch，使用 `CardEffectHelper.ApplyEffect`
  - [x] 修改 EnhanceSystem.cs 中的效果应用 switch，使用 `CardEffectHelper.ApplyEffect`
  - [x] 验证：卡牌效果文本显示和结算逻辑与原代码一致

- [x] Task 3: 统一卡牌类型解析方法
  - [x] 在 CardLibrary.cs 中添加静态方法 `ParseCardTypeFromKeyword(string keyword)`
  - [x] 修改 GameLogic.cs 中 `HasResponseInHand`、`RequestRespondPlay`、`IsCardDisabledByField` 三处内联 switch，改为调用 `CardLibrary.ParseCardTypeFromKeyword`
  - [x] 验证：响应判定、场地禁用判定行为不变

- [x] Task 4: 创建 MainThreadDispatcher 基类
  - [x] 创建 `Assets/Scripts/Common/MainThreadDispatcher.cs`
  - [x] 封装 `ConcurrentQueue<Action>` + `Update()` 出队模式
  - [x] 修改 Client.cs，继承 MainThreadDispatcher 替代内联的 ConcurrentQueue 和 Update 逻辑
  - [x] 修改 Server.cs，继承 MainThreadDispatcher 替代内联的 ConcurrentQueue 和 Update 逻辑
  - [x] 验证：网络消息在主线程正确派发

- [x] Task 5: 创建 NetworkStreamReader 公共类
  - [x] 创建 `Assets/Scripts/Common/NetworkStreamReader.cs`
  - [x] 封装 4KB 缓冲区 + `_receiveBuffer` 拼接 + `\n` 分行逻辑
  - [x] 修改 Client.cs，使用 NetworkStreamReader 替代内联的接收循环
  - [x] 修改 Server.cs 中 ClientConnection 的接收循环，使用 NetworkStreamReader
  - [x] 验证：网络消息接收正常，无丢包、无粘包

- [x] Task 6: 为 GameCard 添加 Clone 方法
  - [x] 在 GameCard.cs 中添加 `Clone()` 方法
  - [x] 修改 CardLibrary.cs 的 `BuildDeck` 方法，使用 `card.Clone()` 替代逐字段复制
  - [x] 验证：卡组创建结果相同

- [x] Task 7: 构造函数初始化空集合
  - [x] 在 GamePlayerState 构造函数中将 handCardIds、fieldCardIds 等初始化为 `new List<int>()`
  - [x] 移除 GameManager.cs 序列化代码中所有 `?? new List<int>()` 防御式写法
  - [x] 移除 GameLogic.cs 中相关的 `?? new List<int>()` 写法
  - [x] 验证：游戏状态序列化和逻辑处理无空引用异常

- [x] Task 8: 拆分 Server.cs 内部类为独立文件
  - [x] 从 Server.cs 中提取 `Room` 类到 `Assets/Scripts/Network/Room.cs`
  - [x] 从 Server.cs 中提取 `ClientConnection` 类到 `Assets/Scripts/Network/ClientConnection.cs`
  - [x] 确保 using 和命名空间正确，编译通过
  - [x] 验证：Server 启动、客户端连接、房间创建/加入功能正常

- [x] Task 9: 提取 GameManager 双人广播方法
  - [x] 在 GameManager.cs 中添加私有方法 `BroadcastToPlayers(GameState, NetworkMessage)`
  - [x] 替换所有重复的 `_server.SendToClientById(pA) + _server.SendToClientById(pB)` 为 `BroadcastToPlayers` 调用
  - [x] 验证：所有消息正常推送给双方玩家

- [x] Task 10: Client.ProcessMessage 表驱动分发
  - [x] 在 Client.cs 中定义 `Dictionary<string, Action<NetworkMessage>> _messageHandlers`
  - [x] 在 Start() 中初始化字典，将各 case 逻辑提取为私有方法
  - [x] 修改 ProcessMessage 为 `_messageHandlers[msg.type]?.Invoke(msg)` 形式
  - [x] 验证：所有消息类型正确处理

- [x] Task 11: 拆分 GameLogic.ResolveCard 和 ResolveChoice 公共逻辑
  - [x] 提取 `CalculateCardEffects` 子方法（效果数值计算 + Buff + 护盾）
  - [x] 提取 `ApplyScoreAndCleanup` 子方法（分数计算 + 状态重置）
  - [x] 修改 ResolveCard 调用 CalculateCardEffects
  - [x] 修改 ResolveRespondCard 调用 CalculateCardEffects
  - [x] ResolveChoice 保留内联效果处理（因其使用抉择选项效果，不适用 CalculateCardEffects）
  - [x] 验证：出牌和抉择结算行为完全一致

# Task Dependencies
- Task 4 和 Task 5 互不依赖，可并行
- Task 1、Task 2、Task 3、Task 6、Task 7 互不依赖，可并行
- Task 8 依赖 Task 4 和 Task 5（Server.cs 需先完成基类和 NetworkStreamReader 重构）
- Task 9 和 Task 10 互不依赖，可并行
- Task 11 可与 Task 9、Task 10 并行
