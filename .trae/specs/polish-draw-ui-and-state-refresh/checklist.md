# Checklist

- [x] 选牌卡牌缩放从 2.2 改为 0.85
- [x] `SetupDrawContainerMask` 已移除
- [x] `BuildHandCards` 重命名为 `InitializeHandCards`
- [x] `InitializeHandCards` 无 diff 逻辑，无 Destroy 逻辑（仅初次构建时全清）
- [x] `ShowGamePanel` 只在手牌容器为空时调用 `InitializeHandCards`
- [x] `_handCardIds` HashSet 正确维护卡牌存在状态
- [x] `AddCardToHand` 正确创建单张卡并注册到 `_handCardIds`
- [x] `RemoveCardFromHand` 正确销毁单张卡并从 `_handCardIds` 移除
- [x] `DrawCardSequence` 末尾用 `AddCardToHand` 替代 `BuildHandCards`
- [x] `HandleStateUpdate` 走 `ShowGamePanel` 纯文本刷新（不碰手牌）
- [x] `HandleResolve` 走 `ShowGamePanel` 纯文本刷新（不碰手牌）
- [x] `HandleTurnStart` 走 `ShowGamePanel` 纯文本刷新（不碰手牌）
- [x] 中央展示卡牌缩放从 1.0 改为 0.75
- [x] 回合结束按钮可交互时 `isPrimary: true`
- [x] 回合结束按钮不可交互时 `isPrimary: false`
