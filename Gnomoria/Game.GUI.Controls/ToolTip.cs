using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Game.GUI.Controls;

public class ToolTip : Control
{
	public override bool Visible
	{
		set
		{
			if (value && Text != null && Text != "" && Skin != null && Skin.Layers[0] != null)
			{
				Vector2 vector = Skin.Layers[0].Text.Font.Resource.MeasureString(Text);
				Width = (int)vector.X + Skin.Layers[0].ContentMargins.Horizontal;
				Height = (int)vector.Y + Skin.Layers[0].ContentMargins.Vertical;
				Left = Mouse.GetState().X;
				Top = Mouse.GetState().Y + 24;
				#if ANDROID
				MouseState mouse = XnaInput.MouseHelper.AndroidState;
				Left = (int)(mouse.X / Manager.Input.InputOffset.RatioX);
							Top = (int)(mouse.Y / Manager.Input.InputOffset.RatioY) + 24;
				#endif
				if (Left + Width > Manager.ScreenWidth)
				{
					Left = (int)MathHelper.Max(Manager.ScreenWidth - Width - Margins.Right, 0f);
				}
				if (Top + Height > Manager.ScreenHeight)
				{
					Top = (int)MathHelper.Max(Manager.ScreenHeight - Height - Margins.Bottom - 48, 0f);
				}
				base.Visible = value;
			}
			else
			{
				base.Visible = false;
			}
		}
	}

	public ToolTip(Manager manager)
		: base(manager)
	{
		Text = "";
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
	}

	public override void Init()
	{
		base.Init();
		CanFocus = false;
		Passive = true;
		StayOnTop = true;
	}

	protected internal override void InitSkin()
	{
		base.InitSkin();
		Skin = Manager.Skin.Controls["ToolTip"];
	}

	protected override void DrawControl(Renderer renderer, Rectangle rect, GameTime gameTime)
	{
		renderer.DrawLayer(this, Skin.Layers[0], rect);
		renderer.DrawString(this, Skin.Layers[0], Text, rect, margins: true);
	}
}
