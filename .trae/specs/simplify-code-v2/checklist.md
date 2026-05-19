# Checklist

## Part A — GameLogic 结算方法合并
- [x] ExecuteCardResolution 核心方法正确合并了 ResolveCard/ResolveChoice/ResolveRespondCard 的公共结算逻辑
- [x] ResolveCard 重构后行为一致（出牌关键词处理 + 分数结算 + 状态清理）
- [x] ResolveChoice 重构后行为一致（抉择效果 switch + 分数结算 + 状态清理）
- [x] ResolveRespondCard 保留内联（语义不同，不适用完整清理）
- [x] 死代码 ApplyScoreAndCleanup 已替换为 ExecuteCardResolution

## Part B — GameManager 守卫提取
- [x] TryGetGame 私有方法替换了 6 处 `lock { _games.TryGetValue }` 模式
- [x] RequireLoggedInAndInRoom 私有方法替换了 6 处 `if (!connection.IsLoggedIn || !connection.HasRoomId) return;`（HandleGameStartRequest 保留原樣）
- [x] GameManager 所有消息处理方法守卫行为与原代码一致

## Part C — 客户端重复消除
- [x] FormatCardType 提取后两个 FormatCardName 重载输出一致
- [x] FormatEffectDescriptions 提取后两个 FormatCardEffects 重载输出一致
- [x] UIHelper.GetOrAddCanvasGroup 替换了 StartPageController（2处）、LobbyController（2处）、GameController（3处+删除私有方法）中所有内联代码
- [x] UIAnimationHelper.ShowTempText 替换了 GameController.ShowErrorTip/HideErrorTipAfterDelay 和 LobbyController.ShowLobbyStatus/HideStatusAfterDelay

## Part D — DTO 统一 + ReceiveLoop 收敛
- [x] GameDataTransferObjects.cs 包含 CardInfo、ConfirmRequestDTO、ResolveDTO，字段与原有类一致
- [x] GameManager 和 GameClientData 中删除了独立的旧版本 DTO 类（CardData、ClientCardInfo、ConfirmRequestData/Info、ResolveData/Info）
- [x] GameController、Client.cs 中的引用已更新为共享 DTO 类型
- [x] JSON 序列化/反序列化字段名称一致，网络通信兼容
- [x] Client.cs 和 ClientConnection.cs 的 TCP 接收循环已改用 NetworkStreamReader.ReadNextLine，接收行为等价

## 整体验证
- [ ] 所有脚本编译通过无报错
