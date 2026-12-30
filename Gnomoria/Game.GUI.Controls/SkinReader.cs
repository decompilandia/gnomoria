using Microsoft.Xna.Framework.Content;

namespace Game.GUI.Controls;

public class SkinReader : ContentTypeReader<SkinXmlDocument>
{
	protected override SkinXmlDocument Read(ContentReader input, SkinXmlDocument existingInstance)
	{
		if (existingInstance == null)
		{
			SkinXmlDocument skinXmlDocument = new SkinXmlDocument();
			skinXmlDocument.LoadXml(input.ReadString());
			return skinXmlDocument;
		}
		existingInstance.LoadXml(input.ReadString());
		return existingInstance;
	}
}
