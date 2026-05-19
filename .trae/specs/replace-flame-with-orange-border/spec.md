# Replace Flame Effect with Orange Border Highlight Spec

## Why
当前的"Respond Flame"火焰特效包含程序化火焰纹理、焦痕、内光晕和16个火花粒子，视觉上过于沉重且与卡牌整体风格不够协调。需要替换为一圈精致的橙色高亮边框，与卡牌搭配自然、精致美观，同时保持"可反制"的视觉提示功能。

## What Changes
- 移除 FloatingCard 中的所有火焰特效代码（程序化纹理生成、焦痕、内光晕、火花粒子系统、相关动画协程）
- 新增橙色高亮边框特效：基于 UI Image + 程序化柔光纹理，环绕卡牌边缘的呼吸发光效果
- **BREAKING**: 删除 FlameParticle 内部类、所有静态缓存的火焰纹理/Sprite、CreateFlameParticles / AnimateParticles / EdgePoint / GetOrCreateFlameSprite / GetOrCreateScorchSprite / GetOrCreateInnerGlowSprite / GetOrCreateSparkSprite
- 保留 `SetRespondFlame(bool)` 公共接口不变，兼容 DraggableCard 和 GameController 的调用

## Impact
- Affected specs: game-ui-fix, polish-draw-ui-and-state-refresh
- Affected code: `Assets/Scripts/Client/FloatingCard.cs` (主要变更)，`DraggableCard.cs` 和 `GameController.cs` 无需修改

## REMOVED Requirements
### Requirement: Flame Particle System
**Reason**: 替换为更简洁的边框发光效果，不再需要火花粒子。  
**Migration**: 粒子相关代码全部移除，无迁移路径。

### Requirement: Programmatic Flame Texture Generation
**Reason**: 不再需要复杂的 Perlin 噪声火焰纹理。  
**Migration**: 替换为简单的径向渐变柔光纹理。

## MODIFIED Requirements
### Requirement: Respond Highlight Visual Effect
系统应当在可反制状态下，为手牌显示一圈精致的橙色高亮边框发光效果，作为视觉提示。

#### Scenario: 进入可反制状态时显示边框高亮
- **WHEN** GameController 调用 `SetRespondFlame(true)`
- **THEN** 卡牌四周显示柔和的橙色发光边框
- **AND** 边框具有呼吸动画（alpha 和轻微缩放的周期性变化）

#### Scenario: 退出可反制状态时隐藏边框高亮
- **WHEN** GameController 调用 `SetRespondFlame(false)`
- **THEN** 橙色发光边框平滑消失

#### Scenario: 边框高亮与卡牌自然融合
- **WHEN** 边框高亮处于激活状态
- **THEN** 发光效果应当从卡牌边缘向外渐隐，没有生硬的切割线
- **AND** 边框颜色应当使用温暖的橙色系(#FF8C00 ~ #FF6A00)，与卡牌色调和谐

## ADDED Requirements
### Requirement: Orange Border Highlight Configuration
系统应当提供可配置的橙色边框高亮参数。

#### Scenario: 默认配置
- **WHEN** 边框高亮首次创建
- **THEN** 使用预设的默认参数：发光宽度约12px、呼吸周期约2.5秒、alpha范围约0.45-0.85、缩放波动范围约±3%

### Requirement: Border Highlight Texture Generation
系统应当使用程序化生成的柔光纹理来实现边框高亮，而不依赖外部资源。

#### Scenario: 纹理生成
- **WHEN** 第一个边框高亮被创建
- **THEN** 生成一张带径向渐变的橙色调柔光纹理（中心透明，边缘发光）
- **AND** 纹理被缓存复用给后续所有卡牌
