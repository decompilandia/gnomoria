using System;
using System.Collections.Generic;
using System.IO;

namespace Game.Common;

public class GameSaveHeader
{
	public static uint CurrentVersion = 89u;

	public uint SaveFileVersion;

	public string FactionName;

	public uint Day;

	public DateTime LastPlayed;

	public List<ModFolder> ModFolders;

	public GameSaveHeader()
	{
		ModFolders = new List<ModFolder>();
	}

	public GameSaveHeader(BinaryReader reader)
	{
		SaveFileVersion = reader.ReadUInt32();
		FactionName = reader.ReadString();
		Day = reader.ReadUInt32();
		LastPlayed = new DateTime(reader.ReadInt64());
		ModFolders = new List<ModFolder>();
		if (SaveFileVersion < 87)
		{
			ModFolder modFolder = new ModFolder();
			if (SaveFileVersion < 74)
			{
				modFolder.Folder = "";
			}
			else
			{
				modFolder.Folder = reader.ReadString();
			}
			if (SaveFileVersion < 85)
			{
				modFolder.SteamWorkshopItemID = 0uL;
			}
			else
			{
				modFolder.SteamWorkshopItemID = reader.ReadUInt64();
			}
			ModFolders.Add(modFolder);
		}
		else
		{
			int num = reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				ModFolders.Add(new ModFolder(reader.ReadString(), reader.ReadUInt64()));
			}
		}
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(SaveFileVersion);
		writer.Write(FactionName);
		writer.Write(Day);
		writer.Write(LastPlayed.Ticks);
		writer.Write(ModFolders.Count);
		foreach (ModFolder modFolder in ModFolders)
		{
			writer.Write(modFolder.Folder);
			writer.Write(modFolder.SteamWorkshopItemID);
		}
	}
}
