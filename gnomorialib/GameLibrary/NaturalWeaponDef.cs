using System.Globalization;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class NaturalWeaponDef
{
	public string Name;

	public string MaterialID;

	[ContentSerializer(Optional = true)]
	public int TemplateMaterialIndex = -1;

	public float Size;

	public WeaponDef WeaponDef;

	public static NaturalWeaponDef GroundWeapon = new NaturalWeaponDef
	{
		MaterialID = "MATERIALID_NONE",
		Size = 10f,
		WeaponDef = new WeaponDef
		{
			AttackMoves = new AttackDef[1]
			{
				new AttackDef
				{
					DamageTypes = new DamageType[1] { DamageType.Blunt }
				}
			},
			TargetedAttackMoves = new TargetedAttackDef[0],
			DefendMoves = new DefendDef[0]
		}
	};

	public static NaturalWeaponDef LavaWeapon = new NaturalWeaponDef
	{
		MaterialID = "MATERIALID_NONE",
		Size = 10f,
		WeaponDef = new WeaponDef
		{
			AttackMoves = new AttackDef[1]
			{
				new AttackDef
				{
					AttackType = AttackType.Temperature,
					DamageTypes = new DamageType[1] { DamageType.Heat }
				}
			},
			TargetedAttackMoves = new TargetedAttackDef[0],
			DefendMoves = new DefendDef[0]
		}
	};

	public static NaturalWeaponDef ParseXML(XmlNode xmlNode)
	{
		NaturalWeaponDef naturalWeaponDef = new NaturalWeaponDef();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "Name":
				naturalWeaponDef.Name = childNode.InnerText;
				break;
			case "MaterialID":
				naturalWeaponDef.MaterialID = childNode.InnerText;
				break;
			case "TemplateMaterialIndex":
			{
				if (int.TryParse(childNode.InnerText, out var result2))
				{
					naturalWeaponDef.TemplateMaterialIndex = result2;
				}
				break;
			}
			case "Size":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					naturalWeaponDef.Size = result;
				}
				break;
			}
			case "WeaponDef":
				naturalWeaponDef.WeaponDef = WeaponDef.ParseXML(childNode);
				break;
			}
		}
		return naturalWeaponDef;
	}
}
