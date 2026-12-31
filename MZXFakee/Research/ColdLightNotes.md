# 寒气、光元素与冰之盾/流星还原记录

工程：D:\other\Fork\MZXfake\MZXFakee，Unity 2022.3.62f3c1。
主入口：Assets/MZX/Scenes/WorldPrototype.unity。
程序：Builds/WorldPrototype/WorldPrototype.exe。

## 本轮可用

- 在现有暗影之箭、青绿之剑之后新增原作普通记忆「冰之盾」「流星」。名称核对 MainLocalization 的简体中文文本，图标、动画和粒子特效来自原作。神龛、商店和背包均使用四种记忆奖池。
- K 打开背包，装入 W/E，1/2 施放；地面拾取仍优先装备空 W/E。
- 冰之盾：单人切片对自身施加 130% AP 护盾，持续 3 秒；护盾破碎或到期时，3.5 米范围内每个敌人受 160% AP 寒气伤害和 1.25 米/0.25 秒击退，每命中一个敌人回复 60% AP 体力。生命条显示剩余护盾。
- 冰之盾的 6 秒冷却在效果结束后开始；装备交换和冷却比例返还无法绕过活跃效果锁定。同类冰之盾最多同时保留五份，超出时结束最旧效果。
- 流星：施放前要求 8 米内存在敌人，每 0.075 秒在 9.5 米范围按敌人体力上限加权选择目标，Lv.1 为 4 颗，数量 Round(3.15 + 0.4 × Lv)。弹丸从目标上方 20 米、速度 30 落下，每颗 70% AP 光伤害，procCoefficient=0.7；冷却 8 秒。
- 流星伤害每级增加 0.25 × 0.45；冰之盾伤害每级增加 0.25，护盾和回复每级增加 0.25 × 0.75。
- 四种元素共存，血条显示原火焰/寒气/光/暗图标与层数。图标置于血条上方，避免与名称重叠。

## 原作规则与来源

- 寒气原 prefab maxStack=1，duration=5 秒。命中刷新，procCoefficient 不影响附加。每层基础减速 35%、减攻速 25%，受 tenacity 和控制免疫影响。
- 无元素强化时，英雄控制效果系数 0.6，首领 0.35。原 Se_Elm_Cold.OnCreate 使用该系数，但元素强化发生更新时 UpdateEffectStrength 不再使用受击者系数；本轮保留这一代码行为，保留最强施加者的强化量。
- 光元素原 maxStack=5、duration=10 秒。先按已有层数放大当前光伤害，再附加下一层；每层增幅 5% 加当前攻击者 lightEffectAmp。已有至少 3 层时标记后续光命中为暴击。本轮没有额外人工乘算暴击伤害。
- 寒气接入玩家和森林小怪的移动、普攻时间推进；位移技能仍用原位移距离/时长。光层不放大其他元素。火/暗规则沿用上一轮。
- 暂停停止模拟时钟；死亡、禁用、重置清元素与护盾。换房清冰之盾和仍在运行的流星序列/弹丸，避免上一房间攻击跨房命中。
- 源码：Research/OriginalCode/Dew.Core/Se_Elm_Cold.cs、Se_Elm_Light.cs、Actor.cs、EntityStatus.cs；Dew.Contents/Se_C_IceBlock.cs、Ai_C_Starfall.cs、Ai_C_Starfall_Projectile.cs、St_C_Starfall.cs；ScalingValue.cs。
- 数据：Research/elemental-schema.json、cold-light-memory-schema.json，原字段从 RecoveredWithScripts_Unity2022 提取，通过相对路径匹配旧导入索引。

## 资源与视觉适配

- 新导入 57 项/12,269,952 bytes，累计 1,868 项/965,930,814 bytes。每项新资源均核对 SHA-256 与本机原导出一致。
- 只在新生成的视觉副本中移除不可用逻辑，原导入资源保持原样；未批量删除原缺失组件。
- URP14 代码适配原粒子纹理透明遮罩，合并纹理亮度与 alpha，修复寒气/光元素及本轮技能中的黑色条带和白色块面。没有生成替代美术。
- 最新离屏图 Research/gameplay-cold-light.png 已实际查看，四种元素图标和持续效果可见。原光元素长条光线保留。

## 验证

- 469 项完整森林玩法检查、95 项世界数据检查、60 项独立战斗回归、78 项原资源/参数核对，合计 702 项通过，运行错误 0。
- 另有 87 项离屏隔离检查通过，包含重复的火/暗与新冰/光、实际技能、护盾扣伤、破盾/到期爆炸、回血、装备交换与冷却锁检查，不重复计入 702。
- 首次隔离测试的一项速度检查遗漏关卡注入的怪物配置，已补齐后通过。首次无截帧的完整回归暴露详情布局未完成时的提前点击，已等待一帧布局再通过实际 EventSystem 点击，完整重跑通过。
- 森林最新增量构建成功，0 errors/0 warnings；此前完整构建保留 37 项原资源缺失组件警告。独立战斗构建成功，0 errors/28 原资源警告。两个程序已更新，所有测试进程均在后台隐藏、静音并正常退出。
- 这些是受控命中、时间推进、加速清场与真实 UI 点击检查，不代表原作完整平衡、全场景画面或完整游戏已经复原。

## 尚待恢复

原冰之盾可给友军施放，当前单人切片仅对自身；流星保留随机弯曲下降，但 StandardProjectile 的所有轨迹、BodyBounds 缩放、Motion Vector 和 Shader Graph 尚未逐项等价。
完整暴击/护甲、其他记忆和精粹、全部首领技能、原拾取到手中、拆解/梦尘和完整经济、其他角色和区域、存档与联机仍待恢复。
森林材质、植被、光照与部分其他技能瞬时特效仍需校准。

本轮代码入口：Combat/ElementalState、OriginalIceShield、OriginalStarfall、OriginalStarProjectile；Gameplay/MemoryProgression；Editor/OriginalElementalSetup.Connect 和 OriginalColdLightMemorySetup.Connect（打开 WorldPrototype 后顺序调用）。不要重新覆盖整套 UI 或整目录导入。
备份：Research/ColdLightBackups/20261015-*。
