# 贴图展台

本例使用 SDK API 1.4.0 的具名 C# 方法与事件常量，游戏须提供匹配版本的 SDK。方法参数的中文说明可在 IDE 提示中查看。

这个展台在本地工坊玩法中添加三个页面。第一页显示图片，第二页将图片放置在画布上，第三页读取 Mod 的 C# 代码保存的标记。

选择要嵌入的 PNG 图片，构建 .NET 8 项目。

```sh
dotnet build examples/managed-texture-gallery/TextureGalleryMod.csproj -c Release \
  -p:WorkshopTexture=/absolute/path/to/your.png
```

项目将图片以 `TextureGallery.cover.png` 的资源名嵌入 `Jiahao.Example.TextureGalleryMod.dll`。

计算 DLL 的 SHA-256，并在启动兼容嘉豪版本时明确批准该文件。从「玩」菜单或工坊管理器打开「贴图展台」，进入预览、标记图片，再切换到记录页。重新打开 Mod 后，可以读回已保存的计数。
