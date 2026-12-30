namespace Game.GUI.Controls;

public class SkinCursor : SkinBase
{
	public Cursor Resource = null;

	public string Asset = null;

	public string Addon = null;

	public SkinCursor()
	{
	}

	public SkinCursor(SkinCursor source)
		: base(source)
	{
		Resource = source.Resource;
		Asset = source.Asset;
	}
}
