---
name: "ugame-rules"
description: "MANDATORY for ALL tasks in this Unity card game project. Loads critical coding rules, conventions, and pitfall warnings. Invoke BEFORE writing ANY code, fixing bugs, refactoring, or adding features. This project has 34+ documented bugs that will recur if rules are ignored."
---

# UGame 项目规则（必读）

> 在对此项目进行**任何代码修改**之前，必须先完整阅读本规则文件。
> 项目历经 34 个 spec 迭代，下面每一条规则背后都有已修复过的严重 bug。

## 第一步：读取完整规则文件

立即用 Read 工具读取 `.trae/rules/project_rules.md`，获取完整规则。

## 核心禁忌速查（违反必出严重 bug）

| # | 规则 | 错误做法 | 正确做法 |
|---|------|---------|---------|
| 1 | **手牌/牌库禁止用 HashSet** | `HashSet<int> handCardIds` | `List<int>`，按位置索引删除 |
| 2 | **禁止 `!= default(Vector2)` 判未初始化** | `pos != default` | 用 `bool _initialized` 标记 |
| 3 | **HomePosition 是唯一归位位置** | 多处维护独立位置副本 | 仅 HandCardArranger 写入，其他只读 |
| 4 | **归位用直算不用隐式转换** | `SetParent(p, true)` | `SetParent(p, false)` + 直接赋值 `anchoredPosition` |
| 5 | **协程必须有引用管理** | `StartCoroutine(X())` 无引用 | `_cr = StartCoroutine(...)` + 启前停旧 |
| 6 | **动画必须有状态守卫** | 无标记，并行执行 | `_isAnimating` 等 bool 守卫 |
| 7 | **静态动画方法必须 null 检查** | 不检查直接访问 | `if (param == null) yield break;` |
| 8 | **OnDestroy/OnDisable 清理协程** | 不清理 | StopCoroutine + 重置所有状态标记 |
| 9 | **对手手牌 ID 不可泄露** | 传 `handCardIds` | 仅传 `handCardCount` |
| 10 | **拖拽检查 playCount > 0 和 handCount > 0** | 只检查 phase | 四个条件同时检查 |
| 11 | **_canRespond 仅防守方** | 出牌方也设 true | 出牌方强制 false |
| 12 | **刷新不走全量 Destroy+Instantiate** | BuildHandCards 全量重建 | 一次 Init + Add/Remove 增量 |
| 13 | **TCP Send 必须线程安全** | 无锁并发写 | lock 保护 |
| 14 | **动态按钮容器必有 LayoutGroup** | 无布局组件 | VerticalLayoutGroup |
| 15 | **FindObjectOfType 改用 SerializeField** | FindObjectOfType<T>() | [SerializeField] 拖拽引用 |

## 架构约定

- 客户端/服务端共享 DTO 定义在 `GameDataTransferObjects.cs`，禁止各自定义
- 消息分发用字典映射 `_messageHandlers[msg.type](msg)`，不用大型 switch
- 守卫模式：`TryGetGame` / `RequireLoggedInAndInRoom`
- 共享工具在 `Common/`：UIHelper、UIAnimationHelper、CardEffectHelper、NetworkStreamReader

## 关键文件

| 文件 | 大小 | 说明 |
|------|------|------|
| `Assets/Scripts/Server/GameLogic.cs` | ~177KB | 核心游戏逻辑 |
| `Assets/Scripts/Server/GameManager.cs` | - | 游戏房间管理、消息路由 |
| `Assets/Scripts/Client/GameController.cs` | ~249KB | 客户端主控制器 |
| `Assets/Scripts/Common/GameDataTransferObjects.cs` | - | 共享 DTO |
| `Assets/Scripts/Server/CardLibrary.cs` | - | 155 张卡牌定义 |
