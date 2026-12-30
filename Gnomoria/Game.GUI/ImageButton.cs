using System;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class ImageButton : Button
{
	private Glyph mPressedGlyph;

	public Glyph PressedGlyph
	{
		get
		{
			return mPressedGlyph;
		}
		set
		{
			mPressedGlyph = value;
		}
	}

	public ImageButton(Manager manager)
		: base(manager)
	{
	}

	protected internal override void InitSkin()
	{
		if (Manager != null && Manager.Skin != null && Manager.Skin.Controls != null)
		{
			SkinControl skinControl = Manager.Skin.Controls["ImageButton"];
			if (skinControl != null)
			{
				Skin = new SkinControl(skinControl);
			}
			else
			{
				Skin = new SkinControl(Manager.Skin.Controls["Control"]);
			}
			return;
		}
		throw new Exception("Control skin cannot be initialized. No skin loaded.");
	}

	protected override void DrawControl(Renderer renderer, Rectangle rect, GameTime gameTime)
	{
		SkinLayer skinLayer = Skin.Layers["Control"];
		if (ControlState == ControlState.Pressed)
		{
			if (PressedGlyph != null)
			{
				Margins contentMargins = skinLayer.ContentMargins;
				renderer.DrawGlyph(rect: new Rectangle(rect.Left + contentMargins.Left, rect.Top + contentMargins.Top, rect.Width - contentMargins.Horizontal, rect.Height - contentMargins.Vertical), glyph: PressedGlyph);
			}
		}
		else if (base.Glyph != null)
		{
			Margins contentMargins = skinLayer.ContentMargins;
			renderer.DrawGlyph(rect: new Rectangle(rect.Left + contentMargins.Left, rect.Top + contentMargins.Top, rect.Width - contentMargins.Horizontal, rect.Height - contentMargins.Vertical), glyph: base.Glyph);
		}
	}
}
