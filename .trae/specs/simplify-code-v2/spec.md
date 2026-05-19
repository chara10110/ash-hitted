# 简化代码 V2 Spec（分部简化）

## Why
上一轮简化已提取了基础工具类（UIHelper、CardEffectHelper、MainThreadDispatcher 等），但项目中仍存在大量重复代码块和过长函数：
- GameLogic 中 `ResolveCard`（93行）、`ResolveChoice`（97行）、`ResolveRespondCard`（50行）共享 80% 结构但各自内联
- GameManager 中 `lock + TryGetValue` 守卫在 6 个方法中各重复一次
- GameManager 中 `IsLoggedIn + HasRoomId` 守卫在 7 个方法中各重复一次
- GameController（1219 行）中 `FormatCardName`/`FormatCardEffects` 存在冗余重载、`GetOrAddCanvasGroup` 在多个文件各自内联
- 客户端和服务端并行定义了相同的 ResolveData / ConfirmRequestData DTO
- TCP 接收循环在 Client 和 ClientConnection 间重复

本 spec 采用分部策略，按影响和耦合度分组，分 4 个 Part 逐批简化。

## What Changes
- **Part A（核心结算合并）**: 提取 GameLogic 中 ResolveCard/ResolveChoice/ResolveRespondCard 共享逻辑
- **Part B（GameManager 守卫提取）**: 提取 TryGetGame、RequireLoggedInAndInRoom 为私有方法
- **Part C（客户端重复消除）**: 统一 FormatCardName/FormatCardEffects、提取 GetOrAddCanvasGroup 到 UIHelper、提取 ShowTempText 协程
- **Part D（DTO 统一 + ReceiveLoop 收敛）**: 合并客户端/服务端并行 DTO、收敛 TCP 接收循环

## Impact
- Affected specs: 无（纯重构，不改变功能行为）
- Affected code:
  - `Assets/Scripts/Server/GameLogic.cs`
  - `Assets/Scripts/Server/GameManager.cs`
  - `Assets/Scripts/Client/GameController.cs`
  - `Assets/Scripts/Common/UIHelper.cs`
  - `Assets/Scripts/Client/GameClientData.cs`
  - `Assets/Scripts/Network/Client.cs`
  - `Assets/Scripts/Network/ClientConnection.cs`
  - `Assets/Scripts/Network/StartPageController.cs`
  - `Assets/Scripts/Network/LobbyController.cs`
  - 新增文件：`Assets/Scripts/Common/GameDataTransferObjects.cs`

## ADDED Requirements

### Requirement: Part A — GameLogic 结算方法合并
系统 SHALL 提取 `ExecuteCardResolution` 核心方法，将 `ResolveCard`、`ResolveChoice`、`ResolveRespondCard` 中的公共结算逻辑合并，消除约 150 行重复代码。

#### Scenario: 普通出牌结算
- **WHEN** `ResolveCard` 被调用
- **THEN** 调用 `ExecuteCardResolution` 完成结算，行为与合并前完全一致

#### Scenario: 抉择卡牌结算
- **WHEN** `ResolveChoice` 被调用
- **THEN** 其效果应用 switch 保留为独立逻辑（因抉择效果与普通出牌不同），但状态清理部分调用共享的 `ExecuteCardResolution` 的后半段

#### Scenario: 响应出牌结算
- **WHEN** `ResolveRespondCard` 被调用
- **THEN** 调用 `ExecuteCardResolution` 完成结算，行为与合并前完全一致

### Requirement: Part B — GameManager 守卫提取
系统 SHALL 在 GameManager 中提取两个私有方法以消除重复守卫代码。

#### Scenario: 获取游戏状态
- **WHEN** GameManager 的任意消息处理方法需要获取 GameState
- **THEN** 统一通过 `TryGetGame(roomId, out state)` 获取，消除 6 处重复的 `lock { _games.TryGetValue }` 模式

#### Scenario: 校验玩家登录和房间状态
- **WHEN** GameManager 处理客户端消息前需校验连接状态
- **THEN** 统一通过 `RequireLoggedInAndInRoom(connection, out roomId)` 校验，消除 7 处重复的 `if (!connection.IsLoggedIn || !connection.HasRoomId) return;`

### Requirement: Part C — 客户端重复消除
系统 SHALL 消除 GameController 和 UI Controller 中的重复代码。

#### Scenario: FormatCardName 统一
- **WHEN** 需要格式化卡牌类型为中文名
- **THEN** 将 `FormatCardName(ClientCardInfo)` 和 `FormatCardName(GameCard)` 两个重载的公共逻辑提取为 `FormatCardType(GameCard)` 私有方法，消除重复的 card-type-to-string switch

#### Scenario: FormatCardEffects 统一
- **WHEN** 需要格式化卡牌效果列表
- **THEN** 将 `FormatCardEffects(ClientCardInfo)` 和 `FormatCardEffects(GameCard)` 两个重载的公共逻辑提取为 `FormatEffectDescriptions(List<EffectPair>)` 私有方法

#### Scenario: GetOrAddCanvasGroup 统一
- **WHEN** 任意 UI Controller 需要获取或添加 CanvasGroup 组件
- **THEN** 统一调用 `UIHelper.GetOrAddCanvasGroup(GameObject)`，消除 StartPageController、LobbyController、GameController 中各处的内联代码

#### Scenario: 临时状态文本显示
- **WHEN** 需要在 TMP_Text 上显示一段文本并在 N 秒后自动隐藏
- **THEN** 统一使用 `UIAnimationHelper.ShowTempText(TMP_Text, string, float)` 协程，替代 GameController 和 LobbyController 中各自内联的相同协程

### Requirement: Part D — DTO 统一 + ReceiveLoop 收敛
系统 SHALL 将客户端/服务端并行定义的序列化 DTO 合并为共享类，并收敛 TCP 接收循环的重复逻辑。

#### Scenario: 结算数据序列化
- **WHEN** 服务端需要序列化 ResolveData 发送给客户端
- **THEN** 使用共享的 `GameDataTransferObjects.ResolveData` 类，客户端反序列化到同一个类

#### Scenario: 确认请求数据序列化
- **WHEN** 服务端需要序列化 ConfirmRequestData 发送给客户端
- **THEN** 使用共享的 `GameDataTransferObjects.ConfirmRequestData` 类

#### Scenario: TCP 接收循环
- **WHEN** Client 或 ClientConnection 需要从 TCP 流读取以 `\n` 分隔的消息
- **THEN** 统一使用已有的 `NetworkStreamReader` 公共类（当前未充分使用），消除 Client.cs 和 ClientConnection.cs 中的内联接收循环

## MODIFIED Requirements
无修改项。

## REMOVED Requirements
无移除项。
