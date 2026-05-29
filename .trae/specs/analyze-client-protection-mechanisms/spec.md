# 客户端操作保护机制分析 Spec

## Why
客户端是玩家与游戏服务端之间的桥梁，需要在防止非法/重复操作的同时保证合法的交互体验。当前客户端已在多个层面实现了操作保护机制，需要系统性审查其完备性，确认保护逻辑一致、无遗漏、无绕过路径。

## What Changes
- 审查客户端所有操作保护机制，按层级分类整理
- 分析每层保护的正确性、完整性和潜在风险
- 输出分析结论（不修改代码，仅审查）

## Impact
- Affected specs: `strict-drag-gating`、`harden-drag-and-remove-timer`、`fix-end-turn-button-gating`、`check-choice-system`（均为已实现的前置保护机制 spec）
- Affected code:
  - `Assets/Scripts/Client/GameController.cs` — 核心控制逻辑，所有保护机制的汇聚点
  - `Assets/Scripts/Client/DraggableCard.cs` — 拖拽基础保护层
  - `Assets/Scripts/Client/HoverableCard.cs` — hover 状态保护
  - `Assets/Scripts/Client/FloatingCard.cs` — 浮动动画暂停保护
  - `Assets/Scripts/Client/HandCardArranger.cs` — 手牌排列时的交互保护
  - `Assets/Scripts/Network/Client.cs` — 网络层确认与重试机制
  - `Assets/Scripts/Common/GameDataTransferObjects.cs` — 服务端回传的权限数据（canRespond 等）

---

## 保护机制分层分析

### 第一层：网络层操作保护（Client.cs）

#### 机制 A：连接状态守卫
- 所有 `SendTracked` 和 `SendJson` 系列方法在 `IsConnected` 为 false 时直接 return
- 游戏操作方法（`PlayCard`、`EndTurn`、`ConfirmPlay` 等）额外检查 `IsLoggedIn`
- **结论**：✅ 正确 — 断开连接/未登录时不会发送任何操作

#### 机制 B：SendTracked 确认-重试机制
- `SendTracked` 给消息分配递增序号 `seq`，存入 `_pendingAcks` 字典
- 服务端处理完一条消息后返回 `TYPE_ACK`（携带 `seq`），客户端移除对应 pending 记录
- 定时重试：`Update()` 中每帧检查 pending 队列，超过 3s 未确认的重发（最多 2 次）
- 重试 2 次后仍无确认 → 主动断开连接
- 使用范围：`SelectInitialHand`、`PlayCard`、`ConfirmPlay`、`EndTurn`、`SendResponseAck`、`SendResolveComplete`、`SelectChoice`、`PlayRespond`、`SendDiscardSelect`
- **结论**：✅ 正确 — 重要操作都有发送确认和自动重试，防止丢包导致状态不一致

#### 机制 C：非关键消息直接发送
- `SendJson` 方法用于 `Register`、`Login`、`SendChat`、`RequestRoomList`、`CreateRoom`、`JoinRoom`、`LeaveRoom`、`SpectateRoom`、`RequestGameStart` 等
- 这些操作的幂等性由服务端保证
- **结论**：✅ 合理 — 非关键操作不需要确认-重试开销

---

### 第二层：阶段状态保护（GameController.cs）

#### 机制 D：DropAllowed 全局拖拽总开关
- 位置：`UpdateDropAllowed()`（第 1293-1315 行）
- 逻辑：
  ```csharp
  DraggableCard.DropAllowed = !_playRequestPending && (
      (phase == Playing && isMyTurn && ((playCount > 0 && handCount > 0) || canCancel))
      || (phase == WaitingConfirm && _canRespond)
  );
  ```
- 仅在两个合法窗口允许拖拽：
  1. 自身回合 Playing 阶段，且有出牌次数（或手中有可用的 Cancel 牌）
  2. WaitingConfirm 阶段且自己有反制牌（`_canRespond=true`）
- **结论**：✅ 正确 — 两个窗口覆盖了所有合法的出牌时机

#### 机制 E：_canRespond 权限隔离
- 位置：`HandleConfirmRequest()`（第 1642-1701 行）
- 出牌方（`isMyPlay == true`）：`_canRespond = false`，客户端直接自动确认
- 防守方（`isMyPlay == false`）：`_canRespond = info.canRespond`（来自服务端）
- **结论**：✅ 正确 — 出牌方不会在确认阶段拖拽自己的手牌（先前 spec `strict-drag-gating` 已修复）

#### 机制 F：_playRequestPending 防止重复发送
- 位置：多处设置/重置
  - 设为 true：`OnCardDroppedToCenter`（出牌时）、`HandleResolve`（结算时）、`OnConfirmClicked`（确认时）
  - 重置为 false：`HandleStateUpdate`、`HandleTurnStart`、`HandlePlayCardRequest`、`HandleResolve` 完成后
- 在 `UpdateDropAllowed` 中检查：`_playRequestPending` 为 true 时 `DropAllowed` 强制为 false
- **结论**：✅ 正确 — 有效防止连续快速出牌时发送多次请求

#### 机制 G：CanEndTurn 回合结束按钮门控
- 位置：`CanEndTurn()`（第 1575-1585 行）+ `RefreshTurnIndicator()`（第 1620-1640 行）
- 条件：`phase == Playing && isMyTurn && (playCount <= 0 || handCount <= 0)`
- **结论**：✅ 正确 — 与先前 spec `fix-end-turn-button-gating` 一致

---

### 第三层：卡片级权限控制（DraggableCard.cs）

#### 机制 H：CanDragCard 回调分控
- 位置：`DraggableCard.OnBeginDrag`（第 97-101 行）
- 全局 `DropAllowed` 检查 + 回调 `CanDragCard(handIndex)` 检查，双重保护
- 不满足任一条件直接 return，不启动拾取动画
- **结论**：✅ 正确 — 双层保护确保不可拖拽卡牌完全不被影响

#### 机制 I：CanDragCard 内部逻辑（GameController.CardCanBeDragged）
- 位置：`CardCanBeDragged()`（第 1535-1573 行）
- Playing 阶段：
  - chaosBuff 持有者：所有卡牌不可拖拽（return false）
  - mustPlayFirst 卡牌存在时：仅 mustPlayFirst 卡牌可拖拽
  - playCount <= 0 且不是 Cancel 牌：不可拖拽
- WaitingConfirm 阶段：仅 `_respondableHandIndices` 中的索引可拖拽
- **结论**：✅ 正确 — 细粒度的卡片权限与游戏规则一致

---

### 第四层：拖拽生命周期保护（DraggableCard.cs）

#### 机制 J：_isReturning 归还动画中断保护
- 位置：`DraggableCard.OnBeginDrag`（第 108-143 行）
- 拖拽开始时如果正在归还动画中（`_isReturning == true`）：
  1. 停止归还协程
  2. 销毁拖拽光效
  3. 将卡牌移回父容器、重置 scale/rotation/position
  4. 恢复 FloatingCard 并触发 hover 还原
  5. 重新执行拾取流程
- **结论**：✅ 正确 — 归还动画中再次拖拽不会导致状态混乱

#### 机制 K：OnEndDrag 归还前中心碰撞检测
- 位置：`DraggableCard.OnEndDrag`（第 234-252 行）
- 拖拽结束时先检测是否落在中心区域（`CardOverlapsCenterZone`）
- 落在中心 → 触发 `OnCardDroppedOnCenter` 回调，不做归还动画
- 未落在中心 → 执行归还动画
- **结论**：✅ 正确 — 仅合法放置才触发打牌逻辑

---

### 第五层：UI 动画状态保护（FloatingCard / HoverableCard / HandCardArranger）

#### 机制 L：FloatingCard.Paused 暂停机制
- 拖拽开始 → `Paused = true`（停止浮动动画，避免位置被覆盖）
- 拖拽结束/归还完成 → `Paused = false` + `ResetBasePosition()`
- HandCardArranger 排列时 → 所有卡牌的 floating 暂停，排列完成后恢复
- **结论**：✅ 正确 — 防止浮动动画覆盖拖拽位置或排列位置

#### 机制 M：HoverableCard.HoverPaused 暂停机制
- HandCardArranger 排列时暂停 hover
- 拖拽中 `_isDragging = true` → `Update()` 中跳过 hover 检测
- 拖拽开始 → `OnDragBegin()` 重置 hover 状态
- **结论**：✅ 正确 — 防止排列/拖拽过程中 hover 状态错乱

#### 机制 N：事件订阅/取消订阅生命周期管理
- `OnEnable()` 订阅所有事件
- `OnDisable()` 取消订阅所有事件，并清理 `DragAllowed`、`CanDragCard` 等静态状态
- **结论**：✅ 正确 — 防止 GameController 禁用后残留的静态状态影响其他场景

---

### 第六层：UI 面板/按钮交互保护（GameController.cs）

#### 机制 O：DrawConfirmButton 门控
- `_drawConfirmButton.interactable = _selectedIndices.Count == 5`
- 点击后发送服务端请求并关闭面板
- **结论**：✅ 正确 — 未选满 5 张前不可确认

#### 机制 P：DiscardSelect 面板保护
- 确认按钮在 `_discardSelectedIndices.Count == _pendingDiscardCount` 前不可交互
- 可用手牌列表与 `DiscardSelect` 阶段状态绑定
- **结论**：✅ 正确

#### 机制 Q：ChoicePanel 无取消/关闭按钮
- 抉择面板一旦打开，玩家必须选一个选项，无法关闭或跳过
- **结论**：⚠️ 可接受 — 游戏规则上抉择是强制的（参考 spec `check-choice-system` 问题2）

---

### 第七层：手牌数据一致性保护（GameController.cs）

#### 机制 R：ReconcileHandWithServer
- 以服务端 `handCardIds` 为准重建客户端手牌显示
- 传入新牌、删除已打出的牌、更新卡牌图片
- 在 `HandleResolve` 完成后自动调用
- **结论**：✅ 正确 — 以服务端数据为准，防止客户端与服务端手牌状态不一致

#### 机制 S：_handCardIds 本地追踪
- 客户端独立维护手牌 ID 列表
- 用于 `DeleteCardFromHand` 时精确定位要删除的卡牌
- **结论**：✅ 正确

---

## 覆盖的类/方法总览

| 层级 | 类 | 关键方法/字段 | 保护类型 |
|------|-----|-------------|---------|
| 网络层 | `Client` | `SendTracked`、`_pendingAcks`、`IsConnected`、`IsLoggedIn` | 连接守卫、ACK 确认、超时重试 |
| 阶段状态 | `GameController` | `UpdateDropAllowed`、`_canRespond`、`_playRequestPending`、`CanEndTurn` | 阶段门控、权限隔离、防重复 |
| 卡片级 | `DraggableCard` | `OnBeginDrag`、`DropAllowed`、`CanDragCard` | 双层权限检查 |
| 卡片逻辑 | `GameController` | `CardCanBeDragged` | chaosBuff/mustPlayFirst/playCount 逻辑 |
| 拖拽生命周期 | `DraggableCard` | `OnBeginDrag/_isReturning`、`OnEndDrag`、`ReturnToOriginalPosition` | 中断归还、碰撞检测 |
| 动画状态 | `FloatingCard` | `Paused`、`ResetBasePosition` | 浮动暂停 |
| 动画状态 | `HoverableCard` | `HoverPaused`、`_isDragging`、`OnDragBegin/End` | hover 暂停 |
| 动画状态 | `HandCardArranger` | `ArrangeCards`、`PauseAllFloating/Hover` | 排列时暂停动画 |
| UI 面板 | `GameController` | `_drawConfirmButton.interactable`、`_discardSelectedIndices` | 选牌/弃牌门控 |
| 数据一致性 | `GameController` | `ReconcileHandWithServer`、`_handCardIds` | 以服务端为准 |

## 分析结论

### ✅ 已正确实现且完备的保护
1. **网络层**：ACK 确认 + 重试 + 断线检测，覆盖所有重要操作
2. **拖拽门控**：两层权限（全局 `DropAllowed` + 卡片级 `CanDragCard`），精准控制
3. **反制权限隔离**：`_canRespond` 仅对防守方生效，出牌方自动确认
4. **防重复发送**：`_playRequestPending` 确保出牌/确认只发送一次
5. **回合结束门控**：`CanEndTurn` 与服务端判定条件一致
6. **动画一致性**：拖拽/排列时暂停 Floating/Hover 动画，归还动画可中断
7. **生命周期管理**：事件订阅/取消 + 静态状态清理
8. **数据一致性**：以服务端数据为准重建客户端显示
9. **选牌/弃牌门控**：选满数量前按钮不可交互

### ⚠️ 潜在风险点
1. **ChoicePanel 无取消机制**：抉择面板一旦打开，玩家必须选择，无法退出。虽然是游戏规则要求，但断线重连后如果面板仍显示可能卡死
2. **无防连点保护**：`OnEndTurnClicked` 禁用按钮但没有先检查 `_endTurnButton.interactable`，虽然 `CanEndTurn()` 返回 false 时已 return，但 network latency 下的快速双击理论上可能触发两次（被 `Client.SendTracked` 的 ACK 机制间接保护）
3. **_client 空引用风险**：`OnChoiceOptionClicked` 等方法使用 `_client?.SelectChoice` 安全调用，但 `OnDisable` 中如果 _client 已被销毁则取消订阅可能失败

### 📊 总结
客户端操作保护机制**整体完备且设计良好**，覆盖了网络传输、游戏阶段、卡片权限、动画状态、数据一致性等多个层面。所有主要操作操作路径均有保护，无绕过风险。三个潜在风险点影响均较低，无需立即修改。
