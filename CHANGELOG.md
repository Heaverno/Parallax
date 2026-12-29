# Parallax Shoulder Framing 1.0.0.5 · 2026-12-30

- 修复已有预设时保存新预设引发的索引越界。保存或重命名后，详情栏立即读取最新列表中的选中项。预设格式不变。
- Fixed an out-of-range error when adding a preset to a nonempty list. The details panel now reads the current selection after saving or renaming. The preset format is unchanged.

# Parallax Shoulder Framing 1.0.0.4 · 2026-12-30

- 普通第三人称、步行越肩和骑乘越肩可分别设置视场角与滚轮步长，并随预设保存。
- 越肩步长按 XYZ 轨道长度计算，默认每格 0.25 米。构图页显示轨道全长和所需格数。两端 Z 相同也能沿 X、Y 移动。
- 贴地或靠墙时，游戏仍会收短镜头距离。碰撞回缩不再反向推动越肩构图，达到目标后停止构图插值。
- Independent third-person and shoulder FOV and wheel controls. Wheel steps use the full XYZ path length. Collision no longer drives shoulder framing back and forth.

# Parallax Shoulder Framing 1.0.0.3 · 2026-12-21

- 修复滚轮缩放时横向和高度偏移抢先跳到目标位置的问题。步行和骑乘共用游戏的缩放插值进度，切换至越肩途中也可以平滑滚动。沿用已有的终点和预设。
- Shoulder framing follows the native interpolated distance on foot and mounted. Scrolling during shoulder entry also preserves native zoom smoothing. Existing endpoints and presets are unchanged.

# Parallax Shoulder Framing 1.0.0.2 · 2026-12-21

- 移除百分比滑块。新增 XYZ 终点偏移、可拖动的终点和「自动计算横向构图」。滚轮沿两点之间的直线移动。偏移默认为零。
- Replaced percentage compensation with an editable XYZ endpoint, a straight zoom path and one-click horizontal framing. Offsets default to zero.

# Parallax Shoulder Framing 1.0.0.1 · 2026-12-21

- 步行、骑乘分别支持缩放时保持横向构图，默认 100%。滑块归零恢复原版轨迹。构图预览同步显示缩放路径，预设保存各自的补偿比例。
- Independent on-foot and mounted zoom compensation, adjustable from the original fixed offset (0%) to proportional framing (100%, default). The preview shows the zoom path. Presets store both settings.

# Parallax 1.0

- 低头可见自己的身体，越肩自由观察；可分别调整步行、战斗、骑乘和飞行镜头，保存并分享预设。<br>
  See your body in first person, look around in shoulder view, tune the camera for walking, combat, riding and flight, and save or share presets.
- 输入 `/para` 打开双语设置页，校准视点并在 3D 预览里调整肩位。<br>
  Open bilingual settings with `/para` to calibrate your viewpoint and adjust shoulder framing in the 3D preview.
- 从 POV+ 迁移时，请先停用旧插件并保留配置。Parallax 首次启动会复制现有设置和预设。<br>
  To migrate from POV+, disable it and keep its configuration. Parallax copies your settings and presets on first launch.
