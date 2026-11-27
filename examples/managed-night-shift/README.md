# 本地可信夜班规则示例

在仓库根目录构建独立的 .NET 8 作者 DLL。

```sh
dotnet build examples/managed-night-shift/NightShiftMod.csproj -c Release
```

产物为相对于本目录的 `bin/Release/net8.0/Jiahao.Example.NightShiftMod.dll`。项目只引用公开 SDK。独立作者项目可以把 `ProjectReference` 改为指向 `Jiahao.ModSdk.dll` 的程序集 `Reference`。

`INightShiftMod.GetNightShiftRules()` 返回一份复制的规则快照。Mod ID 为 `oddlemon.night-shift`，补给品名称为 `夜班咖啡`，价格为 25 个十分之一刀乐，UTC 工作时段为 22 点至次日 6 点，获胜奖励为 30 个十分之一刀乐。金额使用整数十分之一刀乐。宿主校验规则快照，并负责工作、购买和持久化事务。

只启用你明确信任的代码，并提供其绝对路径与精确 SHA-256。代码使用游戏进程的权限执行，摘要固定用于确认文件字节身份。宿主加载通过校验的字节缓冲区，复制规则，然后释放程序集上下文。加载器只解析宿主提供的依赖。

## 运行预览

使用包含夜班宿主的兼容嘉豪版本。在本 SDK 仓库构建示例，然后向游戏可执行文件传入 DLL 的绝对路径和摘要。以下命令使用 macOS 导出应用。

```sh
plugin="$PWD/examples/managed-night-shift/bin/Release/net8.0/Jiahao.Example.NightShiftMod.dll"
digest="$(shasum -a 256 "$plugin" | cut -d ' ' -f1)"
/absolute/path/to/Jiahao.app/Contents/MacOS/Jiahao --headless -- \
  --trusted-night-shift "--plugin=$plugin" "--sha256=$digest"
```

游戏输出 `JIAHAO_NIGHT_SHIFT` JSON 结果。在 `--` 后添加 `--action=buy --request=first-coffee` 可购买一杯咖啡，添加 `--action=work --request=first-shift --stake-tenths=100` 可在配置的 UTC 班次内以 10 刀乐参与工作。社区存档按动作和 Mod 记录每个请求 ID，使用相同 ID 重试会返回重复事务。

`--no-trusted-code` 使用基础规则打开同一个社区存档。再次批准相同 Mod 后，可以重新看到购买的咖啡。这些命令使用本地社区世界 `night-shift`。
