# Tasks

- [x] Task 1: 修复预见未来空手牌卡死
  - [x] 在 `GameLogic.ResolveCard` 的 `foresee_future` 空手牌分支（L1556-L1561）中，不再仅将 card 弃入 discardPile 后直接 return，而是进入占卜流程（类似有手牌路径但跳过弃牌阶段）
  - [x] 在 `GameManager.HandleDiscardSelect` 中处理空手牌场景：设置 `foreseeFutureDiscardType = -1`（表示无弃牌类型可匹配），然后进入 Divination
  - [x] 在 `GameManager.HandleDivinationConfirm` 的 `foreseeFuturePending` 分支中，当 `foreseeFutureDiscardType == -1` 时仍抽 1 张，但不做类型匹配额外抽牌

- [x] Task 2: 修复预谋揭示为随机 2 张
  - [x] 在 `GameLogic.CalculateCardEffects` 的 `reveal_all_opponent_cards` 分支（L2460-L2473）中，将全量揭示改为随机选取最多 2 张
  - [x] 使用 `System.Random` 从对手手牌索引中随机选择不重复的 2 个索引加入 `revealedCardIds`

- [x] Task 3: 修复听风之盾护盾结附
  - [x] 在 `GameLogic.ExecuteCardResolution` 中找到合适位置（其他 effect 消费之后），检查 `stats.shield > 0`
  - [x] 调用 `BuffSystem.AddShieldToPlayer(attacker, stats.shield)` 将护盾实际附加到出牌方的 buff 上

# Task Dependencies
- Task 1、Task 2、Task 3 相互独立，可并行执行
