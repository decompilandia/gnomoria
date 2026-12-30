using Microsoft.Xna.Framework.Graphics;

namespace Game.GUI.Controls;

public class SkinImage : SkinBase
{
	public Texture2D Resource = null;

	public string Asset = null;

	public string Addon = null;

	public SkinImage()
	{
	}

	public SkinImage(SkinImage source)
		: base(source)
	{
		Resource = source.Resource;
		Asset = source.Asset;
	}
}
