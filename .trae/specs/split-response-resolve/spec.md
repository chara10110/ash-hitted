# 响应卡双结算拆分

## Why
当前有响应卡时，服务端依次结算响应卡和原卡，但只发送一次结算消息（响应卡的stats + 最终stateJson）。客户端只播放一次结算动画，无法区分响应卡和原卡各自的结算效果，视觉上缺乏层次感。

## What Changes
- **服务端**：有响应时发送两次 `SendResolveResult`，第一次用响应卡的stats，第二次用原卡的stats。新增 `isResponseResolve` 字段标记哪次是响应卡结算。新增防重入保护。
- **客户端**：收到两次结算消息时，依次对各自展示区的卡执行 `HandleResolveSequence`。所有结算相关的状态更新、音效、历史记录全部在协程内部执行，确保时序正确。
- **无响应时不改动**。

## Impact
- Affected code: `GameManager.cs` (HandleResponseAck, AIResponseAck), `GameDataTransferObjects.cs` (ResolveDTO), `GameController.cs` (HandleResolve, HandleResolveSequence, OnResolveFinished)
- 不影响无响应的正常结算流程

---

## 一、服务端时序

### 1.1 HandleResponseAck 完整流程

```
HandleResponseAck(connection, message)
│
├─ 校验 RequireLoggedInAndInRoom / TryGetGame
│
├─ if (state.respondPlayerId > 0)  ← 有响应卡
│   │
│   ├─ ① 防重入保护
│   │   int respondPid = state.respondPlayerId;
│   │   int respondCardId = state.respondCardId;
│   │   state.respondPlayerId = 0;         ← 立即清零，防止重试/重复调用
│   │
│   ├─ ② 查找手牌索引
│   │   for (i = 0; i < handCardIds.Count; i++)
│   │       if (handCardIds[i] == respondCardId) → handIndex = i
│   │
│   ├─ ③ 防御性检查
│   │   if (handIndex < 0) → LogWarning + SendAck + return
│   │   （卡牌已被移除，说明是重复 ack，跳过）
│   │
│   ├─ ④ 结算响应卡
│   │   respondStats = GameLogic.ResolveRespondCard(state, respondPid, handIndex)
│   │   → 移除手牌、计算效果、应用伤害/治疗/Buff、处理特殊卡牌
│   │   → state 被修改（中间状态）
│   │
│   ├─ ⑤ 发送响应卡结算消息
│   │   SendResolveResult(state, respondStats, respondCardId, isResponseResolve: true)
│   │   → ResolveDTO.stats = respondStats（响应卡的效果）
│   │   → ResolveDTO.stateJson = SerializeGameState(state)（中间状态：已结算响应卡，未结算原卡）
│   │
│   ├─ ⑥ 结算原卡
│   │   stats = GameLogic.ResolveCard(state)
│   │   → 如果 responseNullifies=true → nullified=true，原卡效果为0
│   │   → 如果 responseNullifies=false → 正常结算原卡效果
│   │   → state 被修改（最终状态）
│   │
│   └─ ⑦ 发送原卡结算消息
│       SendResolveResult(state, stats, resolvedCardId)
│       → ResolveDTO.stats = stats（原卡的效果）
│       → ResolveDTO.stateJson = SerializeGameState(state)（最终状态）
│       → isResponseResolve = false（默认值）
│
├─ else  ← 无响应卡
│   ├─ stats = GameLogic.ResolveCard(state)
│   ├─ 如果 pendingRevealChoiceActive → SendRevealChoiceRequest + return
│   └─ SendResolveResult(state, stats, resolvedCardId)  ← 只发一次
│
└─ SendAck(connection, message.seq)
```

### 1.2 AIResponseAck 同样修改

与 HandleResponseAck 相同的防重入保护和双重结算逻辑：
- `state.respondPlayerId = 0` 立即清零
- `handIndex < 0` 时 return（不再继续调用 ResolveRespondCard）
- 先发响应卡结算，再发原卡结算

### 1.3 服务端发送顺序

```
时间轴 →
│
├─ SendResolveResult(respondStats, respondCardId, isResponseResolve=true)
│   → stats = 响应卡效果（如看破：shield=1, shieldBlocked=0）
│   → stateJson = 中间状态（响应卡已结算，原卡未结算）
│
└─ SendResolveResult(stats, resolvedCardId, isResponseResolve=false)
    → stats = 原卡效果（如鲁莽：physicalDamage=3, shieldBlocked=1）
    → stateJson = 最终状态（两卡都已结算）
```

**关键点**：两次发送的 `stateJson` 不同。第一次是中间状态，第二次是最终状态。

---

## 二、客户端时序

### 2.1 HandleResolve 完整流程

```
HandleResolve(info: ResolveDTO)
│
├─ ① 重置响应状态
│   _canRespond = false
│   _respondableHandIndices = null
│   _playRequestPending = true
│   RefreshTurnIndicator()
│
├─ ② 采集"旧值"（用于伤害数字动画的差值计算）
│   从 _currentState 读取：
│   - myOldHp, oppOldHp（双方旧HP）
│   - myOldStanceId, oppOldStanceId（双方旧立场）
│   - oldFieldCardId（旧场地卡）
│   - attackerOldHandCount（攻击方旧手牌数）
│   - defenderOldPoison（防守方旧毒层数）
│
├─ ③ 确定展示区卡牌（centerCards）
│   if (info.isResponseResolve)
│       _responseScenarioActive = true
│       responseArea = _lastResolveAttackerIsMe ? _opponentDisplayArea : _myDisplayArea
│       centerCards = GrabDisplayCardsFromArea(responseArea)
│   else if (_responseScenarioActive)
│       originalArea = _lastResolveAttackerIsMe ? _myDisplayArea : _opponentDisplayArea
│       centerCards = GrabDisplayCardsFromArea(originalArea)
│   else
│       centerCards = GrabAllDisplayCards()
│
├─ ④ 投影卡展示
│   if (info.projectionDisplayCardId > 0) → SpawnProjectionDisplayCard → 加入 centerCards
│
├─ ⑤ 隐藏确认按钮
│   _confirmButton.gameObject.SetActive(false)
│
└─ ⑥ 入队或启动协程
    if (_isResolving)
        → 入队 _pendingResolveQueue（不更新 _currentState）
    else
        → _currentState = JsonUtility.FromJson(info.stateJson)  ← 更新状态
        → _isResolving = true
        → StartCoroutine(HandleResolveSequence(...))
```

**关键设计**：
- **第一次 HandleResolve**（响应卡）：`_isResolving=false` → 立即更新 `_currentState` 为中间状态 → 启动协程
- **第二次 HandleResolve**（原卡）：`_isResolving=true` → 入队，**不更新 `_currentState`**
- 第二次的"旧值"从 `_currentState`（中间状态）采集 → 保证差值计算正确
- **音效和历史记录不在 HandleResolve 中执行** → 全部移到 HandleResolveSequence

### 2.2 HandleResolveSequence 完整流程

```
HandleResolveSequence(info, centerCards, myOldStanceId, ...)
│
├─ ① 更新状态（协程内部，与动画绑定）
│   _currentState = JsonUtility.FromJson(info.stateJson)
│   _pendingDiscardCount = info.pendingDiscardCount
│   UpdateRevealedCardsButton()
│
├─ ② 音效（只在协程启动时播放，不是消息到达时）
│   if (info.cardId == 36) → PlaySFX(_theWorldSound) + StartTheWorldEffect()
│   if (info.cardId == 72) → PlayUBWMusic()
│   if (info.shieldBlocked > 0) → PlayShieldBlockSFX()
│
├─ ③ 历史记录
│   构建效果文本（物伤/法伤/真伤/淬毒/护盾/回复/HP损失）
│   AddHistoryEntry("resolve", sourceName, cardName + effects)
│   if (revealedCardId > 0) → AddHistoryEntry("reveal", ...)
│
├─ ④ 结算光效
│   AnimateResolveGlow(centerCards)  ← 只针对目标展示区的卡
│
├─ ⑤ 立场触发动画
│   检测立场触发条件 → PlayStanceTriggerEffect
│
├─ ⑥ 自动弃牌动画
│   AnimateAutoDiscardAll/N
│
├─ ⑦ 手牌对账
│   ReconcileHandCoroutine()
│
├─ ⑧ 场地卡/立场卡移动
│   UpdateFieldCardImage + UpdateStanceImages
│   AnimateCardToStanceArea（如果卡牌是 Field/Stance 类型）
│
├─ ⑨ 投影卡动画
│   AnimateProjectionCardToCenter
│
├─ ⑩ 弹跳伤害动画
│   AnimateSingleBounce（反复弹跳）
│
├─ ⑪ 待处理交互
│   占卜选择 / 牌库选择 / 对手手牌选择 / 投影选择 / 弃牌选择
│
├─ ⑫ 伤害弹道 + 伤害数字
│   计算 myDamage = myOldHp - me.hp, oppDamage = oppOldHp - opp.hp
│   确定弹道源（sourceArea）：
│     if (info.isResponseResolve)
│         sourceArea = _lastResolveAttackerIsMe ? _opponentDisplayArea : _myDisplayArea
│     else if (_responseScenarioActive)
│         sourceArea = _lastResolveAttackerIsMe ? _myDisplayArea : _opponentDisplayArea
│     else
│         sourceArea = _lastResolveAttackerIsMe ? _myDisplayArea : _opponentDisplayArea
│   AnimateDamageProjectile(cardId, targetPortrait, sourceArea, centerCards)
│   AnimateDamageNumber(damage, damageText, scoreText)
│   屏幕震动（伤害>=5 或 >=2）
│
├─ ⑬ 刷新游戏面板
│   ShowGamePanel()  ← 此时 _currentState 已是本次结算的状态
│   → UpdatePlayerHP() - 双方HP更新
│   → UpdateOpponentHandAnimation() - 对手手牌变化
│   → UpdateBuffs() - Buff 显示
│
├─ ⑭ 中心卡牌消散
│   AnimateAllCenterCards(centerCards)
│
└─ ⑮ 完成
    OnResolveFinished()
```

### 2.3 OnResolveFinished 流程

```
OnResolveFinished()
│
├─ _client.SendResolveComplete()  ← 通知服务端本次结算动画完成
│
├─ if (_pendingResolveQueue.Count > 0)
│   ├─ next = _pendingResolveQueue.Dequeue()
│   ├─ if (!next.info.isResponseResolve) → _responseScenarioActive = false
│   └─ StartCoroutine(HandleResolveSequence(next.info, ...))
│       ← 不更新 _currentState（由 HandleResolveSequence 内部更新）
│
└─ else
    ├─ _isResolving = false
    └─ _responseScenarioActive = false
```

**关键设计**：OnResolveFinished **不更新 `_currentState`**，状态更新由下一个 HandleResolveSequence 在协程内部完成。

---

## 三、响应卡双结算完整时序图

以"看破(card 79) 响应 鲁莽(card 31)"为例，防守方视角：

```
服务端                                    客户端（防守方）
────────                                  ────────
                                          _lastResolveAttackerIsMe = false
                                          （HandleConfirmRequest 中设置：
                                           isMyPlay = false，原卡是对手打的）

HandleResponseAck:
  respondPlayerId = 0（防重入）
  handIndex 查找看破 → 找到

  ResolveRespondCard(看破):
    CalculateCardEffects → 无伤害
    ProcessGrantBuffs → 给自己加 shield(1)
    → state 中自己有 1 层盾

  SendResolveResult(respondStats, cardId=79, isResponseResolve=true)
  ──────→  收到第1次结算消息
           HandleResolve(info1):
             旧值: myOldHp = 自己HP（中间状态前）
             centerCards: isResponseResolve=true
               → responseArea = _myDisplayArea（_lastResolveAttackerIsMe=false）
               → 从 _myDisplayArea 采集看破的展示卡
             _isResolving=false → 更新 _currentState（中间状态）
             → _isResolving=true → 启动协程

                                          HandleResolveSequence(info1):
                                            _currentState = 中间状态（看破已结算）
                                            shieldBlocked=0 → 不播放护盾音效 ✓
                                            AddHistoryEntry("resolve", "看破 | 护盾1")
                                            AnimateResolveGlow(看破展示卡)
                                            ... 动画 ...
                                            ShowGamePanel() → 显示中间状态
                                              自己HP不变，盾+1
                                            AnimateAllCenterCards → 看破消散
                                            OnResolveFinished()
                                              → SendResolveComplete

  ResolveCard(鲁莽):
    CalculateCardEffects → physicalDamage=4
    ApplyShieldBlock → 盾挡1点 → shieldBlocked=1, physicalDamage=3
    ExecuteCardResolution → 对手HP -= 3

  SendResolveResult(stats, cardId=31, isResponseResolve=false)
  ──────→  收到第2次结算消息
           HandleResolve(info2):
             旧值: myOldHp = 自己HP（中间状态，有盾）← 正确！
             centerCards: _responseScenarioActive=true
               → originalArea = _opponentDisplayArea（_lastResolveAttackerIsMe=false）
               → 从 _opponentDisplayArea 采集鲁莽的展示卡
             _isResolving=true → 入队（不更新 _currentState）

                                          OnResolveFinished() 出队:
                                            _responseScenarioActive = false
                                            启动 HandleResolveSequence(info2)

                                          HandleResolveSequence(info2):
                                            _currentState = 最终状态（鲁莽已结算）
                                            shieldBlocked=1 → 播放护盾音效 ✓
                                            AddHistoryEntry("resolve", "鲁莽 | 物伤3")
                                            AnimateResolveGlow(鲁莽展示卡)
                                            ... 动画 ...
                                            弹道源 = _opponentDisplayArea（攻击方）✓
                                            AnimateDamageProjectile(鲁莽, 自己头像, ...)
                                            AnimateDamageNumber(1, ...) ← 盾挡1点
                                            ShowGamePanel() → 显示最终状态
                                              自己HP-3，盾消失
                                            AnimateAllCenterCards → 鲁莽消散
                                            OnResolveFinished()
                                              → SendResolveComplete
                                              → _isResolving = false
```

---

## 四、关键设计决策

### 4.1 为什么 HandleResolve 中更新第一次 _currentState？

两次 HandleResolve 在同一帧同步执行（协程尚未启动）。如果不在 HandleResolve 中更新第一次的 `_currentState`，第二次 HandleResolve 采集的"旧值"会来自更新前的状态，导致伤害差值计算错误。

```
HandleResolve(响应卡): 旧值从旧状态采集 → 更新 _currentState 为中间状态
HandleResolve(原卡):   旧值从中间状态采集 → 入队（不更新）
                       ↓
                       旧值 = 中间状态的 HP ← 正确！
```

### 4.2 为什么音效和历史记录移到 HandleResolveSequence？

如果在 HandleResolve 中执行音效，两次 HandleResolve 同一帧执行，音效会同时播放。移到协程内部后：
- 响应卡协程启动时播放响应卡音效
- 原卡协程启动时播放原卡音效（如护盾打击）
- 时序与动画绑定，不会提前播放

### 4.3 为什么 OnResolveFinished 不更新 _currentState？

如果在 OnResolveFinished 中更新 `_currentState`，UI 会在下一个协程启动前刷新，导致原卡数据在动画前闪现。将更新放在 HandleResolveSequence 开头，确保状态更新与动画启动同步。

### 4.4 弹道源（sourceArea）判断逻辑

| 场景 | isResponseResolve | _responseScenarioActive | sourceArea |
|------|-------------------|------------------------|------------|
| 响应卡结算 | true | - | 响应方展示区（与攻击方相反） |
| 原卡结算（有响应） | false | true | 攻击方展示区 |
| 普通结算（无响应） | false | false | 攻击方展示区 |

### 4.5 服务端防重入保护

`SendTracked` 有 3 秒超时重试机制。如果第一次 `HandleResponseAck` 的 `SendAck` 丢失，客户端会重发 `response_ack`。此时：
- `state.respondPlayerId` 已被清零 → 进入 else 分支 → 正常结算原卡（无响应路径）
- 但这会导致原卡被重复结算！

因此需要 `state.respondPlayerId = 0` 立即清零 + `handIndex < 0` 防御性检查双重保护。

---

## 五、ADDED Requirements

### Requirement: 服务端双结算消息
有响应时，服务端依次发送两次 `TYPE_GAME_RESOLVE`：
1. 响应卡结算：`ResolveDTO.cardId` = 响应卡ID，stats = 响应卡的效果，`isResponseResolve = true`，stateJson = 中间状态
2. 原卡结算：`ResolveDTO.cardId` = 原卡ID，stats = 原卡的效果，`isResponseResolve = false`，stateJson = 最终状态

### Requirement: 服务端防重入保护
- 进入响应分支后立即 `state.respondPlayerId = 0`
- `handIndex < 0` 时跳过结算，仅 SendAck
- AIResponseAck 同样处理

### Requirement: 客户端结算时序
- HandleResolve：采集旧值、确定展示区、入队或启动协程
- HandleResolveSequence：更新状态 → 音效 → 历史记录 → 动画 → SendResolveComplete
- OnResolveFinished：出队启动下一个协程，不更新状态

### Requirement: 弹道源展示区
- 响应卡结算：从响应方展示区发射
- 原卡结算（有响应）：从攻击方展示区发射
- 普通结算：从攻击方展示区发射

---

## 六、MODIFIED Requirements

### Requirement: ResolveDTO 数据结构
新增 `isResponseResolve` 字段：
```csharp
public bool isResponseResolve;  // true=响应卡结算, false=原卡结算或无响应
```

### Requirement: HandleResolve 展示区采集
根据 `isResponseResolve` 决定采集范围：
- `isResponseResolve=true` → 只从响应方展示区采集卡牌
- `isResponseResolve=false` 且 `_responseScenarioActive` → 只从原牌方展示区采集
- `isResponseResolve=false` 且无响应 → `GrabAllDisplayCards()`

### Requirement: 判断谁是响应方
`_lastResolveAttackerIsMe` 在 `HandleConfirmRequest` 中设置（`isMyPlay = info.playedByPlayerId == _myPlayerId`）：
- `_lastResolveAttackerIsMe=true` → 我是原牌方，对手是响应方 → 响应方展示区 = `_opponentDisplayArea`
- `_lastResolveAttackerIsMe=false` → 对手是原牌方，我是响应方 → 响应方展示区 = `_myDisplayArea`

**注意**：防守方出响应卡时（`_canRespond` 分支）**不修改** `_lastResolveAttackerIsMe`。该值只在 `HandleConfirmRequest` 中根据 `isMyPlay` 设置。

---

## 七、关键代码引用

| 方法 | 文件 | 行号 | 说明 |
|------|------|------|------|
| `HandleResponseAck` | GameManager.cs | 2122-2181 | 服务端响应确认处理（含防重入+双结算） |
| `AIResponseAck` | GameManager.cs | 2736-2790 | AI 响应确认处理 |
| `SendResolveResult` | GameManager.cs | 901-1017 | 发送结算结果 |
| `ResolveRespondCard` | GameLogic.cs | 3484-3629 | 结算响应卡 |
| `ResolveCard` | GameLogic.cs | 1308-1687 | 结算原卡 |
| `HandleResolve` | GameController.cs | 2445-2527 | 客户端结算入口（旧值采集+展示区+入队） |
| `HandleResolveSequence` | GameController.cs | 2696-3110 | 结算动画协程（状态更新+音效+动画） |
| `OnResolveFinished` | GameController.cs | 2678-2694 | 结算完成→出队启动下一个 |
| `GrabDisplayCardsFromArea` | GameController.cs | 4641-4650 | 从单个展示区采集卡牌 |
| `ResolveSnapshot` | GameController.cs | 2432-2443 | 结算快照结构体 |
