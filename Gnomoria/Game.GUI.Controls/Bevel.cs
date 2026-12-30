using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game.GUI.Controls;

public class Bevel : Control
{
	private BevelBorder border = BevelBorder.All;

	private BevelStyle style = BevelStyle.Etched;

	public BevelBorder Border
	{
		get
		{
			return border;
		}
		set
		{
			if (border != value)
			{
				border = value;
				if (!Suspended)
				{
					OnBorderChanged(new EventArgs());
				}
			}
		}
	}

	public BevelStyle Style
	{
		get
		{
			return style;
		}
		set
		{
			if (style != value)
			{
				style = value;
				if (!Suspended)
				{
					OnStyleChanged(new EventArgs());
				}
			}
		}
	}

	public event EventHandler BorderChanged;

	public event EventHandler StyleChanged;

	public Bevel(Manager manager)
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

	protected internal override void InitSkin()
	{
		base.InitSkin();
	}

	protected override void DrawControl(Renderer renderer, Rectangle rect, GameTime gameTime)
	{
		if (Border != 0 && Style != 0)
		{
			if (Border != BevelBorder.All)
			{
				DrawPart(renderer, rect, Border, Style, all: false);
				return;
			}
			DrawPart(renderer, rect, BevelBorder.Left, Style, all: true);
			DrawPart(renderer, rect, BevelBorder.Top, Style, all: true);
			DrawPart(renderer, rect, BevelBorder.Right, Style, all: true);
			DrawPart(renderer, rect, BevelBorder.Bottom, Style, all: true);
		}
	}

	private void DrawPart(Renderer renderer, Rectangle rect, BevelBorder pos, BevelStyle style, bool all)
	{
		SkinLayer skinLayer = Skin.Layers["Control"];
		Color color = Utilities.ParseColor(skinLayer.Attributes["LightColor"].Value);
		Color color2 = Utilities.ParseColor(skinLayer.Attributes["DarkColor"].Value);
		Color color3 = Utilities.ParseColor(skinLayer.Attributes["FlatColor"].Value);
		if (Color != Control.UndefinedColor)
		{
			color3 = Color;
		}
		Texture2D resource = Skin.Layers["Control"].Image.Resource;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int x = 0;
		int y = 0;
		int num5 = 0;
		int num6 = 0;
		if (style == BevelStyle.Bumped || style == BevelStyle.Etched)
		{
			if (all && (pos == BevelBorder.Top || pos == BevelBorder.Bottom))
			{
				rect = new Rectangle(rect.Left + 1, rect.Top, rect.Width - 2, rect.Height);
			}
			else if (all && pos == BevelBorder.Left)
			{
				rect = new Rectangle(rect.Left, rect.Top, rect.Width, rect.Height - 1);
			}
			switch (pos)
			{
			case BevelBorder.Left:
				num = rect.Left;
				num2 = rect.Top;
				num3 = 1;
				num4 = rect.Height;
				x = num + 1;
				y = num2;
				num5 = num3;
				num6 = num4;
				break;
			case BevelBorder.Top:
				num = rect.Left;
				num2 = rect.Top;
				num3 = rect.Width;
				num4 = 1;
				x = num;
				y = num2 + 1;
				num5 = num3;
				num6 = num4;
				break;
			case BevelBorder.Right:
				num = rect.Left + rect.Width - 2;
				num2 = rect.Top;
				num3 = 1;
				num4 = rect.Height;
				x = num + 1;
				y = num2;
				num5 = num3;
				num6 = num4;
				break;
			case BevelBorder.Bottom:
				num = rect.Left;
				num2 = rect.Top + rect.Height - 2;
				num3 = rect.Width;
				num4 = 1;
				x = num;
				y = num2 + 1;
				num5 = num3;
				num6 = num4;
				break;
			}
		}
		else
		{
			switch (pos)
			{
			case BevelBorder.Left:
				num = rect.Left;
				num2 = rect.Top;
				num3 = 1;
				num4 = rect.Height;
				break;
			case BevelBorder.Top:
				num = rect.Left;
				num2 = rect.Top;
				num3 = rect.Width;
				num4 = 1;
				break;
			case BevelBorder.Right:
				num = rect.Left + rect.Width - 1;
				num2 = rect.Top;
				num3 = 1;
				num4 = rect.Height;
				break;
			case BevelBorder.Bottom:
				num = rect.Left;
				num2 = rect.Top + rect.Height - 1;
				num3 = rect.Width;
				num4 = 1;
				break;
			}
		}
		switch (Style)
		{
		case BevelStyle.Bumped:
			renderer.Draw(resource, new Rectangle(num, num2, num3, num4), color);
			renderer.Draw(resource, new Rectangle(x, y, num5, num6), color2);
			break;
		case BevelStyle.Etched:
			renderer.Draw(resource, new Rectangle(num, num2, num3, num4), color2);
			renderer.Draw(resource, new Rectangle(x, y, num5, num6), color);
			break;
		case BevelStyle.Raised:
		{
			Color color4 = color;
			color4 = ((pos != BevelBorder.Left && pos != BevelBorder.Top) ? color2 : color);
			renderer.Draw(resource, new Rectangle(num, num2, num3, num4), color4);
			break;
		}
		case BevelStyle.Lowered:
		{
			Color color4 = color;
			color4 = ((pos != BevelBorder.Left && pos != BevelBorder.Top) ? color : color2);
			renderer.Draw(resource, new Rectangle(num, num2, num3, num4), color4);
			break;
		}
		default:
			renderer.Draw(resource, new Rectangle(num, num2, num3, num4), color3);
			break;
		}
	}

	protected virtual void OnBorderChanged(EventArgs e)
	{
		if (this.BorderChanged != null)
		{
			this.BorderChanged(this, e);
		}
	}

	protected virtual void OnStyleChanged(EventArgs e)
	{
		if (this.StyleChanged != null)
		{
			this.StyleChanged(this, e);
		}
	}
}
