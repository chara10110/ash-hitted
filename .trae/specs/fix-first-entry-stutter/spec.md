# 修复首次进入主页面流场图淡出后卡顿 Spec

## Why
首次进入 MainPage 时，过场遮罩淡出过程中，流场背景动画会卡一下（单帧卡顿）。仅首次进入出现，后续进入正常。

## 根因分析

### 为什么之前的方案无效
- **注销 overlay Canvas**：无效，因为 `CanvasGroup.alpha` 变化不触发 Canvas rebuild
- **去掉 SetActive(false)**：无效，因为 SetActive(false) 不是卡顿原因

### 真正的根因：Breathe 协程每帧触发 MainPage Canvas rebuild

UIBackgroundLighting 的 5 个 Breathe 协程每帧修改 `Image.color`（alpha 值按正弦波变化）。每次修改都标记 Image 为 dirty → Unity 在下一帧重建 MainPage Canvas 的批处理几何体。

**首次进入时**：
1. MainPage Canvas 包含 8 个 BackgroundLighting Image 层 + FlowMap RawImage + 4 个 ButtonEdgeHighlight 等大量新 UI 元素
2. 这些元素的 CanvasRenderer 首次参与批处理计算
3. Unity 需要为新元素建立批处理映射（哪些渲染器可以合并、材质/纹理排序等）
4. 淡出期间 Breathe 协程继续每帧触发 rebuild → 某一帧的批处理重建开销超出帧预算 → 单帧卡顿

**后续进入时**：
1. UI 元素已经存在，批处理映射已建立
2. Breathe 触发的 rebuild 只需更新颜色值，批处理结构不变 → 开销极小

### 为什么 FlowMap 不受影响
FlowMap shader 使用 `_Time.y` 驱动动画，这是 shader uniform 变化，不触发 Canvas rebuild。FlowMap 动画在 Canvas 不 rebuild 的情况下也能正常运行。

## What Changes
- 在 TransitionOverlay 的 FadeOut 之前，暂停 UIBackgroundLighting 的 Breathe 协程
- FadeOut 完成后恢复 Breathe 协程
- 淡出期间 MainPage Canvas 不被 rebuild，使用最后一次优化好的批处理几何体渲染
- FlowMap 动画不受影响（shader uniform 独立于 Canvas rebuild）

## Impact
- Affected code: `Assets/Scripts/Common/TransitionOverlay.cs`, `Assets/Scripts/Common/UIBackgroundLighting.cs`

## Requirements

### Requirement: 淡出期间暂停 Breathe 协程
UIBackgroundLighting 提供 `Paused` 属性。Breathe 协程在 `Paused=true` 时跳过颜色更新。TransitionOverlay 在 FadeOut 前设 `Paused=true`，FadeOut 后设 `Paused=false`。

#### Scenario: 首次进入主页面
- **WHEN** StartPage→MainPage 过渡完成，开始淡出
- **THEN** Breathe 协程暂停，MainPage Canvas 不被 rebuild
- **AND** 流场背景动画不卡顿
- **AND** FlowMap shader 动画继续正常运行

#### Scenario: 淡出完成后
- **WHEN** FadeOut 动画结束
- **THEN** Breathe 协程恢复，背景光照继续呼吸效果
- **AND** 恢复时相位跳变不可感知（暂停仅 0.4s，呼吸周期 7-19s）

#### Scenario: 后续进入
- **WHEN** 再次触发过场到 MainPage
- **THEN** 行为一致，Breathe 在淡出期间暂停

#### Scenario: 无 UIBackgroundLighting 的过渡
- **WHEN** Lobby→Game 等不涉及 MainPage 的过渡
- **THEN** FindObjectOfType 返回 null，无暂停操作，行为不变
