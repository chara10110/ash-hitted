# Checklist

- [x] UIHelper.EnsureCanvasScaler 在 StartPageController、LobbyController、GameController 中均被正确替换
- [x] UIAnimationHelper.ExpandPanel 在 StartPageController 和 LobbyController 中均被正确替换
- [x] CardEffectHelper.GetEffectDisplayName 在所有 switch 中替换后效果文本一致
- [x] CardEffectHelper.ApplyEffect 在 GameLogic.ResolveChoice 和 EnhanceSystem 中替换后结算一致
- [x] CardLibrary.ParseCardTypeFromKeyword 在三处替换后类型判定正确
- [x] MainThreadDispatcher 基类正确封装 ConcurrentQueue + Update，Client/Server 继承后消息派发正常
- [x] NetworkStreamReader 正确解析 `\n` 分隔的消息，Client/Server 接收无丢包粘包
- [x] GameCard.Clone() 返回完整副本，CardLibrary.BuildDeck 结果与原代码相同
- [x] GamePlayerState 构造函数初始化空集合后，无 `?? new List<T>()` 残留，无空引用异常
- [x] Server.cs 拆分后 Room.cs 和 ClientConnection.cs 独立编译通过
- [x] GameManager.BroadcastToPlayers 替换所有双人广播模式，消息推送正常
- [x] Client.ProcessMessage 改为字典分发后所有消息类型正确处理
- [x] GameLogic.ResolveCard 和 ResolveChoice 拆分后出牌与抉择结算行为完全一致
- [x] 整体编译无报错
