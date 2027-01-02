using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Game;
using Microsoft.Xna.Framework;

internal static class Regression
{
    private static int failures;
    private static readonly MethodInfo present = typeof(FreezeWatchdog).GetMethod("EndDrawCompleted");
    private static readonly MethodInfo ui = typeof(FreezeWatchdog).GetMethod("BeatUi");
    private static readonly MethodInfo background = typeof(FreezeWatchdog).GetMethod("SetBackground");
    private static string path;

    private static void Check(bool condition, string message)
    {
        Console.WriteLine((condition ? "PASS " : "FAIL ") + message);
        if (!condition) failures++;
    }

    private static void Pulses(int milliseconds, bool update = true, bool draw = true, bool uiAlive = true)
    {
        long until = Environment.TickCount64 + milliseconds;
        while (Environment.TickCount64 < until)
        {
            if (update) FreezeWatchdog.Beat();
            if (draw) present?.Invoke(null, null);
            if (uiAlive) ui?.Invoke(null, null);
            Thread.Sleep(10);
        }
    }

    private static string Since(int offset) => File.ReadAllText(path).Substring(offset);

    private static void TextureRoundTrips()
    {
        Random random = new Random(7331);
        foreach (int count in new[] { 0, 1, 33, 1024, 2048 * 2048 })
        {
            Color[] source = new Color[count];
            random.NextBytes(MemoryMarshal.AsBytes(source.AsSpan()));
            byte[] expected = MemoryMarshal.AsBytes(source.AsSpan()).ToArray();
            TextureBackup backup = new TextureBackup(source);
            Array.Clear(source); // Captured pixels must not alias the input.
            Color[] first = backup.GetPixels();
            Check(MemoryMarshal.AsBytes(first.AsSpan()).SequenceEqual(expected), $"atlas roundtrip pixels={count}");
            Array.Clear(first); // Repeated context loss needs an independent restore.
            Color[] second = backup.GetPixels();
            Check(MemoryMarshal.AsBytes(second.AsSpan()).SequenceEqual(expected), $"atlas second restore pixels={count}");
        }
    }

    public static int Main(string[] args)
    {
        TextureRoundTrips();
        path = Path.GetFullPath(args[0]);
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.Delete(path);
        File.Delete(path + ".mirror");
        FreezeWatchdog.Start(path, path + ".mirror");
        Pulses(2600);
        Check(!File.ReadAllText(path).Contains("STALL"), "healthy Update/EndDraw/UI has no stall");

        FreezeWatchdog.Stage("owner");
        Task.Run(() => FreezeWatchdog.Stage("foreign-worker")).GetAwaiter().GetResult();
        GameDiagnostics.Error = _ => throw new Exception("overlay failed");
        GameDiagnostics.ReportError(new InvalidOperationException("injected Draw failure", new Exception("inner evidence")));
        GameDiagnostics.Error = null;
        string error = File.ReadAllText(path);
        Check(error.Contains("[exception] stage=owner") && error.Contains("injected Draw failure")
              && error.Contains("inner evidence"), "full exception persists with game-thread stage even if overlay fails");
        Check(File.ReadAllText(path + ".mirror").Contains("inner evidence"), "exception mirrored externally");

        int start = File.ReadAllText(path).Length;
        Pulses(3400, draw: false);
        Check(Since(start).Contains("STALL EndDraw"), "Update alive and EndDraw stopped");
        Pulses(600);

        start = File.ReadAllText(path).Length;
        Pulses(3400, update: false);
        Check(Since(start).Contains("STALL Update"), "UI alive and Update stopped");
        Pulses(600);

        start = File.ReadAllText(path).Length;
        Pulses(3400, uiAlive: false);
        Check(Since(start).Contains("STALL UI"), "Update alive and UI stopped");
        Pulses(600);

        start = File.ReadAllText(path).Length;
        background?.Invoke(null, new object[] { true });
        Pulses(3400, update: false, draw: false, uiAlive: false);
        Check(!Since(start).Contains("STALL"), "background suspension has no false stall");
        background?.Invoke(null, new object[] { false });
        Pulses(600);

        int seconds = args.Length > 1 ? int.Parse(args[1]) : 0;
        long until = Environment.TickCount64 + seconds * 1000L;
        int rounds = 0;
        start = File.ReadAllText(path).Length;
        while (Environment.TickCount64 < until)
        {
            Pulses(100);
            background?.Invoke(null, new object[] { true });
            Task.Run(() => FreezeWatchdog.Stage("save-worker")).GetAwaiter().GetResult();
            Pulses(100, update: false, draw: false, uiAlive: false);
            background?.Invoke(null, new object[] { false });
            rounds++;
        }
        Check(!Since(start).Contains("STALL"), $"managed lifecycle stress seconds={seconds} rounds={rounds}");
        Console.WriteLine($"RESULT failures={failures}");
        return failures == 0 ? 0 : 1;
    }
}
