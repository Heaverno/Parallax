# Parallax Shoulder Framing · 越肩构图

《最终幻想 XIV》国服镜头插件，适用于 Dalamud API 15。拖动终点就能调整越肩镜头的缩放轨迹。普通第三人称、步行越肩和骑乘越肩各有独立的视场角与滚轮步长。

[下载最新版本](https://github.com/Heaverno/Parallax/releases/latest) · [安装说明](#安装本分支) · [更新记录](CHANGELOG.md) · [English](#english)

## 为什么独立维护

我在 2026 年 12 月 21 日向上游提交了[可编辑越肩缩放轨迹的 PR #1](https://github.com/pascalial98-hue/Parallax/pull/1)。截至 12 月 29 日还没有收到评审反馈，我关闭了这个 PR，决定在这里继续维护。这样大家可以直接用上后续的视场角和滚轮设置，以及贴地回弹和预设保存的修复。

本分支基于 [pascalial98-hue 的 Parallax 1.0.0.0](https://github.com/pascalial98-hue/Parallax/tree/9fadadae3f11694643f3fef12d56368713f0b9cd)，沿用 [Tiraesias 的 POV+](https://github.com/TiraesiascenGraven/POVPlus) 和 POV+ Enhanced 的工作。感谢原作者和贡献者。完整署名见 [NOTICE](NOTICE.md)，许可见 [AGPL-3.0-or-later](LICENSE.md)。

![镜头轨迹俯视图，左侧为零偏移，右侧为自动计算终点 X](docs/images/shoulder-zoom.svg)

## 设置

输入 `/para` 打开设置。普通第三人称、步行越肩、骑乘越肩分别保存视场角和滚轮步长。

| 视角 | 设置位置 | 每格滚轮 |
| --- | --- | --- |
| 普通第三人称 | 通用 → 普通第三人称 | 0 沿用游戏步长，可调整至 2 米 |
| 步行越肩 | 步行越肩 → 构图 → 越肩镜头 | 默认 0.25 米，可调 0.01–2 米 |
| 骑乘越肩 | 骑乘越肩 → 构图 → 越肩镜头 | 默认 0.25 米，可调 0.01–2 米 |

打开「自定义视场角」后可设置 20°–120°，初始值 70°。默认关闭，沿用各视角原来的视野。骑乘的滑翔额外视场角叠加在基础值上。第一人称设置保持独立。

在 **步行越肩** 或 **骑乘越肩** 中开启「加入视角循环」，打开 **构图 → 肩位与距离** 设置轨道。通过游戏的视角切换键进入越肩视角，用滚轮沿轨道推拉。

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

起点 `A = (肩位, 高度, 最近距离)`，终点 `B = (肩位 + ΔX, 高度 + ΔY, 最远距离 + ΔZ)`。轨道长度 `L = |B − A|`。每格滚轮沿这条三维直线前进或后退设定的米数，进度变化量为 `步长 / L`。最后一格只走剩余距离。例如，前后相差 0.30 米、上下相差 1 米、左右不变时，轨道全长约 1.044 米。设为每格 0.25 米，从起点到终点共需 5 格。

普通斜向轨道跟随游戏的缩放缓动。碰撞暂时收镜时，构图进度不会倒退，也不会重复计算收镜后恢复的同一段距离。到达目标后停止构图插值，贴地或靠墙仍由游戏避障。两端 Z 相同时可沿 X、Y 滚动，在「轨道进度」中查看或调整位置。只有完全重合的端点才会锁定镜头。

自动计算使用 `ΔX = A.x × (B.z / A.z − 1)`，使横向偏移与镜头深度之比保持不变。例如起点为 (0.46, 0.36, 1.00) 米，最远距离为 4 米，ΔY 和 ΔZ 为 0 时，自动计算写入 ΔX = 1.38 米，终点为 (1.84, 0.36, 4.00) 米。

X 偏移限制为 ±6 米，Y 偏移为 ±3 米，终点深度在起点深度至 10 米之间。自动计算以平视、视场角不变且无遮挡为前提。俯仰、贴墙避障、战斗偏移、速度变化、跟随滞后和飞行效果可能让画面中的位置略有变化。

## 安装本分支

**安装前先备份 `pluginConfigs/Parallax.json`，停用上游 Parallax、POV+ 和其他 Parallax 开发版。** 本分支与上游共用内部名称 `Parallax` 和设置文件。切换版本时只启用一个来源，旧版可能无法导入含有新字段的预设。

**卫月插件仓库**　将下面的地址添加到卫月的自定义插件仓库，在插件安装器中搜索 `Parallax`，确认来源是 `Heaverno/Parallax`，安装后输入 `/para`。

```text
https://raw.githubusercontent.com/Heaverno/Parallax/main/repo.json
```

**手动安装**　从 [Releases](https://github.com/Heaverno/Parallax/releases/latest) 下载 `Parallax-Shoulder-版本号.zip`，解压到独立目录。在卫月设置的开发插件位置添加解压后的 `Parallax.dll`，然后在开发插件列表中启用。也可以[从源码构建](docs/BUILD.md)。

## English

I submitted the editable shoulder zoom path in [upstream PR #1](https://github.com/pascalial98-hue/Parallax/pull/1) on December 21, 2026. I closed it on December 29 after receiving no review feedback. I maintain this fork independently so players can use the new camera controls and the fixes for ground contact and preset saving as they become available.

Use **General → Standard third person** or the **Framing** tab in either shoulder view for independent FOV (20°–120°, off by default) and wheel controls. A standard third-person step of zero keeps native zoom. Shoulder steps default to 0.25 m per notch along the full XYZ path, including paths with equal endpoint depths. Collision can shorten the orbit without reversing or restarting the framing animation.

This fork of [Parallax](https://github.com/pascalial98-hue/Parallax) moves the shoulder camera along a straight line between two points. In `/para`, open the on-foot or mounted framing tab. The near point uses the shoulder, height and minimum zoom. The far point adds XYZ offsets to the original far position. Enter values or click **Edit endpoint** to drag the handles. **Match horizontal framing** sets only the X offset to keep the side-to-depth ratio constant. It runs once, so you can fine-tune the result. Zero offsets restore the original path. Collisions, pitch and FoV changes can still shift framing.

Back up `pluginConfigs/Parallax.json` and disable other builds of Parallax and POV+ first. Both Parallax builds share the same internal name and settings. Add [this repository URL](https://raw.githubusercontent.com/Heaverno/Parallax/main/repo.json) to Dalamud and install Parallax from Heaverno. For a manual install, extract the [latest release ZIP](https://github.com/Heaverno/Parallax/releases/latest) and add its DLL as a development plugin. See [credits](NOTICE.md) and [build instructions](docs/BUILD.md).

## 上游项目介绍 / Original Parallax

<img src="docs/images/parallax-icon.png" width="112" height="112" alt="Parallax">

Parallax 是《最终幻想 XIV》国服的第一人称与越肩镜头插件。低头可以看见自己的身体，也可以把镜头移到肩后，分别调整步行、骑乘和飞行时的构图。<br>
Parallax adds first-person and over-the-shoulder cameras to FFXIV CN. Look down to see your own body, or frame the view over your shoulder with separate controls for walking, riding and flying.

## 从 POV+ 迁移 / Moving from POV+

先在插件管理器中停用 POV+，保留它的配置。首次启动时，Parallax 会把已有的镜头设置、校准值和预设复制到独立配置中，原文件保留。之后两个插件的设置分别保存。<br>
Disable POV+ in the plugin installer and keep its configuration. On first launch, Parallax copies your camera settings, calibration and presets into a separate configuration, preserving the original. Each plugin then saves its own settings.

[发布记录 / Releases](https://github.com/Heaverno/Parallax/releases) · [上游 / Upstream](https://github.com/pascalial98-hue/Parallax) · [构建 / Build](docs/BUILD.md) · [署名 / Credits](NOTICE.md) · [许可 / License](LICENSE.md) · [AI 使用 / AI usage](docs/AI_USAGE.md)
