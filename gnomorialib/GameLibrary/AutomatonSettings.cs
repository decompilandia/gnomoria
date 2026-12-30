using System.Xml;

namespace GameLibrary;

public class AutomatonSettings
{
	public string AutomatonItemID;

	public string CoreItemID;

	public string FuelItemID;

	public string FuelMaterialID;

	public string RepairWorkshopID;

	public static AutomatonSettings ParseXML(string path)
	{
		AutomatonSettings automatonSettings = new AutomatonSettings();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "AutomatonItemID":
				automatonSettings.AutomatonItemID = childNode.InnerText;
				break;
			case "CoreItemID":
				automatonSettings.CoreItemID = childNode.InnerText;
				break;
			case "FuelItemID":
				automatonSettings.FuelItemID = childNode.InnerText;
				break;
			case "FuelMaterialID":
				automatonSettings.FuelMaterialID = childNode.InnerText;
				break;
			case "RepairWorkshopID":
				automatonSettings.RepairWorkshopID = childNode.InnerText;
				break;
			}
		}
		return automatonSettings;
	}
}
