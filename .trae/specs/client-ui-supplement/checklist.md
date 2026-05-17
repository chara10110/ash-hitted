# Checklist

- [ ] LobbyController 中新增 `_lobbyStatusText` 字段，创建/加入/观战房间操作有可视化反馈
- [ ] 状态提示文本 3 秒后自动消失
- [ ] 未选中房间时点击加入/观战显示"请先选择房间"
- [ ] LobbyController 中新增 `_roomPlayerListText` 或 `_roomPlayerPanel`，进入房间后显示玩家列表
- [ ] 订阅 `OnPlayerJoined` / `OnPlayerLeft`，玩家列表实时更新
- [ ] 开始游戏按钮在非房主或人数不足时置灰不可点击
- [ ] 开始游戏按钮在房主且人数 >= 2 时可点击
- [ ] card.prefab 包含 `CardNameText` 子节点（TMP_Text），默认隐藏
- [ ] UIHelper.EnsureGraphicRaycaster 方法存在且功能正确
- [ ] StartPageController、LobbyController、GameController 均调用了 EnsureGraphicRaycaster
- [ ] GameController 中新增 `_turnTimerText` 字段，回合开始时显示倒计时
- [ ] 倒计时在回合结束/结算/确认等时机正确停止或重置
- [ ] LobbyController 中 `OnLeaveLobbyClick` 优先使用 `_startPageController` 引用替代 FindObjectOfType
- [ ] 整体编译无报错
