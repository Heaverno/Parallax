# 构建 / Build

在 Windows 上使用 .NET 10 SDK 和国服 Dalamud API 15 依赖。<br>
Build on Windows with the .NET 10 SDK and Dalamud CN API 15 references.

```powershell
./scripts/build.ps1 -DalamudLibPath '<Dalamud reference directory>'
python scripts/verify_dip17.py src/bin/Release/net10.0-windows7.0
```

构建会运行本地化检查和回归测试。开发用安装包输出在 `src/bin/Release/net10.0-windows7.0/Parallax/latest.zip`。<br>
The build checks localization, runs the regression suite, and creates a development package at the path above.

## 预设页回归检查 / Preset page smoke test

在测试配置中先保存一套预设，再分别点击「保存」和按回车新增两套。每次提交后，详情栏应立即显示新预设的名称，日志中不应出现索引越界。重命名后检查详情同步变化，再删除全部测试预设并重新保存第一套。

With a test configuration, save one preset. Add a second using Save and a third using Enter. Check that the details panel immediately shows each new name without an index error in the log. Rename the selection, check its details, delete all test presets, then save the first preset again.
