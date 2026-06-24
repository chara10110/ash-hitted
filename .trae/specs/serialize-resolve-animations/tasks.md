# Tasks

- [ ] Task 1: 添加 _isResolving 守卫和队列
  - 在 GameController.cs 字段区添加 `private bool _isResolving` 和 `private Queue<...> _pendingResolveInfoQueue`
  - 在 HandleResolve 开头检查 _isResolving：若 true 则 info 入队并 return
  - 若 false 则设 _isResolving = true，照常启动 HandleResolveSequence
  - 在 HandleResolveSequence 末尾（SendResolveComplete 之前）检查队列：有则取出下一个 info 启动新的 HandleResolveSequence；无则设 _isResolving = false

- [ ] Task 2: 添加淡青色发光效果
  - 在 HandleResolveSequence 最开头（before stance trigger）添加 `yield return StartCoroutine(AnimateResolveGlow(centerCards))`
  - 实现 AnimateResolveGlow：遍历 centerCards，对每个 card 的 Image 做淡青色 color tint 动画（约 0.25s 先亮后暗），使用 CanvasGroup 或 material color

- [ ] Task 3: 中心卡牌溶解改为仅己方
  - 修改 `AnimateAllCenterCards` 函数签名：新增 `Transform myDisplayArea` 参数
  - 在遍历 centerCards 时检查 `card.transform.parent != myDisplayArea` → 跳过该卡的溶解动画
  - 在 HandleResolveSequence 调用处传入 `_myDisplayArea`

# Task Dependencies
- Task 2 depends on Task 1 (both modify HandleResolveSequence)
- Task 3 is independent of Task 1 and Task 2
