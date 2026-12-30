using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class HelpTopic
{
	public string Title;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "Item")]
	public HelpBodyItem[] BodyItems;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "Topic")]
	public HelpTopic[] Topics;
}
