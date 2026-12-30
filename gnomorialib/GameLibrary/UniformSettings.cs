using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class UniformSettings
{
	public class Uniform
	{
		public string Name;

		public string HeadItemID;

		public string BodyItemID;

		public string ArmItemID;

		public string LegItemID;

		public string GloveItemID;

		public string FootItemID;

		public string LeftHandItemID;

		public string RightHandItemID;

		public static Uniform ParseXML(XmlNode xmlNode)
		{
			Uniform uniform = new Uniform();
			foreach (XmlNode childNode in xmlNode.ChildNodes)
			{
				switch (childNode.Name)
				{
				case "Name":
					uniform.Name = childNode.InnerText;
					break;
				case "HeadItemID":
					uniform.HeadItemID = childNode.InnerText;
					break;
				case "BodyItemID":
					uniform.BodyItemID = childNode.InnerText;
					break;
				case "ArmItemID":
					uniform.ArmItemID = childNode.InnerText;
					break;
				case "LegItemID":
					uniform.LegItemID = childNode.InnerText;
					break;
				case "GloveItemID":
					uniform.GloveItemID = childNode.InnerText;
					break;
				case "FootItemID":
					uniform.FootItemID = childNode.InnerText;
					break;
				case "LeftHandItemID":
					uniform.LeftHandItemID = childNode.InnerText;
					break;
				case "RightHandItemID":
					uniform.RightHandItemID = childNode.InnerText;
					break;
				}
			}
			return uniform;
		}
	}

	public class MaterialGroup
	{
		[ContentSerializer(FlattenContent = true, CollectionItemName = "OrderedMaterialID")]
		public List<string> OrderedMaterialIDs;

		[ContentSerializer(FlattenContent = true, CollectionItemName = "ItemID")]
		public List<string> ItemIDs;

		public static MaterialGroup ParseXML(XmlNode xmlNode)
		{
			MaterialGroup materialGroup = new MaterialGroup();
			materialGroup.OrderedMaterialIDs = new List<string>();
			materialGroup.ItemIDs = new List<string>();
			foreach (XmlNode childNode in xmlNode.ChildNodes)
			{
				switch (childNode.Name)
				{
				case "OrderedMaterialID":
					materialGroup.OrderedMaterialIDs.Add(childNode.InnerText);
					break;
				case "ItemID":
					materialGroup.ItemIDs.Add(childNode.InnerText);
					break;
				}
			}
			return materialGroup;
		}
	}

	[ContentSerializer(FlattenContent = true, CollectionItemName = "DefaultUniform")]
	public List<Uniform> DefaultUniforms;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "MaterialGroup")]
	public List<MaterialGroup> MaterialGroups;

	[ContentSerializer(CollectionItemName = "ItemID")]
	public List<string> Weapons;

	[ContentSerializer(CollectionItemName = "ItemID")]
	public List<string> Shield;

	[ContentSerializer(CollectionItemName = "ItemID")]
	public List<string> Armor;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "Any1HWeapon")]
	public List<List<string>> Any1HWeapon;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "Any2HWeapon")]
	public List<List<string>> Any2HWeapon;

	public static UniformSettings ParseXML(string path)
	{
		UniformSettings uniformSettings = new UniformSettings();
		uniformSettings.DefaultUniforms = new List<Uniform>();
		uniformSettings.MaterialGroups = new List<MaterialGroup>();
		uniformSettings.Weapons = new List<string>();
		uniformSettings.Shield = new List<string>();
		uniformSettings.Armor = new List<string>();
		uniformSettings.Any1HWeapon = new List<List<string>>();
		uniformSettings.Any2HWeapon = new List<List<string>>();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "DefaultUniform":
				uniformSettings.DefaultUniforms.Add(Uniform.ParseXML(childNode));
				break;
			case "MaterialGroup":
				uniformSettings.MaterialGroups.Add(MaterialGroup.ParseXML(childNode));
				break;
			case "Weapons":
				foreach (XmlNode childNode2 in childNode.ChildNodes)
				{
					if (childNode2.Name == "ItemID")
					{
						uniformSettings.Weapons.Add(childNode2.InnerText);
					}
				}
				break;
			case "Shield":
				foreach (XmlNode childNode3 in childNode.ChildNodes)
				{
					if (childNode3.Name == "ItemID")
					{
						uniformSettings.Shield.Add(childNode3.InnerText);
					}
				}
				break;
			case "Armor":
				foreach (XmlNode childNode4 in childNode.ChildNodes)
				{
					if (childNode4.Name == "ItemID")
					{
						uniformSettings.Armor.Add(childNode4.InnerText);
					}
				}
				break;
			case "Any1HWeapon":
			{
				List<string> list = new List<string>();
				foreach (XmlNode childNode5 in childNode.ChildNodes)
				{
					if (childNode5.Name == "Item")
					{
						list.Add(childNode5.InnerText);
					}
				}
				uniformSettings.Any1HWeapon.Add(list);
				break;
			}
			case "Any2HWeapon":
			{
				List<string> list = new List<string>();
				foreach (XmlNode childNode6 in childNode.ChildNodes)
				{
					if (childNode6.Name == "Item")
					{
						list.Add(childNode6.InnerText);
					}
				}
				uniformSettings.Any2HWeapon.Add(list);
				break;
			}
			}
		}
		return uniformSettings;
	}
}
