# 卡牌动效全面升级 · 规范文档

## 设计哲学 (Design Philosophy)

> **「有重量的纸牌」**
>
> 卡牌不是平面的 UI 元件,而是有物理质量的实体物件。
> 浮动暗示其在桌面上的存在,阴影随层级变化表达"拿起"和"放下"的重量转移。
> 动效克制、精确,每一步都有因果逻辑 — 不求炫技,但求可信。

### 动效核心构想 (Interaction Thesis)

| # | 动效 | 情感诉求 | 物理隐喻 |
|---|------|---------|---------|
| 1 | 悬浮呼吸 | 卡牌是"活"的,在等待你的选择 | 桌面纸牌被微气流扰动 |
| 2 | 悬停抽出 | 「这张牌准备好了」 | 手指靠近时牌自然抬起 |
| 3 | 拾起变大一回落 | 确认操作意图,允许反悔 | 拿起一张牌看,又放回去 |
| 4 | 落地打出 | 打出有力度,决策不可逆 | 拍在桌上,弹跳稳定 |
| 5 | 抽牌入场 | 新资源加入,期待感 | 牌从牌库滑入手中 |
| 6 | 排列滑入 | 手牌有序重组,不突兀 | 多米诺骨牌依次到位 |
| 7 | 音效 | 多感官反馈闭环 | 纸张摩擦 + 拍击 |

---

## 一、卡牌悬浮浮动效果

### 视觉描述

手牌区中的每张卡牌持续做微小的上下浮动运动,同时阴影跟随位置偏移变化。
浮动幅度极小(约 ±3px),周期约 2.5-3.5 秒,每张牌相位随机偏移,避免同步运动显得机械。

### 参数

| 参数 | 值 | 说明 |
|------|----|------|
| 浮动幅度 | ±3 px | anchoredPosition.y 偏移范围 |
| 浮动周期 | 2.5 ~ 3.5 秒(随机) | 每张牌独立随机 |
| 随机相位 | 0 ~ 周期 | 初始相位均匀随机,避免同步 |
| 缓动函数 | Sine 波 | `Mathf.Sin(time * 2π / period)` |
| 悬停时暂停 | 是 | 鼠标悬停时暂停浮动,由悬停动画接管 |

### 阴影细节

- **现有阴影**: `UIHelper.ApplyDropShadow()` 已用子 GameObject + `ShadowColor`(0,0,0,0.35) 实现
- **动态调整**: 浮动上升时阴影 offset 略大(距离感增强),alpha 略低;下降时 offset 略小,alpha 略高
- 阴影 offset 随浮动在 `(3,-3)` ~ `(6,-6)` 之间平滑变化
- 阴影 alpha 随浮动在 `0.28` ~ `0.40` 之间平滑变化

### 技术方案

- 新增组件: `FloatingCard` (挂载到卡牌 GameObject)
- 使用 `Update()` + `Mathf.Sin` 做正弦浮动
- 在 `OnEnable` 中随机化周期和相位
- 暴露 `public bool Paused { get; set; }` 供悬停动画暂停使用
- 持有对 shadow GameObject 的引用,实时更新其 RectTransform offsetMin/offsetMax 和 Image.color

```
文件: Assets/Scripts/Client/FloatingCard.cs (新建)
挂载: card.prefab 上添加 FloatingCard 组件
```

---

## 二、手牌悬停抽出动画

### 视觉描述

鼠标指针停留在手牌区某张卡牌上时(不点击),该卡牌平滑向上抽出约 15px,
同时轻微放大(1.0 → 1.05),阴影加深变大。
鼠标离开时平滑复原。整个过程约 0.2 秒,使用 ease-out 缓动。

### 参数

| 参数 | 值 | 说明 |
|------|----|------|
| 上移距离 | 15 px | anchoredPosition.y 偏移(相对于原位) |
| 放大倍数 | 1.05 | localScale 倍率 |
| 动画时长 | 0.2 秒 | 抽出和复原均用此时间 |
| 缓动函数 | easeOutBack | 轻微过冲,有弹性感 |
| 阴影深度 | alpha 0.35 → 0.50 | 悬停时阴影更浓 |
| 阴影偏移 | (4,-4) → (8,-8) | 悬停时阴影更远 |

### 触发条件

- `IPointerEnterHandler` — 鼠标进入 → 开始抽出动画
- `IPointerExitHandler` — 鼠标离开 → 开始复原动画
- 拖拽开始时(`OnBeginDrag`) → 立即复原并暂停悬停检测
- 暂停 `FloatingCard` 的浮动

### 技术方案

- 新增组件: `HoverableCard` (挂载到卡牌 GameObject)
- 实现 `IPointerEnterHandler`, `IPointerExitHandler`
- 使用协程驱动动画,存储原始位置/缩放用于复原
- 需要 `FloatingCard` 组件的引用以暂停/恢复浮动
- 与 `DraggableCard` 协同: 拖拽开始时会触发 `OnEndDrag` 的 pointerExit 逻辑,因此需要在 `DraggableCard.OnBeginDrag` 中通知 `HoverableCard` 强制重置

```
文件: Assets/Scripts/Client/HoverableCard.cs (新建)
挂载: card.prefab 上添加 HoverableCard 组件
修改: DraggableCard.cs — OnBeginDrag 中通知 HoverableCard
```

---

## 三、拖拽拾起效果 & 松手回落

### 视觉描述

**(拖出时)** 卡牌被拖拽的瞬间,不是简单跟随鼠标,而是表现出"被拿起"的效果:
- 从手牌区位置快速上浮 20px,放大到 1.25x
- 阴影大幅扩散(offset 12/-12, alpha 0.5) — 仿佛牌离桌面更远了
- 有一个轻微的旋转(-3° ~ +3° 之间随机),模拟拿起时的不规则角度
- 动画 0.15 秒,easeOutBack

**(松手未打出时)** 卡牌平滑飞回手牌区原位:
- 缩放 1.25x → 原始缩放
- 阴影恢复
- 旋转归零
- 动画 0.3 秒,easeOutCubic

### 参数

| 参数 | 值 | 说明 |
|------|----|------|
| 拖出上浮距离 | 20 px | 相对于原来悬浮位置的额外偏移 |
| 拖出放大 | 1.25x | 相比原 1.8x 的额外倍率 |
| 拖出动画时长 | 0.15 秒 | 拾起动画 |
| 拖出缓动 | easeOutBack | 有弹性 |
| 随机旋转 | -3° ~ +3° | 均匀随机 |
| 回落动画时长 | 0.3 秒 | 当前是 0.2 秒 Linear |
| 回落缓动 | easeOutCubic | 先快后慢,有减速感 |

### 技术方案

- **修改**: `DraggableCard.cs` 的 `OnBeginDrag` — 增加上浮/旋转/阴影动画
- **修改**: `DraggableCard.cs` 的 `ReturnToOriginalPosition` — 改用 easeOutCubic,增加 0.3 秒,同时还原阴影和旋转
- 获取或创建阴影引用,在拖拽起落时动态调整
- 获取 `FloatingCard` 引用并暂停其浮动

```
修改文件: Assets/Scripts/Client/DraggableCard.cs
```

---

## 四、打出落地效果 & 衔接中央展示

### 视觉描述

当卡牌被拖入中央区打出时,展现三段式动画:

1. **飞向中央** (0.15s) — 卡牌从拖拽位置快速移动到中央展示区上方,缩放从 1.25x → 1.0x
2. **落地弹跳** (0.3s) — 卡牌快速落到展示区,有轻微弹跳:
   - y 方向: 从上方落下 → 穿透目标 y → 回弹 → 稳定在目标 y
   - 使用 easeOutBounce 或分阶段手动缓动
   - 阴影在落地瞬间变深(alpha 0.5 → 0.6)再恢复
3. **放大展示** (0.2s) — 落定后放大到 2.2x,展示在中央区

### 参数

| 阶段 | 时长 | 缓动 | 缩放变化 | 阴影 |
|------|------|------|---------|------|
| 飞向中央 | 0.15s | easeInQuad | 1.25x → 1.0x | 跟随 |
| 落地弹跳 | 0.30s | easeOutBounce | 1.0x | alpha 先深后浅 |
| 展示放大 | 0.20s | easeOutBack | 1.0x → 2.2x | alpha 0.35 |

### 技术方案

- **修改**: `GameController.ShowCardInCenter()` — 不再直接 Instantiate + Destroy,改为:
  1. 打出时,将手牌 GameObject 从手牌容器移出到根 Canvas
  2. 播放三段动画序列
  3. 动画结束后替换为静态展示卡牌(或直接保留为展示卡)
- 新增方法: `GameController.PlayCardLandingAnimation(GameObject cardGo)`
- 使用协程序列串联三阶段动画

```
修改文件: Assets/Scripts/Client/GameController.cs
```

---

## 五、抽卡动画

### 视觉描述

当玩家从牌库抽到新卡时:
1. 卡牌从抽牌堆位置(屏幕上方或侧方)生成
2. 以弧线轨迹飞入手牌区末尾
3. 飞入过程中缩放从 0.5x → 1.8x
4. 到手牌区后,触发手牌排列动画(效果七)

参数:

| 参数 | 值 | 说明 |
|------|----|------|
| 起始位置 | 抽牌堆 UI 位置 | 从 `_drawPileCountText` 附近 |
| 终点位置 | 手牌容器末尾 | 新卡在手牌最后 |
| 动画时长 | 0.4 秒 | |
| 缓动 | easeOutCubic | 弧线轨迹 |
| 弧线高度 | 80px | 抛物线最高点偏移 |
| 起始缩放 | 0.5x | |
| 终点缩放 | 1.8x | 与手牌区缩放一致 |

### 技术方案

- **修改**: `GameController.BuildHandCards()` — 当前每次全量销毁重建,需要改为增量更新
- 新增方法: `GameController.AnimateDrawCard(int cardId)` — 创建临时卡牌 GameObject,播放飞入动画,到位后挂入手牌容器
- 弧线轨迹: 使用贝塞尔曲线(起始点、控制点、终点)
- 动画结束后触发手牌排列动画(效果七)

```
修改文件: Assets/Scripts/Client/GameController.cs
```

---

## 六、音效

### 抽牌音效

- 声音特征: 轻快的纸张滑动声,0.3 秒
- 播放时机: 抽卡动画开始时
- 资源: `Assets/Resources/Sounds/draw.mp3` / `.wav`

### 打牌音效

- 声音特征: 有力的拍击桌面声,0.3 秒
- 播放时机: `DraggableCard.OnBeginDrag` 时播放(即开始拖拽瞬间)
- 资源: `Assets/Resources/Sounds/play_card.mp3` / `.wav`

### 技术方案

- **修改**: `AudioManager.cs` — 添加 SFX 播放支持
  - 新增第三个 AudioSource(`_sfxSource`),不循环,用于一次性音效
  - 新增 `public static void PlaySFX(AudioClip clip, float volume = 0.7f)`
  - 新增 `[SerializeField] private AudioClip _drawCardSound;`
  - 新增 `[SerializeField] private AudioClip _playCardSound;`
  - 新增 `public AudioClip DrawCardSound => _drawCardSound;`
  - 新增 `public AudioClip PlayCardSound => _playCardSound;`
- **修改**: `DraggableCard.OnBeginDrag` — 调用 `AudioManager.PlaySFX(AudioManager.Instance.PlayCardSound)`
- **修改**: `GameController.AnimateDrawCard` — 调用 `AudioManager.PlaySFX(AudioManager.Instance.DrawCardSound)`

```
修改文件: Assets/Scripts/Common/AudioManager.cs
修改文件: Assets/Scripts/Client/DraggableCard.cs
修改文件: Assets/Scripts/Client/GameController.cs
需要资源: Assets/Resources/Sounds/draw.mp3 (由用户提供或使用临时音效)
需要资源: Assets/Resources/Sounds/play_card.mp3 (由用户提供或使用临时音效)
```

---

## 七、手牌排列动画

### 视觉描述

当手牌发生增删变化时(抽到新卡、打出卡牌),相邻卡牌不是瞬间跳跃到新位置,
而是像多米诺骨牌般依次平滑位移到位。

每张牌依次延迟 0.05 秒开始移动,平移时长 0.25 秒,easeOutCubic。

### 参数

| 参数 | 值 | 说明 |
|------|----|------|
| 位移时长 | 0.25 秒 | 单张牌移动到新位置的时间 |
| 序列延迟 | 0.05 秒/张 | 相邻牌的错开时间 |
| 缓动 | easeOutCubic | 先快后慢,有减速感 |

### 关键问题

当前 `GameController.BuildHandCards()` 全量销毁并重建手牌 — 这完全不适合做排列动画。
需要改为**增量更新**:

1. 服务器下发 `GameStateUpdate` 时携带变化信息(而非全量状态)
2. 或者客户端 diff 新旧 handCardIds,找出增加/减少的卡牌

### 技术方案

- **新增组件**: `HandCardArranger` — 挂载到手牌容器 GameObject
  - `public void ArrangeCards()` — 读取当前所有子对象的 RectTransform,计算目标位置,依次播放位移动画
  - 使用协程: 遍历每个子对象,设置延迟 `i * 0.05f`,用 0.25s easeOutCubic 移动到目标位置
  - 目标位置由 HorizontalLayoutGroup 的布局计算结果决定
- **修改**: `GameController.BuildHandCards()` — 改为智能更新:
  1. 对比新旧 handCardIds
  2. 移除已不在手牌中的卡牌(播放淡出动画)
  3. 保留仍在手牌中的卡牌(不重建)
  4. 新增手牌中新增的卡牌(可能需要抽卡动画)
  5. 调用 `HandCardArranger.ArrangeCards()`

```
新增文件: Assets/Scripts/Client/HandCardArranger.cs
修改文件: Assets/Scripts/Client/GameController.cs
```

---

## 修改文件汇总

| 文件 | 操作 | 说明 |
|------|------|------|
| `Assets/Scripts/Client/FloatingCard.cs` | **新建** | 卡牌悬浮浮动 + 动态阴影 |
| `Assets/Scripts/Client/HoverableCard.cs` | **新建** | 悬停抽出/复原动画 |
| `Assets/Scripts/Client/HandCardArranger.cs` | **新建** | 手牌排列动画 |
| `Assets/Scripts/Client/DraggableCard.cs` | **修改** | 拖拽拾起效果、回落动画、音效触发 |
| `Assets/Scripts/Client/GameController.cs` | **修改** | 落地动画、抽卡动画、增量手牌更新 |
| `Assets/Scripts/Common/AudioManager.cs` | **修改** | SFX 音效播放能力 |
| `Assets/Scripts/Common/UIAnimationHelper.cs` | **修改** | 新增缓动函数 (easeOutBack, easeOutBounce, easeOutCubic) |
| `Assets/Prefabs/card.prefab` | **修改** | 添加 FloatingCard、HoverableCard 组件; 确保有阴影子对象 |

### 音效资源需求

| 资源 | 路径 | 说明 |
|------|------|------|
| `draw.wav` / `draw.mp3` | `Assets/Resources/Sounds/` | 抽牌音效 |
| `play_card.wav` / `play_card.mp3` | `Assets/Resources/Sounds/` | 打牌音效 |

---

## 实现顺序

按依赖关系,建议以下实现顺序:

```
第一步:  UIAnimationHelper 扩展     ← 新增缓动函数,后续全部依赖
第二步:  FloatingCard               ← 基础悬浮效果,无外部依赖
第三步:  HoverableCard              ← 依赖 FloatingCard(暂停/恢复)
第四步:  DraggableCard 改造          ← 依赖 FloatingCard + HoverableCard
第五步:  AudioManager SFX 扩展       ← 音效基础设施
第六步:  HandCardArranger           ← 排列动画,无强依赖
第七步:  GameController 改造         ← 落地+抽卡动画,依赖以上全部
第八步:  card.prefab 配置            ← 挂载新组件,配置阴影子对象
```

---

## 边界情况 & 注意事项

1. **卡牌销毁时** — 必须停止所有协程(`FloatingCard`, `HoverableCard`, 动画协程), 参考 `DraggableCard.OnDestroy`
2. **网络延迟** — 如果服务器连续快速下发状态更新,需避免动画重叠: 新的排列动画开始时取消正在进行的排列动画
3. **对手回合** — 对手回合时,我方手牌不应响应悬停和拖拽(当前 `DraggableCard` 已通过阶段判断控制)
4. **无图卡牌** — 使用卡牌名文本显示的卡牌同样需要所有动效,阴影需应用在父级 GameObject
5. **音效缺失** — 如果未配置音效资源,`AudioManager.PlaySFX` 应静默跳过,不报错
6. **性能** — 浮动使用 `Update` + `Mathf.Sin`,每张牌独立。10 张牌以内性能无忧
