# Tasks

- [x] Task 1: 新增网络消息类型
  - [x] SubTask 1.1: 在 `NetworkMessage.cs` 中添加 `TYPE_TUTORIAL_START` 常量

- [x] Task 2: 实现脚本化 AI `TutorialAI.cs`
  - [x] SubTask 2.1: 创建 `Assets/Scripts/Server/TutorialAI.cs`，继承 AIPlayer
  - [x] SubTask 2.2: 实现预设牌库 — 教学模式使用固定的牌库序列（CreateTutorialDeck）
  - [x] SubTask 2.3: 实现脚本化出牌 — AI 按预设步骤出牌（Step 1 不出牌，Step 2 出一张攻击牌，Step 3 委托 base）
  - [x] SubTask 2.4: 实现脚本化响应 — Step 1/2 中 AI 不响应，Step 3 委托 base

- [x] Task 3: 实现教学遮罩 UI `TutorialOverlay.cs`
  - [x] SubTask 3.1: 创建 `Assets/Scripts/Client/TutorialOverlay.cs`
  - [x] SubTask 3.2: 实现遮罩渲染 — 4 面板遮罩方案（上下左右围住高亮区域）
  - [x] SubTask 3.3: 实现气泡提示 — 文字气泡跟随高亮区域显示
  - [x] SubTask 3.4: 实现交互控制 — 遮罩阻挡非高亮区域的点击
  - [x] SubTask 3.5: 实现遮罩动画 — 淡入/淡出、高亮区域脉冲闪烁

- [x] Task 4: 实现教学主控制器 `TutorialController.cs`
  - [x] SubTask 4.1: 创建 `Assets/Scripts/Client/TutorialController.cs`
  - [x] SubTask 4.2: 实现 Step 1 逻辑 — 高亮手牌 → 等待拖拽 → 高亮确认 → 等待确认
  - [x] SubTask 4.3: 实现 Step 2 逻辑 — AI 出牌 → 高亮响应牌 → 等待响应/确认 → 玩家出牌
  - [x] SubTask 4.4: 实现 Step 3 逻辑 — 显示增强说明 → 等待出牌 → 显示增强触发
  - [x] SubTask 4.5: 实现步骤间过渡 — 完成一步后自动进入下一步
  - [x] SubTask 4.6: 实现教学完成面板 — "开始正式对战"和"返回主页面"按钮
  - [x] SubTask 4.7: 实现"跳过"按钮 — 随时可退出教学

- [x] Task 5: 修改 GameManager 支持教学模式
  - [x] SubTask 5.1: 添加 `HandleTutorialStart()` 方法 — 创建教学游戏（使用 TutorialAI + 预设牌库）
  - [x] SubTask 5.2: 注册 `TYPE_TUTORIAL_START` 消息处理器
  - [x] SubTask 5.3: 教学模式标记 — `_tutorialGameIds` 集合标识教学游戏

- [x] Task 6: 修改客户端入口
  - [x] SubTask 6.1: 在 `MainPageController.cs` 中添加"新手教学"按钮引用和点击处理
  - [ ] SubTask 6.2: 实现首次进入提示 — 新玩家首次进入主页面时弹出教学提示
  - [x] SubTask 6.3: 实现教学模式进入流程 — 发送 `TYPE_TUTORIAL_START` → 接收初始抽牌 → 进入游戏页
  - [x] SubTask 6.4: 实现教学结束处理 — "返回主页面"回到主页面，"开始正式对战"进入 AI 对战

- [x] Task 7: 教学与 GameController 集成
  - [x] SubTask 7.1: TutorialController 与 GameController 的事件对接 — 监听出牌、响应、结算等事件
  - [ ] SubTask 7.2: 教学模式下 GameController 的特殊处理 — 隐藏部分非教学 UI（如 Buff 面板、弃牌堆等）
  - [ ] SubTask 7.3: 教学模式下的拖拽控制 — 教学遮罩控制哪些牌可拖拽

# Task Dependencies

- Task 2 依赖 `ai-opponent` spec 的 AI 消息路由框架
- Task 3 独立，可与 Task 2 并行
- Task 4 依赖 Task 2 和 Task 3（需要 AI 和遮罩 UI）
- Task 5 依赖 Task 2（GameManager 需要调用 TutorialAI）
- Task 6 依赖 Task 1（客户端需要新消息类型）
- Task 7 依赖 Task 4 和 Task 5（需要教学控制器和游戏模式都就绪）
