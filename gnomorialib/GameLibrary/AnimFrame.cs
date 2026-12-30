using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class AnimFrame
{
	[ContentSerializer(FlattenContent = true, CollectionItemName = "SpriteID")]
	public SpriteDesc[] SpriteIDs;

	public float Time;

	public static AnimFrame ParseXML(XmlNode xmlNode)
	{
		AnimFrame animFrame = new AnimFrame();
		List<SpriteDesc> list = new List<SpriteDesc>();
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "SpriteID":
				list.Add(SpriteDesc.ParseXML(childNode));
				break;
			case "Time":
			{
				if (float.TryParse(childNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					animFrame.Time = result;
				}
				break;
			}
			}
		}
		animFrame.SpriteIDs = list.ToArray();
		return animFrame;
	}
}
