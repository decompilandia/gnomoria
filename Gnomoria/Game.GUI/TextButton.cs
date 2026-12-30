using System;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game.GUI;

public class TextButton : Button
{
	private Alignment mAlignment = Alignment.MiddleCenter;

	public virtual Alignment Alignment
	{
		get
		{
			return mAlignment;
		}
		set
		{
			mAlignment = value;
		}
	}

	public TextButton(Manager manager)
		: base(manager)
	{
	}

	protected internal override void InitSkin()
	{
		if (Manager != null && Manager.Skin != null && Manager.Skin.Controls != null)
		{
			SkinControl skinControl = Manager.Skin.Controls["TextButton"];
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
		SkinLayer skinLayer = new SkinLayer(Skin.Layers["Control"]);
		SpriteFont spriteFont = ((skinLayer.Text != null && skinLayer.Text.Font != null) ? skinLayer.Text.Font.Resource : null);
		Color white = Color.White;
		int ox = 0;
		int oy = 0;
		if (ControlState == ControlState.Pressed)
		{
			if (skinLayer.Text != null)
			{
				white = skinLayer.Text.Colors.Pressed;
			}
			ox = 1;
			oy = 1;
		}
		skinLayer.Text.Alignment = mAlignment;
		renderer.DrawString(this, skinLayer, Text, rect, margins: true, ox, oy);
	}
}
