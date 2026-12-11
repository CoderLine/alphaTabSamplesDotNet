# alphaTab PNG Dump Sample

Reads a file and renders every track into a PNG file next to the input file (`song-0.png`, `song-1.png`, …).
It renders with alphaSkia, alphaTab's Skia binding: `AlphaTab` references the managed part, and the sample adds the native builds
`AlphaSkia.Native.Windows`, `AlphaSkia.Native.Linux` and `AlphaSkia.Native.MacOs`.

```bash
dotnet run --project AlphaTab.Samples.PngDump -- path/to/song.gp
```

![The beginning of the first track](screenshot.png)

The sample sets `Core.EnableLazyLoading = false`: without a viewport, every part of the music sheet has to be rendered right away.
