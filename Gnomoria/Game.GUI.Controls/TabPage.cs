using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game.GUI.Controls;

public class TabPage : Control
{
	private Rectangle headerRect = Rectangle.Empty;

	protected internal Rectangle HeaderRect => headerRect;

	public TabPage(Manager manager)
		: base(manager)
	{
		Color = Color.Transparent;
		Passive = true;
		CanFocus = false;
	}

	protected internal void CalcRect(Rectangle prev, SpriteFont font, Margins margins, Point offset, bool first)
	{
		int num = (int)Math.Ceiling(font.MeasureString(Text).X) + margins.Horizontal;
		if (first)
		{
			offset.X = 0;
		}
		headerRect = new Rectangle(prev.Right + offset.X, prev.Top, num, prev.Height);
	}

#if ANDROID
	protected internal void SetHeaderRect(Rectangle rect)
	{
		headerRect = rect;
	}
#endif
}
