using System;
using System.Collections.Generic;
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

	private static readonly Dictionary<string, long> sBoundThrottle = new Dictionary<string, long>();

	private static string sLogPath;

	private static string sMirrorPath;

	private static Thread sThread;

	private static volatile bool sRunning;

	private static long sLastHeartbeat;

	private static long sLastStageTick;

	private static long sLastStallLog;

	private static volatile string sStage = "boot";

	private static volatile string sPreviousStage = "";

	private static volatile string sStats = "";

	public static void Start(string logPath, string mirrorPath = null)
	{
		if (sRunning)
		{
			return;
		}
		sLogPath = logPath;
		sMirrorPath = (mirrorPath != null && mirrorPath != logPath) ? mirrorPath : null;
		EnsureDirectory(logPath);
		EnsureDirectory(sMirrorPath);
		sLastHeartbeat = Environment.TickCount64;
		Interlocked.Exchange(ref sLastStageTick, sLastHeartbeat);
		sStage = "boot";
		sPreviousStage = "boot";
		sStats = "";
		sRunning = true;
		sThread = new Thread(WatchdogLoop)
		{
			IsBackground = true,
			Name = "FreezeWatchdog"
		};
		sThread.Start();
		Write("watchdog started path=" + logPath + (sMirrorPath != null ? " mirror=" + sMirrorPath : ""));
	}

	public static void SetStats(string stats)
	{
		sStats = stats ?? "";
	}

	private static void EnsureDirectory(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return;
		}
		try
		{
			string directory = Path.GetDirectoryName(path);
			if (!string.IsNullOrEmpty(directory))
			{
				Directory.CreateDirectory(directory);
			}
		}
		catch
		{
		}
	}

	/// <summary>
	/// Logged when a defensive iteration cap is reached. Stack comes from the
	/// thread that hit the cap, so freeze.log identifies the exact loop.
	/// </summary>
	public static void BoundHit(string where, long iterations, string detail = null)
	{
		long now = Environment.TickCount64;
		lock (sLogLock)
		{
			if (sBoundThrottle.TryGetValue(where, out var last) && now - last < 5000L)
			{
				return;
			}
			sBoundThrottle[where] = now;
		}
		StringBuilder sb = new StringBuilder();
		sb.Append("[watchdog] LOOP BOUND ").Append(where).Append(" iterations=").Append(iterations);
		if (!string.IsNullOrEmpty(detail))
		{
			sb.Append(' ').Append(detail);
		}
		sb.AppendLine();
		sb.Append(Environment.StackTrace);
		Write(sb.ToString());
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
		string line = DateTime.Now.ToString("HH:mm:ss.fff") + " " + message;
		if (!line.EndsWith("\n"))
		{
			line += "\n";
		}
		lock (sLogLock)
		{
			TryAppend(sLogPath, line);
			if (sMirrorPath != null)
			{
				TryAppend(sMirrorPath, line);
			}
		}
	}

	private static bool TryAppend(string path, string line)
	{
		if (string.IsNullOrEmpty(path))
		{
			return false;
		}
		try
		{
			File.AppendAllText(path, line);
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static void WatchdogLoop()
	{
		long lastHeartbeatLog = Environment.TickCount64;
		while (sRunning)
		{
			try
			{
				Thread.Sleep(500);
				long now = Environment.TickCount64;
				long gap = now - Interlocked.Read(ref sLastHeartbeat);
				if (now - lastHeartbeatLog >= 5000L)
				{
					lastHeartbeatLog = now;
					long stageAge = now - Interlocked.Read(ref sLastStageTick);
					long rssMb = 0L;
					long gcMb = 0L;
					int gen0 = 0;
					int gen1 = 0;
					int gen2 = 0;
					try
					{
						using Process process = Process.GetCurrentProcess();
						rssMb = process.WorkingSet64 >> 20;
					}
					catch
					{
					}
					try
					{
						gcMb = GC.GetTotalMemory(false) >> 20;
						gen0 = GC.CollectionCount(0);
						gen1 = GC.CollectionCount(1);
						gen2 = GC.CollectionCount(2);
					}
					catch
					{
					}
					Write($"[watchdog] heartbeat stage={sStage} previous={sPreviousStage} stageAge={stageAge}ms gap={gap}ms rss={rssMb}MB gc={gcMb}MB gcCounts={gen0}/{gen1}/{gen2} {sStats}");
				}
				if (gap >= StallThresholdMs)
				{
					long lastLog = Interlocked.Read(ref sLastStallLog);
					if (now - lastLog >= StallThresholdMs)
					{
						Interlocked.Exchange(ref sLastStallLog, now);
						long stageAge = now - Interlocked.Read(ref sLastStageTick);
						Write($"[watchdog] STALL game thread quiet {gap}ms stage={sStage} previous={sPreviousStage} stageAge={stageAge}ms {sStats}");
					}
				}
			}
			catch
			{
			}
		}
	}
}
