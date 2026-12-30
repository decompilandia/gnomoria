using System.Collections.Generic;
using Steamworks;

namespace Game.Common;

public class SteamManager
{
	public static AppId_t GnomoriaAppID = new AppId_t(224500u);

	private bool mInitialized;

	private List<string> mModFolders;

	public bool Initialized => mInitialized;

	public List<string> ModFolders => mModFolders;

	public SteamManager()
	{
		mInitialized = false;
		mModFolders = new List<string>();
	}

	public bool Init()
	{
		mInitialized = SteamAPI.Init();
		return mInitialized;
	}

	public void Update()
	{
		if (mInitialized)
		{
			SteamAPI.RunCallbacks();
		}
	}

	public void Shutdown()
	{
		if (mInitialized)
		{
			SteamAPI.Shutdown();
		}
	}

	public void GetSubscribedItems()
	{
		if (mInitialized)
		{
			mModFolders.Clear();
			PublishedFileId_t[] array = new PublishedFileId_t[50];
			uint num = SteamUGC.GetSubscribedItems(array, 50u);
			if (num > 50)
			{
				num = 50u;
			}
			for (uint num2 = 0u; num2 < num; num2++)
			{
				LoadWorkshopItem(array[num2]);
			}
		}
	}

	public bool GetFolderPath(ulong workshopItemID, out string folderPath)
	{
		return GetFolderPath(new PublishedFileId_t(workshopItemID), out folderPath);
	}

	public bool GetFolderPath(PublishedFileId_t workshopItemID, out string folderPath)
	{
		folderPath = "";
		if (!mInitialized)
		{
			return false;
		}
		EItemState itemState = (EItemState)SteamUGC.GetItemState(workshopItemID);
		if (!itemState.HasFlag(EItemState.k_EItemStateInstalled))
		{
			return false;
		}
		if (!SteamUGC.GetItemInstallInfo(workshopItemID, out var _, out folderPath, 1024u, out var _))
		{
			return false;
		}
		return true;
	}

	private void LoadWorkshopItem(PublishedFileId_t workshopItemID)
	{
		if (GetFolderPath(workshopItemID, out var folderPath))
		{
			mModFolders.Add(folderPath);
		}
	}
}
