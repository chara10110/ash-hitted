# 全程流畅动画与卡牌实体复用 Spec

## Why
1. 选牌卡牌 0.85x 太小，需要增大但必须适配容器不溢出
2. 手牌归位使用了 `_originalCanvasPosition`（根 Canvas 坐标）+ `SetParent(..., true)`（用 `worldPositionStays=true` 做坐标换算）的间接路径，容易因坐标系转换引入精度误差。应改为直接计算手牌容器内坐标并赋值
3. 游戏流程中仍有三处触发全量重建：`HandleGameStart`→`ShowGamePanel`→`InitializeHandCards`（手牌容器空时重建）、对手回合结束时 `HandleStateUpdate` 手牌被错误重建、以及 `HandleTurnStart` 可能触发重建
4. `LandingSequence` 在卡牌飞到中央后 Destroy 原卡 + Instantiate 新展示卡，该机制纯属浪费，应直接复用拖出的卡牌实体
5. 需要两个中央横幅提示「你的回合」和「回合结束」，用动画出入

## What Changes

### 1. 选牌卡牌增大
- 卡牌缩放从 0.85x → 1.1x
- `_drawCardContainer` 不再添加 `HorizontalLayoutGroup` 的 child control 标志，用 `childForceExpandWidth/Height=false` 保持原有布局逻辑，仅靠卡牌自身 scale 适配

### 2. 修复归位坐标计算
- `DraggableCard.ReturnToOriginalPosition` 中移除 `_originalCanvasPosition`（根 Canvas 坐标）作为归位目标
- 改为：归位动画结束后直接 `SetParent(originalParent, false)` + `anchoredPosition = HomePosition` + `localScale = RestingScale`
- 根因修复：不再依赖 `SetParent(..., worldPositionStays=true)` 的坐标系隐式转换，直接用手牌容器本地坐标赋值

### 3. 彻底杜绝全量重建
- `ShowGamePanel` 中删除 `InitializeHandCards` 的条件调用
- 改为 `ShowGamePanel` 仅负责文本刷新和面板显隐
- 手牌初始化移至 `HandleTurnStart` 首次收到时显式调用一次
- 新增 `_handCardsInitialized` 布尔标记防止重复初始化
- `HandleStateUpdate` 不再能间接触发重建
- `HandleResolve` 中手牌不被触碰

### 4. 卡牌实体复用 — 拖出卡即展示卡
- `LandingSequence` 删除 `Destroy(card.gameObject); ShowCardInCenter(cardId);`
- 改为：`cardRect.SetParent(_centerCardArea, false)` → 缩放到展示大小 → `localPosition = Vector3.zero`
- 拖出的卡牌直接成为中央展示卡，后续 `ClearCenterCard` 正常销毁
- `ShowCardInCenter` 方法保留但仅用于 `HandleConfirmRequest` 等非拖拽场景

### 5. 中央横幅提示
- `GameController` 新增两个 `[SerializeField] GameObject`：
  - `_turnStartBanner` — 回合开始横幅
  - `_turnEndBanner` — 回合结束横幅
- 新增 `ShowTurnBanner(GameObject banner)` 协程：FadeIn → 停留1秒 → FadeOut
- `HandleTurnStart` 中若为自身回合则播放 `_turnStartBanner`
- `OnEndTurnClicked` 发送后 / `HandleStateUpdate` 检测到回合切换后播放 `_turnEndBanner`

## Impact
- Affected specs: `consolidate-card-home-position`（强化归位，`_originalCanvasPosition` 仅作动画起点）、`polish-draw-ui-and-state-refresh`（彻底杜绝重建）
- Affected code:
  - `Assets/Scripts/Client/GameController.cs` — `ShowDrawPanel`、`ShowGamePanel`、`LandingSequence`、`HandleTurnStart`、`HandleGameStart`、新增 banner 逻辑
  - `Assets/Scripts/Client/DraggableCard.cs` — `ReturnToOriginalPosition`

## ADDED Requirements

### Requirement: 选牌卡牌匹配容器尺寸
选牌卡牌 SHALL 缩放至与容器视觉匹配，不溢出也不缩太小。

#### Scenario: 选牌面板
- **WHEN** 初始选牌面板显示 8 张卡牌
- **THEN** 卡牌以 1.1x 缩放显示
- **AND** 确认按钮不被遮挡

### Requirement: 归位坐标直算
`DraggableCard.ReturnToOriginalPosition` SHALL 在归位结束后直接用 `HomePosition` 赋值 `anchoredPosition`，不依赖 `SetParent(worldPositionStays=true)` 的坐标系隐式转换。

#### Scenario: 拖拽归位
- **WHEN** 玩家拖拽卡牌后释放（未放入中央区域）
- **THEN** 返回动画结束后 `SetParent(originalParent, false)` + `anchoredPosition = HomePosition`
- **AND** 位置无累计漂移

### Requirement: 全场无全量重建
系统 SHALL 在任何状态刷新、回合切换、结算事件中永不触发手牌的全量 Destroy + Instantiate。

#### Scenario: 对手回合结算后状态刷新
- **WHEN** 对手出牌结算，`HandleResolve` → `ShowGamePanel`
- **THEN** 仅更新计分板文本
- **AND** 我方手牌 GameObject 不增不减（已打出的牌由 `LandingSequence` 自行销毁）

#### Scenario: 新回合开始
- **WHEN** 收到 `HandleTurnStart`
- **THEN** 若 `_handCardsInitialized` 为 false，调用一次 `InitializeHandCards` 并标记为 true
- **AND** 此后永不调用 `InitializeHandCards`
- **AND** 仅刷新文本（回合指示、分数等）

### Requirement: 拖出卡牌实体复用
系统 SHALL 将玩家从手牌拖出到中央区域的卡牌直接作为展示卡使用，不再销毁后 Instantiate 新卡。

#### Scenario: 出牌落地
- **WHEN** 玩家拖拽手牌到中央区域
- **THEN** `LandingSequence` 将卡牌飞动画到中央
- **AND** 动画结束后 `card.SetParent(_centerCardArea, false)` + `localPosition = Vector3.zero`
- **AND** 不执行 Destroy + Instantiate 新卡

### Requirement: 回合横幅动画提示
系统 SHALL 在回合开始和结束时播放中央横幅动画。

#### Scenario: 自身回合开始
- **WHEN** 服务器通知自身回合开始（`HandleTurnStart` 中 `isMyTurn == true`）
- **THEN** `_turnStartBanner` FadeIn → 停留1秒 → FadeOut

#### Scenario: 回合结束
- **WHEN** 玩家点击回合结束按钮 / 服务器通知回合切换
- **THEN** `_turnEndBanner` FadeIn → 停留1秒 → FadeOut

## MODIFIED Requirements

无

## REMOVED Requirements

无
