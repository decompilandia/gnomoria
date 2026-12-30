using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game.GUI.Controls;

public class GroupPanel : Container
{
	public GroupPanel(Manager manager)
		: base(manager)
	{
		CanFocus = false;
		Passive = true;
		Width = 64;
		Height = 64;
	}

	public override void Init()
	{
		base.Init();
	}

	protected override void DrawControl(Renderer renderer, Rectangle rect, GameTime gameTime)
	{
		SkinLayer skinLayer = Skin.Layers["Control"];
		SpriteFont spriteFont = ((skinLayer.Text != null && skinLayer.Text.Font != null) ? skinLayer.Text.Font.Resource : null);
		Color color = ((skinLayer.Text != null) ? skinLayer.Text.Colors.Enabled : Color.White);
		Point point = new Point(skinLayer.Text.OffsetX, skinLayer.Text.OffsetY);
		renderer.DrawLayer(this, skinLayer, rect);
		if (spriteFont != null && Text != null && Text != "")
		{
			renderer.DrawString(this, skinLayer, Text, new Rectangle(rect.Left, rect.Top + skinLayer.ContentMargins.Top, rect.Width, Skin.ClientMargins.Top - skinLayer.ContentMargins.Horizontal), margins: false, point.X, point.Y, ellipsis: false);
		}
	}
}
