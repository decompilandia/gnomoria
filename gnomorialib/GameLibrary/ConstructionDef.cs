using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class ConstructionDef
{
	public const string CONSTRUCTION_NAME = "CONSTRUCTION_NAME";

	public const string AN_CONSTRUCTION_NAME = "AN_CONSTRUCTION_NAME";

	public const string CONSTRUCTIONID_NONE = "CONSTRUCTIONID_NONE";

	public string ID;

	[ContentSerializer(Optional = true)]
	public string Prefix = null;

	public string Name;

	[ContentSerializer(Optional = true)]
	public string Description = string.Format("[{0}].", "AN_CONSTRUCTION_NAME");

	[ContentSerializer(Optional = true)]
	public string ToolTip = null;

	[ContentSerializer(Optional = true)]
	public string GroupName = null;

	[ContentSerializer(Optional = true)]
	public ConstructionProperties Properties = new ConstructionProperties();

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "Effect")]
	public List<ItemEffect> Effects;

	[ContentSerializer(Optional = true)]
	public float Value = 1f;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "SpriteID")]
	public SpriteDesc[] SpriteIDs;

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "StateSprite")]
	public Dictionary<string, SpriteDesc[]> StateSprites = null;

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "AnimFrame")]
	public AnimFrame[] Animation = null;

	[ContentSerializer(Optional = true)]
	public bool Rotates = false;

	[ContentSerializer(Optional = true)]
	public bool Destructible = false;

	[ContentSerializer(Optional = true)]
	public float Thickness = 1f;

	[ContentSerializer(Optional = true)]
	public bool BuildAdjacent = false;

	[ContentSerializer(Optional = true)]
	public bool RequiresFloor = true;

	[ContentSerializer(Optional = true)]
	public bool RequiresSupportWall = false;

	[ContentSerializer(Optional = true)]
	public string BlueprintID = "BLUEPRINTID_NONE";

	[ContentSerializer(FlattenContent = true, CollectionItemName = "Component")]
	public ItemComponent[] Components;

	public static ConstructionDef ParseXML(XmlNode xmlNode)
	{
		ConstructionDef constructionDef = new ConstructionDef();
		constructionDef.Effects = new List<ItemEffect>();
		List<SpriteDesc> list = new List<SpriteDesc>();
		List<AnimFrame> list2 = new List<AnimFrame>();
		List<ItemComponent> list3 = new List<ItemComponent>();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "ID":
				constructionDef.ID = childNode.InnerText;
				break;
			case "Prefix":
				constructionDef.Prefix = childNode.InnerText;
				break;
			case "Name":
				constructionDef.Name = childNode.InnerText;
				break;
			case "Description":
				constructionDef.Description = childNode.InnerText;
				break;
			case "ToolTip":
				constructionDef.ToolTip = childNode.InnerText;
				break;
			case "GroupName":
				constructionDef.GroupName = childNode.InnerText;
				break;
			case "Properties":
				constructionDef.Properties = ConstructionProperties.ParseXML(childNode);
				break;
			case "Effect":
				constructionDef.Effects.Add(ItemEffect.ParseXML(childNode));
				break;
			case "Value":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result7))
				{
					constructionDef.Value = result7;
				}
				break;
			}
			case "SpriteID":
				list.Add(SpriteDesc.ParseXML(childNode));
				break;
			case "StateSprite":
				if (constructionDef.StateSprites == null)
				{
					constructionDef.StateSprites = new Dictionary<string, SpriteDesc[]>();
				}
				ParseXMLHelper.StateSprite(childNode, constructionDef.StateSprites);
				break;
			case "AnimFrame":
				list2.Add(AnimFrame.ParseXML(childNode));
				break;
			case "Rotates":
			{
				if (bool.TryParse(childNode.InnerText, out var result6))
				{
					constructionDef.Rotates = result6;
				}
				break;
			}
			case "Destructible":
			{
				if (bool.TryParse(childNode.InnerText, out var result5))
				{
					constructionDef.Destructible = result5;
				}
				break;
			}
			case "Thickness":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result4))
				{
					constructionDef.Thickness = result4;
				}
				break;
			}
			case "BuildAdjacent":
			{
				if (bool.TryParse(childNode.InnerText, out var result3))
				{
					constructionDef.BuildAdjacent = result3;
				}
				break;
			}
			case "RequiresFloor":
			{
				if (bool.TryParse(childNode.InnerText, out var result2))
				{
					constructionDef.RequiresFloor = result2;
				}
				break;
			}
			case "RequiresSupportWall":
			{
				if (bool.TryParse(childNode.InnerText, out var result))
				{
					constructionDef.RequiresSupportWall = result;
				}
				break;
			}
			case "BlueprintID":
				constructionDef.BlueprintID = childNode.InnerText;
				break;
			case "Component":
				list3.Add(ItemComponent.ParseXML(childNode));
				break;
			}
		}
		constructionDef.SpriteIDs = list.ToArray();
		constructionDef.Animation = list2.ToArray();
		constructionDef.Components = list3.ToArray();
		return constructionDef;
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

	public int ComponentIndex(int index)
	{
		if (index >= Components.Length)
		{
			return -1;
		}
		int num = 0;
		for (int i = 0; i < index; i++)
		{
			num += (int)Components[i].Quantity;
		}
		return num;
	}
}
