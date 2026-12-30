using System;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class FpsDisplay : Label
{
	public FpsDisplay(Manager manager)
		: base(manager)
	{
		Text = "FPS: -";
	}

	protected internal override void InitSkin()
	{
		if (Manager != null && Manager.Skin != null && Manager.Skin.Controls != null)
		{
			SkinControl skinControl = Manager.Skin.Controls["Label"];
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

	protected internal override void Update(GameTime gameTime)
	{
		base.Update(gameTime);
		Text = $"FPS: {GnomanEmpire.Instance.SampledFPS}";
	}
}
