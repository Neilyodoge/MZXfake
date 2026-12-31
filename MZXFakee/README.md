# MZXFakee

<!-- NATIVE_CURRENT_ENTRY -->
在 Unity 中打开 Assets/MZXNative/Scenes/Splash.unity 并点击 Play。开场跳过设置已保存；Native Play 会自动隔离旧 Resources，停止后恢复。当前进展为 Editor-only。

已安装：16 个 Native Shader 的 115 项颜色属性恢复为 Color，补回 6 项 MainColor 标记；修正 OriginalUISprite 缺少 INNEROUTLINE 时误用 ONLYINNEROUTLINE 的分支；恢复一份原树叶材质的 _ALPHATEST_ON，并修正恢复脚本的开关判定，原 _AlphaClip=0.5、_Cutoff=0.45 保留。

Editor 已验证天赋四类高亮和详情可读、颜色与描边检查、升级灯两次自然亮灭，以及两轮 Play/Stop 资源隔离与恢复；最终编译错误为 0。

天赋背景射线与细线仍需调整；森林截图中的白树、蓝白亮团仍未通过视觉验收。Alpha 修复后尚未重跑全森林画面对比。本轮源码尚未重新打包；现有 Builds/FullGame/MZXFakeeFull.exe 尚未包含这些 Editor 修复。

完整游戏、清关动态 UI、原作同种子出生点和整体视觉等价仍未完成。旧 Player 的失败结果及全部证据见 [完整移植记录](Research/FullGamePort/README.md)。

下面保留早期构建与 WorldPrototype 的历史记录。
<!-- /NATIVE_CURRENT_ENTRY -->

《梦之形》完整复刻进行中，Unity 2022.3.62f3c1。当前为拉塞尔塔的森林与破碎雪山基础玩法、成长和跨区流程，尚非完整游戏。
模型、地图、动画、纹理、图标、字体、界面和特效均使用本机原作资源。

## 原完整运行程序兼容移植（历史构建记录）

原运行库、40,522 项原资源、8,769 个运行根 GUID 与原场景已接入 Assets/MZXNative。入口为 Assets/MZXNative/Scenes/Splash.unity，196 个原场景加入正式构建；旧原型保留。

本轮原资源包和正式 Player 已构建成功，Player 为 Succeeded，0 errors。隐藏、静音验收通过原启动、动画引用、大厅和森林战斗房间观察，运行错误 0；测试只临时替换显式诊断探针，正式 Shader 与玩法运行库保留，探针现已恢复。

血条材质所有者冲突、生成器遗漏字体方法及两个后处理引用已修复。原作同种子出生点、更多房间／区域、清关动态 UI、存档和整体视觉尚待验收，仍有植被和粒子 Shader 需要适配。

详情：[完整移植记录](Research/FullGamePort/README.md)、[本轮验收](Research/FullGamePort/native-current-production-validation.json)。下面原型说明与历史检查不能替代原完整入口的验收。

## 原作出生点与实际刷新修复（2026-10-16）

恢复 43 房间、75 分区的原保存三角形采样；普通怪保留原 3 米最小距离，固定出生点不再随机换位。修复难度初始化把怪物送回预制体原点的问题，并补上上下层导航和窄平台重试。两个程序已更新，2410 项后台隐藏静音检查通过，运行错误 0；另有 9,600 个原采样参考坐标和随机状态核对一致。

详情：[修正记录](Research/OriginalSpawnRestoreNotes.md)、[验证汇总](Research/OriginalSpawnValidationSummary.json)。最终坐标尚未做原作同种子画面对照。

## 地面与地形渲染修正（2026-10-16）

修复地面用全局 0.56 平滑度覆盖原各层 0 值造成的反光；发光与材质参数按层覆盖混合，禁用地形层不再漏色，恢复噪声贴图缩放/偏移。森林植被仍使用原配色。两个程序已更新，587 项后台隐藏静音检查通过，运行错误 0。逐像素视觉还原仍需原作参考。

详情：[修正记录](Research/SurfaceRenderingNotes.md)、[验证汇总](Research/SurfaceRenderingValidationSummary.json)。

## 打开与运行

主场景：Assets/MZX/Scenes/WorldPrototype.unity。
程序：Builds/WorldPrototype/WorldPrototype.exe。
开始梦境后选择地图相邻节点，进入战斗区触发多波怪物。清理全部分区后解锁可能出现的记忆/精粹神龛，靠近按 E 使用，拾取出现的物品后继续选路。物品可以留在原房间，返回后继续领取。商人房间可购买和出售，击败森林首领后等待灵魂，E 选择免费强化物品，领取货币和星尘，再 E 进入破碎雪山；雪山首领奖励领取后可结束当前梦境。

- WASD 移动，鼠标瞄准，左键普攻，Q 手炮，R 三连射，空格闪避。
- 1/2 施放 W/E 记忆；D 火蜥粉末为被动。手炮/粉末附加火焰，第四次普攻的粉末弹丸命中燃烧目标时增伤 100%；暗影之箭叠加暗元素，提高后续暗伤害。冰之盾提供护盾并在结束时爆炸和回复，流星连续附加光元素。黑色长矛刺击、眩晕并拉拢；敏捷斩击突进时不可阻挡，首次命中返还冷却；沁爽水枪有三次充能，命中敌人眩晕，命中友军回复并清除燃烧。
- K 背包与装备，选择物品后点击 W/E 装记忆，点击 Q/W/E/R 镶嵌精粹；支持翻页、卸下、放在地上和商人房间出售。地面记忆优先装备空 W/E，同类已装备精粹在拾取时自动合并品质。
- M/Tab 地图，C 角色，E 神龛/拾取/商店/推进，Esc 暂停/返回，F5 重开。

## 已接入

原主菜单、暂停、设置、指南、详情、背包装备、奖励、六件商品商店、森林结束提示与 HUD。
森林 25 个原房间、42 个分区多边形、原出生节点、导航、屏障、多波刷怪、返回与重开。
原甲虫、吐丝蜘蛛、战士蜘蛛、猎犬、树人和森林首领；森林首领已接回普通/困难两套技能池的核心招式，其余怪物恢复基础攻击与部分特殊技能。
暗影之箭、青绿之剑、冰之盾、流星、黑色长矛、敏捷斩击、沁爽水枪，高效/自信/致命精粹、D 火蜥粉末被动与燃烧增伤联动；普通奖励队列、商店数量/价格、背包、装备和出售。
原记忆/精粹神龛、清场解锁、单次使用、原拾取模型与出现时序、跨房间保留、背包放下/拾回、空槽自动装备和同类已装备精粹合并。
原火焰、寒气、光、暗元素状态：燃烧、移动/普攻减速、同元素伤害增幅、叠层与到期清除，血条原元素图标和层数。冰之盾支持护盾扣伤、破盾/到期爆炸、按命中人数回血和结束后冷却；流星连续落下光属性弹丸。

黑色长矛护盾增伤与强化回血、敏捷斩击沿途单次命中与冷却返还、沁爽水枪多目标判定与顺序充能；眩晕阻断移动/攻击，暂停冻结控制和充能时钟，换槽保留充能，W/E HUD 显示充能数字与进度。

20 种新增原精粹，覆盖元素转化、条件增伤、施放增益、治疗/护盾、低血量救援和新房间奖励。普通/稀有按原权重和品质区间抽取；护甲与普攻暴击、原品质缩放接入实际战斗和角色详情。
K 背包可用梦尘升级记忆/精粹、合并同类精粹、拆解未装备物品；地面物品靠近 F 连按三次拆解。升级精粹 +50 品质，升级多充能记忆保留充能进度，原 HUD 显示梦尘。保留背包便捷升级入口；地图词条中的原闪耀之井已接入，靠近 E 可强化已装备物品及 Q/R/D。

闪耀之井的原比例、原地图图标和反复强化接入关卡。起点黄金/梦之尘碎片，战斗房间的原概率资源、受损/击碎状态保留、原金币/梦之尘光球磁吸、转场结算与重开清理已可用。左键攻击资源；地面拆解后等光球飞到角色，钱包才到账。井界面当前复用背包面板。

击杀掉落原经验与金币光球，原HUD经验条和30级英雄成长已接入。升级增加原生命/攻击/法强并回复部分缺失生命；Q/R/D与装备记忆仍由梦尘单独强化。暂停、跨房分包结算与重开清理覆盖这些奖励。

首领死亡后等待 4 秒生成原灵魂，0.75 秒后 E 使用；已装备记忆免费 +1 级、精粹 +80 品质，强化弹丸命中才生效。按原时序释放金币/梦尘和普通难度 18 星尘，地面星尘靠近 E 拾取，原 HUD 显示本局钱包。首领高概率/普通怪按血量概率掉落原回复球，治疗弹丸命中一次回复 12.5% 最大生命。首领后继续探索、返回结算、暂停/重开与防重复奖励已覆盖。

## 本轮歇斯底里与爪击渲染

森林首领灵魂有原 10% 概率掉落独特记忆“歇斯底里”，地面 E 拾取后空 W/E 自动装备，离开再返回可继续领取；不进入普通神龛或商店奖池。按 1/2 蓄力 0.5 秒后狂怒 6 秒，向鼠标移动，左右爪持续造成暗影伤害并逐目标治疗，低于 40% 生命时治疗为 2.5 倍；可翻滚、不可阻挡，状态结束才开始 15 秒冷却。水银精粹与负 50% 速度效果按原同组计算，死亡/换装/切房和重开会清理状态。

接入七组原效果、原裁剪动画、灯光和狂怒后处理；修复 Main_tex 原纹理未进入 Shader 导致爪击实心色块的问题，保留原透明笔触。W/E HUD 显示状态时间，难度 HUD 已移到房间状态下方。两个程序已更新，最终 1860 项后台隐藏静音检查通过，运行错误 0，适配/UI Shader 错误/警告 0；原资源依赖的构建警告保留。

详情：[歇斯底里记录](Research/HysteriaNotes.md)、[最终验证汇总](Research/HysteriaValidationSummary.json)。其他角色、后续区域、完整奖池、存档、联机和逐像素视觉还原仍未完成。

## 前轮难度与选择流程

主菜单已接四档原难度选择、原大厅面板和图标。新局固定当局难度；返回标题修改选项后继续梦境保留旧局，HUD 和结算显示当局名称。敌人血量/伤害/速度/攻速/技能加速、首领护甲、普通分区人口、治疗和回复球概率接入原修正。困难首领按原四区域一轮中选 0/0/1/2 个区域决定，不会将所有高难度首领强行切换为困难技能池。

四档首领灵魂实际发放并拾取 16/18/20/23 星尘。最终 1389 项后台隐藏静音检查通过，运行错误 0，Shader 错误/警告 0；原资源缺失组件的构建警告保留。完整环境等级、预测采样、追踪者/多人规则、完整动画混合仍待接入。
详情：[难度与菜单记录](Research/DifficultyNotes.md)、[最终验证汇总](Research/DifficultyValidationSummary.json)。

## 前轮森林首领

普通首领已接回递增环形弹幕、三波树刺震地、蓄力突进与连续闪步。困难变体支持直线攻击、三轮弯曲树带、原怪物召唤和低血量追踪攻击；主菜单已接四档原难度；困难技能池按原每轮选区规则进入实际游玩。

32 处原 FX、20 个新增原材质、原线形预警填充/透明度与暂停时钟已接入。召唤怪使用分区节点且不掉落收益；玩家/首领死亡、换房和重开会清理所属攻击。首领死亡继续进入灵魂强化和森林结算。

最终构建 1,177 项检查全部通过，运行错误 0，Shader 错误/警告 0。含首领专项与自主 AI 131 项、森林 659 项、UI 113 项、GPU 214 项、独立战斗 60 项；均在后台隐藏、静音完成。
详情：[首领战斗记录](Research/ForestBossCombatNotes.md)、[验证汇总](Research/ForestBossValidationSummary.json)。环境等级/多人倍率、部分原 FX 运算及逐帧视觉仍待恢复。

## 此前渲染与特效

世界版和独立战斗版已更新。恢复 373 个原材质、59 个 GPU 着色器家族、25 个房间的昼夜与 Volume、水面/天空、粒子流和 47 个 UI 材质。UI 图集边界、遮罩和动态生命刻度已接入。

新增 7 个原 Galaxy 材质的星云/云层 Cubemap 渲染；实体溶解与正面、阴影、深度、法线同步。8 组角色/怪物美术配置按原死亡行为、动画速度及时序处理，3 个原死亡特效可实际触发，重开恢复可见性。三类 Sine 粒子读取原 Custom1 曲线，爆炸球使用原噪声、渐变及边缘/地面交接参数。

前轮 1,375 项检查通过，编译错误、运行错误和 Shader 警告 0，后台隐藏静音。原 shader 运算源码没有导出，复杂效果仍是适配重建，整款游戏尚未完整还原。
详情：[最新渲染记录](Research/AdvancedRenderingNotes.md)、[验证汇总](Research/RenderingValidationSummary.json)、[前次光照/UI记录](Research/RenderingNotes.md)。

## 还原范围与验证

普通神龛和商店包含七种 common 记忆、23 种精粹（11 普通、12 稀有）；首领另有独特记忆“歇斯底里”，尚非完整奖池。其他记忆和精粹、完整攻击效果/状态链、其他神龛与完整编辑模式、拾取到手中、白金币掉落、完整经济、环境等级/完整难度规则、其他角色、后续区域、存档和联机仍待恢复。
8 区域的原地图算法与 182 房间配置已恢复，当前实际玩法和美术覆盖森林。渲染已接入原材质、昼夜光照、Volume、地面/植被、水面/天空、粒子和 UI 动效；复杂 ShaderGraph 与逐像素颜色仍需校准。原缺失组件警告保留。

前轮首领奖励 1264 项检查通过，运行错误 0，后台隐藏静音。详情：[首领灵魂与回复球](Research/BossRewardNotes.md)、[验证汇总](Research/BossRewardValidationSummary.json)。
前轮击杀成长：[GrowthNotes.md](Research/GrowthNotes.md)、GrowthValidationSummary.json（985 项主检查、65 项专项）。
前轮闪耀之井与探索收益：[EconomyNotes.md](Research/EconomyNotes.md)、EconomyValidationSummary.json（937项主检查、69项专项）。
前轮精粹与成长：[BuildcraftNotes.md](Research/BuildcraftNotes.md)、BuildcraftValidationSummary.json（1292 项主检查、275 项隔离）。
前轮三记忆扩充：[MemoryExpansionNotes.md](Research/MemoryExpansionNotes.md)、MemoryExpansionValidationSummary.json（784 项主回归、130 项隔离）。
前轮寒气/光元素记录：Research/ColdLightNotes.md、ColdLightValidationSummary.json（702 项主回归、87 项隔离）。
上一轮火/暗元素记录：Research/ElementalNotes.md、ElementalValidationSummary.json。
神龛/地面拾取记录：Research/WorldLootNotes.md、WorldLootValidationSummary.json。
上一轮记忆/精粹记录：Research/MemoryProgressionNotes.md、MemoryProgressionValidationSummary.json。
之前的森林界面/分区记录：Research/GameplayPrototypeNotes.md；地图算法：Research/WorldPrototypeNotes.md。
独立战斗场景：Assets/MZX/Scenes/CombatPrototype.unity；程序：Builds/CombatPrototype/CombatPrototype.exe。
原数据和恢复参考：Research/OriginalCode、original-progression-source.json、memory-progression-schema.json、forest-monsters-schema.json、forest-encounters-schema.json、RecoveredWithScripts_Unity2022/ExportedProject。

## 最新进度：破碎雪山

新增雪山 18 个原房间、33 个分区和 6 种敌人，接入森林后的跨区流程，保留装备和成长。恢复原雪地/冰晶/极光材质与特效，接入基础雪山战斗和斯科尔部分招式。最终后台静音检查 1439 项通过，运行异常 0。完整范围及待还原内容见 [SnowNotes](Research/SnowNotes.md)，验证见 [SnowValidationSummary](Research/SnowValidationSummary.json)。


## 最新试玩反馈修复（已验证）

修正森林/雪山怪物出生点：采用原分区多边形、Ground、导航、完整路径和间距校验。修正头顶/左下角血条的刻度、颜色、残影、护盾与重开缓存。过关转场采用原贴图和0.5秒曲线，全屏遮盖后切房，揭开后恢复输入，修正纹理边界和透明端点。

世界版和独立战斗版已更新。最新472项专项通过（全房间411、战斗61），运行异常0，构建错误0；保留原资源依赖警告。既有植被/地面颜色差异仍需校准，整款游戏和逐像素还原尚未完成。

详情：[试玩反馈修复记录](Research/PlaytestFixNotes.md)、[验收汇总](Research/PlaytestFixValidationSummary.json)。
