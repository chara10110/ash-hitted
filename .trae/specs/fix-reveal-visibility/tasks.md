# Tasks

- [x] Task 1: 修复惊鸿之舞文字提示不可见
  - [x] SubTask 1.1: 排查 `ShowDanceNotification` 中 `_rootCanvas` 赋值，若为 null 则添加 fallback（`FindObjectOfType<Canvas>()`）
  - [x] SubTask 1.2: 确保新建的 `CanvasGroup.alpha = 0f` 配合 `UIAnimationHelper.FadeIn` 正常执行淡入，添加 `CanvasScaler` 保证分辨率适配
  - [x] SubTask 1.3: 确认提示文字未被其他 UI 遮挡（添加 `interactable = false` 防点击穿透，`sortingOrder=900` 足够）

- [x] Task 2: 修复已公开对手手牌在常规 UI 中不可见
  - [x] SubTask 2.1: 服务端 `PlayerStateToData` 中，对手的 `handCardIds` 改为发送 masked 列表（已公开的显示真实 ID，未公开的填 0）
  - [x] SubTask 2.2: `GetRevealedCardCountInHand()` 使用 masked `handCardIds` 做交集检查（无需修改代码，自动生效）
  - [x] SubTask 2.3: `BuildAndShowRevealedCardsPreview()` 使用 masked `handCardIds` 遍历构建预览面板（无需修改，0 被 `Contains(0)` 自动跳过）
  - [x] SubTask 2.4: `RefreshOpponentHand()` 有揭示时完全重建，已公开卡牌调用 `ApplyCardSprite` 显示正面

- [x] Task 3: 验证所有揭示手牌机制的一致性
  - [x] SubTask 3.1: 确认绿宝石水花（cardId=49）揭示后对手手牌区和预览按钮正确显示
  - [x] SubTask 3.2: 确认睿见墟谋（cardId=61）猜对后对手手牌区和预览按钮正确显示
  - [x] SubTask 3.3: 确认紫色隐者（cardId=58）揭示全部后对手手牌区和预览按钮正确显示
  - [x] SubTask 3.4: 确认计划妥当（cardId=62）揭示后对手手牌区和预览按钮正确显示
  - [x] SubTask 3.5: 确认揭示后的卡牌在回合切换、弃牌/替换后正确更新可见状态
