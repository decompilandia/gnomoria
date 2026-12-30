using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class TargetedAttackDef
{
	[ContentSerializer(FlattenContent = true, CollectionItemName = "TargetedMaterial")]
	public List<MaterialType> TargetedMaterials = new List<MaterialType>();

	public AttackDef AttackDef;

	public TargetedAttackDef()
	{
	}

	public static TargetedAttackDef ParseXML(XmlNode xmlNode)
	{
		TargetedAttackDef targetedAttackDef = new TargetedAttackDef();
		targetedAttackDef.TargetedMaterials = new List<MaterialType>();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "TargetedMaterial":
			{
				if (Enum.TryParse<MaterialType>(childNode.InnerText, out var result))
				{
					targetedAttackDef.TargetedMaterials.Add(result);
				}
				break;
			}
			case "AttackDef":
				targetedAttackDef.AttackDef = AttackDef.ParseXML(childNode);
				break;
			}
		}
		return targetedAttackDef;
	}

	public TargetedAttackDef(BinaryReader reader, uint saveFileVersion)
	{
		int num = reader.ReadInt32();
		TargetedMaterials = new List<MaterialType>(num);
		for (int i = 0; i < num; i++)
		{
			TargetedMaterials.Add((MaterialType)reader.ReadInt32());
		}
		AttackDef = new AttackDef(reader, saveFileVersion);
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(TargetedMaterials.Count);
		foreach (MaterialType targetedMaterial in TargetedMaterials)
		{
			writer.Write((int)targetedMaterial);
		}
		AttackDef.Serialize(writer);
	}
}
