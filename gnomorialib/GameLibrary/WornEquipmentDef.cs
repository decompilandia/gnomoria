using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class WornEquipmentDef
{
	public string ItemID;

	[ContentSerializer(Optional = true)]
	public string SmeltIntoItemID = "MetalSliver";

	public uint SmeltAmount;

	public static WornEquipmentDef ParseXML(XmlNode xmlNode)
	{
		WornEquipmentDef wornEquipmentDef = new WornEquipmentDef();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "ItemID":
				wornEquipmentDef.ItemID = childNode.InnerText;
				break;
			case "SmeltIntoItemID":
				wornEquipmentDef.SmeltIntoItemID = childNode.InnerText;
				break;
			case "SmeltAmount":
			{
				if (uint.TryParse(childNode.InnerText, out var result))
				{
					wornEquipmentDef.SmeltAmount = result;
				}
				break;
			}
			}
		}
		return wornEquipmentDef;
	}
}
