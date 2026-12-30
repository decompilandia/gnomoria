using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game.GUI.Controls;

public class GroupBox : Container
{
	private GroupBoxType type = GroupBoxType.Normal;

	public virtual GroupBoxType Type
	{
		get
		{
			return type;
		}
		set
		{
			type = value;
			Invalidate();
		}
	}

	public GroupBox(Manager manager)
		: base(manager)
	{
		CheckLayer(Skin, "Control");
		CheckLayer(Skin, "Flat");
		CanFocus = false;
		Passive = true;
		Width = 64;
		Height = 64;
		BackColor = Color.Transparent;
	}

	public override void Init()
	{
		base.Init();
	}

	protected override void DrawControl(Renderer renderer, Rectangle rect, GameTime gameTime)
	{
		SkinLayer skinLayer = ((type == GroupBoxType.Normal) ? Skin.Layers["Control"] : Skin.Layers["Flat"]);
		SpriteFont spriteFont = ((skinLayer.Text != null && skinLayer.Text.Font != null) ? skinLayer.Text.Font.Resource : null);
		Color color = ((skinLayer.Text != null) ? skinLayer.Text.Colors.Enabled : Color.White);
		Point point = new Point(skinLayer.Text.OffsetX, skinLayer.Text.OffsetY);
		Vector2 vector = spriteFont.MeasureString(Text);
		vector.Y = spriteFont.LineSpacing;
		Rectangle rect2 = new Rectangle(rect.Left, rect.Top + (int)(vector.Y / 2f), rect.Width, rect.Height - (int)(vector.Y / 2f));
		renderer.DrawLayer(this, skinLayer, rect2);
		if (spriteFont != null && Text != null && Text != "")
		{
			renderer.DrawLayer(rect: new Rectangle(rect2.Left + point.X, rect2.Top - (int)(vector.Y / 2f) + point.Y, (int)vector.X + skinLayer.ContentMargins.Horizontal, (int)vector.Y), layer: Manager.Skin.Controls["Control"].Layers[0], color: new Color(64, 64, 64), index: 0);
			renderer.DrawString(this, skinLayer, Text, new Rectangle(rect2.Left, rect2.Top - (int)(vector.Y / 2f), (int)vector.X, (int)vector.Y), margins: true, 0, 0, ellipsis: false);
		}
	}
}
