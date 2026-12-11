# alphaTab Player Sample

Plays a file in the console with alphaTab's synthesizer and prints the position.

```bash
dotnet run --project AlphaTab.Samples.Player -- path/to/song.gp path/to/soundfont.sf3
```

```
MIDI loaded
SoundFont loaded
Playing, press Enter to stop
00:10.036 (31476) of 01:37.346 (305280)
```

The player is created with `AlphaSynth.CreateWithAudioDevice(settings, openAudioDevice)` and plays through WASAPI on Windows
(`WasapiSynthDevice`) and ALSA on Linux (`AlsaSynthDevice`). Both devices are part of the `AlphaTab` package on .NET 10 and play through NAudio 3,
so the sample references `AlphaTab`, `NAudio.Wasapi` and `NAudio.Alsa`, and no UI package.
There is no built-in audio device for macOS: there the song plays silently, as it does when the device cannot be opened (for example without an ALSA PCM).

Any SoundFont 2 or SoundFont 3 file works, for example `sonivox.sf3` from the alphaTab repository (`packages/alphatab/font/sonivox`).
