# 检查游戏结束后数据清理 Spec

## Why
新增大量卡牌（44-70）和状态字段（惊鸿、火神、钙质化等）后，需确认游戏结束/再来一局时所有客户端和服务端状态是否正确清理，防止残留数据污染新一局。

## What Changes
- 服务端：验证 SendGameEnd 后 _games 移除 + _processedSeqs 清理无遗漏
- 服务端：验证 HandleGameStartRequest 创建全新 GameState，不携带旧局数据
- **客户端**：修复 OnPlayAgainClicked 不清除旧 `_currentState` 和手牌 GameObject 的问题
- 客户端：确保 HandleGameEnd 后复用的 UI 元素（手牌区、中央区、选择面板）被正确重置

## Impact
- Affected specs: card-library (70张卡全部涉及)
- Affected code:
  - `Assets/Scripts/Server/GameManager.cs` — SendGameEnd, HandleGameStartRequest
  - `Assets/Scripts/Server/GameLogic.cs` — ExecuteCardResolution 清理、GameState/GamePlayerState
  - `Assets/Scripts/Client/GameController.cs` — HandleGameEnd, OnPlayAgainClicked, ReturnToLobby

## 当前清理机制分析

### 服务端（正常）
| 清理点 | 位置 | 操作 |
|--------|------|------|
| SendGameEnd | GameManager:L589-592 | `_games.Remove(state.roomId)` 移除 GameState |
| SendGameEnd | GameManager:L592-595 | `_processedSeqs.Remove()` 清理双方去重记录 |
| HandleGameStartRequest | GameManager:L122-128 | 检查 `_games.ContainsKey(roomId)`，拒绝重复 |
| InitializeGame | GameLogic:L191-223 | 创建全新 GameState + GamePlayerState |
| GamePlayerState() | GameLogic:L36-44 | 构造函数初始化所有 List/Dictionary |

**结论**：服务端清理正确。`SendGameEnd` 移除旧局后，`HandleGameStartRequest` 创建全新 `GameState`，不会携带旧数据。

### 客户端（发现问题）
| 清理点 | 位置 | 状态 |
|--------|------|------|
| ReturnToLobby | GameController:L2140-2162 | ✅ `_currentState = null`，清空 `_handCardIds`、`_selectedIndices` 等 |
| OnPlayAgainClicked | GameController:L2134-2138 | ❌ 仅隐藏结束面板 + 发送 RequestGameStart，不清除任何状态 |

**问题**：点击"再来一局"后，旧 `_currentState`（含手牌数据、buff 列表、revealedCardIds 等）、旧的 hand card GameObject 全部残留。新一局开始后会产生：
- 手牌区残留旧局的卡牌 GameObject（卡背/卡面错乱）
- `_handCardIds` 残留旧 ID
- `_currentState` 指向旧局数据
- `_playRequestPending`、`_canRespond` 等控制变量可能处于错误状态

## ADDED Requirements

### Requirement: 再来一局时客户端完全清理
客户端在发起"再来一局"请求前，SHALL 清理所有旧局状态，行为等价于 ReturnToLobby 的客户端清理（但不发送 LeaveRoom）。

#### Scenario: 点击再来一局
- **GIVEN** 一局游戏刚刚结束，结束面板显示中
- **WHEN** 用户点击"再来一局"按钮
- **THEN** 客户端 SHALL 将 `_currentState` 设为 null
- **AND** SHALL 清空 `_handCardIds`、`_selectedIndices` 等所有集合
- **AND** SHALL 将所有控制标志（`_canRespond`、`_playRequestPending` 等）重置为默认值
- **AND** SHALL 销毁所有手牌 GameObject
- **AND** SHALL 隐藏所有面板（choicePanel、resolvePanel 等）
- **AND** THEN 发送 RequestGameStart
