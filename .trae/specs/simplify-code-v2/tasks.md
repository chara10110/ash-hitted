# Tasks（分部简化 V2）

## Part A — GameLogic 结算方法合并

- [x] Task A1: 提取 ExecuteCardResolution 核心结算方法
  - [x] 分析 ResolveCard、ResolveChoice、ResolveRespondCard 的公共逻辑结构
  - [x] 在 GameLogic.cs 中创建 `ExecuteCardResolution` 私有方法（替换死代码 ApplyScoreAndCleanup）
  - [x] 方法包含：手牌移除（handIndex 精确+fallback）、Return 关键词、discard、playCount--、Instant 关键词、ProcessGrantBuffs、分数应用、对手伤害、状态清理
  - [x] 已整合死代码 `ApplyScoreAndCleanup` 的功能

- [x] Task A2: 重构 ResolveCard 调用 ExecuteCardResolution
  - [x] 保留关键词处理（Choice、Field）在 ResolveCard 内
  - [x] 将结算尾部（57行）替换为 ExecuteCardResolution 调用（1行）
  - [x] 验证：出牌结算行为完全一致（等价替换）

- [x] Task A3: 重构 ResolveChoice 调用 ExecuteCardResolution
  - [x] 保留抉择效果 switch 内联处理（clear_self_buffs、clear_opponent_buffs、clear_field）
  - [x] 将结算尾部（34行）替换为 ExecuteCardResolution 调用（1行）
  - [x] 验证：抉择结算行为完全一致（等价替换）

- [x] Task A4: ResolveRespondCard 保留内联
  - [x] ResolveRespondCard 不清理 pending 状态（只设 pendingCardNullified=true），与 ExecuteCardResolution 语义不同
  - [x] 方法仅 50 行，内联处理足够清晰，无需强制提取

## Part B — GameManager 守卫提取

- [x] Task B1: 提取 TryGetGame 私有方法
  - [x] 在 GameManager.cs 中添加 `private bool TryGetGame(int roomId, out GameState state)`
  - [x] 方法体：`lock (_lock) { return _games.TryGetValue(roomId, out state); }`
  - [x] 替换 HandleInitialSelect、HandlePlayCard、HandleConfirmPlay、HandleEndTurn、HandleChoiceSelect、HandleRespond 共 6 处

- [x] Task B2: 提取 RequireLoggedInAndInRoom 私有方法
  - [x] 在 GameManager.cs 中添加 `private bool RequireLoggedInAndInRoom(ClientConnection connection, out int roomId)`
  - [x] 方法体：检查 IsLoggedIn、HasRoomId，输出 roomId
  - [x] 替换 HandleInitialSelect、HandlePlayCard、HandleConfirmPlay、HandleEndTurn、HandleChoiceSelect、HandleRespond 共 6 处（HandleGameStartRequest 使用独立错误消息，保留原样）

- [x] Task B3: 验证 Server.ProcessMessage
  - [x] Server.ProcessMessage 路由到 `_gameManager.HandleXxx(msg, connection)`，守卫已在各 Handle 方法内部完成
  - [x] 验证：所有消息路由正确，守卫行为一致

## Part C — 客户端重复消除

- [x] Task C1: 统一 FormatCardName 和 FormatCardEffects
  - [x] 提取 `FormatCardType(int cardType)` 私有方法，消除两处 switch 重复
  - [x] 提取 `FormatEffectDescriptions(List<CardEffect>)` 私有方法，消除两处循环重复
  - [x] 验证：卡牌名称和效果文本显示一致

- [x] Task C2: 提取 GetOrAddCanvasGroup 到 UIHelper
  - [x] 将 GetOrAddCanvasGroup 添加到 UIHelper.cs 作为公共静态方法
  - [x] 替换 StartPageController.cs 中两处内联（ShowStartPage、ShowTemporaryMessagePopup）
  - [x] 替换 LobbyController.cs 中两处内联（OnEnable、返回大厅）
  - [x] 替换 GameController.cs 中三处内联（OnEnable、CreateCenterCard、SetupPanelStyle）+ 删除私有方法
  - [x] 验证：CanvasGroup 获取行为一致

- [x] Task C3: 提取 ShowTempText 协程到 UIAnimationHelper
  - [x] 在 UIAnimationHelper.cs 中添加公共静态方法 `ShowTempText(TMP_Text, string, float)`
  - [x] 替换 GameController.ShowErrorTip/HideErrorTipAfterDelay，去除重复 text/active 设置
  - [x] 替换 LobbyController.ShowLobbyStatus/HideStatusAfterDelay，去除重复 text/active 设置
  - [x] 验证：临时文本显示和隐藏行为一致

## Part D — DTO 统一 + ReceiveLoop 收敛

- [x] Task D1: 创建 GameDataTransferObjects.cs 共享 DTO
  - [x] 创建 `Assets/Scripts/Common/GameDataTransferObjects.cs`
  - [x] 定义 `[Serializable] public class CardInfo`（合并 CardData + ClientCardInfo）
  - [x] 定义 `[Serializable] public class ConfirmRequestDTO`（合并 ConfirmRequestData + ConfirmRequestInfo）
  - [x] 定义 `[Serializable] public class ResolveDTO`（合并 ResolveData + ResolveInfo）

- [x] Task D2: 替换引用共享 DTO
  - [x] 修改 GameManager.cs：删除 CardData/ConfirmRequestData/ResolveData 内部类，改用 CardInfo/ConfirmRequestDTO/ResolveDTO
  - [x] 修改 GameClientData.cs：删除 ClientCardInfo/ConfirmRequestInfo/ResolveInfo，改用 CardInfo/ConfirmRequestDTO/ResolveDTO
  - [x] 修改 GameController.cs：ClientCardInfo→CardInfo、ConfirmRequestInfo→ConfirmRequestDTO、ResolveInfo→ResolveDTO
  - [x] 修改 Client.cs：ConfirmRequestInfo→ConfirmRequestDTO、ResolveInfo→ResolveDTO
  - [x] 验证：JSON 序列化/反序列化字段完全一致，网络通信兼容

- [x] Task D3: 收敛 TCP ReceiveLoop 使用 NetworkStreamReader
  - [x] Client.cs 的 ReceiveLoop 改用 NetworkStreamReader.ReadNextLine，删除 _receiveBuffer 字段
  - [x] ClientConnection.cs 的 ReceiveLoop 改用 _reader.ReadNextLine，删除 _receiveBuffer 字段
  - [x] 验证：网络消息接收行为等价（逐行读取、错误断开）

# Task Dependencies
- Part A、Part B、Part C、Part D 之间无依赖，可并行
- Task D2 依赖 Task D1（需先创建共享 DTO）
- Part A 内部 Task A2/A3/A4 依赖 Task A1（核心方法先创建）
- Part B 内部 B2 可与 B1 并行实现（两个独立方法）
- Part C 内部三个子任务无依赖，可并行
- Part D 内部 D3 独立于 D1/D2，可并行
