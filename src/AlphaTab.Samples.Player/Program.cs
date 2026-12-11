using System;
using System.IO;
using System.Threading;
using AlphaTab.AlphaSynth.Platform;
using AlphaTab.Importer;
using AlphaTab.Midi;
using AlphaTab.Platform.CSharp;
using AlphaTab.Synth;

namespace AlphaTab.Samples.Player;

public static class Program
{
    public static void Main(string[] args)
    {
        if (args.Length != 2)
        {
            Console.WriteLine("Usage: AlphaTab.Samples.Player <PathToFile> <PathToSoundFont>");
            return;
        }

        // load the score and generate the MIDI file for it
        var score = ScoreLoader.LoadScoreFromBytes(File.ReadAllBytes(args[0]));
        var settings = new Settings();
        settings.Player.PlayerMode = PlayerMode.EnabledSynthesizer;
        var midiFile = new MidiFile();
        var generator = new MidiFileGenerator(score, settings, new AlphaSynthMidiFileHandler(midiFile));
        generator.Generate();

        // without a SynchronizationContext the player raises its events on its own threads
        var finished = new ManualResetEventSlim();
        // the player raises Ready as soon as its thread runs: subscribe to everything before Ready loads the data
        var player = Synth.AlphaSynth.CreateWithAudioDevice(settings, OpenAudioDevice);
        player.SoundFontLoaded.On(() => Console.WriteLine("SoundFont loaded"));
        player.SoundFontLoadFailed.On(e => Console.WriteLine($"SoundFont load failed: {e.Message}"));
        player.MidiLoaded.On(_ => Console.WriteLine("MIDI loaded"));
        player.MidiLoadFailed.On(e => Console.WriteLine($"MIDI load failed: {e.Message}"));
        player.ReadyForPlayback.On(() =>
        {
            Console.WriteLine("Playing, press Enter to stop");
            player.Play();
        });
        player.PositionChanged.On(e =>
        {
            var currentTime = TimeSpan.FromMilliseconds(e.CurrentTime);
            var endTime = TimeSpan.FromMilliseconds(e.EndTime);
            Console.Write("\r{0:mm\\:ss\\.fff} ({1}) of {2:mm\\:ss\\.fff} ({3})   ",
                currentTime, e.CurrentTick, endTime, e.EndTick);
        });
        player.Finished.On(() => finished.Set());
        player.Ready.On(() =>
        {
            player.LoadSoundFont(File.ReadAllBytes(args[1]), false);
            player.LoadMidiFile(midiFile);
        });

        var stopRequested = new Thread(() =>
        {
            Console.ReadLine();
            finished.Set();
        }) { IsBackground = true };
        stopRequested.Start();

        finished.Wait();
        Console.WriteLine();
        Console.WriteLine("Playback finished");
        player.Destroy();
    }

    private static ISynthAudioDevice? OpenAudioDevice(SpscAudioSink sink, int sampleRate)
    {
        try
        {
            if (OperatingSystem.IsWindows())
            {
                return WasapiSynthDevice.Open(sink, sampleRate);
            }

            if (OperatingSystem.IsLinux())
            {
                return AlsaSynthDevice.Open(sink, sampleRate);
            }
        }
        catch (Exception e)
        {
            // e.g. no ALSA PCM, or libasound.so.2 missing
            Console.WriteLine($"The audio device cannot be opened ({e.Message}), the song plays silently.");
            return null;
        }

        Console.WriteLine("alphaTab has no audio device for this operating system, the song plays silently.");
        return null;
    }
}
