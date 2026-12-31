# 神龛与地面拾取还原记录

当前为拉塞尔塔的森林单人玩法切片，普通奖池仍只包含暗影之箭、青绿之剑与高效/自信/致命精粹，尚非完整游戏。

## 玩法

- 进入普通战斗房间时预先分配原奖励队列，并在最后一个选定战斗区的可导航地面生成神龛。使用原分区多边形约束落点，优先重投影中心，失败则尝试原出生节点。
- 神龛战斗前锁定，清理全部分区后播放解锁效果。清场不再自动弹出三选一奖励窗口。
- 靠近 3 米内按 E 使用，一次使用产生一件已预生成的物品。按原作延迟 0.5 秒开始出现，记忆准备 0.9 秒、精粹准备 1.2 秒后允许拾取。
- 使用状态与掉落物先写入房间记录，再播放动画。离开和返回不会重刷，未领取神龛及掉落物可以留在原房间；返回不重播已经完成的出现过程。暂停停止时间，死亡、地图、其他菜单、传送与距离限制会阻止领取。
- 拾取普通记忆优先装备空 W，再尝试 E；两槽均满则收入背包。同类已经装备的精粹自动合并，品质遵循原 GetMergedQuality 的加法与整数边界；没有同类已装备精粹则收入背包。
- K 背包增加“放在地上”：已装备物品需要先卸下，放下的物品保存在当前房间，仍可拾回。
- 重开清空所有奖励、掉落和装备记录。房间记录仅在本次运行中保留，目前没有磁盘存档。

## 原资源和规则

- DewCore/Shrines/Shrine_Memory/Shrine_Memory.prefab
- DewCore/Shrines/Shrine_Concept/Shrine_Concept.prefab
- Resources/worldmodels/Skill World Model.prefab
- Resources/worldmodels/Gem World Model.prefab
- Research/OriginalCode/Dew.Core/Shrine.cs、Shrine_Memory.cs、Shrine_Concept.cs、ItemWorldModel.cs、SkillWorldModel.cs、GemWorldModel.cs、SkillTrigger.cs、Gem.cs
- Research/world-loot-schema.json 保存恢复后的模型、特效路径和实际准备时间。

新增 109 项原美术与依赖，总计原美术 1802 项、953394637 bytes。模型、纹理、粒子、图标、字体仍来自原作。只在新生成的纯视觉副本去掉不可用原逻辑；原导入资产保留。

Unity 2022 的生成材质将原纹理字段映射到 URP14，并恢复透明/叠加混合；拾取图标随房间相机转向，应用 common 原颜色。原 Shader Graph 的全部效果与动态高亮仍未完整恢复。

## 验证

最终 Windows 构建成功，0 编译/构建错误，37 项原资源缺失脚本警告保留；运行报告 0 错误。

- world-loot-final-report.json：393 项通过。包含真实 UI 点击、锁定神龛、远距离/暂停/动画期间拒绝领取、单次使用、防重复拾取、离开/返回保留、实际放下按钮、精粹合并、自动装备、实际技能伤害、怪物攻击、多波、全部森林节点与商店、首领和重开。
- world-loot-data-report.json：95 项通过。包含原随机数向量、8 区域/182 房间配置、地图生成和拓扑、森林资源、可选节点与 UI 暂停。
- 393 + 95 = 488 项；WorldLootValidationSummary.json 汇总。
- 路线验证用加速时间和测试伤害清怪，不代表已调平衡或完整人工试玩。
- gameplay-world-loot.png、gameplay-ground-inventory.png 已离屏查看，确认拾取图标朝向、原粒子纹理和背包三按钮布局。

全部测试以隐藏 batchmode 运行并主动静音，没有开启前台游戏；测试进程均已退出。

## 未完成

其他记忆/精粹与完整奖池、元素反应、原拾取到手中和替换操作、拆解/梦尘、其他神龛、完整首领招式、白金币与完整经济、其他角色、后续区域、存档、联机仍待恢复。场景植被、材质和光照仍需进一步校准。
