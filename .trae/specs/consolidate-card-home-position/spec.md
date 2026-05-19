# 统一卡牌归位位置 Spec

## Why
上轮修复增加了 `_isReturning` 防护和 hover 归零，但卡牌仍会错位。深层根因是：`_originalCanvasPosition` 在 `OnBeginDrag` 时通过 `WorldToScreenPoint` 从卡牌当前世界坐标捕获，此时 `FloatingCard` 的正弦浮动偏移（±1.5px）被一起作为「原始位置」记录。拖拽结束后 `ResetBasePosition()` 将这个含浮动偏移的位置设为浮动基准，导致每次拖拽都引入累计偏差。此外 `HoverableCard._restPosition`、`FloatingCard._baseAnchoredPosition`、`DraggableCard._originalCanvasPosition` 三套位置各自独立记录，缺乏唯一权威来源。

## What Changes
- 在 `DraggableCard` 中新增 `HomePosition` 字段，作为该卡牌的唯一权威归位位置（手牌容器坐标系）
- `HandCardArranger` 在完成排列动画后，为每张卡设置 `HomePosition` 为其目标排列位置
- `FloatingCard._baseAnchoredPosition` 改用 `HomePosition` 作为浮动基准
- `HoverableCard._restPosition` 改用 `HomePosition` 作为静止位置
- `DraggableCard.OnBeginDrag`：将 `HomePosition`（手牌容器坐标）转换为根 Canvas 坐标，存入 `_originalCanvasPosition`
- `DraggableCard.ReturnToOriginalPosition`：归位完成后将 `anchoredPosition` 直接设为 `HomePosition`（而非依赖 `SetParent` 的坐标转换）
- `HoverableCard.OnPointerEnter`：`_restPosition` 不再从当前 `anchoredPosition` 捕获，改为引用 `DraggableCard.HomePosition`
- `FloatingCard.ResetBasePosition`：改为从 `DraggableCard.HomePosition` 读取基准位置

## Impact
- Affected specs: `fix-card-drag-snap-back`（替代，之前的修改保留但不足以解决问题）
- Affected code:
  - `Assets/Scripts/Client/DraggableCard.cs` — 新增 `HomePosition` 公共字段；`OnBeginDrag` 用 `HomePosition` 计算 `_originalCanvasPosition`；`ReturnToOriginalPosition` 末尾用 `HomePosition` 覆盖 `anchoredPosition`
  - `Assets/Scripts/Client/FloatingCard.cs` — `ResetBasePosition` 改为接受参数或自行从 `DraggableCard.HomePosition` 读取；`OnEnable` 同理
  - `Assets/Scripts/Client/HoverableCard.cs` — `_restPosition` 在 `OnPointerEnter` 时从 `DraggableCard.HomePosition` 获取
  - `Assets/Scripts/Client/HandCardArranger.cs` — 排列完成后为每张卡设置 `DraggableCard.HomePosition`

## ADDED Requirements

### Requirement: 唯一权威归位位置
每张卡 SHALL 拥有一个存储在 `DraggableCard.HomePosition` 的唯一权威归位位置（手牌容器坐标系），仅由 `HandCardArranger` 在排列完成时写入，不被任何其他组件修改。

#### Scenario: 排列后设定位位置
- **WHEN** `HandCardArranger.ArrangeSequence` 完成对卡牌的位置排列
- **THEN** 每张卡牌的 `DraggableCard.HomePosition` 被设为该卡在排列中的目标位置 (x, 0)
- **AND** `FloatingCard._baseAnchoredPosition` 同时被设为该值

#### Scenario: 拖拽归位回到 HomePosition
- **WHEN** 玩家拖拽卡牌但未放入中央区域而释放
- **AND** 返回动画完成
- **THEN** 卡牌的 `anchoredPosition` 被直接设为 `HomePosition`
- **AND** `FloatingCard` 以 `HomePosition` 为基准重新开始浮动

#### Scenario: 悬浮结束后回到 HomePosition
- **WHEN** 卡牌从悬浮（hover）状态退出
- **THEN** 卡牌归位到 `HomePosition`
- **AND** `HoverableCard._restPosition` 与 `HomePosition` 一致

### Requirement: 拖拽原始位置不含浮动偏移
系统 SHALL 确保拖拽时记录的「原始位置」为 `HomePosition`（不含 FloatingCard 浮动偏移），而非当前世界坐标快照。

#### Scenario: 浮动中开始拖拽
- **WHEN** FloatingCard 正在执行正弦浮动动画（卡牌距基准 ±1.5px）
- **AND** 玩家开始拖拽该卡牌
- **THEN** `_originalCanvasPosition` 从 `HomePosition` 转换而来，不含浮动偏移
- **AND** 拖拽结束后卡牌回到 `HomePosition`，位置不产生累计偏差

### Requirement: 拖拽时不受 Arranger 干扰
系统 SHALL 确保正在被拖拽或正在返回的卡牌不参与 `HandCardArranger` 的排列动画。

#### Scenario: 拖拽中触发排列
- **WHEN** 某张卡牌正在被拖拽（`_isReturning` 为 false 但卡牌在根 Canvas 上）
- **AND** `HandCardArranger.ArrangeCards` 被调用
- **THEN** 正在被拖拽的卡牌被跳过，其 `HomePosition` 不被覆盖

## MODIFIED Requirements

无

## REMOVED Requirements

无
