namespace Game;

public class ModFolder
{
	private string mModFolder;

	private ulong mSteamWorkshopItemID;

	public string Folder
	{
		get
		{
			return mModFolder;
		}
		set
		{
			mModFolder = value;
		}
	}

	public ulong SteamWorkshopItemID
	{
		get
		{
			return mSteamWorkshopItemID;
		}
		set
		{
			mSteamWorkshopItemID = value;
		}
	}

	public ModFolder()
	{
		mModFolder = "";
	}

	public ModFolder(string modFolder, ulong itemID)
	{
		mModFolder = modFolder;
		mSteamWorkshopItemID = itemID;
	}
}
