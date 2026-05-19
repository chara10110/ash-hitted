# Tasks

- [x] Task 1: 创建全局 UI 样式配置脚本 UIStyleConfig.cs
  - [x] 定义全局颜色常量：主背景色、面板背景色、主文本色、次要文本色、强调色、危险色、成功色、禁用色
  - [x] 定义标准圆角、间距、字体大小常量
  - [x] 提供静态工具方法 ApplyButtonStyle / ApplyPanelStyle / ApplyTextStyle 供各处调用

- [x] Task 2: 更新 UIHelper.cs 统一 CanvasScaler 配置
  - [x] 将 matchWidthOrHeight 改为 1.0（以宽度匹配）
  - [x] 新增 EnsurePanelAnchor 方法：根据参数设置 RectTransform 锚点为常用预设（居中、顶部全宽、底部全宽、左上角等）
  - [x] 新增 ApplyDropShadow 方法：为 UI 元素添加程序化阴影效果

- [x] Task 3: 扩展 UIAnimationHelper.cs 添加面板切换动画
  - [x] 新增 FadeIn / FadeOut 协程：通过 CanvasGroup alpha 实现淡入淡出
  - [x] 新增 ScalePopIn / ScalePopOut 协程：缩放弹出/收回效果
  - [x] 新增 SwitchPanel 方法：统一处理 HidePanel + ShowPanel 的组合动画

- [x] Task 4: 修正 card.prefab 预制体
  - [x] 将卡片尺寸从 86×108 调整为 120×160（3:4 比例）
  - [x] 确保锚点为居中 (0.5, 0.5)
  - [x] 子文本 CardNameText 初始设为禁用，锚点填满父级
  - [x] 添加 Image 组件的 preserveAspect 设置

- [x] Task 5: 美化开始页面 (StartPageController)
  - [x] 在 Start 中调用 UIStyleConfig 应用全局按钮/面板/文本样式
  - [x] 将主按钮组（连接、注册、登录）改为左下角垂直排列
  - [x] 设置按钮固定于右上角 (anchorMax=(1,1), anchorMin=(1,1), pivot=(1,1))
  - [x] 为各弹窗（网络设置、注册、登录）应用圆角半透明深色面板 + 居中显示
  - [x] 提示文字居中于画面上方

- [x] Task 6: 美化大厅页面 (LobbyController)
  - [x] 在 OnEnable 中调用 UIStyleConfig 应用全局按钮/面板/文本样式
  - [x] 左侧操作按钮列固定左边栏，垂直均匀分布
  - [x] 右侧房间列表 panel 填充剩余区域，表头行与数据行样式统一
  - [x] 房间玩家列表面板美化，使用圆角半透明面板
  - [x] 状态提示文字固定底部居中
  - [x] 设置面板固定右上角

- [x] Task 7: 美化游戏页面 (GameController)
  - [x] 在 OnEnable 中调用 UIStyleConfig 应用全局按钮/面板/文本样式
  - [x] 重构 ShowGamePanel 中双方信息区的布局锚点修正调用：对手信息固定顶部全宽，我方信息固定底部全宽
  - [x] 手牌容器固定在底部信息区上方
  - [x] 中央展示区 (centerCardArea) 固定在画面中央
  - [x] 回合指示器与倒计时文案显眼（较大字号，明确颜色）
  - [x] 操作按钮（结束回合、确认出牌）固定在右下角
  - [x] 各弹窗面板（_drawPanel, _resolvePanel, _confirmPanel, _choicePanel, _endPanel）统一圆角半透明深色弹窗风格，居中显示
  - [x] 替换 HideAllPanels 调用为带过渡动画的面板切换

- [x] Task 8: 修正 DraggableCard 拖拽表现
  - [x] 卡片拖拽时微放大（1.05x -> 1.1x 已实现，保持不变）
  - [x] 拖拽中卡片添加半透明阴影或发光边框效果
  - [x] 中央放置区在可放置时显示高亮提示（可选）

# Task Dependencies
- Task 2 依赖 Task 1（需要 UIStyleConfig 中的常量）
- Task 3 可与 Task 1,2 并行
- Task 4 独立，可并行
- Task 5,6,7 均依赖 Task 1,2,3（需要样式和动画工具）
- Task 8 可与 Task 7 并行
