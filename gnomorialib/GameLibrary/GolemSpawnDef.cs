using System.Xml;

namespace GameLibrary;

public class GolemSpawnDef
{
	public string ItemID;

	public uint Amount;

	public static GolemSpawnDef ParseXML(XmlNode xmlNode)
	{
		GolemSpawnDef golemSpawnDef = new GolemSpawnDef();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "ItemID":
				golemSpawnDef.ItemID = childNode.InnerText;
				break;
			case "Amount":
			{
				if (uint.TryParse(childNode.InnerText, out var result))
				{
					golemSpawnDef.Amount = result;
				}
				break;
			}
			}
		}
		return golemSpawnDef;
	}
}
