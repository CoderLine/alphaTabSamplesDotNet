# alphaTab WPF Sample

A WPF app with the `AlphaTab` control of `AlphaTab.Windows`, on .NET 10, following MVVM with the CommunityToolkit.Mvvm.

![The WPF sample](screenshot.png)

* `MainViewModel` creates the engine with `AlphaTab.Wpf.AlphaTab.CreateApi(ControlDefaults.CreateSettings())` and destroys it when the app exits.
* The `AlphaTab` control binds `Api`, `Source` and `TrackSelection`; the toolbar binds the commands and properties of the `AlphaTabState` of the engine.
* Open a file, pick the track, play, pause and stop, see the position, loop and zoom (`Api.UpdateSettings`).
* The info button swaps the music sheet for a details page with the song information and the bars used by each track.
  The song keeps playing, and the music sheet comes back without loading again.
* At start the sample shows a bundled song, a WPF resource (`pack://application:,,,/Assets/pachelbel-canon.gp`).

```bash
dotnet run --project AlphaTab.Samples.Wpf
```
