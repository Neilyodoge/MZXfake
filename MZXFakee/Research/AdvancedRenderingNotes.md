# 星云、死亡与粒子渲染更新（2026-10-16）

世界版和独立战斗版均已更新并完成后台隐藏、静音回归。所有纹理、模型、动画、粒子预制体和渐变来自本机原作，没有新增替代美术。

## 本次变化

- 传送门、碎片及天空的 7 个 Galaxy 材质开始采样原星空、云层和暗云 Cubemap。保留各层旋转、原渐变、HDR 强度、Rim、折射和可选暗云边缘参数。天空支持背景绘制，材质依赖未解析数为 0。
- 两种实体 shader 的正面、ShadowCaster、DepthOnly 和 DepthNormals 使用同一世界坐标溶解函数。实际 GPU 深度探针验证了零、一半、完整溶解；四个 pass 的遮罩一致，完整溶解的残留覆盖像素为 0。
- 从原 EntityModel YAML 提取死亡行为和动画速度，写入 8 组美术配置（含独立战斗版猎犬）。甲虫和两种蜘蛛立即隐藏模型并播放 3 个原死亡特效；猎犬、树人、森林首领与拉塞尔塔按原延迟及持续时间溶解。猎犬死亡动画速度为 0.8，森林首领为 0.2。
- 森林首领的 1.5 秒延迟加 2 秒溶解完成后才清理实体，解决原适配 3 秒清理会截断视觉的问题。实际 ForestEnemy 死亡回调、玩家死亡、重开后的可见性及 shader property block 都已验证。
- 三类 Sine 粒子（Simple、Advanced、Depth）读取已恢复的原 Custom1 向量。透明度、发光及侵蚀随原粒子曲线变化；保持 UV/UV2 packing，Depth 的 Custom1XY 后方 Size/Center 数据不会误作颜色通道。
- 爆炸球开始使用原 OffsetNoise、DissolveNoise、Ramp、Rim 与地面深度交接参数。验证直接读取浮点 HDR，避免亮度超过 1 后截成纯白而漏掉变化。

## 验证

最终 1,375 项检查全部通过：新增高级 GPU/死亡 274，场景 GPU 210，UI 113，森林玩法 659，独立战斗 60，菜单捕获 59。编译错误、运行错误及 Shader 警告均为 0。

世界版构建保留 41 条原资源组件警告，独立战斗版保留 32 条。按既定约定不删除原资源组件。

所有报告均为本次最终构建之后生成，已比对时间，测试进程已退出。详细报告及程序数据文件哈希见 [AdvancedRenderingValidationSummary.json](AdvancedRenderingValidationSummary.json)。最终菜单画面位于 AdvancedRenderingVisuals；星云、粒子、各 pass 的溶解遮罩及实体死亡/重开画面位于 Research/advanced-*.png。

## 实际范围

原 shader 导出只有属性，缺少真实 HLSL/ShaderGraph 运算；现在的复杂渲染依据原纹理、参数与源码行为重建，尚未与原作截帧做逐像素校准。Custom1 的映射也是兼容实现；其他复杂粒子家族、完整体积雾、死亡特效中的脚本碎块行为仍未完全恢复。

当前实际可玩范围仍是拉塞尔塔、6 种森林怪物、25 个森林房间、7 种 common 记忆和 23 种精粹。其他角色、后续区域、完整记忆/精粹、首领全部招式、存档和联机尚未完成。

## 文件

- Assets/MZX/Rendering/Shaders/OriginalGalaxyInput.hlsl：Galaxy 层与原纹理采样。
- Assets/MZX/Rendering/Shaders/OriginalLitInput.hlsl 及 OriginalShadowCasterPass、OriginalDepthOnlyPass、OriginalLitDepthNormalsPass：统一实体可见性。
- Assets/MZX/Rendering/OriginalEntityRendering.cs：原死亡行为与元素材质参数；CombatEntity.ResetEntity 会同步复位视觉。
- Research/entity-death-schema.json：原死亡行为、时序、动画速度与特效路径。
- Assets/MZX/Editor/OriginalEntityRenderingSetup.cs：生成原死亡特效副本、绑定美术及验证资源。
- Assets/MZX/Rendering/AdvancedRenderingSmokeRunner.cs：后台 GPU、实际死亡、重开和 HDR 验证。

前次光照、地面、水、UI、描边等记录保存在 [RenderingNotes.md](RenderingNotes.md)。
