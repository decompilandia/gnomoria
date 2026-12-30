using System.Globalization;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class DamageProperty
{
	[ContentSerializer(Optional = true)]
	public float Blocks = float.MaxValue;

	[ContentSerializer(Optional = true)]
	public float Break = float.MaxValue;

	[ContentSerializer(Optional = true)]
	public float PercentTransfered = 0f;

	[ContentSerializer(Optional = true)]
	public float PercentReceived = 1f;

	public static DamageProperty ParseXML(XmlNode xmlNode)
	{
		DamageProperty damageProperty = new DamageProperty();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "Blocks":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result4))
				{
					damageProperty.Blocks = result4;
				}
				break;
			}
			case "Break":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
				{
					damageProperty.Break = result2;
				}
				break;
			}
			case "PercentTransfered":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result3))
				{
					damageProperty.PercentTransfered = result3;
				}
				break;
			}
			case "PercentReceived":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					damageProperty.PercentReceived = result;
				}
				break;
			}
			}
		}
		return damageProperty;
	}
}
