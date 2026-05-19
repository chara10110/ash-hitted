# Checklist

- [x] `_choiceOptionsContainer` 在运行时被添加了 `VerticalLayoutGroup` 组件 — L244-246: `GetComponent` / `AddComponent<VerticalLayoutGroup>()`
- [x] `childAlignment` 设置为 `TextAnchor.MiddleCenter` — L247
- [x] `childForceExpandWidth` 设置为 `false` — L248
- [x] `childForceExpandHeight` 设置为 `false` — L249
- [x] `spacing` > 0（选项按钮之间有可见间距） — L250: `spacing = 12`
- [x] 代码遵循现有 `SetupContainerLayout` 模式（null 检查先行，GetComponent → AddComponent 回退） — L242-246
- [x] 不影响已有的 `_drawCardContainer` 布局设置 — L212 的 `SetupContainerLayout(_drawCardContainer)` 未改动
