# Tasks

- [x] Task 1: 修复服务器消息路由 — 补充抉择和响应消息转发
  - [x] 在 Server.cs 的 `HandleClientMessage` switch 中补充 `TYPE_GAME_CHOICE_SELECT` 和 `TYPE_GAME_RESPOND` 两个 case
  - [x] 验证：抉择和响应消息能正确到达 GameManager

- [x] Task 2: 客户端新增 ERROR 消息处理
  - [x] 在 Client.cs 的 `_messageHandlers` 字典中注册 `TYPE_ERROR` handler
  - [x] 新增 `HandleGameError(NetworkMessage)` 方法，通过事件回调通知 GameController
  - [x] 在 Client.cs 中添加 `OnGameError` 事件 `Action<string>`
  - [x] 在 GameController.cs 中订阅 `OnGameError`，在 UI 上显示错误提示文本（3秒自动消失）

- [x] Task 3: 补全结算数值展示
  - [x] 修改 GameController.HandleResolve 方法，解析 ResolveInfo 中所有字段
  - [x] 从 `ResolveInfo.cardId` 查询卡牌名称
  - [x] 构建结算文本：显示「卡牌名 造成了 X点物理伤害 / Y点法术伤害 / ...」
  - [x] 新增结算面板 UI（`_resolvePanel` + `_resolveCardNameText` + `_resolveDetailText`），显示结算内容
  - [x] 2.5 秒后自动关闭结算面板（`HideResolvePanelAfterDelay` 协程）
  - [x] 支持特殊效果（淬毒、护盾、回复、生命损失）的文本格式化
  - [x] 验证：结算面板正确显示所有伤害/效果类型

- [x] Task 4: 补全对手出牌次数显示
  - [x] 在 GameController.ShowGamePanel 中添加对手 playCount 的 UI 绑定
  - [x] 确保 Inspector 中存在 `_opponentPlayCountText` 的 TMP_Text 引用
  - [x] 验证：对手出牌次数正确显示

- [x] Task 5: 补全受伤数值显示
  - [x] 在 GameController.ShowGamePanel 中为双方添加 `damageTakenLastTurn` 的 UI 绑定
  - [x] 确保 Inspector 中存在 `_myDamageTakenText` 和 `_opponentDamageTakenText` 的引用
  - [x] 当数值为 0 时显示"-"
  - [x] 验证：上回合受伤数正确显示

- [x] Task 6: 错误提示 UI 通用组件
  - [x] 在 GameController 中创建 `_errorTipText` 引用和 `ShowErrorTip(string msg)` 方法
  - [x] 使用协程实现 3 秒延迟自动隐藏
  - [x] 验证：错误提示正确显示，超时后自动消失

# Task Dependencies
- Task 1 无依赖，可最先执行
- Task 2 依赖 Task 1（需先确认消息路由正常工作）
- Task 3、Task 4、Task 5、Task 6 互不依赖，可并行
