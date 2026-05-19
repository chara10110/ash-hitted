# Tasks

- [x] Task 1: 选牌卡牌增大到 1.1x
  - [x] 在 `ShowDrawPanel` 中将 `go.transform.localScale` 从 `0.85f` 改为 `1.1f`

- [x] Task 2: 修复 DraggableCard 归位坐标 — 直接赋值 HomePosition
  - [x] 在 `ReturnToOriginalPosition` 结尾，将 `SetParent(_originalParent, true)` 改为 `SetParent(_originalParent, false)`
  - [x] `_isReturning` snap-back 分支同样改为 `SetParent(_originalParent, false)` + `anchoredPosition = HomePosition`
  - [x] `_originalCanvasPosition` 计算逻辑保持不变（仅作动画目标）

- [x] Task 3: 彻底杜绝全量重建
  - [x] 新增 `private bool _handCardsInitialized = false;`
  - [x] `ShowGamePanel` 中删除 `InitializeHandCards` 条件调用
  - [x] `HandleTurnStart` 中首次调用 `InitializeHandCards` 并设 `_handCardsInitialized = true`
  - [x] `HandleGameStart` 中 `_handCardsInitialized = false`
  - [x] `ReturnToLobby` 中 `_handCardsInitialized = false`

- [x] Task 4: LandingSequence 卡牌实体复用
  - [x] 删除 `Destroy(card.gameObject); ShowCardInCenter(cardId);`
  - [x] 改为 `cardRect.SetParent(_centerCardArea, false)` + `anchoredPosition = Vector2.zero` + `localScale = 0.75f`
  - [x] 清理展示卡上残留的 DraggableCard、HoverableCard、FloatingCard、Button 组件
  - [x] 从 `_handCardIds` 移除并调用 `ArrangeCards()` 重排手牌
  - [x] `FlyToCenter` 中间动画保持不变

- [x] Task 5: 新增回合横幅
  - [x] 新增 `[Header("回合横幅")]` 区块 + `_turnStartBanner` + `_turnEndBanner` SerializeField
  - [x] 新增 `ShowTurnBanner` 协程：FadeInPanel(0.3s) → WaitForSeconds(1f) → FadeOutPanel(0.3s)
  - [x] `HandleTurnStart` 自身回合播放 `_turnStartBanner`
  - [x] `OnEndTurnClicked` 播放 `_turnEndBanner` + `StopTurnTimer()`

# Task Dependencies
- 所有 5 个 Task 已并行完成
