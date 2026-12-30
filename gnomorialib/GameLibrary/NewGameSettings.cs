using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class NewGameSettings
{
	public class EnemyRaceGroup
	{
		public string Name;

		[ContentSerializer(FlattenContent = true, CollectionItemName = "RaceID")]
		public List<string> RaceIDs;

		public static EnemyRaceGroup ParseXML(XmlNode xmlNode)
		{
			EnemyRaceGroup enemyRaceGroup = new EnemyRaceGroup();
			enemyRaceGroup.RaceIDs = new List<string>();
			foreach (XmlNode childNode in xmlNode.ChildNodes)
			{
				switch (childNode.Name)
				{
				case "Name":
					enemyRaceGroup.Name = childNode.InnerText;
					break;
				case "RaceID":
					enemyRaceGroup.RaceIDs.Add(childNode.InnerText);
					break;
				}
			}
			return enemyRaceGroup;
		}
	}

	public class DefaultProfession
	{
		public string Name;

		[ContentSerializer(FlattenContent = true, CollectionItemName = "Skill")]
		public List<string> SkillIDs;

		public static DefaultProfession ParseXML(XmlNode xmlNode)
		{
			DefaultProfession defaultProfession = new DefaultProfession();
			defaultProfession.SkillIDs = new List<string>();
			foreach (XmlNode childNode in xmlNode.ChildNodes)
			{
				switch (childNode.Name)
				{
				case "Name":
					defaultProfession.Name = childNode.InnerText;
					break;
				case "Skill":
					defaultProfession.SkillIDs.Add(childNode.InnerText);
					break;
				}
			}
			return defaultProfession;
		}
	}

	public class Settler
	{
		public Vector2 Offset;

		public string RaceID;

		public string Profession;

		[ContentSerializer(Optional = true)]
		public string TemplateMaterialID = "MATERIALID_NONE";

		[ContentSerializer(FlattenContent = true, CollectionItemName = "HeldItem")]
		public List<ItemSettings> HeldItems;

		public static Settler ParseXML(XmlNode xmlNode)
		{
			Settler settler = new Settler();
			settler.HeldItems = new List<ItemSettings>();
			foreach (XmlNode childNode in xmlNode.ChildNodes)
			{
				switch (childNode.Name)
				{
				case "Offset":
				{
					if (ParseXMLHelper.Vector2(childNode, out var vector))
					{
						settler.Offset = vector;
					}
					break;
				}
				case "RaceID":
					settler.RaceID = childNode.InnerText;
					break;
				case "Profession":
					settler.Profession = childNode.InnerText;
					break;
				case "TemplateMaterialID":
					settler.TemplateMaterialID = childNode.InnerText;
					break;
				case "HeldItem":
					settler.HeldItems.Add(ItemSettings.ParseXML(childNode));
					break;
				}
			}
			return settler;
		}
	}

	public class FarmAnimal
	{
		public Vector2 Offset;

		public string RaceID;

		public GenderType Gender;

		public static FarmAnimal ParseXML(XmlNode xmlNode)
		{
			FarmAnimal farmAnimal = new FarmAnimal();
			foreach (XmlNode childNode in xmlNode.ChildNodes)
			{
				switch (childNode.Name)
				{
				case "Offset":
				{
					if (ParseXMLHelper.Vector2(childNode, out var vector))
					{
						farmAnimal.Offset = vector;
					}
					break;
				}
				case "RaceID":
					farmAnimal.RaceID = childNode.InnerText;
					break;
				case "Gender":
				{
					if (Enum.TryParse<GenderType>(childNode.InnerText, out var result))
					{
						farmAnimal.Gender = result;
					}
					break;
				}
				}
			}
			return farmAnimal;
		}
	}

	public class ItemSettings
	{
		[ContentSerializer(FlattenContent = true)]
		public List<WeightedItem> Items;

		[ContentSerializer(Optional = true)]
		public string MaterialID = "MATERIALID_NONE";

		[ContentSerializer(Optional = true)]
		public int Quantity = -1;

		public static ItemSettings ParseXML(XmlNode xmlNode)
		{
			ItemSettings itemSettings = new ItemSettings();
			itemSettings.Items = new List<WeightedItem>();
			foreach (XmlNode childNode in xmlNode.ChildNodes)
			{
				switch (childNode.Name)
				{
				case "Item":
					itemSettings.Items.Add(WeightedItem.ParseXML(childNode));
					break;
				case "MaterialID":
					itemSettings.MaterialID = childNode.InnerText;
					break;
				case "Quantity":
				{
					if (int.TryParse(childNode.InnerText, out var result))
					{
						itemSettings.Quantity = result;
					}
					break;
				}
				}
			}
			return itemSettings;
		}

		public string SelectItem(Random rand)
		{
			if (Items.Count == 0)
			{
				return "ITEMID_NONE";
			}
			float num = 0f;
			foreach (WeightedItem item in Items)
			{
				num += item.Weight;
			}
			float num2 = (float)rand.NextDouble() * num;
			float num3 = 0f;
			foreach (WeightedItem item2 in Items)
			{
				num3 += item2.Weight;
				if (num2 < num3)
				{
					return item2.ItemID;
				}
			}
			return "ITEMID_NONE";
		}
	}

	public class ItemGenSettings : ItemSettings
	{
		public Vector2 Offset;

		public new static ItemGenSettings ParseXML(XmlNode xmlNode)
		{
			ItemGenSettings itemGenSettings = new ItemGenSettings();
			itemGenSettings.Items = new List<WeightedItem>();
			foreach (XmlNode childNode in xmlNode.ChildNodes)
			{
				switch (childNode.Name)
				{
				case "Item":
					itemGenSettings.Items.Add(WeightedItem.ParseXML(childNode));
					break;
				case "MaterialID":
					itemGenSettings.MaterialID = childNode.InnerText;
					break;
				case "Quantity":
				{
					if (int.TryParse(childNode.InnerText, out var result))
					{
						itemGenSettings.Quantity = result;
					}
					break;
				}
				case "Offset":
				{
					if (ParseXMLHelper.Vector2(childNode, out var vector))
					{
						itemGenSettings.Offset = vector;
					}
					break;
				}
				}
			}
			return itemGenSettings;
		}
	}

	public class ContainerGenSettings : ItemGenSettings
	{
		public List<ItemSettings> Contents;

		public new static ContainerGenSettings ParseXML(XmlNode xmlNode)
		{
			ContainerGenSettings containerGenSettings = new ContainerGenSettings();
			containerGenSettings.Items = new List<WeightedItem>();
			containerGenSettings.Contents = new List<ItemSettings>();
			foreach (XmlNode childNode in xmlNode.ChildNodes)
			{
				switch (childNode.Name)
				{
				case "Item":
					containerGenSettings.Items.Add(WeightedItem.ParseXML(childNode));
					break;
				case "MaterialID":
					containerGenSettings.MaterialID = childNode.InnerText;
					break;
				case "Quantity":
				{
					if (int.TryParse(childNode.InnerText, out var result))
					{
						containerGenSettings.Quantity = result;
					}
					break;
				}
				case "Offset":
				{
					if (ParseXMLHelper.Vector2(childNode, out var vector))
					{
						containerGenSettings.Offset = vector;
					}
					break;
				}
				case "Contents":
					foreach (XmlNode childNode2 in childNode.ChildNodes)
					{
						if (childNode2.Name == "Item")
						{
							containerGenSettings.Contents.Add(ItemSettings.ParseXML(childNode2));
						}
					}
					break;
				}
			}
			return containerGenSettings;
		}
	}

	[ContentSerializer(CollectionItemName = "EnemyRaceIDGroup")]
	public List<EnemyRaceGroup> EnemyRaceOptions;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "Profession")]
	public List<DefaultProfession> DefaultProfessions = new List<DefaultProfession>();

	[ContentSerializer(FlattenContent = true, CollectionItemName = "Settler")]
	public List<Settler> Settlers = new List<Settler>();

	[ContentSerializer(FlattenContent = true, CollectionItemName = "FarmAnimal")]
	public List<FarmAnimal> FarmAnimals = new List<FarmAnimal>();

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "ItemToGenerate")]
	public List<ItemGenSettings> Items = new List<ItemGenSettings>();

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "Container")]
	public List<ContainerGenSettings> Containers = new List<ContainerGenSettings>();

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "Pile")]
	public List<ItemGenSettings> Piles = new List<ItemGenSettings>();

	public void Initialize()
	{
		EnemyRaceOptions = new List<EnemyRaceGroup>();
		DefaultProfessions = new List<DefaultProfession>();
		Settlers = new List<Settler>();
		FarmAnimals = new List<FarmAnimal>();
		Items = new List<ItemGenSettings>();
		Containers = new List<ContainerGenSettings>();
		Piles = new List<ItemGenSettings>();
	}

	public void AddNewGameSettings(NewGameSettings newGameSettings)
	{
		EnemyRaceOptions.AddRange(newGameSettings.EnemyRaceOptions);
		DefaultProfessions.AddRange(newGameSettings.DefaultProfessions);
		Settlers.AddRange(newGameSettings.Settlers);
		FarmAnimals.AddRange(newGameSettings.FarmAnimals);
		Items.AddRange(newGameSettings.Items);
		Containers.AddRange(newGameSettings.Containers);
		Piles.AddRange(newGameSettings.Piles);
	}

	public static NewGameSettings ParseXML(string path)
	{
		NewGameSettings newGameSettings = new NewGameSettings();
		newGameSettings.EnemyRaceOptions = new List<EnemyRaceGroup>();
		newGameSettings.DefaultProfessions = new List<DefaultProfession>();
		newGameSettings.Settlers = new List<Settler>();
		newGameSettings.FarmAnimals = new List<FarmAnimal>();
		newGameSettings.Items = new List<ItemGenSettings>();
		newGameSettings.Containers = new List<ContainerGenSettings>();
		newGameSettings.Piles = new List<ItemGenSettings>();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "EnemyRaceOptions":
				foreach (XmlNode childNode2 in childNode.ChildNodes)
				{
					if (childNode2.Name == "EnemyRaceIDGroup")
					{
						newGameSettings.EnemyRaceOptions.Add(EnemyRaceGroup.ParseXML(childNode2));
					}
				}
				break;
			case "Profession":
				newGameSettings.DefaultProfessions.Add(DefaultProfession.ParseXML(childNode));
				break;
			case "Settler":
				newGameSettings.Settlers.Add(Settler.ParseXML(childNode));
				break;
			case "FarmAnimal":
				newGameSettings.FarmAnimals.Add(FarmAnimal.ParseXML(childNode));
				break;
			case "ItemToGenerate":
				newGameSettings.Items.Add(ItemGenSettings.ParseXML(childNode));
				break;
			case "Container":
				newGameSettings.Containers.Add(ContainerGenSettings.ParseXML(childNode));
				break;
			case "Pile":
				newGameSettings.Piles.Add(ItemGenSettings.ParseXML(childNode));
				break;
			}
		}
		return newGameSettings;
	}
}
