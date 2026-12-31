> 2026-10-16 更新：星云、原死亡行为、跨 pass 溶解与粒子曲线见 [AdvancedRenderingNotes.md](AdvancedRenderingNotes.md)，最终验证共 1,375 项。以下保留前次光照、地面、水和 UI 的实现记录。

# 渲染与特效恢复记录

已安装到 MZXFakee 的 Unity 2022.3 工程，并更新 WorldPrototype 和 CombatPrototype 正式构建。当前仍为森林原型，完整游戏复刻未完成。

## 接入内容

- 373 个原材质、111 个视觉副本恢复原属性、贴图、关键词、透明混合和渲染队列。未解析贴图为 0；原白纹理引用正确映射到 Unity 内置白纹理。
- 57 个实际 GPU 着色器家族。包括实体、植被、地面、粒子、水面、屏障和原渐变天空。水面接入深浅色、波形、岸边泡沫、光照阴影与屏幕折射。
- 25 个森林房间、227 组 Volume 配置、75 组昼夜材质动画。按原曲线恢复太阳、月亮、环境色和 Volume 权重；每个房间拥有独立材质实例。
- HDR、深度、opaque texture、软阴影、附加灯光、原后处理参数、深度/法线描边、高度雾、锐化、折射和动态景深焦点。独立战斗场景使用同一套森林环境。
- 粒子翻页、软粒子、淡入淡出、自定义流 UV 布局、遮罩、噪声、溶解、颜色与混合模式。78 个特效视觉副本接入粒子流配置。移动烟尘按移动条件预览，0.2 秒斩击在存活时刻预览。
- 47 个原 UI 材质的 26 类参数：发光、扭曲、叠加、透明轮廓、渐变、淡出、流动、缩放、闪光、色调和轮廓等。每个控件独立管理图集 UV，保留 stencil 与 RectMask 裁剪，不采样相邻图标。
- 原血条刻度跟随实际生命上限，采用原 500/50 间隔和大刻度最多 40 条的密度规则。各血条拥有独立材质。
- 离屏截图恢复 Canvas 的模式、相机、尺寸和 Transform，避免截图改变后续 UI 布局和点击坐标。

美术模型、地图、纹理、动画、图标、字体与特效预制体仍全部使用本机原作资源。Shader 和运行适配代码为重建实现。

## 验证

后台隐藏、静音，NVIDIA RTX 5070 Ti / D3D11。主验证 1040 条检查通过，菜单截图专项 59 条通过，共 1099 条通过，运行错误 0。

- GPU 渲染：208；[报告](rendering-render-report.json)。覆盖着色器、25 房间绑定、日夜离屏绘制、4 组原特效、天空和错误材质检查。
- UI：113；[报告](rendering-ui-report.json)。覆盖实际材质绘制、动画像素变化、图集裁剪、stencil、血条间隔与生命上限绑定。
- 森林玩法：659；[报告](rendering-integrated-gameplay-report.json)。后续修改仅涉及渲染与截图工具，玩法逻辑未改动。
- 独立战斗：60；[报告](rendering-combat-report.json)。验证最终战斗构建的移动、原动画、攻击、伤害和冷却。
- 菜单离屏截图与真实点击：59；[报告](RenderingVisuals/menu-report.json)。覆盖主菜单、暂停、设置、详情和装备页。先前捕获报告中的 Canvas 恢复失败已修复，旧报告保留作诊断，不计入最终通过数。

世界构建：0 errors / 41 warnings；战斗构建：0 errors / 32 warnings。最终着色器编译警告为 0，保留原资源缺失脚本警告。没有删除原缺失组件；生成视觉副本单独适配。

完整数据与构建摘要：[RenderingValidationSummary.json](RenderingValidationSummary.json)。

## 画面

- [新版主菜单](RenderingVisuals/gameplay-title.png)
- [战斗 HUD](RenderingVisuals/gameplay-combat.png)
- [设置](RenderingVisuals/gameplay-settings.png)
- [装备](RenderingVisuals/gameplay-equipment.png)
- [森林白天](render-Room_Forest_Combat_0-day.png) / [夜晚](render-Room_Forest_Combat_0-night.png)
- [原天空渐变](render-original-sky.png)
- [蜘蛛斩击](render-original-effect-1.png) / [树人特效](render-original-effect-2.png)

## 实际限制

原 shader 导出只有 DummyShaderTextExporter 占位，不包含真实 HLSL/完整 ShaderGraph。当前按原属性、纹理和运行源码恢复行为，没有证明与原作逐像素一致。蓝色植被和发光值来自原材质，未凭观感改为其他颜色。

复杂 ShaderGraph 的自定义粒子流动态、Galaxy 门户/碎片材质与部分特殊特效仍需补齐。实体溶解的 depth/shadow 轮廓尚未完全同步；原 VolumetricFog2 mesh 仍保留旧适配/禁用状态，当前房间用兼容高度雾。Overlay UI 保留原输入方式，未引入新的 UI 相机流程。

实际可玩内容仍是拉塞尔塔、森林 25 房间、六种怪物、七种 common 记忆与 23 种精粹。原作九角色、八区域、182 房间、93 技能、160 精粹、54 怪物的完整内容、完整 UI 行为、存档和联机仍未完成。

主要代码：Assets/MZX/Rendering、Assets/MZX/Editor/OriginalRenderingSetup.cs、OriginalUIRenderingSetup.cs。原数据：rendering-source-schema.json、rendering-material-restoration.json、ui-rendering-restoration.json。备份：Research/RenderingBackups。
