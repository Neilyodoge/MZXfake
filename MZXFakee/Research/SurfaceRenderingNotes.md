# 地面与地形渲染修正（2026-10-16）

本轮修正已进入 WorldPrototype 与 CombatPrototype。所有游戏美术仍来自本机原作资源；未改变植被或地面的原配色。

## 修正内容

- 森林地面各层原平滑度均为 0，旧适配却用全局遗留值 0.56。现在使用每层的 Metallic(R)/Smoothness(A) 贴图及对应原数值，材质的旧全局值不再替代各层参数。
- 网格地面以同一覆盖权重混合颜色、发光、法线、金属度和平滑度。上层完整覆盖后，下层发光不再残留；部分覆盖按比例保留。
- 地形禁用层不再从 alphamap 获得覆盖；有效层权重归一化，无有效覆盖时回退基础层。地形法线按覆盖累加后统一归一化，修复逐层 lerp 的权重偏差。
- 噪声纹理读取原保存的缩放/偏移与自己的采样器。法线和金属度贴图共享 repeat 采样器，保持 D3D11 的 16 sampler 限制。

## 验证

所有测试都在后台隐藏、静音运行，RTX 5070 Ti / D3D11。最终 587 项检查通过，运行错误 0，C# 编译错误 0，两个修改 shader 的错误/警告 0。

- surface_gpu：24 项；[surface-report.json](SurfaceRenderingFinal/surface-report.json)。
- scene_gpu：214 项；[render-report.json](SurfaceRenderingFinal/render-report.json)。
- snow：254 项；[surface-final-snow.json](surface-final-snow.json)。
- ui：34 项；[surface-final-ui.json](surface-final-ui.json)。
- combat：61 项；[surface-final-combat.json](surface-final-combat.json)。

GPU 专项直接读取线性 HDR 像素：检验完整/部分遮挡发光、禁用地形层、覆盖归一化、全局平滑度不影响层参数、原层平滑度/金属度及贴图 alpha 生效、噪声 offset 改变像素，以及输出无 NaN/Infinity。

完整构建曾保留世界版 53 条、独立战斗版 34 条原资源组件警告；最新世界版增量构建 0 errors / 0 warnings，独立战斗版 0 errors / 34 warnings。未删除原资源缺失组件。最终报告时间均在对应程序构建之后，构建摘要及文件 SHA256 见 [验证汇总](SurfaceRenderingValidationSummary.json)。

## 画面对照与范围

- [森林白天修改前](SurfaceRenderingBefore/render-Room_Forest_Combat_0-day.png) / [修改后](SurfaceRenderingFinal/render-Room_Forest_Combat_0-day.png)
- [森林夜晚修改前](SurfaceRenderingBefore/render-Room_Forest_Combat_0-night.png) / [修改后](SurfaceRenderingFinal/render-Room_Forest_Combat_0-night.png)
- [完整覆盖的发光 GPU 探针](SurfaceRenderingFinal/ground-covered-emission.png)
- [禁用地形层 GPU 探针](SurfaceRenderingFinal/terrain-disabled-layer.png)

已确认实际森林材质中多种 frond/vines 的原 BaseColor 确实偏蓝；GrassMat 没有开启 _EMISSION，且不是 Combat_0 中树皮的材质。没有把蓝色植被误判为纹理绑定错误，也没有凭观感改成绿色。

原 HLSL/完整 ShaderGraph 仍缺失。这轮证明了适配计算错误已修正，尚未证明与原游戏逐像素一致。NoiseScales.zw 的细节混合、复杂植被光照和完整体积雾仍需要原作截帧/运算证据再校准。

原 shader 备份保存在 Research/SurfaceRenderingBackups。实现：Assets/OriginalArt/Shader/Dew_Dew New Ground.shader、Dew_Dew New Terrain.shader；验证：Assets/MZX/Rendering/SurfaceRenderingSmokeRunner.cs。
