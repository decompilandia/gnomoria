using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class WeaponDef
{
	public string Skill;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "AttackMove")]
	public AttackDef[] AttackMoves;

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "TargetedAttackMove")]
	public TargetedAttackDef[] TargetedAttackMoves;

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "DefendMove")]
	public DefendDef[] DefendMoves;

	[ContentSerializer(Optional = true)]
	public float Point = 0f;

	[ContentSerializer(Optional = true)]
	public float PenetrationDepth = 0f;

	[ContentSerializer(Optional = true)]
	public float Edge = 0f;

	[ContentSerializer(Optional = true)]
	public float BluntModifier = 1f;

	[ContentSerializer(Optional = true)]
	public float ProjectileModifier = 1f;

	[ContentSerializer(Optional = true)]
	public float VelocityModifier = 1f;

	[ContentSerializer(Optional = true)]
	public float KnockbackModifier = 0f;

	[ContentSerializer(Optional = true)]
	public string AmmoItemID = "ITEMID_NONE";

	[ContentSerializer(Optional = true)]
	public WeaponStatusEffectType StatusEffect = WeaponStatusEffectType.None;

	public WeaponDef()
	{
	}

	public WeaponDef(BinaryReader reader, uint saveFileVersion)
	{
		if (saveFileVersion < 81)
		{
			Skill = ((CharacterSkillType)reader.ReadInt32()).ToString();
		}
		else
		{
			Skill = reader.ReadString();
		}
		int num = reader.ReadInt32();
		AttackMoves = new AttackDef[num];
		for (int i = 0; i < num; i++)
		{
			AttackMoves[i] = new AttackDef(reader, saveFileVersion);
		}
		if (saveFileVersion < 48)
		{
			TargetedAttackMoves = new TargetedAttackDef[0];
		}
		else
		{
			num = reader.ReadInt32();
			TargetedAttackMoves = new TargetedAttackDef[num];
			for (int i = 0; i < num; i++)
			{
				TargetedAttackMoves[i] = new TargetedAttackDef(reader, saveFileVersion);
			}
		}
		num = reader.ReadInt32();
		DefendMoves = new DefendDef[num];
		for (int i = 0; i < num; i++)
		{
			DefendMoves[i] = new DefendDef(reader, saveFileVersion);
		}
		Point = reader.ReadSingle();
		PenetrationDepth = reader.ReadSingle();
		Edge = reader.ReadSingle();
		VelocityModifier = reader.ReadSingle();
		if (saveFileVersion < 5)
		{
			BluntModifier = 1f;
			ProjectileModifier = 0f;
			KnockbackModifier = 0f;
			AmmoItemID = "ITEMID_NONE";
		}
		else
		{
			BluntModifier = reader.ReadSingle();
			ProjectileModifier = reader.ReadSingle();
			KnockbackModifier = reader.ReadSingle();
			if (saveFileVersion < 74)
			{
				AmmoItemID = ((ItemID)reader.ReadInt32()).ToString();
			}
			else
			{
				AmmoItemID = reader.ReadString();
			}
		}
		if (saveFileVersion < 14)
		{
			StatusEffect = WeaponStatusEffectType.None;
		}
		else
		{
			StatusEffect = (WeaponStatusEffectType)reader.ReadInt32();
		}
	}

	public static WeaponDef ParseXML(XmlNode xmlNode)
	{
		WeaponDef weaponDef = new WeaponDef();
		List<AttackDef> list = new List<AttackDef>();
		List<TargetedAttackDef> list2 = new List<TargetedAttackDef>();
		List<DefendDef> list3 = new List<DefendDef>();
		foreach (XmlNode item in xmlNode)
		{
			switch (item.Name)
			{
			case "Skill":
				weaponDef.Skill = item.InnerText;
				break;
			case "AttackMove":
				list.Add(AttackDef.ParseXML(item));
				break;
			case "TargetedAttackMove":
				list2.Add(TargetedAttackDef.ParseXML(item));
				break;
			case "DefendMove":
				list3.Add(DefendDef.ParseXML(item));
				break;
			case "Point":
			{
				if (float.TryParse(item.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result5))
				{
					weaponDef.Point = result5;
				}
				break;
			}
			case "PenetrationDepth":
			{
				if (float.TryParse(item.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
				{
					weaponDef.PenetrationDepth = result2;
				}
				break;
			}
			case "Edge":
			{
				if (float.TryParse(item.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result8))
				{
					weaponDef.Edge = result8;
				}
				break;
			}
			case "BluntModifier":
			{
				if (float.TryParse(item.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result7))
				{
					weaponDef.BluntModifier = result7;
				}
				break;
			}
			case "ProjectileModifier":
			{
				if (float.TryParse(item.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result6))
				{
					weaponDef.ProjectileModifier = result6;
				}
				break;
			}
			case "VelocityModifier":
			{
				if (float.TryParse(item.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result4))
				{
					weaponDef.VelocityModifier = result4;
				}
				break;
			}
			case "KnockbackModifier":
			{
				if (float.TryParse(item.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result3))
				{
					weaponDef.KnockbackModifier = result3;
				}
				break;
			}
			case "AmmoItemID":
				weaponDef.AmmoItemID = item.InnerText;
				break;
			case "StatusEffect":
			{
				if (Enum.TryParse<WeaponStatusEffectType>(item.InnerText, out var result))
				{
					weaponDef.StatusEffect = result;
				}
				break;
			}
			}
		}
		weaponDef.AttackMoves = list.ToArray();
		weaponDef.TargetedAttackMoves = list2.ToArray();
		weaponDef.DefendMoves = list3.ToArray();
		return weaponDef;
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(Skill);
		writer.Write(AttackMoves.Length);
		AttackDef[] attackMoves = AttackMoves;
		foreach (AttackDef attackDef in attackMoves)
		{
			attackDef.Serialize(writer);
		}
		writer.Write(TargetedAttackMoves.Length);
		TargetedAttackDef[] targetedAttackMoves = TargetedAttackMoves;
		foreach (TargetedAttackDef targetedAttackDef in targetedAttackMoves)
		{
			targetedAttackDef.Serialize(writer);
		}
		writer.Write(DefendMoves.Length);
		DefendDef[] defendMoves = DefendMoves;
		foreach (DefendDef defendDef in defendMoves)
		{
			defendDef.Serialize(writer);
		}
		writer.Write(Point);
		writer.Write(PenetrationDepth);
		writer.Write(Edge);
		writer.Write(VelocityModifier);
		writer.Write(BluntModifier);
		writer.Write(ProjectileModifier);
		writer.Write(KnockbackModifier);
		writer.Write(AmmoItemID);
		writer.Write((int)StatusEffect);
	}
}
