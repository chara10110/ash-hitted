# Checklist

- [x] 选牌卡牌缩放为 1.1x
- [x] `DraggableCard.ReturnToOriginalPosition` 用 `SetParent(originalParent, false)` + `anchoredPosition = HomePosition`
- [x] `_isReturning` snap-back 分支同样用 `SetParent(originalParent, false)` + `anchoredPosition = HomePosition`
- [x] 新增 `_handCardsInitialized` 标记
- [x] `ShowGamePanel` 不再调用 `InitializeHandCards`
- [x] `HandleTurnStart` 首次调用 `InitializeHandCards` 并标记已初始化
- [x] `HandleGameStart` / `ReturnToLobby` 重置 `_handCardsInitialized = false`
- [x] 状态刷新（`HandleStateUpdate`、`HandleResolve`）不触发手牌重建
- [x] `LandingSequence` 不再 Destroy 卡牌后 Instantiate 新展示卡
- [x] `LandingSequence` 将拖出卡 reparent 到 `_centerCardArea`
- [x] 拖出卡在中央展示区缩放到 0.75x
- [x] 新增 `_turnStartBanner` 和 `_turnEndBanner` SerializeField
- [x] `HandleTurnStart` 自身回合播放 `_turnStartBanner` 动画
- [x] `OnEndTurnClicked` 播放 `_turnEndBanner` 动画
- [x] `ShowTurnBanner` 协程正确：FadeInPanel → 1s → FadeOutPanel
