# alphaTab .NET MAUI Sample

An app with the `AlphaTabView` of `AlphaTab.Maui`, for Android and Windows, on .NET 11.

![The sample on Android: the music sheet, playing, and the details page](screenshot-android.png)

* `MauiProgram` registers the control with `builder.UseAlphaTab()` and the `PlayerViewModel` as a singleton.
* The `PlayerViewModel` owns the engine (`new AlphaTabApi(ControlDefaults.CreateSettings())`), so the engine outlives the pages:
  the details page is pushed on top of the music sheet, the song keeps playing, and going back shows the music sheet without loading again.
  A rotation on Android keeps the playback running as well.
* At start the sample shows a bundled song, a file of the app package (`Resources/Raw/pachelbel-canon.gp`, `AlphaTabSource.Asset("pachelbel-canon.gp")`).
* Open a file with the file picker, pick the track, play, pause and stop, see the position, loop and zoom (`Api.UpdateSettings`).

![The sample on Android in landscape](screenshot-android-landscape.png)

![The sample on Windows, unpackaged](screenshot-windows.png)

## Build and run

The project targets `net11.0-android`, and on Windows also `net11.0-windows10.0.19041.0`, as the MAUI template does.

```bash
dotnet workload install maui-android          # on Windows also: maui-windows
dotnet build AlphaTab.Samples.Maui -t:Run -f net11.0-android
dotnet build AlphaTab.Samples.Maui -t:Run -f net11.0-windows10.0.19041.0                             # packaged (MSIX)
dotnet build AlphaTab.Samples.Maui -t:Run -f net11.0-windows10.0.19041.0 -p:WindowsPackageType=None  # unpackaged
```

The Android app needs Android 8.0 (API 26) or newer.
