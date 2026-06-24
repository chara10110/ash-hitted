# Tasks

- [x] Task 1: 新增网络消息类型和 DTO
  - [x] SubTask 1.1: 在 `NetworkMessage.cs` 中添加 `TYPE_AI_GAME_START` 常量
  - [x] SubTask 1.2: 在 `GameDataTransferObjects.cs` 中添加 `AIGameStartDTO`（包含 AI 难度等配置）

- [x] Task 2: 实现 AI 决策引擎 `AIPlayer.cs`
  - [x] SubTask 2.1: 创建 `Assets/Scripts/Server/AIPlayer.cs`，定义 `AIPlayer` 类
  - [x] SubTask 2.2: 实现 `SelectInitialHand()` — 从 8 张中选 5 张（评分排序）
  - [x] SubTask 2.3: 实现 `DecidePlayCard()` — 评估手牌，选择最优牌打出或结束回合
  - [x] SubTask 2.4: 实现 `DecideRespond()` — 评估是否响应对手出牌
  - [x] SubTask 2.5: 实现 `SelectChoice()` — 抉择选项选择
  - [x] SubTask 2.6: 实现 `SelectDiscard()` — 弃牌选择（弃低价值牌）
  - [x] SubTask 2.7: 实现 `SelectSituationDraw()` / `SelectDivination()` — 局势抽牌和占卜选择
  - [x] SubTask 2.8: 实现卡牌价值评估函数 `EvaluateCard()`

- [x] Task 3: 修改 GameManager 支持 AI 消息路由
  - [x] SubTask 3.1: 添加 `HandleAIGameStart()` 方法 — 创建 AI 玩家、初始化游戏
  - [x] SubTask 3.2: 添加 AI 玩家标识机制（`_aiPlayerIds` 集合或 `isAI` 标记）
  - [x] SubTask 3.3: 修改消息发送方法 — 检测 AI 玩家时路由到 `AIPlayer`
  - [x] SubTask 3.4: 注册 `TYPE_AI_GAME_START` 消息处理器

- [x] Task 4: 修改大厅入口面板
  - [x] SubTask 4.1: 在 `LobbyController.cs` 的 `_entryPanel` 中添加第三个按钮"AI 对战"的 `[SerializeField]` 引用
  - [x] SubTask 4.2: 实现 `OnEntryAIClick()` — 发送 `TYPE_AI_GAME_START` 到服务端，隐藏入口面板
  - [x] SubTask 4.3: 处理 AI 对战的游戏结束 — "返回大厅"回到大厅入口面板（`_entryPanel.SetActive(true)`）

- [x] Task 5: AI 延迟与体验优化
  - [x] SubTask 5.1: AI 决策添加随机延迟（0.5-1.5 秒），模拟思考时间
  - [ ] SubTask 5.2: AI 出牌时客户端显示对手手牌飞出动画（复用现有 `opponent-hand-zone` 逻辑）

# Task Dependencies

- Task 2 依赖 Task 1（消息类型和 DTO）
- Task 3 依赖 Task 2（GameManager 需要调用 AIPlayer）
- Task 4 依赖 Task 1（客户端需要新消息类型）
- Task 5 依赖 Task 3（需要 AI 流程跑通后再优化体验）
