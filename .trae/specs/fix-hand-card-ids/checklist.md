# Checklist

- [x] `_handCardIds` 的类型从 `HashSet<int>` 改为 `List<int>`
- [x] `AddCardToHand()` 添加同 ID 卡牌时 `_handCardIds` 正确包含多个相同 cardId
- [x] `ReconcileHandWithServer()` 按服务端列表精确重建手牌，不因 ID 去重导致数量丢失
- [x] `DeleteCardFromHand()` 按位置索引删除，不误删同 ID 的其余卡牌
- [x] 所有 `_handCardIds` 引用处适配了类型变更（`.Add()`, `.Remove()`, `.RemoveAt()`, `.Clear()`）
- [x] 开局时玩家手牌数量与服务端数据一致
- [x] 编译通过无语法错误
