# 游戏流程时序分析（v2）

> **更新说明**：基于 EffectStep 驱动系统重写。
> 回合结束/开始的中间效果（架势、Buff、被动、抽牌）改为服务端逐步广播 `TYPE_GAME_EFFECT_STEP`，
> 客户端逐步播放动画并回复 `TYPE_GAME_EFFECT_COMPLETE`，服务端等待双方确认后再发下一步。
> 新增回合切换横幅消息 `TYPE_GAME_TURN_BANNER` / `TYPE_GAME_TURN_BANNER_ACK`。

---

## 一、GamePhase 状态机

### 1.1 阶段枚举

```csharp
public enum GamePhase
{
    WaitingForPlayers,   // 0
    InitialDraw,         // 1
    InitialSelect,       // 2
    Playing,             // 3  主循环
    WaitingConfirm,      // 4  等待双方确认出牌
    ChoicePending,       // 5  抉择等待
    DiscardSelect,       // 6  弃牌选择
    SituationDraw,       // 7  局势选牌
    Ended                // 8
}
```

### 1.2 状态机转换

```
WaitingForPlayers → InitialDraw → InitialSelect → Playing
                                                    │
                     ┌────────────── 出牌 ──────────┤
                     ▼                              │
              WaitingConfirm                        │
                │        │                          │
          无 Response  有 Response                   │
                │        │                          │
                ▼        ▼                          │
            ResolveCard  ResolveCard×2               │
                │        │                          │
         ┌──────┴────────┘                          │
         ▼                                          │
    ChoicePending? ──→ 抉择选择 ──→ ResolveCard     │
    DiscardSelect? ──→ 弃牌选择 ──→ Playing         │
    HP≤0?          ──→ Ended                         │
    正常           ──→ Playing ──→ 继续出牌或结束 ──┘
                                                    │
                     ┌──── 结束回合 ────────────────┘
                     ▼
              EndTurnSequence (服务端协程)
                     │
         ┌───────────┼───────────────┐
         ▼           ▼               ▼
    结束回合效果   切换回合+横幅    回合开始效果
    (EffectStep)   (Banner)        (EffectStep)
         │           │               │
         └───────────┼───────────────┘
                     ▼
              PostEndTurnCoroutine
                     │
         ┌───────────┴───────────┐
         ▼                       ▼
    局势变化?                 无变化
    SituationDraw             SendTurnStart
         │                       │
         ▼                       ▼
    选牌 → Playing          SendActionRequest
```

---

## 二、选牌阶段（InitialSelect）

### 2.1 服务端

`GameManager.HandleInitialSelect` → 双方选完后：

```csharp
GameLogic.StartPlayingPhase(state);   // phase=Playing → StartTurn(firstPlayer)
SendGameStart(state);
SendTurnStart(state, state.currentTurnPlayerId);
SendActionRequestToTurnPlayer(state);
```

### 2.2 客户端

`HandleGameInitialDraw` → `InitialDrawSequence`：

```
淡入游戏面板 → 信息框滑入 → 阶段横幅 → 显示抽牌选择面板
"请选择5张手牌"
→ OnDrawConfirmClicked → SendInitialSelect
```

---

## 三、EffectStep 驱动系统（核心同步机制）

回合结束和回合开始的中间效果（架势触发、Buff 过期、被动技能、抽牌等）不再在服务端一次性执行完，
而是通过 `IEnumerable<EffectStepInfo>` **逐个生成**，每个 step 单独广播给双方客户端，
客户端播放对应动画后回复 EffectComplete，服务端等待双方确认后再发下一个。

### 3.1 消息类型

| 消息 | 方向 | 字段 | 说明 |
|------|------|------|------|
| `TYPE_GAME_EFFECT_STEP` | S→C | `EffectStepInfo` (effectType, damage, heal, drawCount, stateJson, ...) | 服务端广播一个效果步骤 |
| `TYPE_GAME_EFFECT_COMPLETE` | C→S | (仅 seq) | 客户端完成该步骤的动画 |
| `TYPE_GAME_TURN_BANNER` | S→C | `turnPlayerId` | 回合切换横幅通知 |
| `TYPE_GAME_TURN_BANNER_ACK` | C→S | (仅 seq) | 客户端横幅播放完毕 |

### 3.2 服务端循环模式

```csharp
// EndTurnSequence / AIEndTurnSequence 中的统一模式
foreach (var step in GameLogic.ExecuteXxxSequence(state, playerId))
{
    if (step.isDivination)
    {
        SendDivinationRequest(state, ...);
        yield return WaitUntilWithTimeout(() => !state.pendingDivination, 30f, "label");
    }
    else
    {
        SendEffectStep(state, step);  // 重置 A/B 标志 → 发送给双方
        yield return WaitUntilWithTimeout(
            () => state.effectStepCompleteFromPlayerA && state.effectStepCompleteFromPlayerB,
            15f, "label");
    }
    if (!TryGetGame(roomId, out state) || state.phase == GamePhase.Ended) break;
}
```

**SendEffectStep 内部**：
1. `state.effectStepCompleteFromPlayerA = false`
2. `state.effectStepCompleteFromPlayerB = false`
3. 对每个玩家序列化各自的 stateJson（隐藏对方手牌）
4. 发送 `TYPE_GAME_EFFECT_STEP` 给双方

**AI 玩家**：`AIPlayer.HandleMessage` → `OnEffectStep` → `AIEffectComplete` → 标志立即置 true

**超时保护**：`WaitUntilWithTimeout(seconds, label)` — 超时后打印错误日志并继续执行

### 3.3 客户端处理

```csharp
// Client.cs: HandleGameEffectStep → EnqueueAction → GameController.HandleEffectStep
private void HandleEffectStep(EffectStepInfo step)
{
    if (!string.IsNullOrEmpty(step.stateJson))
        _currentState = JsonUtility.FromJson<ClientGameState>(step.stateJson);
    _playRequestPending = true;
    StartCoroutine(PlayEffectStepAnimation(step));
}
```

**PlayEffectStepAnimation**（try/finally 保证 SendEffectComplete）：
```
try:
  1. ReconcileHandWithServer()         — 手牌对账（可能启动抽牌动画）
  2. yield _initialDrawCoroutine       — 等待初始手牌动画完成
  3. yield _drawAnimCoroutine          — 等待抽牌动画完成  ← 关键修复
  4. UpdatePlayerHP()                  — 更新 HP 显示
  5. 立场触发特效 (stance_*)
  6. 弃牌动画 (stance_87)
  7. 惊舞通知 (buff_startling_dance)
  8. HP 抖动 (buff_poison_tick / damage>0)
  9. HP 闪绿 (heal>0)
  10. ArrangeCards()                   — 手牌重新排列
finally:
  _client.SendEffectComplete()         — 始终发送完成确认
```

### 3.4 同步屏障点（WaitPoints）

整个回合转换流程中有以下同步屏障：

| 屏障 | 等待条件 | 超时 | 位置 |
|------|---------|------|------|
| 结束回合效果 | `effectStepCompleteA && B` | 15s | EndTurnSequence |
| 回合切换横幅 | `bannerCompleteA && B` | 15s | EndTurnSequence |
| 回合开始效果 | `effectStepCompleteA && B` | 15s | EndTurnSequence |
| 局势选牌 | `BothSituationSelected()` | 30s | PostEndTurnCoroutine |
| 占卜选择 | `!pendingDivination` | 30s | 各处 |

---

## 四、回合结束 → 回合开始（EndTurnSequence 完整流程）

### 4.1 客户端发起

```
OnEndTurnClicked()
  → _endTurnButton.interactable = false
  → ShowTurnBanner(_turnEndBanner)    — 播放结束回合横幅动画
  → _client.EndTurn()                 — 发送 TYPE_GAME_END_TURN (SendTracked)
```

### 4.2 服务端 EndTurnSequence 协程

```
Phase 1: 结束回合效果（ExecuteEndTurnSequence 生成器）
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
  1. ownTurnsCompleted++
  2. 立场 87 (卡塔娜): 弃手牌第一张 → 2物理伤害+破碎
  3. 立场 96 (焚): 毒总值转魔法伤害
  4. 立场 110 (星辰): 2魔法伤害
  5. 立场 125: 给对手加1张卡牌
  6. 立场倒计时 stanceTurnsRemaining--
     - 111 (月亮): 到期10魔法伤害
     - 114 (镜花): 到期反弹累积伤害
  7. 立场 146: 自身毒≥4时抽2张
  8. 立场 152: 回合结束占卜
  9. 破碎 Buff 倒计时
  10. 毒伤 tick (ResolvePoisonPerTurnForPlayer)
  11. Conclude buff: 未造成伤害→1魔法伤害
  12. 惊鸿之舞 buff: 随机效果
  13. 被动 KZ_1C: 回合结束占卜
  14. 被动 KZ_3C: 回合结束治疗1
  15. 被动 SU_1B: 搜索Response卡
  16. 被动 SU_2B: 从弃牌堆恢复卡牌
  ※ 每个 step → SendEffectStep → WaitUntilWithTimeout(15s)

Phase 2: 切换回合
━━━━━━━━━━━━━━━━━
  GameLogic.SwitchTurnBasic(state, playerId):
    - currentTurnPlayerId = opponent.playerId
    - 重置结束方的本回合标记
    - 检查局势推进 (CheckAndAdvanceSituation)
    - 交换 damageTakenThisTurn → damageTakenLastTurn
  TrimProcessedSeqs(connectionId)

Phase 3: 回合切换横幅
━━━━━━━━━━━━━━━━━━━━━
  SendTurnBanner(state, newTurnPlayerId):
    - state.bannerCompleteFromPlayerA = false
    - state.bannerCompleteFromPlayerB = false
    - 发送 TYPE_GAME_TURN_BANNER 给双方
  yield WaitUntilWithTimeout(15s, "turn-banner")

  客户端 HandleTurnBannerRoutine:
    - ShowGamePanel()
    - RefreshTurnIndicator()
    - AudioManager.PlayTurnStart()
    - ShowTurnBanner(_turnStartBanner)   — 滑入→停留→滑出
    - finally: SendBannerAck()           — try/finally 保证

Phase 4: 回合开始效果（ExecuteTurnStartSequence 生成器）
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
  1. playCount = 1 + nextTurnPlayCountBonus; 重置加成
  2. physicalDamageBonusThisTurn 累加
  3. 重置回合内标记
  4. phase = Playing
  5. 场地 130: 给1护盾
  6. 场地 120: 血量减半
  7. 场地 18: 对手1伤 / 自身治疗1
  8. 场地 156: 加1张卡牌
  9. 立场 98: 扣HP+抽2+playCount+2
  10. 立场 146: 给自身2毒+playCount+1
  11. 立场 142: 加卡牌71
  12. 立场 157: 加卡牌60+playCount+1
  13. 破碎/通缉/暴乱镇压/速度/钙化/幽冥灯/全知 Buff
  14. 被动技能: PASSIVE_1B/2A/2B/2C/3A/SU_1A/SU_1C/SU_2C/SU_3C/KZ_2A/KZ_3B
  15. 最终：抽1张牌 (DrawCardsToHand)
  ※ 每个 step → SendEffectStep → WaitUntilWithTimeout(15s)

Phase 5: PostEndTurnCoroutine
━━━━━━━━━━━━━━━━━━━━━━━━━━━━
  1. 局势变化? → SendSituationChange + SituationDraw (30s超时)
  2. SendTurnStart(state, currentTurnPlayerId)
  3. SendActionRequestToTurnPlayer(state)
     - playCount≤0 且有反制/瞬发卡 → PLAY_CARD_REQUEST
     - playCount≤0 或无手牌 → END_TURN_REQUEST
     - playCount>0 且有可出牌 → PLAY_CARD_REQUEST
     - playCount>0 但无可出牌 → END_TURN_REQUEST
  4. 清理临时状态 (startlingDanceNotification, stanceDiscardCardId 等)
```

### 4.3 AI 回合结束（AIEndTurnSequence）

与人类路径结构相同，已修复：现在包含 `SendTurnBanner` 步骤（之前遗漏）。

```
Phase 1: 结束回合效果 (同上)
Phase 2: SwitchTurnBasic
Phase 3: SendTurnBanner + WaitUntil  ← 已修复添加
Phase 4: 回合开始效果
Phase 5: PostEndTurnCoroutine
```

---

## 五、回合开始客户端处理（HandleTurnStartRoutine）

### 5.1 入口

```csharp
private void HandleTurnStart(TurnStartInfo info)
{
    _currentState = JsonUtility.FromJson<ClientGameState>(info.stateJson);
    _deferredStateUpdate = null;   // 清除延迟状态更新，防止竞争
    _opponentCardPlayed = false;
    StartCoroutine(HandleTurnStartRoutine(info));
}
```

### 5.2 动画时序

```
_playRequestPending = true    — 锁定交互
_turnStartAnimating = true    — 防止动画期间处理出牌请求
try:
  1. 隐藏抽牌面板
  2. ShowGamePanel() + RefreshTurnIndicator()
  3. The World 恢复检查
  4. 混沌自动出牌 (TryAutoPlayChaos)
  5. 历史记录："轮到 XXX 的回合"
  6. UpdateRevealedCardsButton()
  7. ReconcileHandWithServer()
  8. yield _initialDrawCoroutine   — 等待初始手牌动画
  9. yield _drawAnimCoroutine      — 等待抽牌动画
  10. ArrangeCards() + yield       — 排列手牌
  11. UpdateEnPanelRoutine()       — 强化面板更新
finally:
  _turnStartAnimating = false
  if (_pendingPlayCardRequest)     — 处理延迟的出牌请求
    HandlePlayCardRequest()
```

### 5.3 关键状态标志

| 标志 | 作用 | 设置时机 | 清除时机 |
|------|------|---------|---------|
| `_playRequestPending` | 阻止拖拽 | EffectStep/Resolve 开始 | HandlePlayCardRequest |
| `_turnStartAnimating` | 防止出牌请求干扰动画 | HandleTurnStartRoutine 入口 | finally 块 |
| `_pendingPlayCardRequest` | 缓存动画期间的出牌请求 | HandlePlayCardRequest 检测到动画中 | HandleTurnStartRoutine finally |
| `_deferredStateUpdate` | 缓存结算期间的状态更新 | HandleStateUpdate 检测到 _isResolving | OnResolveFinished / HandleTurnStart |

---

## 六、出牌与确认阶段（WaitingConfirm）

### 6.1 服务端出牌流程

```
客户端发送 PlayCard(handIndex, choiceIndex?)
→ GameManager.HandlePlayCard
  → GameLogic.RequestPlayCard:
    - 验证 handIndex 合法性
    - CanPlayCard 检查
    - state.pendingCardId = cardId
    - state.phase = WaitingConfirm
    - 从手牌 RemoveAt(handIndex)
  → 如果是 Choice 卡且无 preResolvedChoiceIndex:
    - state.pendingChoiceCardActive = true
    - SendChoiceCardRequest → 客户端选择
  → 构建 ConfirmRequestDTO 发给对手:
    - playedByPlayerId, card, canRespond, respondableHandIndices
```

### 6.2 客户端确认流程

**出牌方（isMyPlay = true）**：
```
_canRespond = false              — 出牌方不可响应
ShowCardInMyDisplay(cardId)      — 己方展示区显示卡牌
ShowWaitingOpponentText()        — "等待对手响应中……"
_client.ConfirmPlay()            — 自动确认
```

**防守方（isMyPlay = false）**：
```
PlayOpponentCardAnimation(cardId):
  → 隐藏对手手牌区最后一张
  → 创建卡背飞行卡 → 弧线飞行到展示区 (0.35s)
  → FlipCardReveal (X轴缩放翻转显示正面)
Wait 0.5s
_canRespond = info.canRespond    — 仅防守方才可能为 true
_respondableHandIndices = info.respondableHandIndices
AudioManager.PlaySFX(_respondFlameSound) — 响应火焰音效
UpdateDropAllowed()              — 根据 _canRespond 控制拖拽
显示确认按钮 ("确认")
```

### 6.3 响应与确认

**无响应**：双方确认 → `HandleConfirmPlay` → 发 `TYPE_GAME_NO_RESPONSE` 给出牌方

**有响应**：防守方拖拽 Response 卡 → `HandlePlayCard` → `HandleResponseAck`

### 6.4 响应卡双结算（HandleResponseAck）

```
服务端执行两次 ResolveCard:
  1. 响应卡结算 (isResponseResolve=true)  → stateJson = 中间状态
  2. 原卡结算 (isResponseResolve=false)   → stateJson = 最终状态（原卡可能被无效化）

发送两次 TYPE_GAME_RESOLVE 给双方
```

**客户端处理**：
```
HandleResolve(响应卡):
  旧值从 _currentState（初始状态）采集
  centerCards 从响应方展示区采集
  _isResolving=false → 更新 _currentState 为中间状态 → 启动协程

HandleResolve(原卡):
  旧值从 _currentState（中间状态）采集
  centerCards 从原牌方展示区采集
  _isResolving=true → 入队 _pendingResolveQueue（不更新 _currentState）

响应卡协程完成 → OnResolveFinished → 出队原卡 → 启动原卡协程
```

### 6.5 抉择卡流程

```
HandlePlayCard 检测到 Choice 关键字
→ 有 preResolvedChoiceIndex: 立即处理
→ 否则: state.pendingChoiceCardActive = true
   → SendChoiceCardRequest → 客户端 HandleChoiceRequest
     → 显示抉择面板 (ScalePopIn 0.35s)
     → 玩家点击选项 → OnChoiceOptionClicked(index)
       → ScalePopOut (0.2s) → SendSelectChoice(index)
   → HandleChoiceSelect → 设 preResolvedChoiceIndex → ResolveCard → SendResolveResult
```

---

## 七、结算阶段（Resolve）

### 7.1 服务端 ResolveCard

```
1. nullified 判定 (场地无效化 / 特殊无效化)
2. 场地 124 特效: 50%概率交换攻击方/防守方
3. 卡牌 68 特效: 弃置所有法术牌

4. 非 nullified 时:
   4.1 强化卡牌计数
   4.2 抉择处理 (Choice)
   4.3 场地卡设置 (Field)
   4.4 弃牌并获得欧拉 (DiscardAndAddOra)
   4.5 预见未来 (ForeseeFuture)
   4.6 投影魔法 (ProjectionMagic)
   4.7 揭示选择 (Reveal)
   4.8 CalculateCardEffects (核心伤害计算)
       → ApplyFromCard → 各加成/Buff/被动修正

5. ExecuteCardResolution:
   - 卡牌去向 (Return/弃牌堆)
   - playCount 扣减 (Instant 不扣)
   - 立场触发效果
   - 统计计数
   - 抽牌效果
   - 授予 Buff
   - 特殊卡牌效果
   - 扣血: opponent.hp -= stats.TotalOffensiveValue()
   - 治疗: HealPlayer(attacker, stats.heal)
   - 护盾: AddShieldToPlayer(attacker, stats.shield)
   - 中毒处理
   - Stance/Divination 关键字
   - 清理 pending 状态
   - 检查 HP≤0 → Ended / Playing
```

### 7.2 客户端结算动画（HandleResolveSequence）

```
Phase 1: 状态更新 + 音效 + 历史记录
  - _currentState = JsonUtility.FromJson(info.stateJson)
  - 音效: 护盾格挡 / 时之世界 / UBW
  - AddHistoryEntry("resolve", ...)

Phase 2: 中央卡牌发光
  - AnimateResolveGlow(centerCards)

Phase 3: 立场触发检测
  - PlayStanceTriggerEffect(attackerImage)

Phase 4: 自动弃牌动画
  - AnimateAutoDiscardN/All(discardN)

Phase 5: 手牌对账
  - ReconcileHandCoroutine()

Phase 6: 场地/立场卡飞入
  - AnimateCardToStanceArea(...)

Phase 7: 投影魔术
  - AnimateProjectionCardToCenter(projectedCard)

Phase 8: 弹跳伤害 (repeatCount)
  - AnimateSingleBounce × N

Phase 9: 待处理交互
  - 占卜 / 检索 / 弃牌 / 投影选择 → yield break（等待玩家操作）

Phase 10: 伤害弹道 + 震屏
  - AnimateDamageProjectile (贝塞尔曲线+拖尾+粒子+冲击波)
  - AnimateDamageNumber ("-N" 弹出→飞向HP)
  - 伤害≥5: ShakeScreen(0.6s, 28px) + FlashScreenRed
  - 伤害≥2: ShakeScreen(0.35s, 15px)

Phase 11: 收尾
  - ShowGamePanel() — 更新 HP/Buff 显示
  - AnimateAllCenterCards (卡牌放大+溶解消散)
  - OnResolveFinished()
    → SendResolveComplete
    → 队列非空: 出队启动下一个 HandleResolveSequence
    → 队列为空: _isResolving=false
                处理 _deferredStateUpdate（如果有）
```

### 7.3 服务端结算完成处理（HandleResolveComplete）

```
双方都发送 ResolveComplete 后:
  SendStateUpdate(state)
  → 检查:
    1. pendingProjectionOnSkillTriggerPlayerId > 0 → 自动 ResolveCard(cardId=71)
    2. phase == DiscardSelect → 等待弃牌选择
    3. pendingProjectionSelect → 等待投影选择
    4. pendingDivination → 等待占卜
    5. phase == Ended → SendGameEnd
    6. phase == Playing → SendActionRequestToTurnPlayer
```

---

## 八、局势抽牌阶段（SituationDraw）

### 8.1 触发条件

先手玩家结束回合时，`SwitchTurnBasic` → `CheckAndAdvanceSituation`：
- 先手第 4 回合结束 → EarlyGame → MidGame
- 先手第 8 回合结束 → MidGame → LateGame

### 8.2 服务端流程

```
PostEndTurnCoroutine 检测 lastSituationChange >= 0:
  1. SendSituationChange(state, newSituation)  — 广播局势变化
  2. state.phase = SituationDraw
  3. ClearSituationDrawState
  4. SendSituationDrawToPlayer(A) — 抽8张候选牌
  5. SendSituationDrawToPlayer(B) — 抽8张候选牌
  6. WaitUntilWithTimeout(BothSituationSelected, 30s)
  7. ClearSituationDrawState → phase = Playing

自动选择：抽不到5张或手牌已满 → 全选，不发消息
```

### 8.3 客户端流程

```
HandleSituationChange:
  → AudioManager.PlaySituationMusic(newSituation)  — 切换BGM
  → ShowTempText("进入「中盘/终盘」阶段", 3f)

HandleSituationDraw → SituationDrawSequence:
  → ShowPhaseBanner() — 阶段横幅 (滑入0.4s→停留1.2s→滑出0.25s)
  → ShowDrawPanelForSituation(info) — 8张候选牌面板
  → 玩家点击选中/取消（绿色高亮）
  → 选满 requiredCount 张才可确认
  → OnDrawConfirmClicked → SelectSituationHand(keptList)
  → 等待对手 → 双方选完 → HandleTurnStart
```

---

## 九、状态刷新机制（HandleStateUpdate）

### 9.1 延迟机制

```csharp
private void HandleStateUpdate(ClientGameState state)
{
    if (_isResolving)
    {
        _deferredStateUpdate = state;   // 缓存，不立即处理
        return;
    }
    // 正常处理
    _currentState = state;
    StartCoroutine(HandleStateUpdateRoutine());
}
```

**延迟处理时机**：
- `OnResolveFinished` 队列清空时检查 `_deferredStateUpdate`
- `HandleTurnStart` 入口清除 `_deferredStateUpdate`（TurnStart 已携带最新状态）

### 9.2 HandleStateUpdateRoutine

```
_playRequestPending = true
_turnStartAnimating = true
ShowGamePanel() + RefreshTurnIndicator()
UpdateRevealedCardsButton()
ReconcileHandWithServer() + 等待动画
ArrangeCards() + yield
UpdateEnPanelRoutine()
_turnStartAnimating = false
→ HandlePlayCardRequest 或 UpdateDropAllowed
```

---

## 十、完整消息时序图

### 10.1 正常出牌→结算→继续出牌

```
客户端                    服务端                    AI(如适用)
  │                         │                         │
  │── PlayCard ────────────→│                         │
  │                         │── ConfirmRequest ──────→│
  │                         │←── ConfirmPlay ─────────│
  │←── NO_RESPONSE ─────────│                         │
  │── Resolve ─────────────→│                         │
  │                         │── Resolve ─────────────→│
  │←── Resolve ─────────────│                         │
  │  [播放结算动画]          │                         │
  │── ResolveComplete ─────→│                         │
  │                         │←── ResolveComplete ─────│
  │                         │── StateUpdate ─────────→│
  │←── StateUpdate ─────────│                         │
  │←── PlayCardRequest ─────│                         │
  │  [继续出牌]              │                         │
```

### 10.2 结束回合→回合切换→新回合

```
客户端                    服务端                    AI
  │                         │                         │
  │── EndTurn ─────────────→│                         │
  │                         │                         │
  │  ──── Phase 1: 结束回合效果 ────                   │
  │←── EffectStep[0] ───────│── EffectStep[0] ───────→│
  │  [播放动画]              │                         │
  │── EffectComplete ──────→│                         │── EffectComplete
  │                         │                         │
  │←── EffectStep[1] ───────│── EffectStep[1] ───────→│
  │  [播放动画]              │                         │
  │── EffectComplete ──────→│                         │── EffectComplete
  │  ... (N个step)           │                         │
  │                         │                         │
  │  ──── Phase 2: 切换回合 ────                       │
  │                         │ (SwitchTurnBasic)        │
  │                         │                         │
  │  ──── Phase 3: 回合横幅 ────                       │
  │←── TurnBanner ──────────│── TurnBanner ──────────→│
  │  [横幅动画]              │                         │
  │── BannerAck ───────────→│                         │── BannerAck
  │                         │                         │
  │  ──── Phase 4: 回合开始效果 ────                   │
  │←── EffectStep[0] ───────│── EffectStep[0] ───────→│
  │  [播放动画]              │                         │
  │── EffectComplete ──────→│                         │── EffectComplete
  │  ... (M个step，最后一个是抽牌)                      │
  │                         │                         │
  │  ──── Phase 5: 收尾 ────                           │
  │                         │                         │
  │←── TurnStart ───────────│── TurnStart ───────────→│
  │←── PlayCardRequest ─────│── (AI自动出牌)           │
  │  [解锁拖拽，开始新回合]   │                         │
```

### 10.3 响应卡双结算

```
出牌方                   服务端                    防守方
  │                         │                         │
  │                         │←── PlayCard(Response) ──│
  │←── ResponseInfo ────────│                         │
  │                         │                         │
  │←── Resolve(响应卡) ─────│── Resolve(响应卡) ─────→│
  │←── Resolve(原卡) ───────│── Resolve(原卡) ───────→│
  │                         │                         │
  │  [播放两次结算动画]      │                         │
  │── ResolveComplete ─────→│                         │
  │                         │←── ResolveComplete ─────│
  │←── StateUpdate ─────────│                         │
  │←── PlayCardRequest ─────│                         │
```

---

## 十一、关键状态标志总结

| 标志 | 位置 | 类型 | 作用 |
|------|------|------|------|
| `effectStepCompleteFromPlayerA/B` | GameState (服务端) | bool | EffectStep 完成确认 |
| `bannerCompleteFromPlayerA/B` | GameState (服务端) | bool | Banner 完成确认 |
| `_playRequestPending` | GameController (客户端) | bool | 阻止拖拽交互 |
| `_turnStartAnimating` | GameController (客户端) | bool | 防止出牌请求干扰动画 |
| `_pendingPlayCardRequest` | GameController (客户端) | bool | 缓存动画期间的出牌请求 |
| `_isResolving` | GameController (客户端) | bool | 正在结算中 |
| `_deferredStateUpdate` | GameController (客户端) | ClientGameState | 缓存结算期间的状态更新 |
| `_responseScenarioActive` | GameController (客户端) | bool | 响应卡双结算场景标记 |
| `_canRespond` | GameController (客户端) | bool | 当前是否可出响应卡 |
| `_handCardsInitialized` | GameController (客户端) | bool | 手牌是否已初始化（只初始化一次） |

---

## 十二、关键代码引用

### 12.1 服务端

| 方法 | 文件 | 行号 | 说明 |
|------|------|------|------|
| `EndTurnSequence` | GameManager.cs | 1125 | 结束回合→回合开始完整协程 |
| `AIEndTurnSequence` | GameManager.cs | 2765 | AI 结束回合协程 |
| `PostEndTurnCoroutine` | GameManager.cs | 1045 | 局势选牌+TurnStart+ActionRequest |
| `SendEffectStep` | GameManager.cs | 3320 | 广播 EffectStep 给双方 |
| `SendTurnBanner` | GameManager.cs | 3395 | 发送回合切换横幅 |
| `HandleEffectComplete` | GameManager.cs | 3295 | 处理客户端 EffectComplete |
| `HandleBannerComplete` | GameManager.cs | 3354 | 处理客户端 BannerAck |
| `WaitUntilWithTimeout` | GameManager.cs | 116 | 超时保护的 WaitUntil |
| `SafeRun` | GameManager.cs | 96 | 协程异常保护包装器 |
| `ExecuteEndTurnSequence` | GameLogic.cs | 4208 | 结束回合效果生成器 |
| `ExecuteTurnStartSequence` | GameLogic.cs | 4848 | 回合开始效果生成器 |
| `SwitchTurnBasic` | GameLogic.cs | 5511 | 切换回合基础逻辑 |
| `ResolveCard` | GameLogic.cs | 1311 | 卡牌结算核心 |
| `ExecuteCardResolution` | GameLogic.cs | 2008 | 执行结算（扣血/治疗/护盾） |
| `HandlePlayCard` | GameManager.cs | 834 | 出牌消息处理 |
| `HandleConfirmPlay` | GameManager.cs | 912 | 确认出牌 |
| `HandleResolveComplete` | GameManager.cs | 2265 | 结算完成处理 |
| `HandleChoiceSelect` | GameManager.cs | 2508 | 抉择选择处理 |

### 12.2 客户端

| 方法 | 文件 | 行号 | 说明 |
|------|------|------|------|
| `HandleTurnBannerRoutine` | GameController.cs | 1368 | 回合横幅动画 (try/finally) |
| `HandleTurnStart` | GameController.cs | 1389 | 回合开始入口 |
| `HandleTurnStartRoutine` | GameController.cs | 1405 | 回合开始动画 (try/finally) |
| `HandleEffectStep` | GameController.cs | 1527 | EffectStep 入口 |
| `PlayEffectStepAnimation` | GameController.cs | 1541 | EffectStep 动画 (try/finally) |
| `HandlePlayCardRequest` | GameController.cs | 6481 | 解锁拖拽+启用结束按钮 |
| `HandleConfirmRequest` | GameController.cs | 2466 | 确认/响应 UI |
| `HandleResolve` | GameController.cs | 2543 | 结算入口（含队列入队） |
| `HandleResolveSequence` | GameController.cs | 2543+ | 结算动画序列 |
| `OnResolveFinished` | GameController.cs | 2776 | 结算完成处理+队列出队 |
| `HandleStateUpdate` | GameController.cs | 1653 | 状态更新（延迟机制） |
| `HandleStateUpdateRoutine` | GameController.cs | 1665 | 状态更新动画 |
| `HandleChoiceRequest` | GameController.cs | 1150 | 抉择 UI |
| `ReconcileHandWithServer` | GameController.cs | 2061 | 手牌对账 |
| `ShowTurnBanner` | GameController.cs | 3318 | 横幅动画 |

### 12.3 网络消息

| 消息类型 | 方向 | 数据 | 说明 |
|---------|------|------|------|
| `TYPE_GAME_EFFECT_STEP` | S→C | EffectStepInfo | 效果步骤广播 |
| `TYPE_GAME_EFFECT_COMPLETE` | C→S | (seq) | 效果步骤完成 |
| `TYPE_GAME_TURN_BANNER` | S→C | turnPlayerId | 回合切换横幅 |
| `TYPE_GAME_TURN_BANNER_ACK` | C→S | (seq) | 横幅播放完成 |
| `TYPE_GAME_TURN_START` | S→C | TurnStartData | 回合开始数据 |
| `TYPE_GAME_PLAY_CARD_REQUEST` | S→C | — | 可以出牌 |
| `TYPE_GAME_END_TURN_REQUEST` | S→C | — | 请求结束回合 |
| `TYPE_GAME_PLAY_CARD` | C→S | handIndex, choiceIndex | 出牌 |
| `TYPE_GAME_CONFIRM_PLAY` | C→S | — | 确认出牌 |
| `TYPE_GAME_RESPOND` | C→S | handIndex | 响应出牌 |
| `TYPE_GAME_RESOLVE` | S→C | ResolveDTO | 结算结果 |
| `TYPE_GAME_RESOLVE_COMPLETE` | C→S | (seq) | 结算动画完成 |
| `TYPE_GAME_SITUATION_CHANGE` | S→C | situation | 局势变化 |
| `TYPE_GAME_SITUATION_DRAW` | S→C | SituationDrawData | 候选牌数据 |
| `TYPE_GAME_SITUATION_SELECT` | C→S | keptIndices | 局势选牌确认 |
| `TYPE_GAME_CHOICE_REQUEST` | S→C | ChoiceRequestInfo | 抉择选项 |
| `TYPE_GAME_CHOICE_SELECT` | C→S | choiceIndex | 抉择选择 |
| `TYPE_GAME_STATE_UPDATE` | S→C | ClientGameState | 状态刷新 |
| `TYPE_GAME_NO_RESPONSE` | S→C | — | 无响应通知 |

---

**文档版本**：2.0
**最后更新**：2026-06-24
**维护者**：TRAE AI Assistant
