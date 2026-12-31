# 黑色长矛、敏捷斩击与沁爽水枪还原记录

工程：D:\other\Fork\MZXfake\MZXFakee，Unity 2022.3.62f3c1。
主场景：Assets/MZX/Scenes/WorldPrototype.unity。
程序：Builds/WorldPrototype/WorldPrototype.exe。

## 本轮可用

现有四种记忆之后新增原作普通记忆「黑色长矛」「敏捷斩击」「沁爽水枪」。名称从原 MainLocalization 简体中文条目核对。神龛、商店和背包共用七种 common 记忆奖池，三种 common 精粹沿用现有实现。K 打开背包、装备 W/E，1/2 施放。

- 黑色长矛：前方 2.5×6.5 米矩形、偏移 (0,3.25)，造成 230% AD 暗伤害，眩晕 0.45 秒，并在 0.075 秒内向刺击中线拉拢（随机偏移幅度 0.35）。前摇 0.175 秒，后摇 0.125 秒，冷却 5 秒。按暴击率强化，增伤 100%、标记暴击，每命中一个敌人回复 20% AD；回复每级增加 0.25×0.5。对护盾额外造成 100% 伤害，倍率只作用于护盾扣除，不会扩大穿透护盾后扣除的生命。
- 敏捷斩击：在 0.22 秒内以 EaseOutQuad 向前突进至多 5.5 米，受导航边界限制。按原 1.5×2.5 米、偏移 (0,0.61) 矩形沿途扫掠，造成 220% AD 伤害，每个目标每次施放只命中一次。冷却 7 秒，首次命中仅一次返还剩余冷却 40%。突进期间不可阻挡，拒绝眩晕与击退，仍可受伤。
- 沁爽水枪：三次储存充能，4 秒顺序回复一个，前摇 0.05 秒。12 米射程、速度 30、半径 1、前置 1.25 米，使用原水平和竖直曲线，不被地形消散。穿过多个不同实体，每个只命中一次；敌人受 1 点伤害和 1.5 秒眩晕，友军回复 70% AP 并只清除 Fire，召唤物额外回复 40%。当前实际玩法仍为单人无召唤，友军/召唤分支通过隔离实体命中验证。

三项伤害/水枪回复按原 ScalingValue 每级增加 0.25。完整原护甲与通用暴击系统尚未接入，现有数值检查基于当前战斗适配层。

## 控制、充能与界面

- CombatEntity 接入眩晕和不可阻挡时钟，受 tenacity、控制免疫和无敌影响。眩晕阻断玩家施放、森林小怪实际移动/攻击，暂停动画 mixer。暂停自然冻结时钟；禁用、死亡、重置和换房清控制，换房清仍运行的技能动作与弹丸。
- 水枪充能按记忆实例 id 保存，在 W/E 间交换或卸下到背包后保留，不能通过换槽刷新。普通单充能技能保留原槽位冷却，防交换绕过。背包中的多充能继续回复；掉到地上时不在库存，当前暂停计时，原作该细节尚未专门对齐。
- 百分比冷却返还回复当前排队的充能，最多三次。W/E 原 Multiple Charges 模板绑定 Charge Fill 与 Charge Text，实际 HUD 显示剩余次数和回复进度。
- 黑色长矛强制拉拽与眩晕并存，拉拽结束后敌人保持眩晕，再恢复移动。

## 来源与资源

原规则来自 Research/OriginalCode/Dew.Contents 的 Ai_C_DarkSpear、St_C_DarkSpear、Ai_C_SwiftSlash、St_C_SwiftSlash、Ai_C_SparklingWaterGun、St_C_SparklingWaterGun；通用参考为 Dew.Core 的 StunEffect、UnstoppableEffect、ScalingValue。
字段与原特效子树记录在 Research/memory-expansion-schema.json。完整字段导出与旧美术导出 GUID 不同，按相对路径匹配，不直接移植 GUID。

本轮新增 69 项原美术/13,752,717 bytes，累计 1,937 项/979,683,531 bytes。逐项 SHA-256 核对本机原导出，图标、动画、纹理与粒子均来自原作。只在新生成的纯视觉副本移除不可用逻辑，原导入资源和缺失组件警告保留。使用既有 URP14 透明遮罩适配；没有重新覆盖整套原 UI。

部分候选技能（例如 IceBolt、SpearThrow、LuckyHammer）恢复代码为空体或参考程序集，本轮选择原字段和逻辑完整的三项，没有据图标猜造它们的规则。

## 验证

512 项完整森林玩法、95 项世界数据、60 项独立战斗回归、117 项原美术/参数核对，共 784 项通过，运行错误 0。另有 130 项隔离检查通过，含重复的火/暗/冰/光检查，不重复计入 784。
检查包含实际命中、护盾倍率、强化回血、拉拽和眩晕分离、敌人眩晕结束后恢复、免疫、突进扫掠且只命中一次、水枪敌人/友军/召唤回复、只清 Fire、三次充能与第四次拒绝、换槽防刷新、暂停冻结、顺序回复、冷却返还和真实 UI 点击。

首次隔离检查将长矛尚未结束的强制拉拽误计为眩晕期间走动；检查等待 0.1 秒使 0.075 秒拉拽结束，再采样眩晕下 0.15 秒移动，完整隔离重跑通过。玩法完整回归也已重跑通过。
Research/gameplay-memory-expansion-inventory.png 与 gameplay-memory-expansion-hud.png 已实际查看，新记忆图标、描述、装备和水枪三次充能清晰可见。
森林最新增量构建成功，0 errors/0 warnings；此前完整构建的 37 项原缺失组件警告保留。独立战斗构建成功，0 errors/28 项原资源警告。两个程序均更新。所有测试后台隐藏、静音运行并已退出。

这些是受控数值、时间推进、实际 UI 点击与加速清场回归，不能代替原作完整平衡和全场景画面比对。

## 尚待恢复

当前仍是森林单角色切片。完整暴击/护甲/攻击效果、全部记忆和精粹、完整友军与召唤玩法、其他神龛、拾取到手中/拆解、完整经济、首领全部招式、其他角色/区域、存档与联机尚未完成。
轨迹、场景材质、光照、植被及其他瞬时技能特效仍需逐项校准；离屏截图中的森林外侧白色地面尚未解决，不能视为原作画面等价。

代码入口：Combat/LacertaMemoryExpansion、CombatEntity、CombatAnimation、CombatProjectile、OriginalIceShield、SkillCharges；Gameplay/MemoryProgression；UI/OriginalSkillHud；Editor/OriginalMemoryExpansionSetup.Connect（只追加新三项）。
备份：Research/MemoryExpansionBackups/20261015-*。前轮记录：ColdLightNotes.md、ColdLightValidationSummary.json。
