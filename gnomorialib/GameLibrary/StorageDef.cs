using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class StorageDef
{
	public const string STORAGEID_NONE = "STORAGEID_NONE";

	[ContentSerializerIgnore]
	public ItemGroup AllowedItems;

	public string StorageID;

	[ContentSerializer(Optional = true)]
	public bool RequireSame = false;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "AllowedItem")]
	private List<string> AllowedItemsHelper
	{
		get
		{
			return AllowedItems.AllowedItems.ToList();
		}
		set
		{
			foreach (string item in value)
			{
				AllowedItems.AddItem(item);
			}
		}
	}

	public StorageDef()
	{
		AllowedItems = new ItemGroup();
	}

	public static StorageDef ParseXML(XmlNode xmlNode)
	{
		StorageDef storageDef = new StorageDef();
		storageDef.AllowedItems = new ItemGroup();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "StorageID":
				storageDef.StorageID = childNode.InnerText;
				break;
			case "RequireSame":
			{
				if (bool.TryParse(childNode.InnerText, out var result))
				{
					storageDef.RequireSame = result;
				}
				break;
			}
			case "AllowedItem":
				storageDef.AllowedItems.AddItem(childNode.InnerText);
				break;
			}
		}
		return storageDef;
	}
}
