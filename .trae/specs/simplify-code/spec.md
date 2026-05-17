# 简化代码 Spec

## Why
项目中存在大量代码重复（工具方法、效果 key 映射、DTO 定义、TCP 接收逻辑）和过长函数（ResolveCard、ResolveChoice、ProcessMessage），增加了维护成本和新功能开发难度。通过提取公共方法、统一映射表、拆分过长函数来降低代码复杂度。

## What Changes
- 提取重复的 UI 工具方法（EnsureCanvasScaler、ExpandPanel）到公共 Helper 类
- 提取重复的效果 key 映射到统一字典
- 提取重复的卡牌类型解析方法
- 提取重复的 TCP 接收循环为公共工具类
- 提取重复的 MainThreadDispatcher 模式为基础类
- 拆分 GameLogic.ResolveCard 和 ResolveChoice 中的公共逻辑
- 拆分 Client.ProcessMessage 为表驱动分发
- 提取重复的「双人广播」模式为公共方法
- 拆分 Server.cs 中的内部类为独立文件
- 为 GameCard 添加 Clone 方法，简化卡组创建
- 在构造函数中初始化空集合，移除防御式 ?? new List<T>()

## Impact
- Affected specs: 无（纯重构，不改变功能行为）
- Affected code: 
  - `Assets/Scripts/Network/StartPageController.cs`
  - `Assets/Scripts/Network/LobbyController.cs`
  - `Assets/Scripts/Network/Client.cs`
  - `Assets/Scripts/Network/Server.cs`
  - `Assets/Scripts/Server/GameLogic.cs`
  - `Assets/Scripts/Server/GameManager.cs`
  - `Assets/Scripts/Server/GameCard.cs`
  - `Assets/Scripts/Server/CardLibrary.cs`
  - `Assets/Scripts/Client/GameController.cs`
  - 新增文件：UI 工具类、MainThreadDispatcher 基类、CardGameHelper、独立 Room 类、独立 ClientConnection 类

## ADDED Requirements

### Requirement: 公共 UI 工具方法
系统 SHALL 提供 `UIHelper.EnsureCanvasScaler(Canvas)` 静态方法和 `UIAnimationHelper.ExpandPanel()` 缓动动画方法，供所有 UI Controller 复用。

#### Scenario: Canvas 缺少 CanvasScaler 时自动补齐
- **WHEN** 任意 UI Controller 调用 `UIHelper.EnsureCanvasScaler(canvas)`
- **THEN** 若 canvas 没有 CanvasScaler 组件，则自动添加一个 1920x1080 的 Scaler；若已有则跳过

#### Scenario: 面板展开动画复用
- **WHEN** UI Controller 需要对 RectTransform 执行 easeInOutQuad 展开动画
- **THEN** 调用 `UIAnimationHelper.ExpandPanel()` 即可启动该协程

### Requirement: 统一效果 Key 映射字典
系统 SHALL 在 `CardLibrary` 或新建的 `CardEffectHelper` 中提供一个静态字典，将效果 key 字符串映射到对应的中文名称和对 GameStats 的应用逻辑。

#### Scenario: 客户端格式化卡牌效果文本
- **WHEN** `GameController.FormatCardEffects(ClientCardInfo)` 或 `FormatCardEffects(GameCard)` 需要获取效果的中文描述
- **THEN** 统一从 `CardEffectHelper.GetEffectDisplayName(key)` 获取，不再各自维护 switch 语句

#### Scenario: 服务端应用效果到 GameStats
- **WHEN** `EnhanceSystem` 或 `GameLogic.ResolveChoice` 需要根据效果 key 修改 GameStats
- **THEN** 统一调用 `CardEffectHelper.ApplyEffect(key, value, stats)` 方法

### Requirement: 统一卡牌类型解析
系统 SHALL 提供 `CardLibrary.ParseCardTypeFromKeyword(string)` 方法，将 "action"/"spell"/"skill"/"special" 字符串解析为 CardType 枚举。

#### Scenario: 服务端判断手牌中是否有响应牌
- **WHEN** `GameLogic.HasResponseInHand` 需要根据 keywordParam 匹配卡牌类型
- **THEN** 调用 `CardLibrary.ParseCardTypeFromKeyword(keywordParam)` 获取 CardType，不再内联 switch

### Requirement: TCP 接收循环公共类
系统 SHALL 提供 `NetworkStreamReader` 类，封装 4KB 缓冲区 + `_receiveBuffer` 拼接 + 按 `\n` 分割行的逻辑，供 Client 和 Server 的 ClientConnection 复用。

#### Scenario: Client 端从 TCP 流读取行数据
- **WHEN** Client 的接收协程需要从 NetworkStream 读取以 `\n` 分隔的消息行
- **THEN** 使用 `NetworkStreamReader.ReadLines(stream, callback)` 方法

#### Scenario: Server 端从 TCP 流读取行数据
- **WHEN** Server 的 ClientConnection 接收协程需要读取消息行
- **THEN** 使用相同的 `NetworkStreamReader` 方法

### Requirement: MainThreadDispatcher 基类
系统 SHALL 提供 `MainThreadDispatcher` 基类，封装 `ConcurrentQueue<Action>` + `Update()` 出队模式。

#### Scenario: Client 需从后台线程派发到主线程
- **WHEN** Client 的接收线程产生待处理事件
- **THEN** 通过继承 `MainThreadDispatcher` 的 `EnqueueAction(Action)` 方法入队，`Update()` 自动出队执行

#### Scenario: Server 需从后台线程派发到主线程
- **WHEN** Server 的后台线程产生待处理消息
- **THEN** 通过继承 `MainThreadDispatcher` 派发，逻辑与 Client 一致

### Requirement: ResolveCard 逻辑拆分
系统 SHALL 将 `GameLogic.ResolveCard()`（104 行）拆分为 `ValidateCardPlay`、`CalculateCardEffects`、`ApplyScoreChanges`、`CleanupAfterResolve` 等子方法，并与 `ResolveChoice` 共享公共部分。

#### Scenario: 玩家出牌结算
- **WHEN** ResolveCard 被调用
- **THEN** 依次调用拆分的子方法完成结算，行为与拆分前完全一致

### Requirement: ProcessMessage 表驱动分发
系统 SHALL 将 `Client.ProcessMessage()` 中的大型 switch 改为字典映射方式分发。

#### Scenario: 客户端接收到网络消息
- **WHEN** ProcessMessage 被调用
- **THEN** 通过 `_messageHandlers[msg.type](msg)` 字典查找并执行处理函数

### Requirement: GameCard Clone 方法
系统 SHALL 为 `GameCard` 提供 `Clone()` 方法，取代 CardLibrary 中手动逐字段复制的代码。

#### Scenario: 创建初始卡组
- **WHEN** CardLibrary.BuildDeck 需要复制模板卡牌
- **THEN** 调用 `card.Clone()` 获取副本

### Requirement: 空集合构造函数初始化
系统 SHALL 在 GamePlayerState 等数据模型类的构造函数中将 handCardIds、fieldCardIds 等集合字段初始化为空列表。

#### Scenario: 序列化 GamePlayerState
- **WHEN** 将 GamePlayerState 序列化为 JSON 时需要读取 handCardIds
- **THEN** 无需防御式 `?? new List<int>()`，因为构造函数已保证不为 null

## MODIFIED Requirements

### Requirement: Server.cs 拆分
Server.cs（807 行）中的 `Room` 内部类和 `ClientConnection` 内部类 SHALL 拆分为独立的 `.cs` 文件，但保持命名空间和交互逻辑不变。

#### Scenario: Room 相关逻辑修改
- **WHEN** 开发者需要修改房间逻辑
- **THEN** 直接在独立的 `Room.cs` 文件中定位，无需在 807 行的文件中搜索

### Requirement: GameManager 双人广播提取
GameManager 中重复出现的「双人广播」模式 SHALL 提取为 `BroadcastToPlayers(GameState, NetworkMessage)` 私有方法。

#### Scenario: 需要向双方玩家推送消息
- **WHEN** GameManager 需要发送相同消息给 playerA 和 playerB
- **THEN** 调用 `BroadcastToPlayers(state, msg)` 一次性完成，减少重复代码

## REMOVED Requirements
无移除项。
