using System;
using System.Globalization;
using System.Xml;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class MaterialProperty
{
	public const string MATERIALID_NONE = "MATERIALID_NONE";

	[ContentSerializer(Optional = true)]
	public float Sustains = float.MaxValue;

	public string ID;

	public string Name;

	[ContentSerializer(Optional = true)]
	public string GroupName = null;

	[ContentSerializer(Optional = true)]
	public bool OnlyAddUniqueName = false;

	public MaterialType Type;

	[ContentSerializer(Optional = true)]
	public Vector4 Color = SpriteDef.NoTintVector;

	public float Value;

	public float Strength;

	[ContentSerializer(Optional = true)]
	public float SlashModifier = 1f;

	[ContentSerializer(Optional = true)]
	public float PierceModifier = 1f;

	[ContentSerializer(Optional = true)]
	public float BluntModifier = 1f;

	[ContentSerializerIgnore]
	public DamageProperty[] DamageProperties;

	[ContentSerializer(ElementName = "Slash", Optional = true)]
	private DamageProperty SlashSerializationHelper
	{
		get
		{
			return DamageProperties[0];
		}
		set
		{
			DamageProperties[0] = value;
		}
	}

	[ContentSerializer(ElementName = "Pierce", Optional = true)]
	private DamageProperty PierceSerializationHelper
	{
		get
		{
			return DamageProperties[1];
		}
		set
		{
			DamageProperties[1] = value;
		}
	}

	[ContentSerializer(ElementName = "Blunt", Optional = true)]
	private DamageProperty BluntSerializationHelper
	{
		get
		{
			return DamageProperties[2];
		}
		set
		{
			DamageProperties[2] = value;
		}
	}

	[ContentSerializer(ElementName = "Heat", Optional = true)]
	private DamageProperty HeatSerializationHelper
	{
		get
		{
			return DamageProperties[3];
		}
		set
		{
			DamageProperties[3] = value;
		}
	}

	[ContentSerializer(ElementName = "Cold", Optional = true)]
	private DamageProperty ColdSerializationHelper
	{
		get
		{
			return DamageProperties[4];
		}
		set
		{
			DamageProperties[4] = value;
		}
	}

	[ContentSerializer(ElementName = "Poison", Optional = true)]
	private DamageProperty PoisonSerializationHelper
	{
		get
		{
			return DamageProperties[5];
		}
		set
		{
			DamageProperties[5] = value;
		}
	}

	public MaterialProperty()
	{
		DamageProperties = new DamageProperty[6];
		for (int i = 0; i < DamageProperties.Length; i++)
		{
			DamageProperties[i] = new DamageProperty();
		}
	}

	public Color ConvertColor(float visibility)
	{
		return new Color((int)(Color.X * visibility), (int)(Color.Y * visibility), (int)(Color.Z * visibility), (int)Color.W);
	}

	public string GroupNameOrName()
	{
		if (GroupName != null)
		{
			return GroupName;
		}
		return Name;
	}

	public static MaterialProperty ParseXML(XmlNode xmlNode)
	{
		MaterialProperty materialProperty = new MaterialProperty();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "Sustains":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result7))
				{
					materialProperty.Sustains = result7;
				}
				break;
			}
			case "ID":
				materialProperty.ID = childNode.InnerText;
				break;
			case "Name":
				materialProperty.Name = childNode.InnerText;
				break;
			case "GroupName":
				materialProperty.GroupName = childNode.InnerText;
				break;
			case "OnlyAddUniqueName":
			{
				if (bool.TryParse(childNode.InnerText, out var result5))
				{
					materialProperty.OnlyAddUniqueName = result5;
				}
				break;
			}
			case "Type":
			{
				if (Enum.TryParse<MaterialType>(childNode.InnerText, out var result2))
				{
					materialProperty.Type = result2;
				}
				break;
			}
			case "Color":
			{
				if (ParseXMLHelper.Vector4(childNode, out var vector))
				{
					materialProperty.Color = vector;
				}
				break;
			}
			case "Value":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result8))
				{
					materialProperty.Value = result8;
				}
				break;
			}
			case "Strength":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result6))
				{
					materialProperty.Strength = result6;
				}
				break;
			}
			case "SlashModifier":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result4))
				{
					materialProperty.SlashModifier = result4;
				}
				break;
			}
			case "PierceModifier":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result3))
				{
					materialProperty.PierceModifier = result3;
				}
				break;
			}
			case "BluntModifier":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					materialProperty.BluntModifier = result;
				}
				break;
			}
			case "Slash":
				materialProperty.DamageProperties[0] = DamageProperty.ParseXML(childNode);
				break;
			case "Pierce":
				materialProperty.DamageProperties[1] = DamageProperty.ParseXML(childNode);
				break;
			case "Blunt":
				materialProperty.DamageProperties[2] = DamageProperty.ParseXML(childNode);
				break;
			case "Heat":
				materialProperty.DamageProperties[3] = DamageProperty.ParseXML(childNode);
				break;
			}
		}
		return materialProperty;
	}
}
