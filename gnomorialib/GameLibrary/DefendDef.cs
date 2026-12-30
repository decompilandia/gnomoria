using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class DefendDef
{
	public string Verb;

	[ContentSerializer(Optional = true)]
	public string SFXEventName = null;

	[ContentSerializer(Optional = true)]
	public float DefendTime = 1f;

	[ContentSerializer(Optional = true)]
	public float AttackDelay = 1f;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "DefendType")]
	public AttackType[] DefendTypes;

	public DefendDef()
	{
	}

	public static DefendDef ParseXML(XmlNode xmlNode)
	{
		DefendDef defendDef = new DefendDef();
		List<AttackType> list = new List<AttackType>();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "Verb":
				defendDef.Verb = childNode.InnerText;
				break;
			case "SFXEventName":
				defendDef.SFXEventName = childNode.InnerText;
				break;
			case "DefendTime":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result3))
				{
					defendDef.DefendTime = result3;
				}
				break;
			}
			case "AttackDelay":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
				{
					defendDef.AttackDelay = result2;
				}
				break;
			}
			case "DefendType":
			{
				if (Enum.TryParse<AttackType>(childNode.InnerText, out var result))
				{
					list.Add(result);
				}
				break;
			}
			}
		}
		defendDef.DefendTypes = list.ToArray();
		return defendDef;
	}

	public DefendDef(BinaryReader reader, uint saveFileVersion)
	{
		Verb = reader.ReadString();
		DefendTime = reader.ReadSingle();
		if (saveFileVersion >= 47)
		{
			AttackDelay = reader.ReadSingle();
		}
		else
		{
			AttackDelay = 1f;
		}
		int num = reader.ReadInt32();
		DefendTypes = new AttackType[num];
		for (int i = 0; i < num; i++)
		{
			DefendTypes[i] = (AttackType)reader.ReadInt32();
		}
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(Verb);
		writer.Write(DefendTime);
		writer.Write(AttackDelay);
		writer.Write(DefendTypes.Length);
		AttackType[] defendTypes = DefendTypes;
		foreach (AttackType value in defendTypes)
		{
			writer.Write((int)value);
		}
	}

	public bool DefendsAgainst(AttackType attackType)
	{
		AttackType[] defendTypes = DefendTypes;
		foreach (AttackType attackType2 in defendTypes)
		{
			if (attackType2 == attackType)
			{
				return true;
			}
		}
		return false;
	}
}
