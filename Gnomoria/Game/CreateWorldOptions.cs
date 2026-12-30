using System;
using System.Collections.Generic;

namespace Game;

public class CreateWorldOptions
{
	public int SizeX;

	public int SizeY;

	public int SizeZ;

	public uint Seed;

	public int OffsetX;

	public int OffsetY;

	public double GroundHeight;

	public double GroundFrequency;

	public int GroundOctave;

	public string KingdomName;

	public DifficultySetting DifficultySettings;

	public List<ModFolder> ModFolders;

	public CreateWorldOptions()
	{
		SizeX = 128;
		SizeY = 128;
		SizeZ = 128;
		Seed = (uint)Math.Abs(DateTime.Now.Ticks);
		OffsetX = 0;
		OffsetY = 0;
		GroundHeight = 0.1;
		GroundFrequency = 1.75;
		GroundOctave = 2;
		KingdomName = null;
		DifficultySettings = new DifficultySetting();
		ModFolders = new List<ModFolder>();
		SetBaseMod(new ModFolder());
	}

	public void ResetTerrainDefaults()
	{
		GroundHeight = 0.1;
		GroundFrequency = 1.75;
		GroundOctave = 2;
	}

	public void SetBaseMod(ModFolder modFolder)
	{
		ModFolders.Clear();
		ModFolders.Add(modFolder);
	}
}
