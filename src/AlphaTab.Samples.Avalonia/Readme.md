# alphaTab Avalonia Sample

A desktop app with the `AlphaTabView` of `AlphaTab.Avalonia`, on Avalonia 12 and .NET 10, following MVVM with the CommunityToolkit.Mvvm.

![The sample in the light and the dark theme variant](screenshot.png)

* `MainViewModel` creates the engine (`new AlphaTabApi(ControlDefaults.CreateSettings())`) and destroys it when the app exits.
* The views bind `Api`, `Source` and `TrackSelection`; the toolbar binds the commands and the properties of `Api.State`.
* Open a file, pick the track, play, pause and stop, see the position, loop and zoom (`Api.UpdateSettings`).
* The theme switch shows the cursor and background colours of the alphaTab theme in the light and the dark variant.
* The info button swaps the music sheet for a details page. The song keeps playing, and the music sheet comes back without loading again:
  the new `AlphaTabView` attaches to the same engine.
* At start the sample shows a bundled song, an Avalonia resource (`avares://AlphaTab.Samples.Avalonia/Assets/pachelbel-canon.gp`).

![The details page while the song plays](screenshot-details.png)

```bash
dotnet run --project AlphaTab.Samples.Avalonia
```

Audio plays through WASAPI on Windows and ALSA on Linux. On macOS the music sheet works, but the player has no built-in audio device.
