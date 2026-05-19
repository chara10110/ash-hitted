# Tasks

- [x] Task 1: UpdateDropAllowed 增加 playCount 和 handCardCount 校验
  - [x] 在 `UpdateDropAllowed` 的 `phase == Playing` 分支增加 `playCount > 0 && handCardIds.Count > 0`
  - [x] `WaitingConfirm` 分支保持不变（不校验 playCount）

# Task Dependencies
- 无
