using Microsoft.Xna.Framework;

namespace Game.GUI.Controls;

public class Label : Control
{
	private Alignment alignment = Alignment.MiddleLeft;

	private bool ellipsis = true;

	public virtual Alignment Alignment
	{
		get
		{
			return alignment;
		}
		set
		{
			alignment = value;
		}
	}

	public virtual bool Ellipsis
	{
		get
		{
			return ellipsis;
		}
		set
		{
			ellipsis = value;
		}
	}

	public Label(Manager manager)
		: base(manager)
	{
		CanFocus = false;
		Passive = true;
		Width = 64;
		Height = 26;
	}

	public override void Init()
	{
		base.Init();
	}

	protected override void DrawControl(Renderer renderer, Rectangle rect, GameTime gameTime)
	{
		SkinLayer skinLayer = new SkinLayer(Skin.Layers[0]);
		skinLayer.Text.Alignment = alignment;
		renderer.DrawString(this, skinLayer, Text, rect, margins: true, 0, 0, ellipsis);
	}
}
