# alphaTab .NET Samples

Samples for using [alphaTab](https://www.alphatab.net) from .NET: the UI controls for WPF, WinForms, Avalonia and .NET MAUI,
the finished app of the [.NET tutorial](https://www.alphatab.net/docs/tutorial-net/introduction), and console apps using the engine directly.

| Sample | Package | Runs on |
|---|---|---|
| [AlphaTab.Samples.Wpf](src/AlphaTab.Samples.Wpf) | `AlphaTab.Windows` | Windows |
| [AlphaTab.Samples.WinForms](src/AlphaTab.Samples.WinForms) | `AlphaTab.Windows` | Windows |
| [AlphaTab.Samples.Avalonia](src/AlphaTab.Samples.Avalonia) | `AlphaTab.Avalonia` | Windows, Linux, macOS |
| [AlphaTab.Samples.Maui](src/AlphaTab.Samples.Maui) | `AlphaTab.Maui` | Android, Windows |
| [AlphaTab.Samples.Tutorial](src/AlphaTab.Samples.Tutorial) | `AlphaTab.Avalonia` | Windows, Linux, macOS |
| [AlphaTab.Samples.ScoreDump](src/AlphaTab.Samples.ScoreDump) | `AlphaTab` | any |
| [AlphaTab.Samples.PngDump](src/AlphaTab.Samples.PngDump) | `AlphaTab` + alphaSkia natives | Windows, Linux, macOS |
| [AlphaTab.Samples.Player](src/AlphaTab.Samples.Player) | `AlphaTab.Avalonia` (audio devices) | Windows, Linux |

The GUI samples share one feature set: open a file, pick the track, play and pause, show the position, loop and zoom.
In each of them the engine lives in the app (a view model or the form), so it outlives the views that display it.

## Requirements

* [.NET 10 SDK](https://dotnet.microsoft.com/download) for all samples except MAUI.
* For the MAUI sample: the .NET 11 SDK and the MAUI workloads (`dotnet workload install maui-android`, on Windows also `maui-windows`).
  The Android head needs a JDK 17 and the Android SDK; the Windows head builds on Windows only.
* WPF and WinForms build on every operating system, but run on Windows only.

## Build

```bash
cd src
dotnet build AlphaTab.Samples.Avalonia
dotnet run --project AlphaTab.Samples.Avalonia
```

Every sample folder builds the same way. The samples use the newest alphaTab 1.10 packages from nuget.org, including the nightly builds
(`src/Directory.Packages.props`).

### Against a local alphaTab build

Pack alphaTab into a folder and enable the commented-out package source `alphatab-local` in [nuget.config](nuget.config).
A locally packed version wins over the nightly builds. NuGet caches packages by version: remove the `alphatab*` folders from
`~/.nuget/packages` (or restore with a separate `--packages` folder) before you restore a new local build.

## License

The samples are licensed under the [MIT License](LICENSE). The bundled song is Iron Waltz, the demo song of alphaTab from [alphatab.net](https://www.alphatab.net/files/iron-waltz.gp) (notation © 2026 Daniel Kuschny). The icons of the WPF, Avalonia and tutorial samples are
[Fluent UI System Icons](https://github.com/microsoft/fluentui-system-icons) (MIT License, Copyright (c) 2020 Microsoft Corporation).
