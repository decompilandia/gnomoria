using Microsoft.Xna.Framework;

namespace Game.GUI.Controls;

public class ClipBox : Control
{
	public ClipBox(Manager manager)
		: base(manager)
	{
		Color = Color.Transparent;
		BackColor = Color.Transparent;
		CanFocus = false;
		Passive = true;
	}

	protected override void DrawControl(Renderer renderer, Rectangle rect, GameTime gameTime)
	{
		base.DrawControl(renderer, rect, gameTime);
	}

	protected override void OnMouseWheel(MouseEventArgs e)
	{
		base.OnMouseWheel(e);
		if (Parent != null)
		{
			Parent.SendMessage(Message.MouseWheel, e);
		}
	}
}
