using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class PlantDef
{
	public class HarvestedItem
	{
		public string ItemID;

		public string MaterialID;

		public static HarvestedItem ParseXml(XmlNode xmlNode)
		{
			HarvestedItem harvestedItem = new HarvestedItem();
			foreach (XmlNode childNode in xmlNode.ChildNodes)
			{
				switch (childNode.Name)
				{
				case "ItemID":
					harvestedItem.ItemID = childNode.InnerText;
					break;
				case "MaterialID":
					harvestedItem.MaterialID = childNode.InnerText;
					break;
				}
			}
			return harvestedItem;
		}
	}

	public const string PLANTID_NONE = "PLANTID_NONE";

	public string PlantID;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "SpriteID")]
	public SpriteDesc[] SpriteIDs;

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "StateSprite")]
	public Dictionary<string, SpriteDesc[]> StateSprites = null;

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "HarvestedItem")]
	public HarvestedItem[] HarvestedItems;

	public string SeedItemID;

	public float GrowTimeMin;

	public float GrowTimeMax;

	[ContentSerializer(Optional = true)]
	public bool Underground = false;

	[ContentSerializer(Optional = true)]
	public string FruitID = "ITEMID_NONE";

	[ContentSerializer(Optional = true)]
	public float FruitGrowTimeMin = 0f;

	[ContentSerializer(Optional = true)]
	public float FruitGrowTimeMax = 0f;

	public bool HasFruit()
	{
		return FruitID != "ITEMID_NONE";
	}

	public static PlantDef ParseXML(XmlNode xmlNode)
	{
		PlantDef plantDef = new PlantDef();
		List<SpriteDesc> list = new List<SpriteDesc>();
		List<HarvestedItem> list2 = new List<HarvestedItem>();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			float result;
			switch (childNode.Name)
			{
			case "PlantID":
				plantDef.PlantID = childNode.InnerText;
				break;
			case "SpriteID":
				list.Add(SpriteDesc.ParseXML(childNode));
				break;
			case "StateSprite":
				if (plantDef.StateSprites == null)
				{
					plantDef.StateSprites = new Dictionary<string, SpriteDesc[]>();
				}
				ParseXMLHelper.StateSprite(childNode, plantDef.StateSprites);
				break;
			case "HarvestedItem":
				list2.Add(HarvestedItem.ParseXml(childNode));
				break;
			case "SeedItemID":
				plantDef.SeedItemID = childNode.InnerText;
				break;
			case "GrowTimeMin":
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
				{
					plantDef.GrowTimeMin = result;
				}
				break;
			case "GrowTimeMax":
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
				{
					plantDef.GrowTimeMax = result;
				}
				break;
			case "Underground":
			{
				if (bool.TryParse(childNode.InnerText, out var result2))
				{
					plantDef.Underground = result2;
				}
				break;
			}
			case "FruitID":
				plantDef.FruitID = childNode.InnerText;
				break;
			case "FruitGrowTimeMin":
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
				{
					plantDef.FruitGrowTimeMin = result;
				}
				break;
			case "FruitGrowTimeMax":
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
				{
					plantDef.FruitGrowTimeMax = result;
				}
				break;
			}
		}
		plantDef.SpriteIDs = list.ToArray();
		plantDef.HarvestedItems = list2.ToArray();
		return plantDef;
	}
}
