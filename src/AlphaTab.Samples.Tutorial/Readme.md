# alphaTab Tutorial App

The finished app of the [.NET tutorial](https://www.alphatab.net/docs/tutorial-net/introduction): an Avalonia 12 app on .NET 10 with a viewport and
loading indicator, a track selector, count-in, metronome, looping, zoom and layout controls, and the player.

![The tutorial app](screenshot.png)

The files are the ones of the tutorial pages, including the project file `AlphaTabTutorial.csproj` created by
`dotnet new avalonia.mvvm -n AlphaTabTutorial -f net10.0`. That is why this project has its own package versions instead of the central ones
(see `Directory.Packages.props` in this folder).

```bash
dotnet run --project AlphaTab.Samples.Tutorial
```

Open a song with the folder button, for example [Iron Waltz](https://www.alphatab.net/files/iron-waltz.gp).
