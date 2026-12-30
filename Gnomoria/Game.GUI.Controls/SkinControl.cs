namespace Game.GUI.Controls;

public class SkinControl : SkinBase
{
	public string Inherits = null;

	public Size DefaultSize;

	public int ResizerSize;

	public Size MinimumSize;

	public Margins OriginMargins;

	public Margins ClientMargins;

	public SkinList<SkinLayer> Layers = new SkinList<SkinLayer>();

	public SkinList<SkinAttribute> Attributes = new SkinList<SkinAttribute>();

	public SkinControl()
	{
	}

	public SkinControl(SkinControl source)
		: base(source)
	{
		Inherits = source.Inherits;
		DefaultSize = source.DefaultSize;
		MinimumSize = source.MinimumSize;
		OriginMargins = source.OriginMargins;
		ClientMargins = source.ClientMargins;
		ResizerSize = source.ResizerSize;
		Layers = new SkinList<SkinLayer>(source.Layers);
		Attributes = new SkinList<SkinAttribute>(source.Attributes);
	}
}
