# 游戏页面逻辑检查 & 客户端缺失功能 Spec

## Why
游戏客户端与服务端通信存在两处致命 Bug（抉择/响应消息未路由、错误消息未处理），大量服务端下发的数据在客户端被丢弃（结算数值、对手出牌次数、上回合受伤数），导致游戏核心流程断裂、玩家无法获得关键反馈。需要修复通信漏洞并补齐缺失的 UI 展示。

## What Changes

### Bug 修复
- **P0** 修复 Server.cs 未路由 `TYPE_GAME_CHOICE_SELECT` 和 `TYPE_GAME_RESPOND` 消息 — **抉择/响应功能完全不可用**
- **P0** 客户端新增 `TYPE_ERROR` 消息处理 — **所有游戏错误静默丢失**
- **P1** 补全 `HandleResolve` 中的结算数值显示 — 服务器发送了全部 8 种伤害/效果数值，客户端全部丢弃
- **P1** 补全对手 `playCount` 显示 — 当前只显示自己的出牌次数
- **P1** 补全 `damageTakenLastTurn` 显示 — Enhance 词条的触发条件对玩家是黑盒

### UI 新增
- 结算面板：显示 `CardName 造成了 X伤害`，并列出物伤/法伤/真伤/淬毒/护盾/回复/HP损失各项数值
- 对手出牌次数文本
- 上回合受伤数值显示（我方 + 对手）
- 通用错误提示 UI（`TYPE_ERROR` 展示）
- 待出牌区/结算区增强：显示结算中卡牌的名称

## Impact
- Affected specs: simplify-code（基础重构已完成，在此之上修复）
- Affected code:
  - `Assets/Scripts/Network/Server.cs` — 补充消息路由
  - `Assets/Scripts/Network/Client.cs` — 新增 ERROR handler
  - `Assets/Scripts/Client/GameController.cs` — 补全结算显示、对手信息、错误提示
  - `Assets/Scripts/Client/GameClientData.cs` — 可能需要补充字段

## ADDED Requirements

### Requirement: 抉择与响应消息路由
系统 SHALL 在 Server.HandleClientMessage 中将 `TYPE_GAME_CHOICE_SELECT` 和 `TYPE_GAME_RESPOND` 转发到 GameManager。

#### Scenario: 玩家选择抉择选项
- **WHEN** 客户端发送 `TYPE_GAME_CHOICE_SELECT` 消息
- **THEN** 服务器将其路由到 `_gameManager.HandleGameMessage`，触发 `HandleChoiceSelect`

#### Scenario: 对手打出响应卡
- **WHEN** 客户端发送 `TYPE_GAME_RESPOND` 消息
- **THEN** 服务器将其路由到 `_gameManager.HandleGameMessage`，触发 `HandleRespond`

### Requirement: 客户端错误消息处理
系统 SHALL 在 Client 的消息分发字典中注册 `TYPE_ERROR` handler，并在 GameController 中提供错误提示 UI。

#### Scenario: 服务器返回游戏错误
- **WHEN** 客户端收到 `TYPE_ERROR` 消息（如"无法出牌"、"无效的抉择选项"）
- **THEN** 在游戏界面上显示错误提示文本，持续 2-3 秒后消失

### Requirement: 结算数值展示
系统 SHALL 在 `HandleResolve` 中解析并展示 `ResolveInfo` 中的所有结算字段。

#### Scenario: 卡牌结算完成
- **WHEN** 客户端收到 `TYPE_GAME_RESOLVE` 消息
- **THEN** 显示结算卡牌名称及各项效果数值（物理伤害、法术伤害、真实伤害、淬毒、护盾、回复、生命损失），并在 2-3 秒后自动切换回游戏主界面

### Requirement: 对手出牌次数显示
系统 SHALL 在游戏主面板的对手信息区域显示对手当前剩余出牌次数。

#### Scenario: 游戏状态更新
- **WHEN** 客户端刷新游戏主面板
- **THEN** 对手的 `playCount` 显示在对手信息区域

### Requirement: 受伤数值显示
系统 SHALL 在游戏主面板中显示双方玩家上回合受到的伤害数值。

#### Scenario: 回合开始
- **WHEN** 新回合开始，server 下发最新的 `damageTakenLastTurn`
- **THEN** 我方和对手的上回合受伤数分别显示在对应信息区域，若无受伤则显示"-"或隐藏

### Requirement: 结算卡牌名称关联
系统 SHALL 在结算时从 `ResolveInfo.cardId` 查询卡牌名称并展示。

#### Scenario: 结算面板展示
- **WHEN** 结算面板显示时
- **THEN** 显示格式如 「欧拉 造成了 2 点物理伤害」「擂响战鼓 获得 Buff」等

## MODIFIED Requirements
无修改项。

## REMOVED Requirements
无移除项。
