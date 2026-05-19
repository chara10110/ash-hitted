# 修复卡牌向上漂移 Spec

## Why

卡牌持续向上推后错位，根因在 `FloatingCard` 的两处 `HomePosition != default` 检查。

`FloatingCard.OnEnable` 和 `ResetBasePosition()` 中这样读取基准位置：

```csharp
if (draggable != null && draggable.HomePosition != default)
    _baseAnchoredPosition = draggable.HomePosition;
else
    _baseAnchoredPosition = _rectTransform.anchoredPosition; // 泄漏错误值
```

`Vector2` 的 `default` 值是 `(0, 0)`。手牌区居中的卡牌，其 `HandCardArranger` 计算的目标位置 `targetPositions[i]` 恰好也是 `(0, 0)`。因此**居中卡牌的 `HomePosition == (0, 0) == default(Vector2)`**，条件判定失败，回退到从 `_rectTransform.anchoredPosition`（当时可能是 hover 抬起的 `y=15` 或浮动偏移 `y=±1.5`）读取基准。该错误值被锁定为浮动基准后，卡牌永久向上漂移。

所有 6 处 `ResetBasePosition()` 调用点都受影响：
- `HoverableCard.OnDragEnd` (line 97)
- `HoverableCard.HoverDown` (line 175)
- `DraggableCard.OnBeginDrag` 的 `_isReturning` 分支 (line 97)
- `DraggableCard.ReturnToOriginalPosition` 末尾 (line 258)
- `HandCardArranger.ArrangeSequence` 末尾 (line 116)
- `FloatingCard.OnEnable` (line 87)

## What Changes

- 删除 `FloatingCard.OnEnable` 和 `ResetBasePosition()` 中的 `!= default` 判断
- 只要 `draggable != null` 就使用 `draggable.HomePosition`，不再回退到 `_rectTransform.anchoredPosition`
- `HomePosition` 在 `DraggableCard.Awake` 中已初始化为 `_rectTransform.anchoredPosition`，`HandCardArranger` 在每次排列后都会更新它——因此永远不会有「未初始化」的情况，无需 `!= default` 兜底

## Impact

- Affected specs: `consolidate-card-home-position`（强化：HomePosition 真正成为唯一权威来源）
- Affected code: `Assets/Scripts/Client/FloatingCard.cs` — `OnEnable`、`ResetBasePosition`

## ADDED Requirements

### Requirement: HomePosition 无条件作为浮动基准
`FloatingCard` SHALL 在任何情况下以 `DraggableCard.HomePosition` 作为浮动基准，不因 HomePosition 恰好为 `(0, 0)` 而回退到 `_rectTransform.anchoredPosition`。

#### Scenario: 居中卡牌浮动基准正确
- **WHEN** 一张手牌被排列到手牌区居中位置（`HomePosition == (0, 0)`）
- **AND** `FloatingCard.ResetBasePosition()` 被调用
- **THEN** `_baseAnchoredPosition` 被设为 `(0, 0)`
- **AND** 卡牌在 `y=0` 附近浮动，不产生向上偏移

#### Scenario: hover 结束后居中卡牌位置正确
- **WHEN** 玩家hover一张居中卡牌后移开鼠标
- **AND** `HoverDown` 结束时调用 `ResetBasePosition()`
- **THEN** 卡牌归位到 `HomePosition (0, 0)` 并以此为基准浮动
- **AND** 不因 `HomePosition == default` 而使用错误的 `_rectTransform.anchoredPosition`（含浮动偏移的值）

## MODIFIED Requirements

无

## REMOVED Requirements

无
