# Tasks

- [x] Task 1: 新增网络消息类型常量
  - [x] 在 NetworkMessage.cs 中新增 `TYPE_GAME_RESPONSE_INFO`、`TYPE_GAME_NO_RESPONSE`、`TYPE_GAME_RESPONSE_ACK`、`TYPE_GAME_RESOLVE_COMPLETE`、`TYPE_GAME_END_TURN_REQUEST`、`TYPE_GAME_PLAY_CARD_REQUEST` 六个常量
  - [x] 在 Client.cs 的消息路由字典中注册对应 handler（HandleGameResponseInfo、HandleGameNoResponse、HandleGameEndTurnRequest、HandleGamePlayCardRequest）
  - [x] 在 Client.cs 中添加事件声明和解析触发：`OnGameResponseInfo`、`OnGameNoResponse`、`OnGameEndTurnRequest`、`OnGamePlayCardRequest`
  - [x] 在 Client.cs 中添加发送方法：`SendResponseAck()`、`SendResolveComplete()`
  - [x] 在 GameController.cs 的 OnEnable/OnDisable 中注册/注销对应事件

- [x] Task 2: 重构客户端出牌即时展示 + 抉择前置
  - [x] 修改 OnCardDroppedToCenter：拖拽到展示区后立刻调用 ShowCardInCenter 显示牌面，手牌自动排列，关闭拖拽
  - [x] 检测被拖卡牌是否有 Choice 关键词，若有则先弹出抉择面板，抉择完成后才发送出牌消息（含 choiceIndex）
  - [x] 若无 Choice 则直接发送出牌消息并设置 _playRequestPending=true
  - [x] 修改 HandleTurnStart：回合开始时清空 _playRequestPending，开启拖拽出牌功能（UpdateDropAllowed），播放回合开始横幅动画

- [x] Task 3: 重构对手客户端出牌动画→确认阶段衔接
  - [x] 修改 HandleConfirmRequest：当 isMyPlay=false 时，将 PlayOpponentCardAnimation 改为协程方式，先播放动画再进入确认阶段
  - [x] 动画结束后才显示确认按钮、发光特效、开启可拖拽反制

- [x] Task 4: 实现对手反制拖拽流程
  - [x] 修改确认阶段反制拖拽逻辑：拖拽到展示区时清除原有牌实体（ClearCenterCard），将反制牌显示在展示区（ShowCardInCenter）
  - [x] 立刻关闭拖拽功能和发光特效（ClearAllRespondFlames），隐藏确认按钮
  - [x] 向服务器发送反制消息并设置 _playRequestPending=true

- [x] Task 5: 重构服务端 HandlePlayCard 流程
  - [x] 修改 HandlePlayCard：不再立即向双方广播 ConfirmRequest，改为只向出牌方发送受理回执
  - [x] 若无 Choice 关键词则随后向对手发送 ConfirmRequest（含出牌信息）
  - [x] 若有 Choice 则等待 ChoiceSelect 后再向对手发送 ConfirmRequest
  - [x] 出牌方不再自动确认（移除 player.confirmedCurrentPlay = true 的自动确认逻辑，或延迟到服务器需要时再确认）

- [x] Task 6: 实现服务器反制通知流程 + 无响应通知流程
  - [x] 新增 HandleResponseAck 处理客户端动画回执
  - [x] 修改 HandleRespond：收到反制后不再直接结算，改为向出牌方发送 TYPE_GAME_RESPONSE_INFO（含反制牌信息），向反制方发送 TYPE_GAME_RESPOND_ACK
  - [x] 等待双方回执后统一进入结算
  - [x] 修改 HandleConfirmPlay：双方确认（对手跳过）后向出牌方发送 TYPE_GAME_NO_RESPONSE，等待出牌方回执

- [x] Task 7: 实现客户端反制/无响应动画 + 回执
  - [x] 新增 HandleResponseInfo：收到被反制通知后清除展示区，播放对手反制动画（PlayOpponentCardAnimation），动画结束后发送 TYPE_GAME_RESPONSE_ACK
  - [x] 新增 HandleNoResponse：收到无响应通知后直接发送 TYPE_GAME_RESPONSE_ACK（无动画需要播放）

- [x] Task 8: 实现结算完毕回执流程
  - [x] 在服务器 GameManager 中新增成员变量跟踪双方结算回执状态
  - [x] 修改 SendResolveResult：发送结算后不立即发 StateUpdate，等待双方结算完毕回执
  - [x] 新增 HandleResolveComplete：收到客户端 TYPE_GAME_RESOLVE_COMPLETE，记录回执状态，双方都回执后继续后续流程
  - [x] 客户端修改 HandleResolve：结算面板播放完毕（HideResolvePanelAfterDelay 结束后）发送 TYPE_GAME_RESOLVE_COMPLETE

- [x] Task 9: 实现服务器驱动回合结束请求
  - [x] 双方结算完毕回执到齐后，服务器检查当前出牌方 playCount
  - [x] 若 playCount == 0：向出牌方发送 TYPE_GAME_END_TURN_REQUEST，等待回合结束回执
  - [x] 若 playCount > 0：向出牌方发送 TYPE_GAME_PLAY_CARD_REQUEST，循环回 Task 2 逻辑

- [x] Task 10: 实现客户端回合结束流程
  - [x] 新增 HandleEndTurnRequest：高亮回合结束按钮并使其可点击
  - [x] 修改 OnEndTurnClicked：点击后按钮立刻不可点击并失去高亮，播放回合结束横幅动画
  - [x] 动画结束后向服务器发送 TYPE_GAME_END_TURN，等待服务器回合切换

- [x] Task 11: 实现客户端收到再出牌请求
  - [x] 新增 HandlePlayCardRequest：收到服务器再次出牌请求时，开启拖拽出牌功能（UpdateDropAllowed），从第 1 条逻辑重复
  - [x] 确保此时展示区为空，手牌状态正确

- [ ] Task 12: 全流程联调测试
  - [ ] 验证：自身出牌→展示区显示→对手动画→确认→跳过→结算→回合结束 完整流程
  - [ ] 验证：自身出牌→展示区显示→对手动画→反制→反制动画→结算→继续出牌 完整流程
  - [ ] 验证：抉择牌出牌→抉择面板→对手动画→确认 流程
  - [ ] 验证：多轮出牌后回合切换正常

# Task Dependencies
- Task 2 依赖 Task 1（需新消息类型和事件）
- Task 3 依赖 Task 1
- Task 4 依赖 Task 3（需确认阶段动画完成后才能反制）
- Task 5 依赖 Task 1
- Task 6 依赖 Task 5（需重构后的 HandlePlayCard 作为基础）
- Task 7 依赖 Task 1 和 Task 6（需服务器发送反制/无响应通知）
- Task 8 依赖 Task 6 和 Task 7（结算在反制流程之后）
- Task 9 依赖 Task 8（结算回执到齐后才检查 playCount）
- Task 10 依赖 Task 9
- Task 11 依赖 Task 9
- Task 12 依赖 Task 2-11 全部完成
