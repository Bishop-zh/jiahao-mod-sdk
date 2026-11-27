# Managed AI chat

Build from the repository root:

```sh
dotnet build examples/managed-ai-chat/AiChatMod.csproj -c Release
```

Output: `bin/Release/net8.0/Jiahao.Example.AiChatMod.dll` within this directory.
Plugin ID: `ai_chat`. Implements only `Jiahao.ModSdk.IWorkshopMod`.

The host owns service connections, model selection, credentials, transport and
request cancellation. This plugin only returns `ai_request` commands and
handles `ai_result` events. It contains no service URL or credential.

Submitting input `prompt` appends a user message and requests a brief Chinese
reply using at most 6144 UTF-8 bytes of new text plus the previous 1024-byte
summary. Successful replies append assistant chat, request a speech bubble,
and return `save_set` commands for `last_reply` and the capped Int32 turn count.
Failures show recovery copy without changing saved state. Truncation walks
Unicode scalars, preserving UTF-8 boundaries; chat and bubble values stay within
8192 bytes and saved summaries within 1024 bytes.
