# Checklist

- [x] `CanEndTurn()` 方法存在且判定逻辑复刻服务端（phase=Playing, isMyTurn, playCount<=0||handCount==0）
- [x] `RefreshTurnIndicator()` 使用 `CanEndTurn()` 决定 `_endTurnButton.interactable`
- [x] `CanEndTurn()` true 时按钮高亮（isPrimary: true）
- [x] `CanEndTurn()` false 时按钮禁用且普通样式（isPrimary: false）
- [x] `HandleResolve` 链路：结算后按钮状态正确更新
- [x] `HandleTurnStart` 链路：回合开始时按钮状态正确更新
- [x] `HandleStateUpdate` 链路：状态更新时按钮状态正确更新
