# Checklist

## 数据结构
- [x] `CardKeyword.Choice` 枚举值存在且唯一（不与其它关键字冲突）— 枚举值=5，与前后不重叠
- [x] `ChoiceOption` 类包含 `description` (string) 和 `effects` (List&lt;CardEffect&gt;) 两个字段
- [x] `GameCard.choiceOptions` 字段类型为 `List&lt;ChoiceOption&gt;`
- [x] `GameCard.Clone()` 方法正确复制 `choiceOptions` 字段 — 浅拷贝，与项目其他 List 字段克隆模式一致，安全

## 卡牌数据
- [x] 净化卡牌（cardId=9）的 `keyword` 设置为 `CardKeyword.Choice`
- [x] 净化卡牌包含 3 个有效选项，每个选项有 `description` 和 `effects`
- [x] 选项效果 key 使用 `clear_self_buffs`、`clear_opponent_buffs`、`clear_field`

## 服务端核心逻辑（GameLogic.cs）
- [x] `ResolveCard` 在 `card.keyword == CardKeyword.Choice` 时正确设置 `state.phase = GamePhase.ChoicePending`
- [x] `ResolveCard` 在 Choice 分支中正确保存 `pendingChoiceCardId` 和 `pendingChoiceByPlayerId`
- [x] `ResolveCard` 在 Choice 分支中返回空 stats（不执行任何效果）
- [x] `ResolveChoice` 校验 `state.phase == GamePhase.ChoicePending`，不匹配时返回 error
- [x] `ResolveChoice` 校验 `choiceIndex` 在 `choiceOptions` 范围内，越界时返回 error
- [x] `ResolveChoice` 遍历 chosen effects 的 switch-case 覆盖所有已知 effect key（damage/heal/shield/poison/hp_loss + 3 个 clear_*）
- [x] `ResolveChoice` 中特殊动作（clear_self_buffs / clear_opponent_buffs / clear_field）正确实现
- [x] `ResolveChoice` 在效果应用后正确调用 `BuffSystem.ApplyBuffEffects`
- [x] `ResolveChoice` 在效果应用后正确调用 `EnhanceSystem` 和 `BuffSystem.ApplyShieldBlock` — Enhance 分支在当前 Choice 卡牌场景下为死代码（防御性）
- [x] `ResolveChoice` 最终调用 `ExecuteCardResolution` 完成卡牌结算
- [x] `ExecuteCardResolution` 正确重置 `pendingChoiceCardId` 和 `pendingChoiceByPlayerId`

## 服务端网络层（GameManager.cs）
- [x] `SendChoiceRequest` 正确构造 `ChoiceRequestData` 并发送 `TYPE_GAME_CHOICE_REQUEST` 消息
- [x] `SendChoiceRequest` 消息发送给正确的玩家（`pendingChoiceByPlayerId`）
- [x] `HandleChoiceSelect` 校验 `state.phase == GamePhase.ChoicePending`
- [x] `HandleChoiceSelect` 校验 `pendingChoiceByPlayerId == connection.PlayerId`
- [x] `HandleChoiceSelect` 在 `ResolveChoice` 失败时发送错误并返回
- [x] `HandleChoiceSelect` 在决议成功后发送 `SendResolveResult` 和 `SendStateUpdate`

## 网络协议（NetworkMessage.cs）
- [x] `TYPE_GAME_CHOICE_REQUEST = "game_choice_request"` 定义存在
- [x] `TYPE_GAME_CHOICE_SELECT = "game_choice_select"` 定义存在
- [x] `choiceIndex` 字段存在且类型为 int

## 客户端网络层（Client.cs）
- [x] `OnChoiceRequest` 事件定义存在 — `Action<ChoiceRequestInfo>`
- [x] 收到 `game_choice_request` 消息时正确触发 `OnChoiceRequest` — 通过 HandleGameChoiceRequest → ParseChoiceRequest → EnqueueAction 主线程触发
- [x] `SelectChoice` 方法正确发送 `TYPE_GAME_CHOICE_SELECT` 消息带 `choiceIndex`

## 客户端数据（GameClientData.cs）
- [x] `ClientChoiceOption` 包含 `description` 和 `effects` 字段
- [x] `ChoiceRequestInfo` 包含 `cardId`、`cardName`、`cardType`、`options` 字段

## 客户端 UI（GameController.cs）
- [x] `HandleChoiceRequest` 有 `_choicePanel` null 检查保护
- [x] `HandleChoiceRequest` 正确设置 `_choiceCardNameText.text`
- [x] `HandleChoiceRequest` 销毁旧子节点后重新生成选项按钮
- [x] 选项按钮正确绑定 click 事件到 `OnChoiceOptionClicked`
- [x] 选项按钮文本正确拼接 description 和 effects 显示名
- [x] 选项按钮文本对特殊效果 key（clear_*）隐藏效果值显示
- [x] `OnChoiceOptionClicked` 隐藏抉择面板后调用 `_client.SelectChoice(index)`

## 事件订阅/取消订阅
- [x] `GameController` 正确订阅 `_client.OnChoiceRequest` — OnEnable 中订阅
- [x] `GameController` 在 OnDisable 中正确取消订阅 `_client.OnChoiceRequest`

## 边界条件（额外审查）
- [x] 抉择阶段对手无任何通知 — 单播模式，对手被动等待
- [x] 抉择完成时双方均收到 ResolveResult — 广播模式
- [x] ResolveChoice 中 Enhance 检查确认为死代码 — 当前 Choice 卡牌不会触发
- [x] 断线/超时无处理 — 游戏会永久卡在 ChoicePending（⚠️ 需后续改进）
