using Microsoft.Xna.Framework.Content;

namespace Game.GUI.Controls;

public class LayoutReader : ContentTypeReader<LayoutXmlDocument>
{
	protected override LayoutXmlDocument Read(ContentReader input, LayoutXmlDocument existingInstance)
	{
		if (existingInstance == null)
		{
			LayoutXmlDocument layoutXmlDocument = new LayoutXmlDocument();
			layoutXmlDocument.LoadXml(input.ReadString());
			return layoutXmlDocument;
		}
		existingInstance.LoadXml(input.ReadString());
		return existingInstance;
	}
}
