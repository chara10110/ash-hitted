# 新手教学系统 Checklist

## 消息类型
- [x] `TYPE_TUTORIAL_START` 消息类型已添加到 `NetworkMessage.cs`

## 脚本化 AI
- [x] `TutorialAI.cs` 文件存在于 `Assets/Scripts/Server/`
- [x] 教学模式使用预设牌库序列
- [x] Step 1: AI 不出牌，等待玩家操作
- [x] Step 2: AI 按脚本出一张攻击牌
- [x] Step 3: AI 按脚本配合出牌

## 教学遮罩 UI
- [x] `TutorialOverlay.cs` 文件存在于 `Assets/Scripts/Client/`
- [x] 遮罩正确覆盖全屏，目标区域挖空可见
- [x] 气泡提示文字正确显示在高亮区域旁
- [x] 遮罩阻挡非高亮区域的点击
- [x] 遮罩有淡入/淡出动画

## 教学主控制器
- [x] `TutorialController.cs` 文件存在于 `Assets/Scripts/Client/`
- [x] Step 1 正确引导拖拽出牌和确认
- [x] Step 2 正确引导响应和出牌
- [x] Step 3 正确引导增强机制
- [x] 步骤间自动过渡
- [x] 教学完成面板显示正确
- [x] "跳过"按钮可随时退出教学

## GameManager 集成
- [x] `HandleTutorialStart()` 正确创建教学游戏
- [x] 教学游戏使用 TutorialAI 和预设牌库
- [x] 教学游戏不依赖房间系统

## 客户端入口
- [x] 主页面有"新手教学"按钮
- [ ] 首次进入主页面时弹出教学提示
- [x] 教学结束后"返回主页面"正确回到主页面
- [x] 教学结束后"开始正式对战"正确进入 AI 对战

## 兼容性
- [x] 不影响正常对战流程
- [x] 不影响 AI 对战流程
- [x] 教学模式下 GameController 正常工作
- [x] 遵循项目规则：协程引用管理、动画状态守卫、null 检查等
