# AI 对战系统 Checklist

## 消息与 DTO
- [x] `TYPE_AI_GAME_START` 消息类型已添加到 `NetworkMessage.cs`
- [x] `AIGameStartDTO` 已添加到 `GameDataTransferObjects.cs`

## AI 决策引擎
- [x] `AIPlayer.cs` 文件存在于 `Assets/Scripts/Server/`
- [x] AI 能完成初始选牌（8 选 5）
- [x] AI 能在回合中出牌或结束回合
- [x] AI 能响应对手出牌（Response 关键字）
- [x] AI 能做抉择选择（Choice）
- [x] AI 能做弃牌选择（Discard）
- [x] AI 能做局势抽牌选择（SituationDraw）
- [x] AI 能做占卜选择（Divination）
- [x] AI 决策有随机延迟（0.5-1.5 秒）

## GameManager 集成
- [x] `HandleAIGameStart()` 正确创建 AI 玩家并初始化游戏
- [x] 向 AI 玩家发送消息时路由到 AIPlayer 而非 TCP
- [x] AI 对战的游戏状态对人类玩家正确广播
- [x] AI 对战不依赖房间系统（不需要 Room 对象）

## 客户端入口
- [x] 大厅入口面板（`_entryPanel`）有"AI 对战"按钮（与"创建房间""加入房间"并列）
- [x] 点击按钮后直接进入对战（不经过建房流程）
- [x] AI 对战结束后"返回大厅"回到大厅入口面板
- [ ] AI 对战结束后"再来一局"可直接重开 AI 对战

## 兼容性
- [x] 不影响现有的双人联网对战流程
- [x] 不影响房间系统和大厅功能
- [x] 遵循项目规则：List 不用 HashSet、协程引用管理、动画状态守卫等
