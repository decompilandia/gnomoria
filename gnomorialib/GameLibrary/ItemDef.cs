using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class ItemDef
{
	public const string ITEM_NAME = "ITEM_NAME";

	public const string AN_ITEM_NAME = "AN_ITEM_NAME";

	public const string ITEMID_NONE = "ITEMID_NONE";

	public const string ITEMID_ANY = "ITEMID_ANY";

	public const string ITEMID_ANY2H = "ITEMID_ANY2H";

	public string ID;

	[ContentSerializer(Optional = true)]
	public string Prefix = null;

	[ContentSerializer(Optional = true)]
	public string Name = null;

	[ContentSerializer(Optional = true)]
	public string Description = string.Format("[{0}].", "AN_ITEM_NAME");

	[ContentSerializer(Optional = true)]
	public string ObtainDescription = null;

	[ContentSerializer(Optional = true)]
	public string GroupName = null;

	[ContentSerializer(Optional = true)]
	public string Suffix = null;

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "Effect")]
	public List<ItemEffect> Effects;

	[ContentSerializer(Optional = true)]
	public float Thickness = 1f;

	[ContentSerializer(Optional = true)]
	public bool TwoHanded = false;

	[ContentSerializer(Optional = true)]
	public float BaseValue = 0f;

	[ContentSerializer(Optional = true)]
	public float Value = 1f;

	[ContentSerializer(Optional = true)]
	public bool HasQuality = true;

	[ContentSerializer(Optional = true)]
	public float WeaponSize = 1f;

	[ContentSerializer(Optional = true)]
	public float CombatRatingModifier = 0f;

	[ContentSerializer(Optional = true)]
	public WeaponDef WeaponDef = null;

	[ContentSerializer(Optional = true)]
	public EquipmentType EquipSlot = EquipmentType.None;

	[ContentSerializer(Optional = true)]
	public float EquippedMovePenalty = 0f;

	[ContentSerializer(Optional = true)]
	public float EquippedJobPenalty = 0f;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "SpriteID")]
	public SpriteDesc[] SpriteIDs;

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "StateSprite")]
	public Dictionary<string, SpriteDesc[]> StateSprites = null;

	[ContentSerializer(Optional = true)]
	public string EquippedSpriteID = "SPRITEID_NONE";

	[ContentSerializer(Optional = true)]
	public string EquippedDetailSpriteID = "SPRITEID_NONE";

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "HeldSpriteID")]
	public SpriteDesc[] HeldSpriteIDs = null;

	public static ItemDef ParseXML(XmlNode xmlNode)
	{
		ItemDef itemDef = new ItemDef();
		itemDef.Effects = new List<ItemEffect>();
		List<SpriteDesc> list = new List<SpriteDesc>();
		List<SpriteDesc> list2 = new List<SpriteDesc>();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "ID":
				itemDef.ID = childNode.InnerText;
				break;
			case "Prefix":
				itemDef.Prefix = childNode.InnerText;
				break;
			case "Name":
				itemDef.Name = childNode.InnerText;
				break;
			case "Description":
				itemDef.Description = childNode.InnerText;
				break;
			case "ObtainDescription":
				itemDef.ObtainDescription = childNode.InnerText;
				break;
			case "GroupName":
				itemDef.GroupName = childNode.InnerText;
				break;
			case "Suffix":
				itemDef.Suffix = childNode.InnerText;
				break;
			case "Effect":
				itemDef.Effects.Add(ItemEffect.ParseXML(childNode));
				break;
			case "Thickness":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result3))
				{
					itemDef.Thickness = result3;
				}
				break;
			}
			case "TwoHanded":
			{
				if (bool.TryParse(childNode.InnerText, out var result))
				{
					itemDef.TwoHanded = result;
				}
				break;
			}
			case "BaseValue":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result10))
				{
					itemDef.BaseValue = result10;
				}
				break;
			}
			case "Value":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result9))
				{
					itemDef.Value = result9;
				}
				break;
			}
			case "HasQuality":
			{
				if (bool.TryParse(childNode.InnerText, out var result8))
				{
					itemDef.HasQuality = result8;
				}
				break;
			}
			case "WeaponSize":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result7))
				{
					itemDef.WeaponSize = result7;
				}
				break;
			}
			case "CombatRatingModifier":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result6))
				{
					itemDef.CombatRatingModifier = result6;
				}
				break;
			}
			case "WeaponDef":
				itemDef.WeaponDef = WeaponDef.ParseXML(childNode);
				break;
			case "EquipSlot":
			{
				if (Enum.TryParse<EquipmentType>(childNode.InnerText, out var result5))
				{
					itemDef.EquipSlot = result5;
				}
				break;
			}
			case "EquippedMovePenalty":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result4))
				{
					itemDef.EquippedMovePenalty = result4;
				}
				break;
			}
			case "EquippedJobPenalty":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
				{
					itemDef.EquippedJobPenalty = result2;
				}
				break;
			}
			case "SpriteID":
				list.Add(SpriteDesc.ParseXML(childNode));
				break;
			case "StateSprite":
				if (itemDef.StateSprites == null)
				{
					itemDef.StateSprites = new Dictionary<string, SpriteDesc[]>();
				}
				ParseXMLHelper.StateSprite(childNode, itemDef.StateSprites);
				break;
			case "EquippedSpriteID":
				itemDef.EquippedSpriteID = childNode.InnerText;
				break;
			case "EquippedDetailSpriteID":
				itemDef.EquippedDetailSpriteID = childNode.InnerText;
				break;
			case "HeldSpriteID":
				list2.Add(SpriteDesc.ParseXML(childNode));
				break;
			}
		}
		itemDef.SpriteIDs = list.ToArray();
		itemDef.HeldSpriteIDs = list2.ToArray();
		return itemDef;
	}

	public float EffectAmount(ItemEffectType effectType)
	{
		foreach (ItemEffect effect in Effects)
		{
			if (effect.Effect == effectType)
			{
				return effect.Amount;
			}
		}
		return -1f;
	}

	public bool HasEffect(ItemEffectType effectType)
	{
		return EffectAmount(effectType) != -1f;
	}

	public static float ValueModifier(ItemQuality quality)
	{
		return quality switch
		{
			ItemQuality.Poor => 0.9f, 
			ItemQuality.Average => 1f, 
			ItemQuality.Fine => 1.5f, 
			ItemQuality.Superior => 2f, 
			ItemQuality.Masterful => 3f, 
			ItemQuality.Legendary => 5f, 
			_ => 1f, 
		};
	}

	public static float EquipmentValueModifier(ItemQuality quality)
	{
		return quality switch
		{
			ItemQuality.Poor => 0.9f, 
			ItemQuality.Fine => 1.1f, 
			ItemQuality.Superior => 1.2f, 
			ItemQuality.Masterful => 1.4f, 
			ItemQuality.Legendary => 1.8f, 
			_ => 1f, 
		};
	}

	public static float EffectModifier(ItemQuality quality)
	{
		return quality switch
		{
			ItemQuality.Poor => 0.9f, 
			ItemQuality.Average => 1f, 
			ItemQuality.Fine => 1.5f, 
			ItemQuality.Superior => 2f, 
			ItemQuality.Masterful => 3f, 
			ItemQuality.Legendary => 5f, 
			_ => 1f, 
		};
	}

	public static string CraftedText(ItemQuality quality)
	{
		return quality switch
		{
			ItemQuality.Poor => "poorly crafted", 
			ItemQuality.Average => null, 
			ItemQuality.Fine => "finely crafted", 
			ItemQuality.Superior => "superiorly crafted", 
			ItemQuality.Masterful => "masterfully crafted", 
			ItemQuality.Legendary => "legendary", 
			_ => null, 
		};
	}
}
