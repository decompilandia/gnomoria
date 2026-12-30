using System;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class BorderedPanel : Panel
{
	public BorderedPanel(Manager manager)
		: base(manager)
	{
	}

	protected internal override void InitSkin()
	{
		if (Manager != null && Manager.Skin != null && Manager.Skin.Controls != null)
		{
			SkinControl skinControl = Manager.Skin.Controls["BorderedPanel"];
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
		base.DrawControl(renderer, rect, gameTime);
	}
}
