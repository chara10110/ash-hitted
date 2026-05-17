# 客户端 UI 补充与脚本连线 Spec

## Why
经过全面审查，客户端存在多处关键 UI 缺口：大厅操作（加入/创建/观战房间）无视觉反馈、房间内看不到玩家列表、开始游戏按钮无条件判断、card prefab 缺少文本子节点导致卡牌名称回退失效、页面跳转依赖脆弱的 FindObjectOfType。这些缺口导致玩家在核心流程中得不到反馈，体验断裂。

## What Changes

### P0 — 大厅操作反馈
- LobbyController 补充状态文本字段，在加入/创建/观战房间时显示成功或失败提示

### P0 — 房间玩家列表
- LobbyController 新增房间内玩家列表面板，订阅 `OnPlayerJoined` / `OnPlayerLeft` 实时更新

### P1 — 开始游戏按钮状态管理
- `_startGameButton` 增加可交互性判断：非房主或人数不足时置灰

### P1 — 卡牌 prefab 补充 TMP_Text 子节点
- card.prefab 增加 TMP_Text 子节点，用于 sprites 缺失时的卡牌名称回退显示

### P1 — GraphicRaycaster 自动配置
- UIHelper 补充 `EnsureGraphicRaycaster` 方法，各 Controller 在 Start 中调用

### P2 — 通用 Turn Timer 展示
- GameController 新增回合计时器显示

### P2 — 页面跳转引用清洗
- LobbyController 与 StartPageController 之间的跳转改用 Inspector 序列化引用替代 `FindObjectOfType`

## Impact
- Affected specs: game-ui-fix（此前已修复结算/错误提示等核心流程）
- Affected code:
  - `Assets/Scripts/Network/LobbyController.cs` — 新增状态反馈、玩家列表、按钮状态、引用清洗
  - `Assets/Scripts/Network/StartPageController.cs` — 新增序列化引用
  - `Assets/Scripts/Client/GameController.cs` — 新增计时器
  - `Assets/Scripts/Common/UIHelper.cs` — 新增 GraphicRaycaster 自动配置
  - `Assets/Prefabs/card.prefab` — 补充 TMP_Text 子节点

## ADDED Requirements

### Requirement: 大厅操作状态反馈
系统 SHALL 在大厅中为房间创建、加入、观战操作提供可视化的成功/失败提示。

#### Scenario: 创建房间成功
- **WHEN** 玩家点击创建房间按钮且服务器返回成功
- **THEN** 大厅状态文本显示"房间创建成功"，3 秒后消失

#### Scenario: 加入房间失败
- **WHEN** 玩家点击加入房间且服务器返回失败
- **THEN** 大厅状态文本显示具体失败原因（如"房间已满"），3 秒后消失

#### Scenario: 观战房间成功
- **WHEN** 玩家点击观战按钮且进入观战成功
- **THEN** 大厅状态文本显示"正在观战中"，并切换到观战面板

### Requirement: 房间内玩家列表
系统 SHALL 在玩家进入房间后显示当前房间内的玩家列表，并在玩家加入/离开时实时更新。

#### Scenario: 进入房间显示玩家列表
- **WHEN** 玩家成功加入或创建房间
- **THEN** 房间面板显示所有当前玩家的名称列表

#### Scenario: 其他玩家加入
- **WHEN** 新玩家加入当前房间
- **THEN** 玩家列表实时追加新玩家名称，并播放简短提示

#### Scenario: 玩家离开房间
- **WHEN** 某玩家离开当前房间
- **THEN** 该玩家从列表中移除

### Requirement: 开始游戏按钮状态管理
系统 SHALL 根据当前房间状态动态控制开始游戏按钮的可交互性。

#### Scenario: 非房主点击开始游戏
- **WHEN** 当前玩家不是房主
- **THEN** 开始游戏按钮置灰不可点击

#### Scenario: 房间人数不足
- **WHEN** 房间内玩家少于 2 人
- **THEN** 开始游戏按钮置灰不可点击

#### Scenario: 房主且人数满足
- **WHEN** 当前玩家是房主且房间人数 >= 2
- **THEN** 开始游戏按钮可点击

### Requirement: 卡牌 prefab 文本回退
系统 SHALL 在 card.prefab 中内置 TMP_Text 子节点，当精灵图片缺失时自动显示卡牌名称。

#### Scenario: 卡牌精灵存在
- **WHEN** `_cardSprites` 中有对应卡牌 ID 的精灵
- **THEN** 显示精灵图片，隐藏文本

#### Scenario: 卡牌精灵缺失
- **WHEN** `_cardSprites` 中无对应卡牌 ID 的精灵且 Resources.Load 也失败
- **THEN** 隐藏图片，显示卡牌名称文本

### Requirement: GraphicRaycaster 自动配置
系统 SHALL 在 Canvas 初始化时自动确保 GraphicRaycaster 组件存在，保证 UI 交互可用。

#### Scenario: Canvas 缺少 GraphicRaycaster
- **WHEN** 任意 UI Controller 的 Start 方法执行
- **THEN** 自动检测并添加 GraphicRaycaster 组件

### Requirement: 回合计时器显示
系统 SHALL 在游戏主面板显示当前回合剩余时间。

#### Scenario: 回合开始
- **WHEN** 服务器下发 `TurnStartInfo` 包含 `turnDuration`
- **THEN** 计时器开始倒计时显示

#### Scenario: 回合结束或玩家操作
- **WHEN** 玩家打出卡牌并确认或计时器归零
- **THEN** 计时器隐藏或重置

### Requirement: 页面跳转引用清洗
系统 SHALL 用 Inspector 序列化引用替代 `FindObjectOfType` 进行页面间的跳转。

#### Scenario: 从大厅返回开始页
- **WHEN** 玩家点击离开大厅按钮
- **THEN** 通过 `[SerializeField]` 引用直接激活 StartPage 的 Canvas，不再使用 `FindObjectOfType<StartPageController>`

## MODIFIED Requirements
无修改项。

## REMOVED Requirements
无移除项。
