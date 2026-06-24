# Tasks

- [x] Task 1: `DecidePlayCard` 新增 playCount 过滤
  - [x] 在 `AIPlayer.DecidePlayCard` 的 `IsCardLevelPlayable` 检查之后，新增：若 `player.playCount <= 0` 且卡牌关键字不含 `Instant` 和 `Cancel`，则 `continue`
  - [x] 验证：playCount=0 时 AI 仅考虑 Instant/Cancel 卡牌，不会选中普通卡牌导致后续静默失败

- [x] Task 2: `AIPlayCard` 失败兜底
  - [x] 在 `GameManager.AIPlayCard` 中，`RequestPlayCard` 返回 null 后，调用 `AIEndTurn(state, roomId, playerId)` 替代 `return`
  - [x] 验证：AI 无法打出选中卡牌时自动结束回合，不再卡死

# Task Dependencies
- Task 1 和 Task 2 相互独立，可并行执行
