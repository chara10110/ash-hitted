# 严格限制拖拽权限 Spec

## Why
当前存在两个拖拽权限问题：

1. **出牌方也能在确认阶段拖拽**：服务器发送 ConfirmRequestDTO 时 `canRespond` 表示对手是否有反制牌，此值同时发给双方。出牌方的客户端也因此 `_canRespond=true`，导致出牌方在 WaitingConfirm 阶段也能拖拽自己的手牌（且拖到中央后不作任何处理，卡牌浮空丢失）。

2. **应对方可拖拽所有卡牌**：即使 `_canRespond` 正确，WaitingConfirm 阶段 `DropAllowed` 为全局 true，所有卡牌（包括无反制标签的）均可被拖拽。无反制标签的卡牌拖到中央后，`OnCardDroppedToCenter` 的 Respond 分支因 `keyword != Response` 跳过处理，但 `OnEndDrag` 不会执行归还动画（因为 `DropAllowed=true` 提前 return），卡牌浮空丢失。

3. **拖拽开始时无权限检查**：`OnBeginDrag` 无论 `DropAllowed` 真假都会启动拾取动画、设置 `blocksRaycasts=false`，导致不能拖拽的卡牌仍然被拾起暂停浮动。

## What Changes
- `HandleConfirmRequest` 中 `_canRespond` 仅对非出牌方（防守方）设为 true
- 新增卡片级拖拽回调 `DraggableCard.CanDragCard`（`Func<int, bool>`），由 `GameController` 注入
- `DraggableCard.OnBeginDrag` 增加权限检查：回调返回 false 时直接 return，不启动拾取动画
- `UpdateDropAllowed` 中 WaitingConfirm 分支改为仅在 `_canRespond` 时允许全局拖拽（与卡片级回调配合）

## Impact
- Affected specs: `fix-turn-stall`、`harden-drag-and-remove-timer`（拖拽条件进一步收紧）
- Affected code:
  - `GameController.cs` — `HandleConfirmRequest`、`UpdateDropAllowed`、`Awake`/`Start`
  - `DraggableCard.cs` — 新增 `CanDragCard` 静态回调、`OnBeginDrag` 权限检查

## MODIFIED Requirements
### Requirement: 拖拽权限分级控制
系统 SHALL 将拖拽权限分为两级：
1. **全局级** `DropAllowed`：当前游戏阶段是否允许任何拖拽操作
2. **卡片级** `CanDragCard(handIndex)`：具体某张手牌是否可被拖拽

全局级条件：
- `phase == Playing && isMyTurn && playCount > 0 && handCount > 0` → 全局允许
- `phase == WaitingConfirm && _canRespond` → 全局允许（仅防守方）
- 其他 → 全局禁止

卡片级条件（仅在全局允许时生效）：
- Playing 阶段 → 所有手牌均可拖拽
- WaitingConfirm 阶段 → 仅 `keyword == Response` 的手牌可拖拽

#### Scenario: 自己回合正常出牌
- **WHEN** Playing 阶段，自己回合，playCount>0，手牌非空
- **THEN** 所有手牌均可拖拽打牌

#### Scenario: 对手出牌，自己有反制牌
- **WHEN** WaitingConfirm 阶段，自己是防守方，`_canRespond=true`
- **THEN** 仅带有 Response 标签的手牌可以拖拽
- **AND** 非 Response 手牌不可拖拽（只能查看）

#### Scenario: 对手出牌，自己无反制牌
- **WHEN** WaitingConfirm 阶段，`_canRespond=false`
- **THEN** 所有手牌不可拖拽（只能查看和点确认按钮）

#### Scenario: 自己出牌后等待确认
- **WHEN** WaitingConfirm 阶段，自己是出牌方
- **THEN** `_canRespond=false`，所有手牌不可拖拽
- **AND** 客户端自动确认，不需要任何操作

#### Scenario: 不可拖拽的手牌尝试拖拽
- **WHEN** 玩家对不可拖拽的手牌按下鼠标
- **THEN** 不启动拾取动画，不暂停浮动，不改变 `blocksRaycasts`
- **AND** 仍然触发 hover 上移（通过 `HoverableCard` 独立的 `Update()` 轮询）

## REMOVED Requirements
无（收紧已有权限，不删除功能）
