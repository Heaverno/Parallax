# Parallax Shoulder Framing · 越肩构图

基于 [pascalial98-hue 的 Parallax 1.0.0.0](https://github.com/pascalial98-hue/Parallax/tree/9fadadae3f11694643f3fef12d56368713f0b9cd) 的国服 Dalamud API 15 分支，沿用 [Tiraesias 的 POV+](https://github.com/TiraesiascenGraven/POVPlus) 和 POV+ Enhanced 的工作。修改记录见 [CHANGELOG](CHANGELOG.md)，完整署名见 [NOTICE](NOTICE.md)。本分支沿用 [AGPL-3.0-or-later](LICENSE.md)。

![镜头轨迹俯视图，左侧为零偏移，右侧为自动计算终点 X](docs/images/shoulder-zoom.svg)

## 设置

输入 `/para`，在 **步行越肩** 或 **骑乘越肩** 中开启「加入视角循环」，再打开 **构图 → 终点偏移**。通过游戏的视角切换键进入越肩视角，用滚轮沿轨道推拉。

1. 先用原来的肩位、高度和滚轮最近距离确定起点。滚轮最远距离决定未偏移的终点深度。
2. 在 **终点偏移** 中直接输入 XYZ 数值，或点 **编辑终点**，在预览里拖动金色终点的坐标轴。再次点击可返回普通相机编辑。绿色标记为起点。
3. 点 **自动计算横向构图** 可一次性写入 X 偏移。Y 和 Z 不变，之后仍可手调。切换左右肩会同时镜像起点和终点。更改起点或最远距离后可再点一次计算。
4. 步行、骑乘和预设分别保存。三个偏移默认均为 0，对应原版轨迹。早期试验版的百分比不会沿用。

| 终点偏移 | 正值 | 负值 |
| --- | --- | --- |
| X | 向右 | 向左 |
| Y | 向上 | 向下 |
| Z | 拉远 | 拉近 |

### 计算方式

起点 `A = (肩位, 高度, 最近距离)`，终点 `B = (肩位 + ΔX, 高度 + ΔY, 最远距离 + ΔZ)`。滚轮设定目标距离，游戏负责前后移动的缓动和碰撞。每帧按原生镜头已经插值到的距离计算轨迹进度，横向和高度随之移动。反向滚动时从当前位置接着走。两端深度相同时固定在起点。

自动计算使用 `ΔX = A.x × (B.z / A.z − 1)`，使横向偏移与镜头深度之比保持不变。例如起点为 (0.46, 0.36, 1.00) 米，最远距离为 4 米，ΔY 和 ΔZ 为 0 时，自动计算写入 ΔX = 1.38 米，终点为 (1.84, 0.36, 4.00) 米。

X 偏移限制为 ±6 米，Y 偏移为 ±3 米，终点深度在起点深度至 10 米之间。自动计算以平视、视场角不变且无遮挡为前提。俯仰、贴墙避障、战斗偏移、速度变化、跟随滞后和飞行效果可能让画面中的位置略有变化。

## 安装本分支

本分支与上游共用内部名称 `Parallax` 和设置文件。先备份 `pluginConfigs/Parallax.json`，停用上游 Parallax 及 POV+，避免同时加载。解压本分支的发布包到独立目录，在卫月设置的开发插件位置添加解压后的 `Parallax.dll`，在开发插件列表中启用。也可以[从源码构建](docs/BUILD.md)。切回原版前先停用本分支。新版导出的预设含新增字段，旧版可能无法导入。

## English

This fork of [Parallax](https://github.com/pascalial98-hue/Parallax) moves the shoulder camera along a straight line between two points. In `/para`, open the on-foot or mounted framing tab. The near point uses the shoulder, height and minimum zoom. The far point adds XYZ offsets to the original far position. Enter values or click **Edit endpoint** to drag the handles. **Match horizontal framing** sets only the X offset to keep the side-to-depth ratio constant. It runs once, so you can fine-tune the result. Zero offsets restore the original path. Collisions, pitch and FoV changes can still shift framing.

Back up your Parallax settings and disable the original and POV+ before loading this fork. Extract the release ZIP, add its DLL as a local development plugin in Dalamud and enable it. Both builds use the same internal name. See [credits](NOTICE.md) and [build instructions](docs/BUILD.md).

## 上游项目介绍 / Original Parallax

<img src="docs/images/parallax-icon.png" width="112" height="112" alt="Parallax">

Parallax 是《最终幻想 XIV》国服的第一人称与越肩镜头插件。低头可以看见自己的身体，也可以把镜头移到肩后，分别调整步行、骑乘和飞行时的构图。<br>
Parallax adds first-person and over-the-shoulder cameras to FFXIV CN. Look down to see your own body, or frame the view over your shoulder with separate controls for walking, riding and flying.

## 从 POV+ 迁移 / Moving from POV+

先在插件管理器中停用 POV+，保留它的配置。首次启动时，Parallax 会把已有的镜头设置、校准值和预设复制到独立配置中，原文件保留。之后两个插件的设置分别保存。<br>
Disable POV+ in the plugin installer and keep its configuration. On first launch, Parallax copies your camera settings, calibration and presets into a separate configuration, preserving the original. Each plugin then saves its own settings.

[发布记录 / Releases](https://github.com/pascalial98-hue/Parallax/releases) · [构建 / Build](docs/BUILD.md) · [署名 / Credits](NOTICE.md) · [许可 / License](LICENSE.md) · [AI 使用 / AI usage](docs/AI_USAGE.md)
