# 修复回合卡死 — 出牌次数耗尽后禁止拖拽 Spec

## 根因分析

完整追踪「扮演唯物之光后卡死」的执行链路：

### 正常出牌后的服务端状态

```
StartTurn → playCount = 1
     ↓
RequestPlayCard → phase = WaitingConfirm（playCount 不变）
     ↓
ConfirmPlay（双方确认）
     ↓
ExecuteCardResolution:
  - handCardIds.Remove(cardId)     ← 从手牌移除
  - discardPileCardIds.Add(cardId) ← 加入弃牌堆
  - attacker.playCount--           ← 1 → 0 ★★★ 关键
  - phase = Playing                ← 回到 Playing
```

**核心问题**：`playCount` 变为 0 后，服务端 `CanPlayCard` 因 `playCount <= 0` 返回 false，**不允许再出牌**。返回后 `SendResolveResult` 将含 `playCount=0` 的完整状态广播给双方。

### 客户端卡死链路

```
SendResolveResult → 客户端 HandleResolve → ShowGamePanel:
  - RefreshTurnIndicator → 回合结束按钮可交互 ✓（CanEndTurn 允许）
  - UpdateDropAllowed:
      phase == Playing && isMyTurn → TRUE ★ 错误！
      WaitConfirm && _canRespond  → FALSE

  结果: DropAllowed = true ★ 与 playCount=0 矛盾！
```

客户端判断可拖拽后，用户拖拽卡牌：

```
DraggableCard.OnEndDrag:
  if (droppedOnCenter && DropAllowed)  ← DropAllowed=true，通过
     → OnCardDroppedToCenter(handIndex, card)

OnCardDroppedToCenter:
  phase == Playing && isMyTurn → true ← 走主动出牌分支
     → PlayCardLandingAnimation(card, cardId) ← 卡牌飞中央
     → _client.PlayCard(handIndex)      ← 发送服务端

[卡牌已飞到中央、reparent、移除_handCardIds、移除交互组件]

服务端:
  RequestPlayCard → CanPlayCard → playCount <= 0 → FAIL
  → SendGameError("无法出牌")

客户端收到错误提示，但卡牌实体已不可逆地移出牌区 → 手牌丢失 → 游戏状态损坏
```

**卡死表象**：卡牌飞入中央但服务端拒绝，视觉上看起来已出牌但游戏不推进。用户反复点结束回合来「自救」，但牌已毁。

## What Changes

- `UpdateDropAllowed` 增加 `playCount > 0 && handCardIds.Count > 0` 双重校验
- 仅在 Playing 出牌分支需检查，WaitingConfirm 响应分支不受影响
- 不涉及服务端修改

### 修改前
```csharp
DraggableCard.DropAllowed =
    (phase == GamePhase.Playing && isMyTurn)
    || (phase == GamePhase.WaitingConfirm && _canRespond);
```

### 修改后
```csharp
DraggableCard.DropAllowed =
    (phase == GamePhase.Playing && isMyTurn && playCount > 0 && handCardIds.Count > 0)
    || (phase == GamePhase.WaitingConfirm && _canRespond);
```

## Impact
- Affected specs: `harden-drag-and-remove-timer`（加固拖拽条件）
- Affected code: `Assets/Scripts/Client/GameController.cs` — `UpdateDropAllowed` 仅一行

## ADDED Requirements

### Requirement: 出牌次数耗尽后禁止拖拽
系统 SHALL 在 `UpdateDropAllowed` 中校验当前玩家的 `playCount > 0` 且手牌数 > 0，不满足条件时禁止拖拽。

#### Scenario: 出牌一次后 playCount=0
- **WHEN** 玩家在自己回合打出一张非 Instant 牌，结算后 `playCount = 0`
- **THEN** `DraggableCard.DropAllowed = false`
- **AND** 玩家不能拖拽任何手牌
- **AND** 只能点「结束回合」

#### Scenario: Instant 牌出牌后 playCount>0
- **WHEN** 玩家打出 Instant 牌，`ProcessInstantKeyword` 将 `playCount` 加回 1，且手牌仍有卡
- **THEN** `DraggableCard.DropAllowed = true`
- **AND** 玩家可以继续出牌

#### Scenario: 对手出牌等待确认时
- **WHEN** 对手出牌进入 WaitingConfirm，自己有反制牌（`_canRespond = true`）
- **THEN** `DraggableCard.DropAllowed = true`
- **AND** playCount 不参与判断（确认阶段无出牌次数概念）

## MODIFIED Requirements

无

## REMOVED Requirements

无
