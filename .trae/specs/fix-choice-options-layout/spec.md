# 抉择选项布局修复 Spec

## Why
当净化卡牌打出后，抉择面板上的 3 个选项按钮全部重叠在一起，因为 `_choiceOptionsContainer` 没有任何自动布局组件（LayoutGroup），所有实例化的按钮使用相同的默认锚点位置 (0,0)，导致视觉上挤成一团、无法正常点击。

## What Changes
- 在 `SetupContainers()` 中为 `_choiceOptionsContainer` 添加 `VerticalLayoutGroup` 组件，使选项按钮垂直排列、互不重叠

## Impact
- Affected specs: check-choice-system（抉择系统审查）
- Affected code: [GameController.cs](file:///d:/ugame/b001/Assets/Scripts/Client/GameController.cs) — `SetupContainers()` 方法

## 根因分析

[GameController.SetupContainers](file:///d:/ugame/b001/Assets/Scripts/Client/GameController.cs#L210-L226) 只对 `_drawCardContainer` 调用了 `SetupContainerLayout`，**没有对 `_choiceOptionsContainer` 做任何布局设置**。

[GameController.SetupContainerLayout](file:///d:/ugame/b001/Assets/Scripts/Client/GameController.cs#L228-L238) 会给容器添加 `HorizontalLayoutGroup` 并配置居中排列和间距。

而 [GameController.HandleChoiceRequest](file:///d:/ugame/b001/Assets/Scripts/Client/GameController.cs#L398-L453) 直接 `Instantiate(_choiceOptionPrefab, _choiceOptionsContainer)`，没有任何定位逻辑。预制体默认中心锚定 (0,0) 位置，3 个按钮全部堆叠在同一位置。

## ADDED Requirements
### Requirement: 抉择选项按钮垂直排列
系统 SHALL 在抉择面板上以垂直列表形式展示所有选项按钮，按钮之间应有合理的间距，不应重叠。

#### Scenario: 净化卡牌打出 3 个选项
- **WHEN** 玩家打出「净化」卡牌
- **THEN** 抉择面板上显示 3 个垂直排列的选项按钮，间距合理，文字完整可见

#### Scenario: 含有任意数量选项的 Choice 卡牌
- **WHEN** 玩家打出任意含有 N 个选项的 Choice 卡牌
- **THEN** 抉择面板上显示 N 个垂直排列的选项按钮，自动适配数量

## MODIFIED Requirements
（无）

## REMOVED Requirements
（无）
