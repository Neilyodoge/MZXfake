# 击杀奖励与英雄成长

工程 D:\other\Fork\MZXfake\MZXFakee，Unity 2022.3.62f3c1。
主场景 Assets/MZX/Scenes/WorldPrototype.unity；运行 Builds/WorldPrototype/WorldPrototype.exe。

## 本轮可玩变化

森林怪物死亡接入原类别金币与经验规则，光球飞到角色后才进入钱包或经验条。原小/中/大经验球与金币球按每球数额选型，按原正常路径分三包、余数放第一包，第二/三包隔帧生成。暂停停止飞行和分包时钟；换房把已飞行与尚未生成的收益结算一次；重开丢弃这些收益。

死亡回调核对怪物属于当前 encounter、已经死亡且尚未登记，重复回调、资源或未登记对象不能获得击杀奖励。资源黄金与梦尘仍走前轮各自领取链，不混入英雄经验。英雄死亡后停止领取，重开重置；首领胜利界面打开前结算当前收益，避免暂停后漏掉经验。

## 原参数与计算

按带字段的原导出 Resources/gss/GSS - Default.asset 核对，实际 maxHeroLevel=30，覆盖 DewGameplayExperienceSettings 的 C# 默认20。英雄每级所需经验为 (int)((50+10*level)*Pow(1.2,level))，1–3级依次72、100、138。经验跨多个等级保留余量，当前适配满级后清零经验、经验条显示满；满级不会新掉经验球。

Forest 是区域0、单人、默认倍率1。本轮精确接入此配置分支；其他难度/词条、玩家被动和联机倍率及原全局随机流尚未接入。
基础经验为 5×类别倍数，原调整值随机取整后乘全局倍率及0.9–1.1扰动，再按死亡掉落脚本截断到整数。甲虫类别 Lesser 倍数0.25；蜘蛛/猎犬/树人为 Normal 倍数1；森林首领 Boss 倍数16。单人通常分别0–2、4–5、72–87经验；不能沿用此前临时的5/20/150。
金币类别基础数值分别0.15、0.8、0；同样有0.9–1.1扰动，并使用原随机取整。普通怪物平均0.8金币，允许某次为0。首领死亡金币为0，原首领房间的独立结算奖池尚未恢复。本轮没有额外伪造首领金币或房间收益。

拉塞尔塔原 baseStats：生命220、攻击43、法强41；scalingStats：每级攻击+1、法强+1，最大生命=220×(1+0.2×(level-1))，2级264、4级352、30级1496。
升级先增加最大生命差额到当前生命，再回复缺失生命×Clamp(0.2-oldLevel×0.0075,0.05,1)。例如1级生命100升级到2级先补44，再回复23.1，生命167.1/264。成长传给实际普攻、技能伤害和详情面板。英雄经验升级不提升Q/R/D或装备记忆的等级；这些继续用井的梦尘强化。

## 原美术与显示

本轮新增15项原资源/4,325,284 bytes，累计2140项/1,001,728,391 bytes，逐项SHA256核对。使用原三档经验/金币光球、HeroLevelUp特效及既有原HUD经验条，不生成替代美术。
经验球保留原运动参数：6米吸引、0.5米拾取半径、0.2秒延迟、0.5秒超时磁吸、速度和20%扰动；金币各档使用各自原加速值与0.25秒超时磁吸。
原XP条接入实际经验比例、0.1秒平滑填充和原UpDelta缩放；原边框、底图、填充贴图与颜色保留。原流动纹理/叠加材质的完全等价仍未实现。

离屏检查发现通用材质转换漏掉CenterGlow的叠加混合、HDR发光强度，HeroLevelUp漏掉_MaskTex/_FixedMaskTex及_TintColor。已在新视觉副本中按原贴图与参数接回；新增适配遮罩shader只负责采样原资源，原文件保留。经验球可见、升级梁不再是无遮罩面片，但完整噪声/扭曲/层叠及HDR呈色还未等价。截图也仍能看到植物、背景、部分其他特效和HUD材质的适配问题。

## 验证

985项主检查通过，另有65项成长专项通过，运行错误0。主检查为最终森林流程、前轮经济、独立战斗、世界地图及115项原数据/资源/材质审计；详见GrowthValidationSummary.json。
专项覆盖真实弹丸击中原怪、真实死亡回调、类别统计与扰动、分包、磁吸、到账、暂停、重复领取、受损生命升级、连续升级、角色详情、满级、跨房间队列结算、重开、死亡禁止领取和首领胜利结算。
首次截图取景未覆盖光球；随后近景发现材质遗漏并修正，重建后再次运行专项和森林流程通过。拍摄/阈值验证的额外经验、光球与伤害源仅由 --mzx-growth-test 注入，正式开局没有测试资金或测试升级。
森林全流程包含受控清场与模拟输入，不能证明完整游戏平衡或美术等价；金币改为原低数值后，部分商人路径因余额不足执行拒购检查，因此检查总数与前轮不同。
最终构建森林0 errors/41原资源警告，独立战斗0 errors/32原资源警告。全部测试后台隐藏、静音，原资源缺失脚本警告保留。

## 仍待还原

仍是森林单角色阶段。完整首领奖池、回复球/药剂、星尘与白金币收入、难度与词条经济、全部角色和后续区域、原编辑模式、存档与联机没有完成。原HUD、美术与特效也尚未完全等价。
前轮井与资源：EconomyNotes.md、EconomyValidationSummary.json；配装成长：BuildcraftNotes.md。
代码：Gameplay/HeroGrowth、HeroGrowthCatalog、MonsterDrops、CurrencyPickup、ForestEncounter；UI/OriginalCombatHud；Editor/OriginalGrowthSetup.Connect；Combat/OriginalGrowthMask.shader。
来源：GameManager.GetExpDropFromEntity/GetKillGoldAmount、PickupManager.HandleDeathDrop/DropExpRoutine/DropGoldRoutine、Hero.exp/maxExp/OnHeroLevelUp、EntityStatus.CalculateStats/OnLevelChanged、UI_EntityExpBar、UI_GenericBar、Hero_Lacerta.prefab。
备份：Research/GrowthBackups/20261015-*。
