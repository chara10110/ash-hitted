# Tasks

- [x] Task 1: ResolveDTO 新增 isResponseResolve 字段
  - [x] SubTask 1.1: 在 GameDataTransferObjects.cs 的 ResolveDTO 中新增 `public bool isResponseResolve;`
  - [x] SubTask 1.2: SendResolveResult 新增 isResponseResolve 参数，填入 DTO

- [x] Task 2: 服务端 HandleResponseAck 发送两次结算消息
  - [x] SubTask 2.1: 结算响应卡后，调用 SendResolveResult 发送响应卡的 stats（isResponseResolve=true），stateJson 为中间状态
  - [x] SubTask 2.2: 结算原卡后，调用 SendResolveResult 发送原卡的 stats（isResponseResolve=false），stateJson 为最终状态
  - [x] SubTask 2.3: AIResponseAck 同步修改

- [x] Task 3: 服务端防重入保护
  - [x] SubTask 3.1: 进入响应分支后立即 `state.respondPlayerId = 0`
  - [x] SubTask 3.2: `handIndex < 0` 时跳过结算，仅 SendAck + return
  - [x] SubTask 3.3: AIResponseAck 同样处理（handIndex < 0 时 return）

- [x] Task 4: 客户端 HandleResolve 根据 isResponseResolve 采集指定展示区的卡
  - [x] SubTask 4.1: isResponseResolve=true 时，只从响应方展示区采集卡牌作为待动画对象
  - [x] SubTask 4.2: isResponseResolve=false 且 _responseScenarioActive 时，只从原牌方展示区采集
  - [x] SubTask 4.3: isResponseResolve=false 且无响应时，走原有 GrabAllDisplayCards 逻辑
  - [x] SubTask 4.4: 判断响应方：`_lastResolveAttackerIsMe=true` → `_opponentDisplayArea` 是响应方；`false` → `_myDisplayArea` 是响应方

- [x] Task 5: 客户端结算时序修正
  - [x] SubTask 5.1: HandleResolve 中第一次更新 _currentState（保证第二次旧值正确），入队时不更新
  - [x] SubTask 5.2: 音效（护盾/时之世界/UBW）从 HandleResolve 移到 HandleResolveSequence 开头
  - [x] SubTask 5.3: 历史记录从 HandleResolve 移到 HandleResolveSequence 开头
  - [x] SubTask 5.4: OnResolveFinished 不更新 _currentState，由 HandleResolveSequence 内部更新

- [x] Task 6: 弹道源展示区修正
  - [x] SubTask 6.1: 响应卡结算时弹道从响应方展示区发射
  - [x] SubTask 6.2: 原卡结算（有响应）时弹道从攻击方展示区发射

- [x] Task 7: 防守方 _lastResolveAttackerIsMe 不被覆盖
  - [x] SubTask 7.1: 删除防守方出响应卡时的 `_lastResolveAttackerIsMe = true`

- [x] Task 8: 验证无响应场景不受影响
  - [x] SubTask 8.1: 确认无响应时 HandleResponseAck else 分支只发送一次，isResponseResolve=false
  - [x] SubTask 8.2: 确认客户端收到 isResponseResolve=false 时走原有 GrabAllDisplayCards 逻辑

# Task Dependencies
- Task 2 依赖 Task 1
- Task 3 依赖 Task 2
- Task 4 依赖 Task 1
- Task 5 依赖 Task 4
- Task 6 依赖 Task 4
- Task 7 独立
- Task 8 依赖 Task 2 和 Task 4
