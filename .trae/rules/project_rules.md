# 项目规则与踩坑记录

> **本文件由 `.trae/skills/ugame-rules/SKILL.md` 自动触发加载。**
> 每次新对话中，Skill 系统会自动匹配并加载核心规则。
> 本文件为详细版，记录所有历史踩坑、架构约定和代码模式，防止重复犯错。
>
> 如果你在新对话中发现规则未被加载，请确认 `.trae/skills/ugame-rules/SKILL.md` 存在。

---

## 项目概述

- **类型**：Unity 2022.3.62f3c1 联网双人对战卡牌游戏
- **架构**：Client-Server，TCP 长连接，`\n` 分隔的 JSON 消息
- **代码目录**：`Assets/Scripts/Client/` | `Server/` | `Common/` | `Network/`
- **关键文件**：
  - 服务端：`GameLogic.cs` (~177KB)、`GameManager.cs`、`CardLibrary.cs`、`GameCard.cs`、`BuffSystem.cs`、`EnhanceSystem.cs`
  - 客户端：`GameController.cs` (~249KB)、`GameClientData.cs`
  - 共享：`GameDataTransferObjects.cs`、`NetworkMessage.cs`、`UIHelper.cs`、`UIAnimationHelper.cs`
- **Spec 文档**：`.trae/specs/` 下有 34 个已完成功能的 spec（Why / What Changes / Impact / Requirements 格式）

---

## 一、数据类型与集合（极易踩坑！）

### 🔴 禁止用 `HashSet<int>` 存储手牌 ID —— 牌库允许重复 ID
> 详细参见 [fix-hand-card-ids spec](.trae/specs/fix-hand-card-ids/spec.md)

- 牌库中有 6 张 cardId=1 的"欧拉"，HashSet 自动去重后 5 张牌只显示 4 张
- **手牌/牌库等允许重复 ID 的集合必须用 `List<int>`**
- 删除同 ID 卡牌时必须按**位置索引**删除，不能按 cardId 删除

### 🔴 `Vector2` 的 `default` 值是 `(0,0)`，不能用作"未初始化"检测
> 详细参见 [fix-upward-drift spec](.trae/specs/fix-upward-drift/spec.md)

- 居中卡牌的 HomePosition 恰好也是 `(0,0)`
- **禁止用 `!= default(Vector2)` 判断是否已初始化**，必须用单独的 `bool` 标记

### 🟡 数据模型构造函数中必须初始化空集合
> 详细参见 [simplify-code spec](.trae/specs/simplify-code/spec.md)

- `GamePlayerState` 等数据模型类中，`handCardIds`、`fieldCardIds` 等集合字段在构造函数中初始化为空列表
- 消除业务代码中到处写 `?? new List<T>()` 的防御式代码

---

## 二、坐标系统与位置管理（极易踩坑！）

### 🔴 `DraggableCard.HomePosition` 是唯一权威归位位置
> 详细参见 [consolidate-card-home-position spec](.trae/specs/consolidate-card-home-position/spec.md)

- 只有 `HandCardArranger` 在排列完成时写入 HomePosition
- 所有其他组件（FloatingCard、HoverableCard）都从 HomePosition 读取，不得维护自己的位置副本
- **禁止存在多套独立位置记录**（如 `_originalCanvasPosition`、`_restPosition`、`_baseAnchoredPosition` 各自独立）

### 🔴 归位坐标必须直算，不能依赖 `SetParent(worldPositionStays=true)` 隐式转换
> 详细参见 [smooth-game-flow spec](.trae/specs/smooth-game-flow/spec.md)

- `SetParent(..., worldPositionStays=true)` 做坐标系隐式转换容易因精度误差引入累计偏差
- **正确做法**：`SetParent(originalParent, false)` + 直接赋值 `anchoredPosition = HomePosition`

### 🔴 记录拖拽原始位置时必须排除浮动偏移
> 详细参见 [fix-card-drag-snap-back spec](.trae/specs/fix-card-drag-snap-back/spec.md)

- FloatingCard 的正弦浮动偏移（±1.5px）会被 `WorldToScreenPoint` 一起记录
- HoverableCard 的 hover 上移（15px）也会污染位置
- **必须从 HomePosition（静止位置）转换，而非从当前 RectTransform 坐标**

### 🟡 拖拽中/归还中的卡牌不参与 HandCardArranger 排列
- 排列时跳过正在拖拽的卡牌，其 HomePosition 不被覆盖

---

## 三、拖拽权限与控制

### 🔴 拖拽权限必须两级控制：全局 `DropAllowed` + 卡片级 `CanDragCard(handIndex)`
> 详细参见 [strict-drag-gating spec](.trae/specs/strict-drag-gating/spec.md)

**全局允许条件**（必须全部满足）：
```csharp
DraggableCard.DropAllowed =
    (phase == Playing && isMyTurn && playCount > 0 && handCardIds.Count > 0)
    || (phase == WaitingConfirm && _canRespond);
```
- **注意**：必须检查 `playCount > 0` 和 `handCardIds.Count > 0`，不能只检查 `phase == Playing && isMyTurn`

**卡片级条件**（仅在全局允许时生效）：
- Playing 阶段 → 所有手牌可拖拽
- WaitingConfirm 阶段 → 仅 `keyword == Response` 的手牌可拖拽

### 🔴 `_canRespond` 仅对防守方生效，出牌方必须为 false
- 服务器广播 ConfirmRequestDTO 时 `canRespond` 同时发给双方
- `HandleConfirmRequest` 中：防守方 `_canRespond = info.canRespond`，出牌方 `_canRespond = false`

### 🔴 `OnBeginDrag` 必须有权限检查，不满足时直接 return
- 不可拖拽的卡牌：不启动拾取动画、不暂停浮动、不改变 blocksRaycasts
- 但仍然触发 hover 上移（通过 `HoverableCard` 独立的 `Update()` 轮询）

### 🟡 `_playRequestPending` 防止重复发送请求
- 出牌/确认时设为 true，状态刷新/回合开始时重置为 false
- `DropAllowed` 检查此项，true 时强制不可拖拽

---

## 四、动画协程保护（极易踩坑！）

### 🔴 每个协程必须有引用管理：先停旧后启新
```csharp
if (_returnCoroutine != null) StopCoroutine(_returnCoroutine);
_returnCoroutine = StartCoroutine(ReturnToOriginalPosition());
```
- **反例**：直接 `StartCoroutine` 不保存引用
- **反例**：用 `StopAllCoroutines` 粗粒度停止（会误杀同 GameObject 上的其他协程）

### 🔴 动画必须有状态守卫防止并行
- 使用 `_isAnimating` / `_isReturning` / `Paused` 等布尔标记
- 进入动画时设为 true，退出时设为 false
- 进入前检查标记，如果已在动画中则跳过

### 🔴 所有接受引用类型参数的静态动画方法必须有 null 检查
> 详细参见 [polish-animation-system spec](.trae/specs/polish-animation-system/spec.md)

- `UIAnimationHelper` 中 `FadeIn`、`FadeOut`、`ScalePopIn` 等方法的入口：`if (param == null) yield break;`

### 🔴 `OnDisable` / `OnDestroy` 必须清理所有协程和重置状态
> 详细参见 [check-animation-protection spec](.trae/specs/check-animation-protection/spec.md)

- GameController.OnDisable：停止 `_healthBarCoroutine`、`_centerFadeCoroutine`、`_gamePanelFadeCoroutine`、`_drawAnimCoroutine`、`_discardUIUpdateCoroutine`、`_theWorldOverlayCoroutine`
- HoverableCard.OnDisable：重置 `_isHovered`、`_previewShown`、`_previewTimer`、`HoverPaused`

### 🔴 动画协程中每帧检查 `this` / `gameObject` 是否仍然有效
```csharp
while (...) {
    if (this == null || gameObject == null) yield break;
    // ...
}
```

### 🟡 FloatingCard 在拖拽/排列时必须暂停
- 拖拽开始 → `Paused = true`
- 拖拽结束/归还完成 → `Paused = false` + `ResetBasePosition()`
- 排列时所有卡牌暂停，完成后恢复

---

## 五、状态清理与生命周期

### 🔴 "再来一局"必须完全清理客户端状态
> 详细参见 [check-game-end-cleanup spec](.trae/specs/check-game-end-cleanup/spec.md)

- 清理行为等价于 ReturnToLobby 的客户端清理（设 null、清空集合、重置标志、销毁 GameObjects、隐藏面板），但不发送 LeaveRoom
- **反例**：仅隐藏结束面板 + 发送 RequestGameStart，不清除旧状态

### 🔴 手牌 GameObject 整局只初始化一次，后续走增删
> 详细参见 [polish-draw-ui-and-state-refresh spec](.trae/specs/polish-draw-ui-and-state-refresh/spec.md) 和 [smooth-game-flow spec](.trae/specs/smooth-game-flow/spec.md)

- `InitializeHandCards` 仅在游戏开始时调用一次（用 `_handCardsInitialized` 标记守卫）
- 后续通过 `AddCardToHand` / `RemoveCardFromHand` + `ArrangeCards` 完成增删
- **反例**：每次状态刷新走 `ShowGamePanel` → `BuildHandCards` 全量 Destroy + Instantiate（导致视觉闪烁）

### 🔴 `ReconcileHandWithServer` —— 以服务端数据为准
- `HandleResolve` 后以服务端 `handCardIds` 为准重建客户端手牌显示
- 防止客户端与服务端手牌状态不一致

### 🟡 事件订阅/取消订阅生命周期
- `OnEnable()` 订阅所有事件
- `OnDisable()` 取消所有订阅并清理静态状态（`DragAllowed`、`CanDragCard` 等）

---

## 六、客户端-服务端通信

### 🔴 对手手牌 ID 绝对不可泄露到客户端
> 详细参见 [fix-network-communication spec](.trae/specs/fix-network-communication/spec.md)

- `PlayerStateToData()` 中对手的 `handCardIds` 必须设为空列表，仅传 `handCardCount`

### 🔴 TCP 写入必须线程安全
- 多线程并发写入 `NetworkStream` 会导致 JSON 数据混叠
- `Send()` 方法必须加线程安全锁

### 🔴 关键游戏消息必须有 ACK + 重试机制
- `SendTracked` 分配递增序号 `seq`
- 服务端处理成功后回复 `ack`（含相同 `seq`）
- 超时 3 秒自动重试（最多 2 次）
- 服务端用 `_processedSeqs` 去重

### 🔴 `_processedSeqs` 需定期清理
> 详细参见 [fix-server-performance-degradation spec](.trae/specs/fix-server-performance-degradation/spec.md)

- 每个玩家回合切换时清理旧条目，只保留最近 100 个序号

### 🟡 服务端序列化需精简以减少 GC 压力
- 非当前玩家的手牌只传数量不传 ID
- 非当前玩家的弃牌堆也只传计数不传 ID 列表
- `GetCardById` 用字典代替线性查找（O(1)）

---

## 七、代码架构

### 🔴 消除并行 DTO 定义 —— 客户端和服务端共享 DTO
> 详细参见 [simplify-code-v2 spec](.trae/specs/simplify-code-v2/spec.md)

- 所有共享数据结构定义在 `GameDataTransferObjects.cs`
- **禁止**客户端和服务端各自定义相同结构的 DTO

### 🔴 守卫提取模式
- `TryGetGame`：消除重复的 `lock { _games.TryGetValue }` 模式
- `RequireLoggedInAndInRoom`：消除重复的 `if (!connection.IsLoggedIn || !connection.HasRoomId) return;`

### 🔴 共享工具方法提取到公共 Helper
- `UIHelper`：`EnsureCanvasScaler(Canvas)`、`EnsureGraphicRaycaster(Canvas)`、`GetOrAddCanvasGroup(GameObject)`
- `UIAnimationHelper`：`FadeIn()`、`FadeOut()`、`ScalePopIn()`、`ExpandPanel()`、`FadePageIn()`、`ShowTempText()`
- `CardEffectHelper`：`GetEffectDisplayName(key)` / `ApplyEffect(key, value, stats)`
- `NetworkStreamReader`：TCP 接收循环统一

### 🔴 表驱动消息分发替代大型 switch
- `ProcessMessage` 改为 `_messageHandlers[msg.type](msg)` 字典映射

### 🔴 `FindObjectOfType` 替换为 `[SerializeField]` 序列化引用
- 页面间跳转不用 `FindObjectOfType<StartPageController>()`，改用 Inspector 序列化引用

---

## 八、卡牌系统逻辑

### 🔴 伤害计分规则：只加攻击方得分，不减对手得分
> 详细参见 [fix-damage-score-and-drum spec](.trae/specs/fix-damage-score-and-drum/spec.md)

- 造成伤害时**只增加攻击方得分**，不减少对手得分
- `damageTakenThisTurn`（用于强化条件判定）仍正常记录

### 🔴 Buff 必须按卡牌实际伤害类型过滤
- 擂响战鼓的 `physicalDamageDealtBonus` 仅在卡牌本身 `stats.physicalDamage > 0` 时才附加
- 不能给任意类型伤害都附加物理伤害 bonus

### 🔴 抉择（Choice）卡牌完整流程
```
玩家打出 Choice 卡牌 → ResolveCard 检测 Choice 关键字
→ GamePhase.ChoicePending
→ GameManager.SendChoiceRequest 发送选项到客户端
→ Client.OnChoiceRequest 触发事件
→ GameController.HandleChoiceRequest 显示抉择面板
→ 玩家点击选项 → SelectChoice(index)
→ GameManager.HandleChoiceSelect → GameLogic.ResolveChoice
→ 执行选项效果 → ExecuteCardResolution → 发送结果
```

### 🔴 服务端 nullified 状态必须在 ResolveChoice 中重新检查
- `ResolveCard` 中设置的 `nullified` 状态在进入 `ChoicePending` 时未持久化
- `ResolveChoice` 内需重新调用 `IsCardDisabledByField`

### 🔴 写卡牌效果前必须先搜索已有同类实现
> 详细参见 [fix-three-card-bugs spec](.trae/specs/fix-three-card-bugs/spec.md)

- 项目中有多种实现同一效果的方式（如护盾有 `grantBuffs` 和 `effects key="shield"` 两种），不是每种都生效
- **在写新卡或修卡之前，先用 `Grep` 搜索已有卡牌的实现模式**，确保与新卡保持一致
- 例如：护盾统一用 `grantBuffs: [BuffDefs.CreateShield(N)]`，不要用 `effects: [{ key: "shield", … }]`
- **反例**：听风之盾 (cardId=131) 最初用了 `effects key="shield"`，而其他 7 张护盾卡全部用了 `grantBuffs` → `stats.shield` 无人消费，护盾从未生效

### 🟡 `stats.*` 各字段消费路径速查（防止多路径混淆）
> 审计日期：2026-06-21

`ApplyFromCard` 将 `effects` 中的 key 设置到 `GameStats` 对应字段。每个字段有不同的消费路径，**不是每个字段都被消费**：

| stats 字段 | effects key | 消费位置 | 消费方式 |
|-----------|------------|---------|---------|
| `physicalDamage` | `KEY_PHYSICAL_DAMAGE` | `TotalOffensiveValue()` → `opponent.hp -= scoreGain` | ✅ 正常 |
| `magicDamage` | `KEY_MAGIC_DAMAGE` | `TotalOffensiveValue()` → `opponent.hp -= scoreGain` | ✅ 正常 |
| `trueDamage` | `KEY_TRUE_DAMAGE` | `TotalOffensiveValue()` → `opponent.hp -= scoreGain` | ✅ 正常 |
| `hpLoss` | `KEY_HP_LOSS` | `TotalOffensiveValue()` → `opponent.hp -= scoreGain` | ✅ 正常 |
| `heal` | `KEY_HEAL` | `HealPlayer(attacker, stats.heal)` | ✅ 正常 |
| `poison` | `KEY_POISON` | Buff 系统间接处理 | ⚠️ 不直接消费，走 grantBuffs |
| **`shield`** | `KEY_SHIELD` | 无（已修复：转调 `AddShieldToPlayer`） | ✅ 已修复 |

- **结论**：除 shield 外，所有 `effects key` 都有正确的消费管线。**护盾是唯一例外**。
- **最佳实践**：护盾统一用 `grantBuffs: [CreateShield(N)]`；其他 effects key 可放心在 `effects` 中使用。

---

## 九、UI 布局

### 🔴 动态生成按钮的容器必须有 LayoutGroup
> 详细参见 [fix-choice-options-layout spec](.trae/specs/fix-choice-options-layout/spec.md)

- 动态内容的容器在 `SetupContainers()` 中必须添加 `VerticalLayoutGroup`
- **反例**：所有按钮使用相同的默认锚点 (0,0)，全部重叠在一起

### 🔴 Canvas Scaler 统一配置
- `referenceResolution = (1920, 1080)`，`screenMatchMode = MatchWidthOrHeight`，`matchWidthOrHeight = 1.0`

### 🟡 Card prefab 必须有 TMP_Text 回退节点
- 精灵缺失时自动显示卡牌名称文本

---

## 十、回合与卡牌展示

### 🔴 回合结束按钮必须复刻服务端判定条件
```csharp
bool CanEndTurn() => phase == Playing && isMyTurn && (playCount <= 0 || handCount <= 0);
```
- 客户端按钮状态必须与服务端一致，否则玩家点击后服务端拒绝造成视觉混乱

### 🔴 `ShowCardInCenter` 多次调用导致 alpha 竞争
> 详细参见 [fix-play-card-center-flash spec](.trae/specs/fix-play-card-center-flash/spec.md)

- 启动新 fade-in 前先停止旧的协程
- Playing 路径中不调用 ShowCardInCenter，仅由 HandleConfirmRequest 负责中央展示

### 🟡 拖出卡牌直接复用为展示卡，不销毁重建
- `LandingSequence` 中 `card.SetParent(_centerCardArea, false)` → 缩放到展示大小
- **反例**：Destroy + Instantiate 重建展示卡

---

## 十一、回合转换时序（EndTurnSequence）

> 详细参见 [game-flow-timeline spec](.trae/specs/game-flow-timeline/spec.md)

### 🔴 EndTurnSequence 的 6 个 Phase 顺序不可变更
```
Phase 1: 结束回合效果 (ExecuteEndTurnSequence)
Phase 2: SwitchTurnBasic (切换回合 + 局势推进检查)
Phase 3: 局势选牌 (SituationDraw，仅当局势变化时) ← 选牌在回合之间
Phase 4: TurnBanner + BannerAck                   ← 横幅属于回合开始
Phase 5: 回合开始效果 (ExecuteTurnStartSequence)
Phase 6: PostEndTurnCoroutine → SendTurnStart + SendActionRequest
```
- **SituationDraw 必须在 TurnBanner 之前**：选牌发生在回合之间，不属于任何一方的回合
- **TurnBanner 属于回合开始部分**：提示"轮到 XXX 的回合"，应在选牌之后
- **AI 路径 `AIEndTurnSequence` 必须保持相同 Phase 顺序**
- **反例**：SituationDraw 放在 PostEndTurnCoroutine 中（在回合开始效果之后），导致选牌发生在新回合已开始之后

### 🔴 PostEndTurnCoroutine 只负责收尾，不处理游戏逻辑
- `SendTurnStart` + `SendActionRequestToTurnPlayer` + 清理临时状态
- **禁止**在 PostEndTurnCoroutine 中处理 SituationDraw 或其他游戏阶段逻辑

### 🟡 服务端协程必须用 SafeRun 包装
```csharp
private void HandleEndTurn(int connectionId, ...)
{
    ...
    StartCoroutine(SafeRun(EndTurnSequence(...), OnEndTurnSequenceError));
}
```
- `SafeRun` 捕获协程异常后通过回调上报，避免整个游戏流程卡死
- **反例**：直接 `StartCoroutine(EndTurnSequence(...))`，异常导致协程静默终止，游戏永久卡住

### 🟡 WaitUntilWithTimeout 替代裸 WaitUntil
```csharp
yield return WaitUntilWithTimeout(() => condition, 15f, "label");
```
- 超时后打印错误日志并继续执行，防止永久挂起
- **反例**：`yield return new WaitUntil(() => condition)`，条件永远不满足时游戏永久卡住

---

## 十二、EffectStep 同步机制（回合中间效果）

### 🔴 服务端 EffectStep 循环模式
```csharp
foreach (var step in GameLogic.ExecuteXxxSequence(state, playerId))
{
    if (step.isDivination) { SendDivinationRequest(...); yield return WaitUntilWithTimeout(...); }
    else { SendEffectStep(state, step); yield return WaitUntilWithTimeout(...); }
    if (!TryGetGame(roomId, out state) || state.phase == GamePhase.Ended) break;
}
```
- 每个 step 单独广播给双方，等待双方 EffectComplete 后再发下一个
- `SendEffectStep` 内部重置 `effectStepCompleteFromPlayerA/B = false`
- AI 玩家通过 `AIPlayer.OnEffectStep` → `AIEffectComplete` 立即确认

### 🔴 客户端 EffectStep 动画必须用 try/finally 保证发送 EffectComplete
```csharp
private IEnumerator PlayEffectStepAnimation(EffectStepInfo step)
{
    try { /* 播放动画 */ }
    finally { _client.SendEffectComplete(); }
}
```
- **反例**：动画中途异常 → 永不发送 EffectComplete → 服务端 15s 超时 → 整个回合卡顿

### 🔴 客户端 EffectStep 动画必须等待抽牌动画完成
```csharp
ReconcileHandWithServer();
if (_initialDrawCoroutine != null) yield return _initialDrawCoroutine;
if (_drawAnimCoroutine != null) yield return _drawAnimCoroutine;
```
- `ReconcileHandWithServer` 启动的抽牌动画是 fire-and-forget，不等待会与 ArrangeCards 冲突
- **反例**：不等待 → 抽牌动画未完成时 ArrangeCards 被调用 → 手牌位置错乱

### 🔴 回合横幅动画必须用 try/finally 保证发送 BannerAck
```csharp
private IEnumerator HandleTurnBannerRoutine(int turnPlayerId)
{
    try { /* 播放横幅动画 */ }
    finally { _client.SendBannerAck(); }
}
```
- **反例**：横幅动画异常 → 永不发送 BannerAck → 服务端 15s 超时

---

## 十三、客户端状态标志与延迟处理

### 🔴 `_deferredStateUpdate` 防止结算期间状态覆盖
- `HandleStateUpdate` 检测到 `_isResolving` 时缓存状态，不立即处理
- `OnResolveFinished` 队列清空时检查并处理缓存
- `HandleTurnStart` 入口清除缓存（TurnStart 已携带最新状态）
- **反例**：结算动画播放中收到 StateUpdate → 立即覆盖 `_currentState` → 结算动画读到错误数据

### 🔴 `_turnStartAnimating` 防止出牌请求干扰动画
- `HandleTurnStartRoutine` 入口设 true，finally 设 false
- `HandlePlayCardRequest` 检测到动画中时设 `_pendingPlayCardRequest = true` 并 return
- `HandleTurnStartRoutine` finally 中检查 `_pendingPlayCardRequest` 并处理
- **反例**：回合开始动画未完成时处理 PlayCardRequest → 解锁拖拽 → 手牌位置混乱

### 🔴 响应卡双结算：HandleResponseAck 发两次 Resolve
```
服务端:
  1. ResolveRespondCard → SendResolveResult(isResponseResolve=true)   — 响应卡结算
  2. ResolveCard → SendResolveResult(isResponseResolve=false)         — 原卡结算
客户端:
  HandleResolve(响应卡): _isResolving=false → 更新 _currentState → 启动协程
  HandleResolve(原卡):   _isResolving=true  → 入队 _pendingResolveQueue
  响应卡协程完成 → OnResolveFinished → 出队原卡 → 启动原卡协程
```
- **两次 Resolve 的旧值来源不同**：响应卡从初始状态采集，原卡从中间状态采集
- **响应方按钮始终显示"确认"文字**，不区分"无法反制"和"可以反制但选择不反制"

### 🟡 MainThreadDispatcher 必须 try/catch 隔离每个 action
```csharp
while (_mainThreadActions.TryDequeue(out var action))
{
    try { action?.Invoke(); }
    catch (Exception ex) { Debug.LogException(ex); }
}
```
- 一个 handler 的异常不能阻断后续消息处理
- **反例**：无 try/catch → 一个异常导致队列中所有后续消息（包括 EffectComplete、BannerAck）永不处理 → 服务端超时

---

## 十四、页面过场（TransitionOverlay）

### 🔴 禁止手动强制 GPU 渲染或预热 Canvas
- **原因**：手动调用 `Camera.Render()`、`Canvas.enabled = false/true`、`TMP_Text.ForceMeshUpdate()` 等"预热"操作会干扰 Unity 渲染管线的自然流程，触发 shader 变体编译、RT 内存分配、GPU pipeline flush 等昂贵操作，反而造成卡顿
- **正确做法**：遮罩盖着时，让 Unity 自然处理渲染：`setupAction` → `yield null`（Unity 自动 Canvas 重建）→ `Canvas.ForceUpdateCanvases()`（确保 CPU 布局完成）→ `WaitForEndOfFrame` × 2（等 GPU 自然完成渲染）→ 淡出
- **反例**：`ForceRenderToRT()`（`UICamera.Render()`）+ `ForceDirtyCanvases()`（`canvas.enabled = false/true`）+ `PrewarmTmpText()`（`ForceMeshUpdate()`）→ 强制同步 GPU 渲染 → 卡顿
- **关键原理**：`yield return null` 已包含 Unity 完整的 Canvas 重建流程（Layout → Graphic rebuild → 提交渲染命令）；`WaitForEndOfFrame` 已等待 GPU 完成。手动干预只会重复触发或干扰这些流程
- **相关文件**：`Assets/Scripts/Common/TransitionOverlay.cs`

### 🔴 过场期间不要做多余操作
- **正确做法**：FadeIn → 切页面 → 等渲染完成 → FadeOut。步骤越少越好
- **反例**：在 FadeIn 和 FadeOut 之间插入 PrewarmTmpText、ForceDirtyCanvases、ForceRenderToRT、stayDuration 等多余步骤
- **相关文件**：`Assets/Scripts/Common/TransitionOverlay.cs`

### 🟡 `System.GC.Collect()` 绝对不能在过渡动画中调用
- **原因**：强制全量垃圾回收导致 ~400ms 冻结
- **正确做法**：让 Unity 增量 GC 自动处理
- **反例**：在 TransitionRoutine 中调用 `GC.Collect()` + `GC.WaitForPendingFinalizers()`

---

## 通用编码陷阱速查表

| 陷阱 | ❌ 错误做法 | ✅ 正确做法 |
|------|------------|-----------|
| HashSet 去重 | 手牌用 `HashSet<int>` | 用 `List<int>`，按位置索引删除 |
| Vector2 默认值检测 | `HomePosition != default` | 用 bool 标记 |
| 状态刷新全量重建 | `BuildHandCards` 全量 Destroy+Instantiate | 一次初始化 + 增量增删 |
| 协程无引用 | `StartCoroutine(...)` 不保存引用 | `_cr = StartCoroutine(...)` + 先停后启 |
| 对象销毁后协程继续 | 无清理 | `OnDisable`/`OnDestroy` 中 StopCoroutine + 重置标志 |
| 静态动画方法无 null 检查 | 直接访问参数属性 | `if (param == null) yield break;` |
| 对手数据泄露 | 传输对手 `handCardIds` | 仅传 `handCardCount` |
| 拖拽权限缺 playCount | 只检查 `phase == Playing` | 同时检查 `playCount > 0 && handCardIds.Count > 0` |
| `_canRespond` 双方生效 | 出牌方也被设为 true | 仅防守方设为 `info.canRespond` |
| choice 容器无 Layout | 按钮全部重叠 | 添加 `VerticalLayoutGroup` |
| 用 effects shield 而非 grantBuffs | `effects: [{key:"shield"}]` 仅设 stats.shield 无人消费 | `grantBuffs: [CreateShield(N)]` 走 ProcessGrantBuffs |
| 写新卡牌不参考已有实现 | 自行选择实现方式，与其他卡不一致 | 先搜索同类卡牌用 `Grep` 确认现有模式，保持一致 |
| effects key 消费路径混淆 | 以为所有 effects key 都自动生效，实则不是 | shield 是唯一例外，其余 key 消费路径见章节八的速查表 |
| SituationDraw 位置错误 | 放在 PostEndTurnCoroutine（回合开始效果之后） | 放在 EndTurnSequence Phase 3（TurnBanner 之前） |
| EffectStep 动画无 try/finally | 动画异常 → 永不发 EffectComplete → 服务端超时 | try { 动画 } finally { SendEffectComplete() } |
| Banner 动画无 try/finally | 动画异常 → 永不发 BannerAck → 服务端超时 | try { 动画 } finally { SendBannerAck() } |
| 裸 WaitUntil 无超时 | 条件不满足 → 游戏永久卡住 | WaitUntilWithTimeout(condition, 15f, "label") |
| 服务端协程无 SafeRun | 异常静默终止 → 游戏永久卡住 | StartCoroutine(SafeRun(...)) |
| 结算期间立即处理 StateUpdate | _currentState 被覆盖 → 结算动画读到错误数据 | _isResolving 时缓存到 _deferredStateUpdate |
| 出牌请求干扰回合开始动画 | 解锁拖拽 → 手牌位置混乱 | _turnStartAnimating 守卫 + _pendingPlayCardRequest 缓存 |
| MainThreadDispatcher 无 try/catch | 一个异常阻断整个消息队列 | 每个 action 独立 try/catch |
| EffectStep 不等抽牌动画 | ArrangeCards 与抽牌动画冲突 → 位置错乱 | yield return _initialDrawCoroutine + _drawAnimCoroutine |
| 过场强制 GPU 预热 | `Camera.Render()` + `canvas.enabled=false/true` + `ForceMeshUpdate()` | yield null + ForceUpdateCanvases + WaitForEndOfFrame × 2 |
| 过场调用 GC.Collect | ~400ms 冻结 | 让 Unity 增量 GC 自动处理 |

---

## 如何添加新规则

当遇到新的坑时，按以下格式在本文件尾部追加：

```markdown
### 🔴/🟡 [标题]
- **原因**：[为什么踩坑]
- **正确做法**：[应该怎么做]
- **反例**：[错误的做法]
- **相关 Spec**：[spec 目录名]
```

🔴 = 极易踩坑，违反会导致严重 bug  
🟡 = 重要约定，违反会引入技术债务
