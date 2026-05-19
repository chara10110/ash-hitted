# 卡牌拖拽归位修复 Spec

## Why
当玩家快速连续点击/拖拽卡牌底部时，卡牌会持续上移且无法归位。根因是 `_originalCanvasPosition`（归位目标位置）在返回动画尚未完成时被新一轮 `OnBeginDrag` 重新计算，导致归位目标漂移。另外，hover 动画产生的悬浮偏移也被错误地计入归位目标位置。

## What Changes
- 在 `DraggableCard` 中新增 `_isReturning` 状态标记，追踪返回动画是否正在进行
- `OnBeginDrag` 中检测到返回动画进行中时，立即将卡牌瞬移回原始位置，再开始新拖拽
- `OnBeginDrag` 中保存 `_originalCanvasPosition` 前，先将卡牌从 hover 状态还原到静止位置
- `ReturnToOriginalPosition` 中正确设置和清除 `_isReturning` 标记
- `OnEndDrag` 中清理 hover 状态残留

## Impact
- Affected specs: 无
- Affected code:
  - `Assets/Scripts/Client/DraggableCard.cs` — 主要修改（新增 `_isReturning` 字段，修改 `OnBeginDrag`、`OnEndDrag`、`ReturnToOriginalPosition`）
  - `Assets/Scripts/Client/HoverableCard.cs` — 可能需要小幅修改（确保 `OnDragBegin` 取消 hover 后位置归零）

## ADDED Requirements

### Requirement: 拖拽归位目标位置不可漂移
系统 SHALL 确保每次结束拖拽后卡牌必然回到正确的原始位置，无论拖拽频率多高。

#### Scenario: 快速连续点击卡牌底部不导致上移
- **WHEN** 玩家快速连续在卡牌底部进行点击/拖拽操作
- **AND** 每次操作都以未放入中央区域结束
- **THEN** 卡牌最终停留在与初始位置相同的位置
- **AND** 卡牌不会因频繁触发 `OnBeginDrag` 而持续上移

#### Scenario: 拖拽后正确归位
- **WHEN** 玩家拖拽卡牌但未将其放入中央出牌区域而释放
- **THEN** 卡牌平滑动画回到手牌区原始位置
- **AND** 浮动动画、层级关系、缩放、旋转全部还原

#### Scenario: 返回动画进行中触发新拖拽
- **WHEN** 卡牌正在执行返回动画（`ReturnToOriginalPosition` 协程运行中）
- **AND** 玩家再次开始拖拽该卡牌
- **THEN** 卡牌立即瞬移到原始位置（取消返回动画）
- **AND** 从正确的原始位置开始新的拖拽操作
- **AND** 新的拖拽结束后仍能正确归位

### Requirement: Hover 偏移不污染归位目标
系统 SHALL 确保 hover 动画产生的悬浮偏移不会被存入 `_originalCanvasPosition`。

#### Scenario: Hover 状态下开始拖拽
- **WHEN** 卡牌处于 hover 抬起状态（已上移 15px）
- **AND** 玩家开始拖拽该卡牌
- **THEN** `_originalCanvasPosition` 记录的是卡牌静止位置（不含 hover 偏移）
- **AND** 拖拽结束后卡牌正确归位到静止位置

## MODIFIED Requirements

无

## REMOVED Requirements

无
