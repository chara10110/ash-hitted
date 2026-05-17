# Checklist

- [x] Server.cs 的 switch 中补充了 `TYPE_GAME_CHOICE_SELECT` 和 `TYPE_GAME_RESPOND` 的转发分支
- [x] Client.cs 注册了 `TYPE_ERROR` handler，并暴露 `OnGameError` 事件
- [x] GameController 中 `HandleResolve` 解析所有 ResolveInfo 字段并显示结算面板
- [x] 结算面板显示卡牌名称、各项伤害/效果数值（物伤、法伤、真伤、淬毒、护盾、回复、HP损失）
- [x] 结算面板 2-3 秒后自动关闭切换到游戏主界面
- [x] 对手 `playCount` 在游戏主面板正确显示
- [x] 双方 `damageTakenLastTurn` 在游戏主面板正确显示（0 时不显示或显示"-"）
- [x] GameController 中有 `ShowErrorTip` 方法，3 秒自动消失
- [x] 整体编译无报错
