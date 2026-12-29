# Tasks

- [x] Task 1: UIBackgroundLighting 添加 Paused 属性
  - 添加 `public bool Paused { get; set; }` 属性
  - 5 个 Breathe 协程在循环开头检查 `Paused`，为 true 时跳过 `layer.color = c` 赋值，直接 `yield return null`

- [x] Task 2: TransitionOverlay 淡出前暂停/恢复 Breathe
  - 在 Run 方法中，FadeOut 之前调用 `FindObjectOfType<UIBackgroundLighting>()` 并设 `Paused = true`
  - FadeOut 完成后设 `Paused = false`
  - 使用 null 检查保护（非 MainPage 过场时 UIBackgroundLighting 可能不存在）

# Task Dependencies
- Task 2 depends on Task 1
