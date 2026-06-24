# Specification Compliance Checklist

## 完整需求验证清单

### 1. 数据结构
- [x] ResolveDTO 中已新增 `isResponseResolve` 字段 (bool)

### 2. 服务端逻辑
- [x] HandleResponseAck 中，有响应时发送两次 TYPE_GAME_RESOLVE
- [x] 第一次用响应卡的 stats + isResponseResolve=true
- [x] 第二次用原卡的 stats + isResponseResolve=false
- [x] 第一次的 stateJson 为中间状态（响应卡已结算，原卡未结算）
- [x] 第二次的 stateJson 为最终状态（两卡都已结算）
- [x] AIResponseAck 同步修改
- [x] 无响应时只发一次，isResponseResolve=false（不影响原有逻辑）

### 3. 服务端防重入保护
- [x] 进入响应分支后立即 `state.respondPlayerId = 0`
- [x] `handIndex < 0` 时跳过结算，仅 SendAck + return
- [x] AIResponseAck 同样处理（handIndex < 0 时 return）

### 4. 客户端展示区采集
- [x] isResponseResolve=true 时，只从响应方展示区采集卡牌
- [x] isResponseResolve=false 且 _responseScenarioActive 时，只从原牌方展示区采集
- [x] isResponseResolve=false 且无响应时，走原有 GrabAllDisplayCards 逻辑
- [x] 判断响应方逻辑正确（_lastResolveAttackerIsMe 控制方向）

### 5. 客户端结算时序
- [x] HandleResolve 中第一次更新 _currentState（保证第二次旧值从中间状态采集）
- [x] 入队时不更新 _currentState
- [x] HandleResolveSequence 开头更新 _currentState（与动画绑定）
- [x] HandleResolveSequence 开头播放音效（不在 HandleResolve 中）
- [x] HandleResolveSequence 开头添加历史记录（不在 HandleResolve 中）
- [x] OnResolveFinished 不更新 _currentState
- [x] shieldBlocked=0 时不播放护盾音效（响应卡）
- [x] shieldBlocked>0 时播放护盾音效（原卡）

### 6. 弹道源展示区
- [x] 响应卡结算时弹道从响应方展示区发射
- [x] 原卡结算（有响应）时弹道从攻击方展示区发射
- [x] 普通结算（无响应）时弹道从攻击方展示区发射

### 7. _lastResolveAttackerIsMe 保护
- [x] 防守方出响应卡时不再覆盖 _lastResolveAttackerIsMe = true
- [x] 该值只在 HandleConfirmRequest 中根据 isMyPlay 设置

### 8. 兼容性
- [x] 无响应场景不受影响（服务端只发一次，客户端走 GrabAllDisplayCards）
- [x] 所有 SendResolveComplete 调用正确替换为 OnResolveFinished()
