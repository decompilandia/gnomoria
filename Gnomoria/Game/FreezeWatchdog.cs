using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;

namespace Game;

/// <summary>
/// Lightweight always-on hang watchdog. Normal frames cost only a volatile
/// stage write and a heartbeat tick. If the game thread stops ticking for
/// more than a second the background thread records the stalled stage, and
/// when the frame finally returns the caller dumps the managed stack to
/// freeze.log. Also logs single operations that exceed SlowOperationMs.
/// </summary>
public static class FreezeWatchdog
{
	public const long StallThresholdMs = 2000;

	public const long SlowOperationMs = 1000;

	private static readonly object sLogLock = new object();

	private static string sLogPath;

	private static Thread sThread;

	private static volatile bool sRunning;

	private static long sLastHeartbeat;

	private static long sLastStageTick;

	private static long sLastStallLog;

	private static volatile string sStage = "boot";

	private static volatile string sPreviousStage = "";

	public static void Start(string logPath)
	{
		if (sRunning)
		{
			return;
		}
		sLogPath = logPath;
		sLastHeartbeat = Environment.TickCount64;
		Interlocked.Exchange(ref sLastStageTick, sLastHeartbeat);
		sStage = "boot";
		sPreviousStage = "boot";
		sRunning = true;
		sThread = new Thread(WatchdogLoop)
		{
			IsBackground = true,
			Name = "FreezeWatchdog"
		};
		sThread.Start();
		Write("watchdog started path=" + logPath);
	}

	public static void Stage(string stage)
	{
		if (!sRunning)
		{
			return;
		}
		long now = Environment.TickCount64;
		long lastStageTick = Interlocked.Exchange(ref sLastStageTick, now);
		string previous = sStage;
		sPreviousStage = previous;
		sStage = stage;
		if (lastStageTick != 0L)
		{
			long stageMs = now - lastStageTick;
			if (stageMs >= SlowOperationMs)
			{
				StringBuilder sb = new StringBuilder();
				sb.Append("[watchdog] slow stage ").Append(previous).Append(" -> ").Append(stage).Append(' ').Append(stageMs).Append("ms");
				sb.AppendLine();
				sb.Append(Environment.StackTrace);
				Write(sb.ToString());
			}
		}
	}

	public static void Beat()
	{
		sLastHeartbeat = Environment.TickCount64;
	}

	public static void FrameGap(long gapMs, string where)
	{
		if (!sRunning || gapMs < StallThresholdMs)
		{
			return;
		}
		StringBuilder sb = new StringBuilder();
		sb.Append("[watchdog] frame gap ").Append(gapMs).Append("ms after ").Append(where ?? "?");
		sb.Append(" stage=").Append(sStage).Append(" previous=").Append(sPreviousStage);
		sb.AppendLine();
		sb.Append(Environment.StackTrace);
		Write(sb.ToString());
	}

	public static void SlowOperation(string name, long elapsedMs)
	{
		if (!sRunning || elapsedMs < SlowOperationMs)
		{
			return;
		}
		StringBuilder sb = new StringBuilder();
		sb.Append("[watchdog] slow ").Append(name).Append(' ').Append(elapsedMs).Append("ms");
		sb.AppendLine();
		sb.Append(Environment.StackTrace);
		Write(sb.ToString());
	}

	public static void Info(string message)
	{
		if (sRunning)
		{
			Write("[watchdog] " + message);
		}
	}

	public static void Write(string message)
	{
		if (string.IsNullOrEmpty(sLogPath))
		{
			return;
		}
		try
		{
			string line = DateTime.Now.ToString("HH:mm:ss.fff") + " " + message;
			lock (sLogLock)
			{
				File.AppendAllText(sLogPath, line + (line.EndsWith("\n") ? "" : "\n"));
			}
		}
		catch
		{
		}
	}

	private static void WatchdogLoop()
	{
		while (sRunning)
		{
			try
			{
				Thread.Sleep(500);
				long now = Environment.TickCount64;
				long gap = now - Interlocked.Read(ref sLastHeartbeat);
				if (gap >= StallThresholdMs)
				{
					long lastLog = Interlocked.Read(ref sLastStallLog);
					if (now - lastLog >= StallThresholdMs)
					{
						Interlocked.Exchange(ref sLastStallLog, now);
						long stageAge = now - Interlocked.Read(ref sLastStageTick);
						Write($"[watchdog] STALL game thread quiet {gap}ms stage={sStage} stageAge={stageAge}ms");
					}
				}
			}
			catch
			{
			}
		}
	}
}
