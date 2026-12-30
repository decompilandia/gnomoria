using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class DesignationSettings
{
	[ContentSerializer(CollectionItemName = "SpriteID")]
	public SpriteDesc[] DesignationFloor;

	[ContentSerializer(CollectionItemName = "SpriteID")]
	public SpriteDesc[] TilledSoilSprite;

	[ContentSerializer(CollectionItemName = "SpriteID")]
	public SpriteDesc[] MudSprite;

	public string FarmSeedItemID;

	public string GroveClippingItemID;

	public string FarmMaterialID;

	public string UndergroundFarmMaterialID;

	public string GroveMaterialID;

	public static DesignationSettings ParseXML(string path)
	{
		DesignationSettings designationSettings = new DesignationSettings();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "DesignationFloor":
				designationSettings.DesignationFloor = ParseXMLHelper.SpriteDescArray(childNode);
				break;
			case "TilledSoilSprite":
				designationSettings.TilledSoilSprite = ParseXMLHelper.SpriteDescArray(childNode);
				break;
			case "MudSprite":
				designationSettings.MudSprite = ParseXMLHelper.SpriteDescArray(childNode);
				break;
			case "FarmSeedItemID":
				designationSettings.FarmSeedItemID = childNode.InnerText;
				break;
			case "GroveClippingItemID":
				designationSettings.GroveClippingItemID = childNode.InnerText;
				break;
			case "FarmMaterialID":
				designationSettings.FarmMaterialID = childNode.InnerText;
				break;
			case "UndergroundFarmMaterialID":
				designationSettings.UndergroundFarmMaterialID = childNode.InnerText;
				break;
			case "GroveMaterialID":
				designationSettings.GroveMaterialID = childNode.InnerText;
				break;
			}
		}
		return designationSettings;
	}
}
