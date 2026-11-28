# AI 对话

本例使用 SDK API 1.4.0 的具名 C# 方法与事件常量，游戏须提供匹配版本的 SDK。方法参数的中文说明可在 IDE 提示中查看。

在仓库根目录构建。

```sh
dotnet build examples/managed-ai-chat/AiChatMod.csproj -c Release
```

产物为本目录下的 `bin/Release/net8.0/Jiahao.Example.AiChatMod.dll`。Mod ID 为 `ai_chat`，仅实现 `Jiahao.ModSdk.IWorkshopMod`。

宿主管理服务连接、模型选择、凭据、传输和请求取消。插件返回 `ai_request` 命令，并处理 `ai_result` 事件。服务地址和凭据由宿主保存。

提交 `prompt` 输入后，插件追加一条用户消息，并请求简短的中文回复。每次请求最多包含 6144 字节 UTF-8 新文本和前一次保存的 1024 字节摘要。回复成功后，插件追加助手消息、请求显示气泡，并通过 `save_set` 保存 `last_reply` 和限制在 Int32 范围内的轮次计数。失败时显示重试提示，保留已保存的数据。

文本截断按 Unicode 标量遍历，保持 UTF-8 字符边界完整。对话与气泡文本各自最多 8192 字节，保存的摘要最多 1024 字节。
