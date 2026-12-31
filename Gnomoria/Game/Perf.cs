using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Game;

// Instrumentacao de performance, desligada por padrao (GNOMORIA_PERF=1).
public static class Perf
{
	public static readonly bool Enabled = Environment.GetEnvironmentVariable("GNOMORIA_PERF") == "1";

	private static readonly long Freq = Stopwatch.Frequency;

	public static long sUpdateTotal;
	public static long sWorldUpdate;
	public static long sAI;
	public static long sRegion;
	public static long sEntityUpdate;
	public static long sCharUpdate;
	public static long sFindJob;
	public static long sFindJobAlloc;
	public static long sPathFind;
	public static long sPathFindNav;
	public static long sCanReach;
	public static long sFindDryLand;
	public static long sNavAdd;
	public static long sNavRemove;
	public static long sNavReest;
	public static long sDrawTotal;
	public static long sWorldDraw;
	public static long sMapDraw;
	public static long sRenderTask;
	public static long sDrawBlocks;
	public static long sUiDraw;
	public static long sGuiEnd;
	public static long sSpriteEnd;
	public static long sFrameTotal;
	public static long sInputUpdate;
	public static long sGuiUpdate;
	public static long sUIManagerUpdate;
	public static long sMenuUpdate;
	public static long sAudioUpdate;
	public static long sFrameAlloc;
	public static long[] sTypeTicks = new long[64];
	public static long[] cTypeCounts = new long[64];
	public static long[] sJobGroupTicks = new long[32];
	public static long[] cJobGroupCounts = new long[32];
	public static long sStockSearch;
	public static long sStockSearchAlloc;
	public static long cStockSearch;
	public static long sUpdateBody;
	public static long sUpdateBodyAlloc;
	public static long cUpdateBody;
	public static long sPathAlloc;
	public static long sCharAlloc;
	public static long sEntityAlloc;
	public static long sTotalAlloc;

	public static long cUpdates;
	public static long cAI;
	public static long cRegion;
	public static long cEntityUpdates;
	public static long cCharUpdates;
	public static long cFindJob;
	public static long cPathFind;
	public static long cPathFindNav;
	public static long cCanReach;
	public static long cFindDryLand;
	public static long cNavAdd;
	public static long cNavRemove;
	public static long cNavReest;
	public static long cDrawFrames;
	public static long cRenderTasks;
	public static long cMapPositions;
	public static long cDrawBlocks;

	public static long Now()
	{
		return Stopwatch.GetTimestamp();
	}

	public static void AddType(int typeId, long ticks)
	{
		if ((uint)typeId < 64u)
		{
			sTypeTicks[typeId] += ticks;
			cTypeCounts[typeId]++;
		}
	}

	public static void Reset()
	{
		sUpdateTotal = 0L;
		sWorldUpdate = 0L;
		sAI = 0L;
		sRegion = 0L;
		sEntityUpdate = 0L;
		sCharUpdate = 0L;
		sFindJob = 0L;
		sFindJobAlloc = 0L;
		sPathFind = 0L;
		sPathFindNav = 0L;
		sCanReach = 0L;
		sFindDryLand = 0L;
		sNavAdd = 0L;
		sNavRemove = 0L;
		sNavReest = 0L;
		sDrawTotal = 0L;
		sWorldDraw = 0L;
		sMapDraw = 0L;
		sRenderTask = 0L;
		sDrawBlocks = 0L;
		sUiDraw = 0L;
		sGuiEnd = 0L;
		sSpriteEnd = 0L;
		sFrameTotal = 0L;
		sInputUpdate = 0L;
		sGuiUpdate = 0L;
		sUIManagerUpdate = 0L;
		sMenuUpdate = 0L;
		sAudioUpdate = 0L;
		sFrameAlloc = 0L;
		sPathAlloc = 0L;
		sCharAlloc = 0L;
		sEntityAlloc = 0L;
		sTotalAlloc = 0L;
		cUpdates = 0L;
		cAI = 0L;
		cRegion = 0L;
		cEntityUpdates = 0L;
		cCharUpdates = 0L;
		cFindJob = 0L;
		cPathFind = 0L;
		cPathFindNav = 0L;
		cCanReach = 0L;
		cFindDryLand = 0L;
		cNavAdd = 0L;
		cNavRemove = 0L;
		cNavReest = 0L;
		cDrawFrames = 0L;
		cRenderTasks = 0L;
		cMapPositions = 0L;
		cDrawBlocks = 0L;
		Array.Clear(sTypeTicks, 0, sTypeTicks.Length);
		Array.Clear(cTypeCounts, 0, cTypeCounts.Length);
		Array.Clear(sJobGroupTicks, 0, sJobGroupTicks.Length);
		Array.Clear(cJobGroupCounts, 0, cJobGroupCounts.Length);
		sStockSearch = 0L;
		sStockSearchAlloc = 0L;
		cStockSearch = 0L;
		sUpdateBody = 0L;
		sUpdateBodyAlloc = 0L;
		cUpdateBody = 0L;
	}

	public static long Alloc()
	{
		return GC.GetAllocatedBytesForCurrentThread();
	}

	public static double Ms(long ticks)
	{
		return (double)ticks * 1000.0 / (double)Freq;
	}

	public static void Report()
	{
		if (!Enabled)
		{
			return;
		}
		List<KeyValuePair<string, long>> list = new List<KeyValuePair<string, long>>();
		list.Add(new KeyValuePair<string, long>("Update total", sUpdateTotal));
		list.Add(new KeyValuePair<string, long>("World.Update", sWorldUpdate));
		list.Add(new KeyValuePair<string, long>("  AIDirector.Update", sAI));
		list.Add(new KeyValuePair<string, long>("  Region.Update", sRegion));
		list.Add(new KeyValuePair<string, long>("EntityManager.Update", sEntityUpdate));
		list.Add(new KeyValuePair<string, long>("  Character.Update", sCharUpdate));
		list.Add(new KeyValuePair<string, long>("    Character.UpdateBody", sUpdateBody));
		list.Add(new KeyValuePair<string, long>("    Character.FindJob", sFindJob));
		list.Add(new KeyValuePair<string, long>("      StockManager.FindStockJob", sStockSearch));
		list.Add(new KeyValuePair<string, long>("    Pathfinder.FindPath", sPathFind));
		list.Add(new KeyValuePair<string, long>("    Pathfinder.FindNavPath", sPathFindNav));
		list.Add(new KeyValuePair<string, long>("    Pathfinder.CanReach", sCanReach));
		list.Add(new KeyValuePair<string, long>("    Pathfinder.FindDryLand", sFindDryLand));
		list.Add(new KeyValuePair<string, long>("    NavGraph.AddTile", sNavAdd));
		list.Add(new KeyValuePair<string, long>("    NavGraph.RemoveTile", sNavRemove));
		list.Add(new KeyValuePair<string, long>("    NavGraph.Reestablish", sNavReest));
		list.Add(new KeyValuePair<string, long>("Draw total", sDrawTotal));
		list.Add(new KeyValuePair<string, long>("  World.Draw", sWorldDraw));
		list.Add(new KeyValuePair<string, long>("    Map.DrawIsometric", sMapDraw));
		list.Add(new KeyValuePair<string, long>("      RenderTasks+wait", sRenderTask));
		list.Add(new KeyValuePair<string, long>("      DrawBlocks loop", sDrawBlocks));
		list.Add(new KeyValuePair<string, long>("  GUI BeginDraw", sUiDraw));
		list.Add(new KeyValuePair<string, long>("  GUI EndDraw", sGuiEnd));
		list.Add(new KeyValuePair<string, long>("  SpriteBatch.End", sSpriteEnd));
		list.Add(new KeyValuePair<string, long>("Frame Update", sFrameTotal));
		list.Add(new KeyValuePair<string, long>("  Input.Update", sInputUpdate));
		list.Add(new KeyValuePair<string, long>("  Gui.Update", sGuiUpdate));
		list.Add(new KeyValuePair<string, long>("    UIManager.Update", sUIManagerUpdate));
		list.Add(new KeyValuePair<string, long>("    MenuStack.Update", sMenuUpdate));
		list.Add(new KeyValuePair<string, long>("  Audio.Update", sAudioUpdate));
		list.Sort((KeyValuePair<string, long> a, KeyValuePair<string, long> b) => b.Value.CompareTo(a.Value));
		Console.WriteLine($"[perf] ticks={cUpdates} frames={cDrawFrames} alloc_total={sTotalAlloc / 1024}KiB alloc/tick={(cUpdates > 0 ? sTotalAlloc / cUpdates : 0)}B");
		Console.WriteLine($"[perf] pathAlloc={sPathAlloc / 1024}KiB charAlloc={sCharAlloc / 1024}KiB entityAlloc={sEntityAlloc / 1024}KiB jobAlloc={sFindJobAlloc / 1024}KiB stockAlloc={sStockSearchAlloc / 1024}KiB bodyAlloc={sUpdateBodyAlloc / 1024}KiB frameAlloc={sFrameAlloc / 1024}KiB");
		foreach (KeyValuePair<string, long> item in list)
		{
			if (item.Value > 0)
			{
				long calls = CallsFor(item.Key);
				Console.WriteLine($"[perf] {item.Key,-28} {Ms(item.Value),10:0.0} ms  avg/tick={Ms(item.Value) / Math.Max(1L, cUpdates),8:0.000} ms  calls={calls}  us/call={(calls > 0 ? Ms(item.Value) * 1000.0 / calls : 0.0),8:0.0}");
			}
		}
		Console.WriteLine($"[perf] counts mapPositions={cMapPositions} drawBlocks={cDrawBlocks} renderTasks={cRenderTasks} path={cPathFind} navPath={cPathFindNav} canReach={cCanReach} charUpd={cCharUpdates} entUpd={cEntityUpdates}");
		List<KeyValuePair<int, long>> list2 = new List<KeyValuePair<int, long>>();
		for (int i = 0; i < 64; i++)
		{
			if (sTypeTicks[i] > 0)
			{
				list2.Add(new KeyValuePair<int, long>(i, sTypeTicks[i]));
			}
		}
		list2.Sort((KeyValuePair<int, long> a, KeyValuePair<int, long> b) => b.Value.CompareTo(a.Value));
		for (int j = 0; j < list2.Count && j < 8; j++)
		{
			int key = list2[j].Key;
			Console.WriteLine($"[perf] entity {((GameEntityType)key),-22} {Ms(list2[j].Value),10:0.0} ms  calls={cTypeCounts[key]}  us/call={(Ms(list2[j].Value) * 1000.0 / Math.Max(1L, cTypeCounts[key])),8:0.0}");
		}
		for (int k = 0; k < 32; k++)
		{
			if (sJobGroupTicks[k] > 0)
			{
				Console.WriteLine($"[perf] jobgroup {((JobGroup)k),-18} {Ms(sJobGroupTicks[k]),10:0.0} ms  calls={cJobGroupCounts[k]}  us/call={(Ms(sJobGroupTicks[k]) * 1000.0 / Math.Max(1L, cJobGroupCounts[k])),8:0.0}");
			}
		}
	}

	private static long CallsFor(string name)
	{
		switch (name)
		{
		case "Update total":
			return cUpdates;
		case "World.Update":
			return cUpdates;
		case "  AIDirector.Update":
			return cAI;
		case "  Region.Update":
			return cRegion;
		case "EntityManager.Update":
			return cEntityUpdates;
		case "  Character.Update":
			return cCharUpdates;
		case "    Character.UpdateBody":
			return cUpdateBody;
		case "    Character.FindJob":
			return cFindJob;
		case "      StockManager.FindStockJob":
			return cStockSearch;
		case "    Pathfinder.FindPath":
			return cPathFind;
		case "    Pathfinder.FindNavPath":
			return cPathFindNav;
		case "    Pathfinder.CanReach":
			return cCanReach;
		case "    Pathfinder.FindDryLand":
			return cFindDryLand;
		case "    NavGraph.AddTile":
			return cNavAdd;
		case "    NavGraph.RemoveTile":
			return cNavRemove;
		case "    NavGraph.Reestablish":
			return cNavReest;
		case "Draw total":
			return cDrawFrames;
		case "  World.Draw":
			return cDrawFrames;
		case "    Map.DrawIsometric":
			return cDrawFrames;
		case "      RenderTasks+wait":
			return cDrawFrames;
		case "      DrawBlocks loop":
			return cDrawBlocks;
		case "  GUI BeginDraw":
		case "  GUI EndDraw":
		case "  SpriteBatch.End":
			return cDrawFrames;
		case "Frame Update":
		case "  Input.Update":
		case "  Gui.Update":
		case "    UIManager.Update":
		case "    MenuStack.Update":
		case "  Audio.Update":
			return cUpdates;
		default:
			return 0L;
		}
	}
}
