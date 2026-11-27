# Texture gallery Mod

The gallery adds three pages to a local Workshop mode. The first shows an image,
the second positions it on the canvas, and the third reads the marks saved by
the Mod's C# code.

Build the .NET 8 project with a PNG you want to include.

```sh
dotnet build examples/managed-texture-gallery/TextureGalleryMod.csproj -c Release \
  -p:WorkshopTexture=/absolute/path/to/your.png
```

The project embeds the image as
`TextureGallery.cover.png` inside `Jiahao.Example.TextureGalleryMod.dll`.

Compute the DLL's SHA-256 and approve it explicitly when launching a compatible
Jiahao build. Open **贴图展台** from Play or the Workshop manager. Open the
preview, mark the image, and switch to the records page. Reopen the Mod to see
the saved count.
