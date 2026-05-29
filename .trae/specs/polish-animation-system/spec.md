# 动画系统完善 Spec

## Why
客户端动画系统经过 `smooth-game-flow`（实体复用/归位/横幅）和 `fix-game-animation-flow`（出牌→反制→结算流程）两轮改造后，核心流程已完备。但 `check-animation-protection` 审查发现的 14 个保护缺口（null 检查缺失、协程引用未清理、OnDisable 状态泄漏等）尚未修复，同时仍缺少多项体验性动画（普通可出牌视觉指示、初始手牌入场动画、特殊卡牌特效等）。需要系统性地补齐这些短板。

## What Changes

### 一、动画保护加固（源自 check-animation-protection 审查报告）
- UIAnimationHelper 8 个静态方法添加 null 参数守卫（FadeIn、FadeOut、FadeInPanel、FadeOutPanel、ScalePopIn、ScalePopOut、ExpandPanel、FadePageIn）
- GameController.OnDisable 补全协程清理（_healthBarCoroutine、_centerFadeCoroutine、_gamePanelFadeCoroutine、_drawAnimCoroutine、_discardUIUpdateCoroutine、_theWorldOverlayCoroutine）
- HoverableCard 新增 OnDisable 重置悬停状态（`_isHovered`、`_previewShown`、`_previewTimer`、`HoverPaused`）
- HandCardArranger.ArrangeSequence 中途取消时恢复卡牌 floating/hover 状态并重置位置
- DraggableCard.PickupAnimation/ReturnToOriginalPosition 增加存活检查和超时保护
- DraggableCard.ReturnToOriginalPosition 增加 `_originalParent` 销毁检查
- TransitionOverlay 新增 OnDestroy 清理
- StartPageController/LobbyController 新增动画协程清理

### 二、缺失体验动画
- 普通可出牌卡牌增加「可打出」视觉发光（非 Cancel/Instant 关键词的常规卡牌点亮边框）
- 游戏开始/首次同步手牌时播放卡牌入场动画（从抽牌堆飞入，而非瞬间出现）
- 卡牌翻面动画（对手出牌揭示、Reveal 公开手牌时播放旋转翻面效果）
- 高伤害（>=5）打出时触发加重屏幕震动 + 红色闪屏
- 抽牌堆/弃牌堆视觉区分（弃牌动画飞向独立弃牌堆区域，与抽牌堆不共用 `_drawPileArea`）

### 三、动画风格统一
- AnimateCardToDiscardPile 统一使用 EaseOutCubic 缓动（当前为线性 Lerp，与其他飞行动画不一致）
- AnimateCardToDiscardPile 移除未使用的 handIndex 参数

### 四、全流程联调测试（承接 fix-game-animation-flow Task 12）
- 验证无反制全流程
- 验证有反制全流程
- 验证抉择牌流程
- 验证多轮出牌后回合切换

## Impact
- Affected specs: `check-animation-protection`（执行修复建议）、`fix-game-animation-flow`（执行联调测试）、`smooth-game-flow`（强化归位稳定性）
- Affected code:
  - `Assets/Scripts/Common/UIAnimationHelper.cs` — 添加 null 参数守卫
  - `Assets/Scripts/Client/GameController.cs` — OnDisable 协程清理、入场动画、翻面动画、视觉发光、高伤害特效、抽牌/弃牌堆区分
  - `Assets/Scripts/Client/DraggableCard.cs` — 存活检查、超时保护、父节点检查
  - `Assets/Scripts/Client/HoverableCard.cs` — 新增 OnDisable
  - `Assets/Scripts/Client/HandCardArranger.cs` — 取消时的状态恢复
  - `Assets/Scripts/Common/TransitionOverlay.cs` — 新增 OnDestroy
  - `Assets/Scripts/Network/StartPageController.cs` — 动画协程清理
  - `Assets/Scripts/Network/LobbyController.cs` — 动画协程清理

## ADDED Requirements

### Requirement: UIAnimationHelper null 参数保护
UIAnimationHelper 中所有接受引用类型参数的静态方法 SHALL 在方法入口检查参数是否为 null，若为 null 则直接 yield break 而非抛出 NullReferenceException。

#### Scenario: 传入 null 参数
- **GIVEN** 调用方传入已销毁或未赋值的 CanvasGroup/RectTransform/GameObject
- **WHEN** 方法执行到首次访问该参数之前
- **THEN** 方法 yield break，不抛出异常

### Requirement: GameController 协程全量清理
GameController.OnDisable SHALL 停止所有已启动的动画协程（_healthBarCoroutine、_centerFadeCoroutine、_gamePanelFadeCoroutine、_drawAnimCoroutine、_discardUIUpdateCoroutine、_theWorldOverlayCoroutine）。

#### Scenario: 对象禁用时清理
- **WHEN** GameController 被禁用或场景切换
- **THEN** 所有动画协程被停止，对应的引用置 null
- **AND** TheWorld 覆盖 Canvas（如有）被销毁

### Requirement: HoverableCard 禁用时状态重置
HoverableCard.OnDisable SHALL 重置 `_isHovered`、`_previewShown`、`_previewTimer` 和 `HoverPaused` 到初始状态。

#### Scenario: 卡牌在悬停期间被禁用
- **GIVEN** 玩家鼠标悬停在卡牌上，`_isHovered=true`
- **WHEN** 卡牌因 ArrangeCards 被 SetActive(false)
- **THEN** 重新启用后卡牌不卡在悬停状态

### Requirement: HandCardArranger 取消时状态恢复
ArrangeSequence 在中途被 CancelArrange 停止时，SHALL 恢复所有卡牌的 floating/hover 状态，并将位置重置到 HomePosition。

#### Scenario: 快速连续排列
- **GIVEN** ArrangeSequence 正在循环中移动卡牌
- **WHEN** 外部调用 CancelArrange
- **THEN** 已暂停的 floating/hover 恢复
- **AND** 未完成移动的卡牌位置重置到 HomePosition

### Requirement: DraggableCard 动画存活检查
PickupAnimation 和 ReturnToOriginalPosition SHALL 在每帧循环中检查 `this` 或 `gameObject` 是否仍然有效，若无效则 yield break。

#### Scenario: 卡牌在动画中被销毁
- **GIVEN** 卡牌的拾取或归位动画正在播放
- **WHEN** 卡牌因结算或弃牌被 Destroy
- **THEN** 动画协程安全退出，不抛出 MissingReferenceException

### Requirement: ReturnToOriginalPosition 父节点销毁检查
ReturnToOriginalPosition SHALL 在 `SetParent(_originalParent)` 之前检查 `_originalParent` 是否仍然有效，若无效则直接 Destroy 自身并退出。

#### Scenario: 手牌容器被清空后归位
- **GIVEN** 卡牌正在飞回原位
- **WHEN** 原始父节点（handCardContainer）在动画期间被清空
- **THEN** 卡牌被安全销毁，不产生异常

### Requirement: TransitionOverlay 生命周期清理
TransitionOverlay SHALL 在 OnDestroy 中停止 TransitionRoutine 协程。

#### Scenario: 场景切换时过渡动画仍在播放
- **WHEN** 场景切换导致 TransitionOverlay 被销毁
- **THEN** 正在播放的过渡协程被停止，不访问已销毁的组件

### Requirement: StartPage/Lobby 动画协程清理
StartPageController 和 LobbyController 的 OnDestroy/OnDisable SHALL 停止各自持有的动画协程（_settingsCoroutine、_moreOptionsCoroutine、_statusCoroutine）。

### Requirement: 普通可出牌卡牌视觉发光
系统 SHALL 在玩家回合内、playCount>0 时，为无特殊关键词（非 Cancel/Instant）但可正常打出的手牌显示可打出边框发光效果。

#### Scenario: 自身回合内手牌点亮
- **GIVEN** 当前是自身回合，phase=Playing，playCount>0
- **WHEN** 手牌排列完成
- **THEN** 所有可打出的手牌显示通用可打出发光（如低亮度金色边框呼吸灯）
- **AND** Cancel/Instant 卡牌保持其原有的绿色/蓝色特殊发光

### Requirement: 初始手牌入场动画
系统 SHALL 在游戏开始时或首次同步手牌时播放卡牌从抽牌堆飞入的入场动画。

#### Scenario: 游戏开始手牌入场
- **GIVEN** 收到 HandleGameStart 或首次 HandleTurnStart 且手牌容器为空
- **WHEN** 需要初始化手牌
- **THEN** 逐张卡牌播放从 _drawPileArea 飞入手牌容器的动画
- **AND** 每张卡牌之间有短延迟（如 0.1 秒间隔）形成连续抽牌感

### Requirement: 卡牌翻面动画
对手出牌揭示和 Reveal 公开手牌 SHALL 播放 Y 轴旋转翻面动画，而非直接切换图片。

#### Scenario: 对手出牌翻面
- **GIVEN** 对手卡背已飞入展示区
- **WHEN** 卡背到达展示区后
- **THEN** 播放 0.25 秒 Y 轴旋转 180 度翻面动画
- **AND** 翻面后显示牌面正面
- **AND** 视觉效果为：先缩窄至 Y=0（90 度），再展开至正常（换为正面图片）

### Requirement: 高伤害加重屏幕震动
系统 SHALL 在单次打出的最大伤害 >=5 时，在现有震动基础上增加震动强度和持续时间，并附加红色闪屏。

#### Scenario: 单卡造成高伤害
- **GIVEN** 结算中单卡最大伤害 >= 5
- **WHEN** ShakeScreen 被调用
- **THEN** 震动强度从 6f 增加到 12f，持续时间从 0.15s 增加到 0.3s
- **AND** 屏幕短暂闪现红色覆盖层（0.2s alpha 0→0.3→0）

### Requirement: 抽牌堆与弃牌堆视觉区分
系统 SHALL 拥有独立的弃牌堆区域，弃牌动画飞向弃牌堆而非与抽牌堆共用 `_drawPileArea`。

#### Scenario: 卡牌弃牌动画
- **WHEN** 玩家选择弃牌并确认
- **THEN** 弃牌飞向独立的弃牌堆区域（如 `_discardPileArea`）
- **AND** 弃牌堆和抽牌堆在视觉上分开显示

### Requirement: AnimateCardToDiscardPile 动画风格统一
AnimateCardToDiscardPile SHALL 使用 UIAnimationHelper.EaseOutCubic 缓动（与其他飞行动画一致），并移除未使用的 handIndex 参数。

## MODIFIED Requirements

无

## REMOVED Requirements

无
