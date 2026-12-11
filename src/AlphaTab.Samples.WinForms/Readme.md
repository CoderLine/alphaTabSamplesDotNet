# alphaTab WinForms Sample

A WinForms app with the `AlphaTabControl` of `AlphaTab.Windows`, on .NET 10.

![The WinForms sample](screenshot.png)

* The designer places the control; the control creates its engine when its handle is created and raises `ApiChanged`.
* The play/pause and stop buttons bind the commands of the control's `State` (`ToolStripItem.Command`).
* The `Source` comes from the open-file dialog; at start the sample shows a bundled song, an embedded resource (`AlphaTabSource.Stream`).
* The track list below the music sheet selects the track (`TrackSelection`); loop and zoom change the engine.
* The control draws the cursors and the playback range selection; a click seeks, dragging selects a range.

```bash
dotnet run --project AlphaTab.Samples.WinForms
```
