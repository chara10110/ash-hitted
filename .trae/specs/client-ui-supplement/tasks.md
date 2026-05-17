# Tasks

- [x] Task 1: 大厅操作状态反馈
  - [x] 在 LobbyController 中新增 `[SerializeField] private TMP_Text _lobbyStatusText` 字段
  - [x] 新增 `ShowLobbyStatus(string msg)` 方法：设置文本并启动 3 秒后自动隐藏的协程
  - [x] 修改 `OnCreateRoomResult`：成功时调用 `ShowLobbyStatus("房间创建成功")`，失败时调用 `ShowLobbyStatus("房间创建失败")`
  - [x] 修改 `OnJoinRoomResult`：成功时调用 `ShowLobbyStatus("加入房间成功")`，失败时调用 `ShowLobbyStatus(msg)`
  - [x] 修改 `OnSpectateRoomResult`：成功时调用 `ShowLobbyStatus("正在观战中")`，失败时调用 `ShowLobbyStatus(msg)`
  - [x] 修改 `OnJoinRoomClick` 和 `OnSpectateClick`：未选中房间时调用 `ShowLobbyStatus("请先选择房间")`

- [x] Task 2: 房间内玩家列表
  - [x] 在 LobbyController 中新增 `[SerializeField] private TMP_Text _roomPlayerListText` 字段用于显示玩家列表
  - [x] 新增 `[SerializeField] private GameObject _roomPlayerPanel` 用于包裹玩家列表面板
  - [x] 在 `OnEnable` 中订阅 `_client.OnPlayerJoined` 和 `_client.OnPlayerLeft`
  - [x] 在 `OnDisable` 中取消订阅
  - [x] 新增 `UpdateRoomPlayerList()` 方法：重新构建玩家名称文本（使用 `_client` 持有的房间数据或维护本地玩家列表）
  - [x] `OnPlayerJoined` handler：追加玩家名称到列表文本并刷新面板
  - [x] `OnPlayerLeft` handler：从列表文本移除玩家名称并刷新面板
  - [x] 房间创建/加入成功时调用 `UpdateRoomPlayerList()`

- [x] Task 3: 开始游戏按钮状态管理
  - [x] 在 LobbyController 中新增 `private bool _isHost` 和 `private int _roomPlayerCount` 字段追踪房间状态
  - [x] 新增 `UpdateStartButtonState()` 方法：`_startGameButton.interactable = _isHost && _roomPlayerCount >= 2`
  - [x] 在 `OnEnable` 或房间状态变更时调用 `UpdateStartButtonState()`
  - [x] 房间创建/加入成功后根据 `RoomInfo` 更新 `_isHost` 和 `_roomPlayerCount`
  - [x] 玩家加入/离开时更新 `_roomPlayerCount` 并刷新按钮状态
  - [x] `_startGameButton` 失去焦点时显示灰色禁用效果

- [x] Task 4: card.prefab 补充 TMP_Text 子节点
  - [x] 在 card.prefab 中创建子 GameObject 命名为 "CardNameText"
  - [x] 为该子对象添加 `RectTransform` + `CanvasRenderer` + `TextMeshProUGUI` 组件
  - [x] 设置文本居中、字体大小合适（如 10-12）、默认隐藏 `gameObject.SetActive(false)`
  - [x] 确保 GameController.ApplyCardSprite 中的 `GetComponentInChildren<TMP_Text>()` 能找到该文本

- [x] Task 5: GraphicRaycaster 自动配置
  - [x] 在 UIHelper 中新增 `public static void EnsureGraphicRaycaster(Canvas canvas)` 方法
  - [x] 检测 canvas 上是否已有 `GraphicRaycaster` 组件，若无则添加
  - [x] 在 StartPageController.ActivateAllCanvases 中调用 `UIHelper.EnsureGraphicRaycaster(c)`
  - [x] 在 LobbyController.OnEnable 的 Canvas 遍历中调用 `UIHelper.EnsureGraphicRaycaster(c)`
  - [x] 在 GameController.EnsureCanvasScaler 中同时调用 `UIHelper.EnsureGraphicRaycaster(canvas)`

- [x] Task 6: 回合计时器显示
  - [x] 在 GameController 中新增 `[SerializeField] private TMP_Text _turnTimerText` 字段
  - [x] 新增 `private Coroutine _turnTimerCoroutine` 和 `private float _turnTimeRemaining`
  - [x] 修改 `HandleTurnStart`：解析 `TurnStartInfo` 中的回合持续时间，启动倒计时协程
  - [x] 新增 `TurnTimerCountdown(float duration)` 协程：每秒更新 `_turnTimerText` 显示剩余秒数
  - [x] 在以下时机停止/重置计时器：`HandleGameEnd`、`HandleResolve`、`HandleConfirmRequest`、玩家打出卡牌后
  - [x] 当 `_turnTimerText == null` 时静默跳过

- [x] Task 7: 页面跳转引用清洗
  - [x] 在 LobbyController 中新增 `[SerializeField] private StartPageController _startPageController` 字段
  - [x] 修改 `OnLeaveLobbyClick`：用 `_startPageController` 引用替代 `FindObjectOfType<StartPageController>(true)`
  - [x] 保留 fallback：若 `_startPageController` 为 null 仍尝试 `FindObjectOfType`
  - [x] 验证 Inspector 中可将 StartPage GameObject 拖入该字段

# Task Dependencies
- Task 1、Task 4、Task 5 无依赖，可并行执行
- Task 2 依赖 Task 1（共享 OnCreateRoomResult / OnJoinRoomResult 的修改上下文）
- Task 3 依赖 Task 2（需要 PlayerJoined/PlayerLeft 事件来更新人数）
- Task 6 无依赖，可独立执行
- Task 7 无依赖，可独立执行
