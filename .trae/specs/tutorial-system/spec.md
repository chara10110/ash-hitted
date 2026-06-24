# 新手教学 3 步引导 Spec

## Why

项目有 152 张卡牌、9 种关键字、30+ 种 Buff、增强/取消/抉择/场地/占卜/姿态等复杂机制，但没有任何新手引导。新玩家进入后面对完整的对战界面会感到困惑，不知道如何出牌、什么是响应、增强如何触发。需要一个分 3 步的引导式教学，让新玩家在 5 分钟内掌握核心玩法。

## What Changes

- 新增 `TutorialController.cs`（客户端）：教学主控制器，管理 3 个教学步骤的流程
- 新增 `TutorialStepConfig.cs`（客户端）：教学步骤配置数据（高亮区域、提示文字、目标条件）
- 新增 `TutorialOverlay.cs`（客户端）：教学遮罩层（半透明遮罩 + 高亮框 + 气泡提示）
- 新增 `TutorialAI.cs`（服务端）：脚本化 AI，按预设序列出牌（用于教学模式）
- 修改 `MainPageController.cs`：主页面新增"新手教学"按钮
- 修改 `GameManager.cs`：支持教学模式（使用脚本化 AI + 预设牌库）
- 新增网络消息类型 `TYPE_TUTORIAL_START`：请求开始教学

## Impact

- Affected specs: `ai-opponent`（教学模式复用 AI 对战的消息路由机制）
- Affected code:
  - `Assets/Scripts/Client/TutorialController.cs` — 新文件，教学主控制器
  - `Assets/Scripts/Client/TutorialOverlay.cs` — 新文件，教学遮罩和提示 UI
  - `Assets/Scripts/Server/TutorialAI.cs` — 新文件，脚本化 AI
  - `Assets/Scripts/Server/GameManager.cs` — 教学模式支持
  - `Assets/Scripts/Network/MainPageController.cs` — 新增教学按钮
  - `Assets/Scripts/Network/NetworkMessage.cs` — 新增消息类型

## ADDED Requirements

### Requirement: 教学入口

系统 SHALL 在主页面提供"新手教学"按钮，新玩家首次进入时主动提示。

#### Scenario: 新玩家首次进入
- **WHEN** 新注册玩家首次进入主页面
- **THEN** 弹出提示"是否开始新手教学？"
- **AND** 玩家可选择"开始教学"或"跳过"

#### Scenario: 老玩家手动进入
- **WHEN** 玩家在主页面点击"新手教学"按钮
- **THEN** 直接进入教学模式

### Requirement: 教学 Step 1 — 认识你的手牌

教学第一步 SHALL 教会玩家基本的拖拽出牌操作。

#### Scenario: Step 1 流程
- **WHEN** 教学开始
- **THEN** 进入简化对战（vs 脚本化 AI）
- **AND** 玩家手牌固定为 3 张简单 Level 1 攻击牌
- **AND** 显示教学遮罩，高亮手牌区域，气泡提示"拖拽这张牌到对战区中央"
- **AND** AI 不行动（等待玩家操作）

#### Scenario: 玩家完成拖拽出牌
- **WHEN** 玩家将手牌拖拽到中央区域
- **THEN** 播放出牌动画和中央展示
- **AND** 气泡提示变为"点击确认按钮完成出牌"
- **AND** 高亮确认按钮

#### Scenario: 玩家确认出牌
- **WHEN** 玩家点击确认按钮
- **THEN** 卡牌结算，显示伤害数字
- **AND** 气泡提示"很好！你成功打出了一张牌"
- **AND** 自动进入 Step 2

### Requirement: 教学 Step 2 — 伤害与响应

教学第二步 SHALL 教会玩家伤害结算和响应机制。

#### Scenario: Step 2 流程
- **WHEN** 进入 Step 2
- **THEN** 玩家手牌刷新为 2 张攻击牌 + 1 张 Response 关键字牌
- **AND** AI 出一张简单的攻击牌
- **AND** 气泡提示"对手出牌了！你手中有响应牌，可以拖拽来反制"
- **AND** 高亮可响应的手牌（橙色边框）

#### Scenario: 玩家选择不响应
- **WHEN** 玩家点击确认（不响应）
- **THEN** AI 的牌正常结算
- **AND** 气泡提示"如果不响应，对手的牌就会生效。下次试试用响应牌反制"
- **AND** 进入玩家回合，引导玩家出牌

#### Scenario: 玩家使用响应牌
- **WHEN** 玩家拖拽 Response 牌到中央
- **THEN** 气泡提示"响应成功！对手的牌被无效化了"
- **AND** 进入玩家回合

#### Scenario: Step 2 完成
- **WHEN** 玩家在自己的回合打出一张牌并确认
- **THEN** 气泡提示"你已经掌握了出牌和响应！"
- **AND** 自动进入 Step 3

### Requirement: 教学 Step 3 — 增强与策略

教学第三步 SHALL 教会玩家增强（Enhance）机制和回合策略。

#### Scenario: Step 3 流程
- **WHEN** 进入 Step 3
- **THEN** 玩家手牌刷新为 2 张有增强条件的牌 + 1 张普通牌
- **AND** 气泡提示"这些牌有增强效果——满足条件时会变得更强"
- **AND** 高亮增强词条区域

#### Scenario: 增强触发引导
- **WHEN** 玩家出的第一张牌满足了第二张牌的增强条件
- **THEN** 气泡提示"看到了吗？增强条件满足了，下一张牌会更强！"
- **AND** 高亮增强条件变化

#### Scenario: Step 3 完成
- **WHEN** 玩家完成 Step 3 的出牌
- **THEN** 气泡提示"教学完成！你已经掌握了核心玩法"
- **AND** 显示"开始正式对战"和"返回主页面"两个按钮

### Requirement: 教学 UI 遮罩系统

教学 SHALL 使用遮罩+高亮+气泡的组合 UI 来引导玩家注意力。

#### Scenario: 遮罩显示
- **WHEN** 教学需要引导玩家注意某个区域
- **THEN** 显示半透明黑色遮罩覆盖整个屏幕
- **AND** 目标区域挖空（高亮可见）
- **AND** 目标区域旁显示气泡提示文字

#### Scenario: 遮罩交互
- **WHEN** 遮罩显示时
- **THEN** 只有高亮区域可以交互（遮罩阻挡其他区域的点击）
- **AND** 玩家完成目标操作后遮罩自动消失

### Requirement: 教学可跳过

#### Scenario: 跳过教学
- **WHEN** 教学过程中玩家点击"跳过"按钮
- **THEN** 立即退出教学，回到主页面
- **AND** 不影响后续再次进入教学

### Requirement: 教学模式与正常对战的关系

教学 SHALL 复用正常对战的游戏逻辑和 UI，但使用脚本化 AI 和预设牌库。

#### Scenario: 教学模式初始化
- **WHEN** 服务端收到 `TYPE_TUTORIAL_START`
- **THEN** 创建教学专用游戏（使用 TutorialAI 替代 AIPlayer）
- **AND** 牌库预设为教学专用卡牌序列（确保玩家和 AI 拿到指定的牌）
- **AND** 人类玩家使用默认配置（无需 IronConfig）

#### Scenario: 教学模式客户端
- **WHEN** 客户端进入教学模式
- **THEN** GameController 正常初始化和显示
- **AND** TutorialController 叠加在 GameController 之上（控制遮罩和提示）
- **AND** 教学步骤进度由 TutorialController 根据游戏事件驱动

## MODIFIED Requirements

### Requirement: MainPageController 页面流程

主页面新增"新手教学"按钮。首次进入主页面时弹出教学提示弹窗。

### Requirement: GameManager 教学模式

GameManager 需要支持教学模式：当收到 `TYPE_TUTORIAL_START` 时，使用 TutorialAI 和预设牌库创建游戏。

## REMOVED Requirements

无

## 依赖关系

- 本 spec 依赖 `ai-opponent` spec 的 AI 消息路由机制（Task 3）
- TutorialAI 复用 AIPlayer 的消息路由框架，但使用脚本化决策替代智能评估
