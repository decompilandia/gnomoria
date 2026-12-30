using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class AttackDef
{
	public string Verb;

	[ContentSerializer(Optional = true)]
	public string SFXEventName = null;

	public AttackType AttackType;

	[ContentSerializer(Optional = true)]
	public float AttackTime = 3f;

	[ContentSerializer(Optional = true)]
	public Vector2 AttackRange = new Vector2(0f, 2f);

	[ContentSerializer(Optional = true)]
	public bool RequiresAmmo = false;

	[ContentSerializer(Optional = true)]
	public float Weight = 1f;

	[ContentSerializer(Optional = true)]
	public int MinimumSkillLevel = 1;

	[ContentSerializer(Optional = true)]
	public float DamageScale = 1f;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "Damage")]
	public DamageType[] DamageTypes;

	public AttackDef()
	{
	}

	public AttackDef(BinaryReader reader, uint saveFileVersion)
	{
		Verb = reader.ReadString();
		if (saveFileVersion >= 46)
		{
			SFXEventName = reader.ReadString();
			if (SFXEventName == "")
			{
				SFXEventName = null;
			}
		}
		AttackType = (AttackType)reader.ReadInt32();
		AttackTime = reader.ReadSingle();
		if (saveFileVersion < 5)
		{
			AttackRange = new Vector2(0f, 2f);
			RequiresAmmo = false;
		}
		else
		{
			AttackRange = new Vector2(reader.ReadSingle(), reader.ReadSingle());
			RequiresAmmo = reader.ReadBoolean();
		}
		if (saveFileVersion < 84)
		{
			Weight = 1f;
			MinimumSkillLevel = 1;
		}
		else
		{
			Weight = reader.ReadSingle();
			MinimumSkillLevel = reader.ReadInt32();
		}
		if (saveFileVersion < 46 && Verb == "shoots")
		{
			if (AttackRange.Y == 25f)
			{
				SFXEventName = "PISTOL_FIRE";
			}
			else if (AttackRange.Y == 64f)
			{
				SFXEventName = "BLUNDERBUSS_FIRE";
			}
			else if (AttackRange.Y == 256f)
			{
				SFXEventName = "CROSSBOW_FIRE";
			}
		}
		int num = reader.ReadInt32();
		DamageTypes = new DamageType[num];
		for (int i = 0; i < num; i++)
		{
			DamageTypes[i] = (DamageType)reader.ReadInt32();
		}
	}

	public static AttackDef ParseXML(XmlNode xmlNode)
	{
		AttackDef attackDef = new AttackDef();
		List<DamageType> list = new List<DamageType>();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "Verb":
				attackDef.Verb = childNode.InnerText;
				break;
			case "SFXEventName":
				attackDef.SFXEventName = childNode.InnerText;
				break;
			case "AttackType":
			{
				if (Enum.TryParse<AttackType>(childNode.InnerText, out var result7))
				{
					attackDef.AttackType = result7;
				}
				break;
			}
			case "AttackTime":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result4))
				{
					attackDef.AttackTime = result4;
				}
				break;
			}
			case "AttackRange":
			{
				if (ParseXMLHelper.Vector2(childNode, out var vector))
				{
					attackDef.AttackRange = vector;
				}
				break;
			}
			case "RequiresAmmo":
			{
				if (bool.TryParse(childNode.InnerText, out var result6))
				{
					attackDef.RequiresAmmo = result6;
				}
				break;
			}
			case "Weight":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result5))
				{
					attackDef.Weight = result5;
				}
				break;
			}
			case "MinimumSkillLevel":
			{
				if (int.TryParse(childNode.InnerText, out var result3))
				{
					attackDef.MinimumSkillLevel = result3;
				}
				break;
			}
			case "DamageScale":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
				{
					attackDef.DamageScale = result2;
				}
				break;
			}
			case "Damage":
			{
				if (Enum.TryParse<DamageType>(childNode.InnerText, out var result))
				{
					list.Add(result);
				}
				break;
			}
			}
		}
		attackDef.DamageTypes = list.ToArray();
		return attackDef;
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(Verb);
		if (SFXEventName == null)
		{
			writer.Write("");
		}
		else
		{
			writer.Write(SFXEventName);
		}
		writer.Write((int)AttackType);
		writer.Write(AttackTime);
		writer.Write(AttackRange.X);
		writer.Write(AttackRange.Y);
		writer.Write(RequiresAmmo);
		writer.Write(Weight);
		writer.Write(MinimumSkillLevel);
		writer.Write(DamageTypes.Length);
		DamageType[] damageTypes = DamageTypes;
		foreach (DamageType value in damageTypes)
		{
			writer.Write((int)value);
		}
	}

	public bool IsPhysicalAttack()
	{
		return AttackType >= AttackType.PhysicalStart && AttackType <= AttackType.Projectile;
	}

	public bool IsRangedAttack()
	{
		return AttackRange.Y > 2f;
	}

	public static string DamageString(DamageType damageType)
	{
		return damageType switch
		{
			DamageType.Slash => "cutting", 
			DamageType.Pierce => "poking", 
			DamageType.Blunt => "smashing", 
			DamageType.Heat => "heating", 
			DamageType.Cold => "cooling", 
			_ => "damaging", 
		};
	}

	public static string DestroyString(DamageType damageType)
	{
		return damageType switch
		{
			DamageType.Slash => "slicing through", 
			DamageType.Pierce => "piercing through", 
			DamageType.Blunt => "crushing", 
			DamageType.Heat => "burning", 
			DamageType.Cold => "freezing", 
			_ => "destroying", 
		};
	}
}
