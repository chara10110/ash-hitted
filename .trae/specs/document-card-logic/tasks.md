# Tasks

- [x] Task 1: 确认卡牌数据模型文档完整性 —— 验证 spec.md 中 GameCard / CardEffect / GameStats / GamePlayerState / GameState / GamePhase 的字段描述与实际代码一致
  - [x] 对比 [GameCard.cs](file:///d:/ugame/b001/Assets/Scripts/Server/GameCard.cs) 中的字段定义
  - [x] 对比 [GameLogic.cs](file:///d:/ugame/b001/Assets/Scripts/Server/GameLogic.cs#L4-L147) 中的状态类定义

- [x] Task 2: 确认卡牌库配置记录准确 —— 验证 10 张卡牌的 ID、名称、类型、效果、词条、牌库数量与 [CardLibrary.cs](file:///d:/ugame/b001/Assets/Scripts/Server/CardLibrary.cs) 一致

- [x] Task 3: 确认出牌结算流程记录准确 —— 验证 RequestPlayCard → ConfirmPlay → ResolveCard 的流程描述与 [GameLogic.cs](file:///d:/ugame/b001/Assets/Scripts/Server/GameLogic.cs) 实现一致

- [x] Task 4: 确认六大词条机制记录准确 —— 逐条验证 Response / Enhance / Instant / Return / Choice / Field 的实现描述

- [x] Task 5: 确认 Buff 系统记录准确 —— 验证 BuffDefs / BuffSystem 的工厂方法、结算逻辑、护盾抵消、中毒结算、清除逻辑与 [BuffSystem.cs](file:///d:/ugame/b001/Assets/Scripts/Server/BuffSystem.cs) 一致

- [x] Task 6: 确认增强系统记录准确 —— 验证 EnhanceSystem 的条件评估与效果应用逻辑与 [EnhanceSystem.cs](file:///d:/ugame/b001/Assets/Scripts/Server/EnhanceSystem.cs) 一致

- [x] Task 7: 确认回合流转与胜负判定记录准确 —— 验证 StartTurn / EndTurn / GetWinnerId 的实现描述
