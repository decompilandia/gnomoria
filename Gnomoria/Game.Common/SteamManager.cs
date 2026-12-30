using System.Collections.Generic;

namespace Game.Common;

// Steam removido na modernizacao: stub inerte com a mesma superficie publica.
public class SteamManager
{
	public bool Initialized => false;

	public List<string> ModFolders { get; } = new List<string>();

	public void Init()
	{
	}

	public void Shutdown()
	{
	}

	public void Update()
	{
	}

	public void GetSubscribedItems()
	{
	}

	public bool GetFolderPath(ulong workshopItemID, out string folderPath)
	{
		folderPath = null;
		return false;
	}
}
