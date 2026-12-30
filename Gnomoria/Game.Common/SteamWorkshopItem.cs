using Steamworks;

namespace Game.Common;

public class SteamWorkshopItem
{
	private PublishedFileId_t mWorkshopItemID;

	private UGCUpdateHandle_t mUpdateHandle;

	public SteamWorkshopItem(ulong workshopItemID)
	{
		mWorkshopItemID = new PublishedFileId_t(workshopItemID);
		StartItemUpdate();
	}

	public SteamWorkshopItem(PublishedFileId_t workshopItemID)
	{
		mWorkshopItemID = workshopItemID;
		StartItemUpdate();
	}

	private void StartItemUpdate()
	{
		mUpdateHandle = SteamUGC.StartItemUpdate(SteamManager.GnomoriaAppID, mWorkshopItemID);
	}

	public SteamAPICall_t SubmitItemUpdate(string changeNote)
	{
		return SteamUGC.SubmitItemUpdate(mUpdateHandle, changeNote);
	}

	public void SetItemTitle(string title)
	{
		SteamUGC.SetItemTitle(mUpdateHandle, title);
	}

	public void SetItemDescription(string description)
	{
		SteamUGC.SetItemDescription(mUpdateHandle, description);
	}

	public void SetItemVisibility(ERemoteStoragePublishedFileVisibility visibility)
	{
		SteamUGC.SetItemVisibility(mUpdateHandle, visibility);
	}

	public void SetItemContent(string absolutePath)
	{
		SteamUGC.SetItemContent(mUpdateHandle, absolutePath);
	}

	public void SetItemPreview(string absolutePath)
	{
		SteamUGC.SetItemPreview(mUpdateHandle, absolutePath);
	}

	public EItemUpdateStatus ItemUpdateStatus(out ulong processed, out ulong total)
	{
		return SteamUGC.GetItemUpdateProgress(mUpdateHandle, out processed, out total);
	}
}
