# Paint

A lightweight Windows paint program built with C# and WinForms (.NET 10).

## Features

- Freehand tools: pen, brush, and an upright square eraser
- Shapes: line, rectangle, ellipse, triangle, hexagon
- Flood fill, and a zoom tool that zooms toward the cursor
- Adjustable brush size with a live radius indicator
- Full HSB/RGB colour picker with a hex field and live sliders
- Saveable colour palette (Ctrl+click a swatch to overwrite it)
- Resizable canvas — drag any edge or corner, or use Image → Resize Canvas
- Open and save PNG, JPEG, and BMP files

## Download

Grab the latest `PaintApp.exe` from the [Releases](../../releases) page.
It is a self-contained build — just download and run it. No installation
or .NET runtime is required.

> Requires 64-bit Windows 10 (1607+) or Windows 11.
> On first launch Windows SmartScreen may warn that the app is unsigned —
> click **More info → Run anyway**.

## Building from source

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```sh
# clone, then from the repo root:
cd PaintApp
dotnet build -c Release
```

To produce the single-file self-contained executable:

```sh
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

The result is written to:

```
PaintApp/bin/Release/net10.0-windows/win-x64/publish/PaintApp.exe
```

## License

See [LICENSE](LICENSE).
