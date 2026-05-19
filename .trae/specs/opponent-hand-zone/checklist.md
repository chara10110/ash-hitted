# Checklist

- [x] `GameController` 中 `_opponentHandContainer`、`_opponentCardBackPrefab`、`_opponentHandSpacing` 字段存在
- [x] `RefreshOpponentHand()` 方法根据 `handCardCount` diff 更新卡背数量
- [x] 卡背按水平居中排列
- [x] `ShowGamePanel()` 末尾调用 `RefreshOpponentHand()`
- [x] `PlayOpponentCardAnimation(cardId)` 从对手手牌区飞到中央
- [x] 动画结束后调用 `ShowCardInCenter(cardId)` 显示卡牌正面
- [x] `HandleConfirmRequest` 中对手出牌时触发动画
- [x] `HandleConfirmRequest` 中自己出牌时维持现有逻辑
- [x] `HandleResolve` 后对手手牌区正确刷新
- [x] 对手手牌区初始状态正确（游戏开始时显示初始手牌数量）
