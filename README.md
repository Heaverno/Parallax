# Parallax Shoulder Framing · 越肩构图

基于 [pascalial98-hue 的 Parallax 1.0.0.0](https://github.com/pascalial98-hue/Parallax/tree/9fadadae3f11694643f3fef12d56368713f0b9cd) 的国服 Dalamud API 15 分支，沿用 [Tiraesias 的 POV+](https://github.com/TiraesiascenGraven/POVPlus) 和 POV+ Enhanced 的工作。修改记录见 [CHANGELOG](CHANGELOG.md)，完整署名见 [NOTICE](NOTICE.md)。本分支沿用 [AGPL-3.0-or-later](LICENSE.md)。

![默认步行肩位下的镜头轨迹俯视图，左侧为固定偏移，右侧为等比补偿](docs/images/shoulder-zoom.svg)

## 设置

输入 `/para`，在 **步行越肩** 或 **骑乘越肩** 中开启「加入视角循环」，再打开 **构图 → 缩放时保持横向构图**。通过游戏的视角切换键进入越肩视角，用滚轮拉近拉远。普通第三人称和第一人称保持原样。

| 比例 | 镜头路径 |
| --- | --- |
| 100%（默认） | 拉近时向角色收拢，拉远时向侧面展开，尽量保持人物在画面中的横向位置 |
| 50% | 保留一半原版的构图变化 |
| 0% | 固定水平偏移，恢复上游行为 |

肩位 X 表示在步行 2.2 米或骑乘 3.5 米处的侧向偏移。左右肩均可用。滚轮只改变距离，不会改写这个基准。两个滑块分别随预设保存，旧配置缺少该字段时使用 100%。

在视场角不变、平视且无遮挡时，人物到画面中心的横向距离与 `肩位 / 镜头距离` 成正比。设补偿比例为 `k`，则 `实际肩位 = X × (1 − k + k × 镜头距离 / 基准距离)`。例如步行 X 为 0.46 米，镜头距离为 1.5、2.2、4 米时，100% 对应的实际肩位约为 0.31、0.46、0.84 米。相机保持原来的朝向。

沿用原版的 2 米基础肩位上限和碰撞处理。贴墙、极端俯仰、视场角变化，以及战斗侧移、跟随滞后或飞行晃动都可能让人物短暂偏移。

## 安装本分支

本分支与上游共用内部名称 `Parallax` 和设置文件。先备份 `pluginConfigs/Parallax.json`，停用上游 Parallax 及 POV+，避免同时加载。解压本分支的发布包到独立目录，在卫月设置的开发插件位置添加解压后的 `Parallax.dll`，在开发插件列表中启用。也可以[从源码构建](docs/BUILD.md)。切回原版前先停用本分支。新版导出的预设含新增字段，旧版可能无法导入。

## English

This fork of [Parallax](https://github.com/pascalial98-hue/Parallax) preserves horizontal framing during shoulder zoom by scaling lateral displacement with camera distance. In `/para`, open the walking or mounted shoulder framing tab and adjust **Keep horizontal framing on zoom**. Use 100% for proportional framing or 0% for the upstream path. Reference distances are 2.2 m on foot and 3.5 m mounted. The 2 m base offset limit, collisions, FoV changes and motion effects can still shift framing.

Back up your Parallax settings and disable the original and POV+ before loading this fork. Extract the release ZIP, add its DLL as a local development plugin in Dalamud and enable it. Both builds use the same internal name. See [credits](NOTICE.md) and [build instructions](docs/BUILD.md).

## 上游项目介绍 / Original Parallax

<img src="docs/images/parallax-icon.png" width="112" height="112" alt="Parallax">

Parallax 是《最终幻想 XIV》国服的第一人称与越肩镜头插件。低头可以看见自己的身体，也可以把镜头移到肩后，分别调整步行、骑乘和飞行时的构图。<br>
Parallax adds first-person and over-the-shoulder cameras to FFXIV CN. Look down to see your own body, or frame the view over your shoulder with separate controls for walking, riding and flying.

## 从 POV+ 迁移 / Moving from POV+

先在插件管理器中停用 POV+，保留它的配置。首次启动时，Parallax 会把已有的镜头设置、校准值和预设复制到独立配置中，原文件保留。之后两个插件的设置分别保存。<br>
Disable POV+ in the plugin installer and keep its configuration. On first launch, Parallax copies your camera settings, calibration and presets into a separate configuration, preserving the original. Each plugin then saves its own settings.

[发布记录 / Releases](https://github.com/pascalial98-hue/Parallax/releases) · [构建 / Build](docs/BUILD.md) · [署名 / Credits](NOTICE.md) · [许可 / License](LICENSE.md) · [AI 使用 / AI usage](docs/AI_USAGE.md)
