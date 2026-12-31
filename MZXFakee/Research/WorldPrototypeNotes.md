# 原作关卡流程恢复记录

Unity 2022.3.62f3c1；原作版本 r.1.4.1.2_s。当前实际运行入口为 Assets/MZX/Scenes/WorldPrototype.unity。
程序：Builds/WorldPrototype/WorldPrototype.exe。完整最新玩法说明见 GameplayPrototypeNotes.md。

## 原地图算法与房间池

已适配原 ZoneManager 的 300 次候选评估、距离阈值、20 度连接剪枝、起点交换、首领出口评分和单向吸收距离矩阵。
保留 DewRandom 的 SplitMix32 / xoshiro128**、原随机消耗次序、原种子偏移和商人节点分配规则。
8 区域可生成拓扑，区域配置共有 182 个房间引用。
原算法会删去过近节点，最终节点数可能小于配置数量；Forest 种子 1412 为 19 节点、2 商人。
房间访问时以持久随机流抽取，池子耗尽前不重复；保留原房间朝向与朝向去重。
节点访问、邻接揭示、清理状态、房间身份在当前梦境中保留。

## 本轮关卡推进

原森林 25 房间环境、出生点与相机朝向接入；原地图节点与连线承接鼠标点击。
旧固定 4 猎犬遭遇已替换为原 42 分区、出生节点、刷怪池与多波参数驱动的遭遇。
进入选中分区后封闭屏障，所有分区与敌人清完后开放出口并给予奖励；已清理房间返回不重刷。
25 房间已从原碰撞几何烘焙导航，六种森林怪物沿路径接近、远程或近战攻击。
商人交易、金币/经验、技能强化、森林首领基础战与结束提示已接入；奖励、商品与经济仍是原型规则。
切换保留血量、技能冷却和充能，清理弹丸与未完成动作；重开恢复起点和技能状态。

## 验证

gameplay-world-data-report.json 保留随机数参考、8 区域各 4 种子拓扑、房间池、25 房间资源与出生点、地图节点与连线检查。
gameplay-final-report.json 验证真实 UI 点击、分区多波、怪物攻击、奖励与商店去重、全图合法相邻推进和森林首领结束。
gameplay-combat-regression-final.json 验证原战斗切片与 HUD。
旧 world-test-report-final.json 的 110 项是固定猎犬版本的历史记录；WorldSmokeRunner 的过时固定遭遇部分已移除，当前由 GameplaySmokeRunner 覆盖。
离屏图片为 gameplay-*.png；测试不打开前台游戏窗口，并保持静音。

## 仍待恢复

其他区域当前只有拓扑与配置，完整美术、遭遇与跨区域推进未接入。
完整原奖励池、记忆/宝石与装备、首领全部招式、追猎、任务支线、房间修饰词、存档与联机尚未完成。
原材质、植被、过场与音效流程仍需适配；自动验证不证明画面 1:1 或完整平衡。
恢复资源中的缺失树木/过场组件保留，世界构建仍可能报告 9 警告。

来源：original-world-definition.json、world-runtime-provenance.json、forest-room-schema.json、forest-encounters-schema.json、original-world-ui-manifest.json、original-gameplay-ui-manifest.json。
运行时资产位于 Assets/MZX、Assets/OriginalArt、Assets/OriginalWorldUI 与 Assets/OriginalGameplayUI；所有美术取自原作。
