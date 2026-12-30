using System.Collections.Generic;
using System.Xml;

namespace GameLibrary;

public class GolemSettings
{
	public string CoreItemID;

	public List<GolemSpawnDef> GolemSpawnDefs;

	public void AddGolemSettings(GolemSettings newGolemSettings)
	{
		foreach (GolemSpawnDef golemSpawnDef in newGolemSettings.GolemSpawnDefs)
		{
			bool flag = true;
			foreach (GolemSpawnDef golemSpawnDef2 in GolemSpawnDefs)
			{
				if (golemSpawnDef2.ItemID == golemSpawnDef.ItemID)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				GolemSpawnDefs.Add(golemSpawnDef);
			}
		}
	}

	public static GolemSettings ParseXML(string path)
	{
		GolemSettings golemSettings = new GolemSettings();
		golemSettings.GolemSpawnDefs = new List<GolemSpawnDef>();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "CoreItemID":
				golemSettings.CoreItemID = childNode.InnerText;
				break;
			case "GolemSpawnDefs":
				foreach (XmlNode childNode2 in childNode.ChildNodes)
				{
					golemSettings.GolemSpawnDefs.Add(GolemSpawnDef.ParseXML(childNode2));
				}
				break;
			}
		}
		return golemSettings;
	}
}
