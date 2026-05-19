# Checklist

- [x] `GameController` 中存在 `_centerCardArea`（Transform）和 `_centerCardPrefab`（GameObject）序列化字段
- [x] `GameController` 中存在 `_confirmButton`（Button）和 `_respondButton`（Button）序列化字段（位于游戏面板）
- [x] `DraggableCard.cs` 文件存在且正确实现拖拽接口
- [x] `BuildHandCards` 中为手牌实例添加了 `DraggableCard` 组件
- [x] `ShowCardInCenter(cardId)` 方法存在并正确实例化卡牌预制体到中央区域
- [x] `ClearCenterCard()` 方法存在并正确销毁中央卡牌实例
- [x] `HandleConfirmRequest` 不再使用 `_confirmPanel`
- [x] 我方出牌时自动确认、显示中央卡牌、隐藏按钮
- [x] 对手出牌时显示中央卡牌和确认/回应按钮
- [x] 确认按钮点击发送 `ConfirmPlay` 并隐藏按钮
- [x] 回应按钮点击发送 `PlayRespond` 并隐藏按钮和中央卡牌
- [x] 拖拽手牌到中央区域在 Playing 阶段触发 `PlayCard`
- [x] 拖拽手牌到中央区域在回应阶段触发 `PlayRespond`（仅 Response 词条卡牌）
- [x] `OnHandCardClicked` 保留作为辅助出牌方式
- [x] `HideAllPanels` 中移除了 `_confirmPanel`
- [x] 所有代码编译无错误
