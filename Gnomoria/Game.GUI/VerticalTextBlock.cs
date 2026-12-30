using System;
using System.Text;
using Game.GUI.Controls;

namespace Game.GUI;

public class VerticalTextBlock : Label
{
	public override string Text
	{
		get
		{
			return base.Text;
		}
		set
		{
			StringBuilder stringBuilder = new StringBuilder(value.Length * 2);
			foreach (char c in value)
			{
				stringBuilder.AppendFormat("{0}\n", c);
			}
			base.Text = stringBuilder.ToString();
		}
	}

	public VerticalTextBlock(Manager manager)
		: base(manager)
	{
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
}
