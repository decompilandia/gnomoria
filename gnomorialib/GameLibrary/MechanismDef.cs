using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class MechanismDef
{
	public enum BuildSlot
	{
		Floor,
		Wall,
		Axle
	}

	public const string MECHANISMID_NONE = "MECHANISMID_NONE";

	public string MechanismID;

	[ContentSerializer(Optional = true)]
	public float Power = 0f;

	[ContentSerializer(Optional = true)]
	public string FuelItemID = "ITEMID_NONE";

	[ContentSerializer(Optional = true)]
	public bool PressureSwitch = false;

	[ContentSerializer(Optional = true)]
	public BuildSlot BuildsIn = BuildSlot.Wall;

	[ContentSerializer(Optional = true)]
	public bool RequiresFloor = true;

	public string ConstructionID;

	public Vector3[] ConnectionCells;

	public static MechanismDef ParseXML(XmlNode xmlNode)
	{
		MechanismDef mechanismDef = new MechanismDef();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			bool result5;
			switch (childNode.Name)
			{
			case "MechanismID":
				mechanismDef.MechanismID = childNode.InnerText;
				break;
			case "Power":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result4))
				{
					mechanismDef.Power = result4;
				}
				break;
			}
			case "FuelItemID":
				mechanismDef.FuelItemID = childNode.InnerText;
				break;
			case "PressureSwitch":
				if (bool.TryParse(childNode.InnerText, out result5))
				{
					mechanismDef.PressureSwitch = result5;
				}
				break;
			case "BuildsIn":
			{
				if (Enum.TryParse<BuildSlot>(childNode.InnerText, out var result6))
				{
					mechanismDef.BuildsIn = result6;
				}
				break;
			}
			case "RequiresFloor":
				if (bool.TryParse(childNode.InnerText, out result5))
				{
					mechanismDef.RequiresFloor = result5;
				}
				break;
			case "ConstructionID":
				mechanismDef.ConstructionID = childNode.InnerText;
				break;
			case "ConnectionCells":
			{
				string[] array = childNode.InnerText.Split(new char[3] { ' ', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length % 3 != 0)
				{
					break;
				}
				List<Vector3> list = new List<Vector3>();
				for (int i = 0; i < array.Length; i += 3)
				{
					if (float.TryParse(array[i], NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && float.TryParse(array[i + 1], NumberStyles.Float, CultureInfo.InvariantCulture, out var result2) && float.TryParse(array[i + 2], NumberStyles.Float, CultureInfo.InvariantCulture, out var result3))
					{
						list.Add(new Vector3(result, result2, result3));
					}
				}
				mechanismDef.ConnectionCells = list.ToArray();
				break;
			}
			}
		}
		return mechanismDef;
	}

	public bool RequiresAir()
	{
		return BuildsIn == BuildSlot.Floor;
	}
}
