using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class WorkshopDef
{
	public const string WORKSHOPID_NONE = "WORKSHOPID_NONE";

	public string ID;

	public string Name;

	public string Description;

	[ContentSerializer(Optional = true)]
	public int MaxCapacity = 20;

	[ContentSerializer(Optional = true)]
	public float Value = 1f;

	[ContentSerializer(Optional = true)]
	public string AudioEventClick = "";

	[ContentSerializer(FlattenContent = true, CollectionItemName = "Tile")]
	public WorkshopTile[] Tiles;

	public Rectangle Bounds;

	public Vector2 CraftPosition;

	public Vector2 ComponentsPosition;

	public Vector2 StockPosition;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "CraftableItem")]
	public CraftableItem[] CraftableItems;

	public string ConstructionID;

	[ContentSerializer(Optional = true)]
	public string ResearchID = "RESEARCHID_NONE";

	public void Copy(WorkshopDef workshopDef)
	{
		ID = workshopDef.ID;
		Name = workshopDef.Name;
		MaxCapacity = workshopDef.MaxCapacity;
		Value = workshopDef.Value;
		AudioEventClick = workshopDef.AudioEventClick;
		Tiles = workshopDef.Tiles;
		Bounds = workshopDef.Bounds;
		CraftPosition = workshopDef.CraftPosition;
		ComponentsPosition = workshopDef.ComponentsPosition;
		StockPosition = workshopDef.StockPosition;
		int num = workshopDef.CraftableItems.Length;
		CraftableItems = new CraftableItem[num];
		for (int i = 0; i < num; i++)
		{
			CraftableItems[i] = new CraftableItem();
			CraftableItems[i].Copy(workshopDef.CraftableItems[i]);
		}
		ConstructionID = workshopDef.ConstructionID;
		ResearchID = workshopDef.ResearchID;
	}

	public static WorkshopDef ParseXML(XmlNode xmlNode)
	{
		WorkshopDef workshopDef = new WorkshopDef();
		List<WorkshopTile> list = new List<WorkshopTile>();
		List<CraftableItem> list2 = new List<CraftableItem>();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			Vector2 vector;
			switch (childNode.Name)
			{
			case "ID":
				workshopDef.ID = childNode.InnerText;
				break;
			case "Name":
				workshopDef.Name = childNode.InnerText;
				break;
			case "Description":
				workshopDef.Description = childNode.InnerText;
				break;
			case "MaxCapacity":
			{
				if (int.TryParse(childNode.InnerText, out var result))
				{
					workshopDef.MaxCapacity = result;
				}
				break;
			}
			case "Value":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
				{
					workshopDef.Value = result2;
				}
				break;
			}
			case "AudioEventClick":
				workshopDef.AudioEventClick = childNode.InnerText;
				break;
			case "Tile":
				list.Add(WorkshopTile.ParseXML(childNode));
				break;
			case "Bounds":
			{
				if (ParseXMLHelper.Rectangle(childNode, out var rect))
				{
					workshopDef.Bounds = rect;
				}
				break;
			}
			case "CraftPosition":
				if (ParseXMLHelper.Vector2(childNode, out vector))
				{
					workshopDef.CraftPosition = vector;
				}
				break;
			case "ComponentsPosition":
				if (ParseXMLHelper.Vector2(childNode, out vector))
				{
					workshopDef.ComponentsPosition = vector;
				}
				break;
			case "StockPosition":
				if (ParseXMLHelper.Vector2(childNode, out vector))
				{
					workshopDef.StockPosition = vector;
				}
				break;
			case "CraftableItem":
				list2.Add(CraftableItem.ParseXML(childNode));
				break;
			case "ConstructionID":
				workshopDef.ConstructionID = childNode.InnerText;
				break;
			case "ResearchID":
				workshopDef.ResearchID = childNode.InnerText;
				break;
			}
		}
		workshopDef.Tiles = list.ToArray();
		workshopDef.CraftableItems = list2.ToArray();
		return workshopDef;
	}
}
