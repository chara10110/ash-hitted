# Checklist

- [x] `OnCardDroppedToCenter` Playing 路径中不再调用 `ShowCardInCenter`
- [x] `OnCardDroppedToCenter` Respond 路径保留 `ShowCardInCenter` 调用
- [x] `OnCardDroppedToCenter` Playing 路径保留 Destroy + ArrangeCards 即时反馈
- [x] `ShowCardInCenter` 通过 `_centerFadeCoroutine` 跟踪并停止旧 fade-in 协程
- [x] `HandleConfirmRequest` 仅一次调用 `ShowCardInCenter`，不再与 `OnCardDroppedToCenter` 竞争
- [x] `HandleConfirmRequest` 中对手端正确显示确认按钮
