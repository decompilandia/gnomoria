namespace Game.GUI.Controls;

public class SkinAttribute : SkinBase
{
	public string Value;

	public SkinAttribute()
	{
	}

	public SkinAttribute(SkinAttribute source)
		: base(source)
	{
		Value = source.Value;
	}
}
