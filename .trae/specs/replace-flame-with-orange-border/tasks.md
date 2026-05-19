# Tasks

- [x] Task 1: Remove all flame-related code from FloatingCard.cs
  - [x] SubTask 1.1: Replace flame config fields (`_flamePulseSpeed`, `_flameEdgeWidth`, `_flameInnerGlowWidth`, `_flameTextureSize`, `_flameParticleCount`) with new orange border config fields (`_borderGlowWidth`, `_borderBreathPeriod`, `_borderAlphaMin`, `_borderAlphaMax`, `_borderScalePulse`)
  - [x] SubTask 1.2: Remove flame GameObject/Image references (`_flameGo`, `_flameScorchGo`, `_flameInnerGo`, `_flameRect`, `_flameScorchRect`, `_flameInnerRect`, `_flameImage`, `_flameScorchImage`, `_flameInnerImage`, `_flameCoroutine`, `_flameParticles`), replace with border highlight references (`_borderGlowGo`, `_borderGlowRect`, `_borderGlowImage`, `_borderGlowCoroutine`)
  - [x] SubTask 1.3: Remove all static cached flame textures/sprites fields, replace with cached border glow texture/sprite (`_cachedBorderGlowTexture`, `_cachedBorderGlowSprite`)
  - [x] SubTask 1.4: Remove the FlameParticle inner class entirely
  - [x] SubTask 1.5: Remove the following methods: `CreateFlameParticles`, `AnimateParticles`, `EdgePoint`
  - [x] SubTask 1.6: Remove the following texture generation methods: `GetOrCreateFlameSprite`, `GetOrCreateScorchSprite`, `GetOrCreateInnerGlowSprite`, `GetOrCreateSparkSprite`
  - [x] SubTask 1.7: Remove `CreateFlame`, `DestroyFlame`, `AnimateFlame` methods

- [x] Task 2: Implement new orange border highlight effect
  - [x] SubTask 2.1: Implement `GetOrCreateBorderGlowSprite()` — generate a radial gradient soft glow texture (center transparent, edges warm orange #FF8C00-#FF6A00, soft fade)
  - [x] SubTask 2.2: Implement `CreateBorderGlow()` — create a border glow GameObject (Image overlay slightly larger than card, using the glow sprite) with proper RectTransform anchor/pivot
  - [x] SubTask 2.3: Implement `DestroyBorderGlow()` — stop animation coroutine, destroy all created GameObjects, null out references
  - [x] SubTask 2.4: Implement `AnimateBorderGlow()` coroutine — smooth breathing alpha oscillation and subtle scale pulse between `_borderAlphaMin` and `_borderAlphaMax`
  - [x] SubTask 2.5: Update `SetRespondFlame` to call `CreateBorderGlow` / `DestroyBorderGlow` instead of `CreateFlame` / `DestroyFlame`
  - [x] SubTask 2.6: Update `UpdateShadow` call in animate coroutine to remove flame tint logic, keep shadow at neutral color during breathing

- [x] Task 3: Verify the orange border highlight displays correctly on cards during respond state

# Task Dependencies
- Task 2 depends on Task 1
