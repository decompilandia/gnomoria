using Microsoft.Xna.Framework.Graphics;

namespace Game.GUI.Controls;

public class SkinFont : SkinBase
{
	public SpriteFont Resource = null;

	public string Asset = null;

	public string Addon = null;

	public int Height
	{
		get
		{
			if (Resource != null)
			{
				return (int)Resource.MeasureString("AaYy").Y;
			}
			return 0;
		}
	}

	public SkinFont()
	{
	}

	public SkinFont(SkinFont source)
		: base(source)
	{
		if (source != null)
		{
			Resource = source.Resource;
			Asset = source.Asset;
		}
	}
}
