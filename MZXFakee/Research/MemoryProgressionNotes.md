# 记忆、精粹与商店接入记录

工程：D:\other\Fork\MZXfake\MZXFakee。Unity 2022.3.62f3c1。
入口：Assets/MZX/Scenes/WorldPrototype.unity；程序：Builds/WorldPrototype/WorldPrototype.exe。

## 当前可用

- K 打开背包和六个技能槽，支持选择物品、翻页、装备 W/E 记忆、Q/W/E/R 镶嵌精粹、卸下及商人房间出售。
- 暗影之箭：原 4.5 秒冷却、245% AD、12 米距离、40→20 弹速、30 加减速、原曲线与碰撞宽度、最多三个目标；暴击率触发 80% 增伤和 50% 冷却返还。
- 青绿之剑：原 5.5 秒冷却、0.05 秒伤害延迟、原前方多边形，200% AD/AP 较高者伤害，2.25 米/0.15 秒突进。
- 高效精粹、自信精粹、致命精粹：原品质线性缩放、冷却公式、距离增伤和体力≥70%增伤条件；同类精粹全身只能装备一颗，Q/W/E/R 各有三个基础槽。
- D 火蜥粉末：等级一攻速增加 15%，每第四次基础攻击触发原爆炸与弹丸；D 为身份被动，不能装普通记忆。
- 普通森林奖励按首组“记忆、记忆、空、空”，后续“记忆、精粹、空、空”洗牌。一次奖励只有一件物品，可收进背包或直接装备。领取状态与商店库存按房间保存，返回不重刷。
- 商店为三件记忆与三件精粹，保留原商品数量抽取、common 价格与 0.7 出售价，购买扣减库存并生成独立物品。刷新按钮需白金币，金币不能代替。
- 原 W/E/D HUD 图标、圆形遮罩与 W/E 冷却显示；原商店卡片图标、名称、数量和价格已固定在各自边框中。

操作：WASD 移动、鼠标瞄准、左键普攻、Q 手炮、R 三连射、空格闪避。
1/2 施放 W/E 槽记忆，避免与 WASD 的 W 和 E 交互冲突。E 领取/商店/推进，K 背包，M/Tab 地图，C 角色，Esc 返回，F5 重开。

## 原资源和数据

模型、纹理、地图、字体、图标、动画、界面和特效均为本机原作资源，未生成或下载替代美术。
OriginalArt 为 1693 项，931371764 bytes。本次只增量导入所需依赖，保留现有字体和材质适配。
物品显示名取自 zh-CN 的限定区间，未向后扫描覆盖为 zh-TW。
完整字段依据：Research/original-progression-source.json、memory-progression-schema.json。
原逻辑依据：Research/OriginalCode/Dew.Core 的 RoomRewards、LootManager、HeroSkill、SkillTrigger、Gem、PropEnt_Merchant_Jonas，以及 Dew.Contents 对应技能/精粹类。
Unity 6 到 2022 的 shader 为兼容适配，原图形图尚未完整恢复。

## 仍需恢复

这仍是森林单英雄阶段成果。运行奖池只包含上述两种 common 记忆和三种 common 精粹，并非原作完整奖池。全部稀有度抽取、角色记忆、终极记忆、运气神龛、精粹合成/升级/拆解、梦尘和白金币掉落尚未接入。
奖励当前通过原奖励窗口交付，原锁定神龛和地面拾取物的完整世界交互尚未接入；首领奖励暂用森林结束提示，尚未恢复高稀有度奖励。
火蜥粉末/暗影之箭的原火焰、暗影元素反应，暴击属性传播和攻击特效联动尚未完整实现；当前恢复其基础伤害、轨迹和已列出的强化分支。
青绿之剑使用原伤害多边形和动画切片，原完整上下半身动画混合与曲线位移仍待校准。
击杀金币、经验、人物升级仍采用已有原型数值；商店 common 基础价格已对齐，不代表完整经济系统已经还原。
角色 Q/R 替换、其他角色、后续区域、跨区域流程、存档、联机、完整 UI 内容和首领全部招式仍待完成。
地形、植被和场景颜色仍需校准，原树木/过场缺失脚本警告保留待适配。

## 本轮验证

455 项检查通过，运行错误为 0。各报告如下：

- Research/memory-progression-release-report.json：300 项，UTC 2026-10-15T05:56:36.7903322Z。
- Research/memory-world-data-report.json：95 项，UTC 2026-10-15T05:48:02.5966995Z。
- Research/memory-combat-regression-report.json：60 项，UTC 2026-10-15T05:51:39.2814975Z。

构建与汇总：Research/memory-progression-build-result.json、memory-combat-build-result.json、MemoryProgressionValidationSummary.json。
离屏画面：Research/gameplay-equipment.png、gameplay-shop.png。测试均隐藏、静音，不打开前台窗口。
全路线测试直接击杀敌人加速推进，另行验证真实怪物攻击、记忆命中、精粹效果、强化箭、第四次普攻、实际 UI 点击、购买/出售、库存、返回与重开。自动检查不证明完整平衡或画面 1:1。
