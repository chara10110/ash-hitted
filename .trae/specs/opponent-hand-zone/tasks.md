# Tasks

- [x] Task 1: 在 `GameController` 中新增对手手牌区序列化字段
  - 添加 `[SerializeField] private RectTransform _opponentHandContainer;`
  - 添加 `[SerializeField] private GameObject _opponentCardBackPrefab;`
  - 添加 `[SerializeField] private float _opponentHandSpacing = 3f;`

- [x] Task 2: 实现对手手牌区刷新方法 `RefreshOpponentHand()`
  - 根据 `_currentState.GetOpponent(_myPlayerId).handCardCount` 决定卡背数量
  - diff 方式增删子对象：卡背数量多于现有 → 多余销毁，少于 → Instantiate 新卡背
  - 卡背按水平居中排列（复用 `HandCardArranger` 的居中算法）
  - 在 `ShowGamePanel()` 末尾调用该方法

- [x] Task 3: 实现对手出牌飞入动画 `PlayOpponentCardAnimation(int cardId)`
  - 创建临时动画对象（从 `_centerCardPrefab` 实例化，显示卡牌正面）
  - 起点：对手手牌区最后一张卡背的屏幕位置
  - 终点：`_centerCardArea` 位置
  - 动画时长 0.3s，EaseInQuad 缓动
  - 动画结束后销毁临时对象，调用 `ShowCardInCenter(cardId)`

- [x] Task 4: 在 `HandleConfirmRequest` 中集成对手出牌动画
  - 当 `!isMyPlay`（对手出牌）且 `info.card != null` 时：
    - 先调用 `RefreshOpponentHand()` 减少一张卡背
    - 然后启动 `PlayOpponentCardAnimation(info.card.cardId)` 代替直接 `ShowCardInCenter`
  - 当 `isMyPlay`（自己出牌）时：维持现有 `ShowCardInCenter` 逻辑不变

- [x] Task 5: 在 `HandleResolve` 流程中刷新对手手牌
  - 验证 `HandleResolve → ShowGamePanel → RefreshOpponentHand` 链路正确
  - 无需额外代码（Task 2 已在 `ShowGamePanel` 末尾调用）

# Task Dependencies
- Task 2 depends on Task 1
- Task 3 depends on Task 1
- Task 4 depends on Task 2, Task 3
- Task 5 depends on Task 2
