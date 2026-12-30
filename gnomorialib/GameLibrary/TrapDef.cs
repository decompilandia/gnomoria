using System.Globalization;
using System.Xml;

namespace GameLibrary;

public class TrapDef
{
	public const string TRAPID_NONE = "TRAPID_NONE";

	public string TrapID;

	public float AttackSpeed;

	public float WeaponSize;

	public WeaponDef WeaponDef;

	public static TrapDef ParseXML(XmlNode xmlNode)
	{
		TrapDef trapDef = new TrapDef();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "TrapID":
				trapDef.TrapID = childNode.InnerText;
				break;
			case "AttackSpeed":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
				{
					trapDef.AttackSpeed = result2;
				}
				break;
			}
			case "WeaponSize":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					trapDef.WeaponSize = result;
				}
				break;
			}
			case "WeaponDef":
				trapDef.WeaponDef = WeaponDef.ParseXML(childNode);
				break;
			}
		}
		return trapDef;
	}
}
