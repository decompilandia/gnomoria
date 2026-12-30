using System.Collections.Generic;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class SFXEventDef
{
	public string ID;

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "Intro")]
	public List<string> IntroList = new List<string>();

	[ContentSerializer(Optional = true)]
	public string Loop = null;

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "Shuffle")]
	public List<string> ShuffeList = new List<string>();
}
