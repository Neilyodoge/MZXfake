# 梦之形战斗原型

工程：D:\other\Fork\MZXfake\MZXFakee  
Unity：2022.3.62f3c1，URP 14.0.12  
原作参考版本：r.1.4.1.2_s（Unity 6000.0.77f1）

## 启动与操作

打开 Assets/MZX/Scenes/CombatPrototype.unity 并进入 Play Mode。
场景包含拉塞尔塔与 4 只森林猎犬。

- WASD：按镜头方向移动。
- 鼠标：瞄准；左键：普攻。
- Q：手炮；R：三连射；Space：闪避。
- F5：重置整场战斗。

独立运行版本在 Builds/CombatPrototype/CombatPrototype.exe。
所有角色、网格、贴图、动画、粒子资源及已绑定音效来自恢复的原作资源；没有生成或下载替代美术。

## 本次验证结果

Research/combat-build-result.json：Succeeded，0 errors，0 warnings。
Research/combat-test-report-final.json：31 项检查全部通过，0 runtimeErrors。
Research/combat-test-player-final.log：对应无窗口运行日志。
首轮失败记录保留在 combat-test-report.json；三连射高度漏判随后修复，位移检查拆分为无遮挡与有碰撞阻挡两类。

检查覆盖：

- 原模型与 humanoid Avatar、原作动画播放。
- 移动、基础弹伤害 43、释放攻击指令、友方排除、射程与障碍物。
- 穿透顺序与 3 个命中上限、弹丸清理。
- 三连射 3 发共 154.8 伤害、充能消耗及恢复。
- 手炮近处 73.8 / 远处 32.8 伤害、原作命中多边形、4 米击退、2.75 米后坐力、碰撞停止及冷却。
- 闪避有效期间免伤与期满受伤、5 米位移、充能恢复。
- 猎犬攻击前摇及伤害、双方死亡、胜负状态、重置、串行充能。

测试由 Assets/MZX/Combat/CombatSmokeRunner.cs 启动，仅在命令行含 --mzx-test 时运行。
自动测试在隔离的不可见碰撞地面上验证战斗逻辑；它不证明整个原作房间的导航、全部障碍物或完整游戏流程已经复刻。
另外已通过编辑器离屏渲染检查原作房间和角色显示，全程未打开独立预览窗口。

后台复测 PowerShell 示例：

```powershell
Start-Process -FilePath 'D:\other\Fork\MZXfake\MZXFakee\Builds\CombatPrototype\CombatPrototype.exe' -ArgumentList @('-batchmode','-nographics','--mzx-test','--mzx-report','D:\other\Fork\MZXfake\MZXFakee\Research\combat-test-report-final.json','-logFile','D:\other\Fork\MZXfake\MZXFakee\Research\combat-test-player-final.log') -WindowStyle Hidden
```

## 资源与适配记录

- 原始恢复副本：Research/RecoveredProject_Unity2022/ExportedProject/Assets。
- 原作逻辑参考：Research/OriginalCode；不作为可直接编译的原工程。
- 资源来源和原始 SHA256：Research/original-art-manifest.json，490 项资源，约 253 MB。
- Shader 适配清单：Research/shader-adaptation.json，27 个 Shader。
- 工程内资源：Assets/OriginalArt；纯美术模型及技能 Prefab：Assets/MZX/Generated。
- 本次原作 Prefab 的缺失脚本在工程副本中移除，Research 原始恢复副本保留。
- 战斗场景的活动渲染器没有缺失材质；未启用的原作开门/解锁效果仍有 4 个空材质槽，未纳入此战斗原型。

## 当前范围与下一步

这是本地战斗原型，不是完整游戏或已验证的 1:1 复刻。
当前只实现拉塞尔塔的一组 Q/R/闪避，以及猎犬基础追击/攻击。
已实现原作 HUD 与字体适配、主血量、头顶血条、技能冷却与充能、胜负结算及重开。
拉塞尔塔已接入 8 个原跑步动画及相邻方向混合，手炮已绑定独立准备与开火动画。
尚未实现伤害数字、完整技能体系、猎犬冲锋、关卡生成、成长装备、联机、存档及完整音效流程。

Shader 导出只有属性和占位着色代码，原作特殊光照与溶解图没有恢复：
角色/树木使用 URP14 Lit 兼容 Pass；粒子使用 URP14 Unlit 兼容 Pass；森林地面使用原作颜色和噪声贴图的基础适配。
旧体积雾渲染已关闭，避免占位表面覆盖画面。地形关闭 drawInstanced 以兼容当前适配 Pass。
水面暂用原作深水色，折射、泡沫与风动细节仍需继续恢复。
精确手感、材质和特效保真需要进一步对照原作录屏或指定截帧。


## 2026-10-14 完整复刻推进记录

第二次 AssetRipper 导出启用了程序集字段恢复，补齐 UGUI / TMP 序列化数据；完整导出已结束，后台恢复服务已关闭。
原作 UI 从 PlayGame 场景抽取，保留原图像、字形、布局层级、材质和纹理；游戏逻辑组件移除，UGUI / TMP 脚本引用重映射到 2022 包。
将场景对象 ID 转为有效 Prefab ID，补 TMP Settings、样式与动态字体缓存，并适配 TMP 4 的 m_Material 到 TMP 3 的 material 字段。
原图标使用原圆形图片作为裁剪遮罩。运行时负责的槽位定位与数值绑定已适配；UI 仍需原作画面对照校准。
技能图标为原手炮、三连射与闪避。未实现的 W/E/D 显示原空槽。
原作数值字体组件单独适配为 OriginalNumberLabel；普通文字仍使用原作字体和字库。
仅从 TMP 包提取渲染 Shader 代码，没有使用包内示例字体或图像替代原作美术。

新增文件：Assets/MZX/UI、Assets/MZX/Editor/OriginalHudSetup.cs、Assets/OriginalUI、Assets/MZX/CompatibilityShaders/TMP。
UI 原始资源依赖 254 项，约 60 MB；部分 Shader 改用兼容代码。来源和 SHA256 记录在 original-ui-manifest.json。
当前 UI Shader 为透明、裁剪、数值 SDF 和原纹理叠加的基础适配；原全部描边、星座线条、扭曲、辉光和动态材质效果仍未完整恢复。

最新验证：combat-hud-build-result-final.json 为 Succeeded，0 errors / 0 warnings。
combat-hud-test-report-final.json：60 项全部通过，0 runtimeErrors。
包括原 31 项战斗检查、HUD/血条/重开、数值与 TMP 实际渲染 Mesh、八方向实际移动选择及混合、原手炮动画绑定、Awaitable 帧延迟/异步构建器/异常/取消。
早期失败记录 combat-hud-test-report.json 保留；字体设置异常已修复。整个验证过程无窗口运行。
离屏检查保留在本聊天工作文件目录，不打开前台预览。

original-world-definition.json 已记录 8 区域的原房间池、节点/商人/事件数量、怪物与道具池引用和原始 SHA256。
区域房间池合计 182 个，全部可解析为恢复场景。恢复目录另外含特殊房间场景，因此全部 Room_ 场景名称数量为 189。
这是原始关卡定义提取，不是已实现的世界生成或关卡切换。
完整运行时移植仍需解决 Unity 6 API、原第三方渲染类、资源注册和网络/Steam 初始化的隔离。
Awaitable 兼容层目前仅通过这里列出的主线程行为验证，不表示原作全部程序集已兼容。


本次关卡集成回归：combat-world-regression-report-final.json 共 60 项通过，0 runtimeErrors。新增关卡场景及限制详见 WorldPrototypeNotes.md；原战斗场景继续保留。
