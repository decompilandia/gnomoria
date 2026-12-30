using System;
using System.Collections.Generic;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game.GUI;

public class MultilineLabel : Label
{
	private List<string> textLines;

	private int fullHeight;

	public int FullHeight => fullHeight;

	public MultilineLabel(Manager manager)
		: base(manager)
	{
		textLines = new List<string>();
		base.TextChanged += WrapText;
		base.Resize += ResizeControl;
	}

	protected void ResizeControl(object sender, ResizeEventArgs e)
	{
		if (e.OldWidth != e.Width)
		{
			WrapText();
		}
	}

	protected void WrapText(object sender, Game.GUI.Controls.EventArgs e)
	{
		WrapText();
	}

	protected void WrapText()
	{
		SpriteFont resource = Skin.Layers[0].Text.Font.Resource;
		textLines = TextBox.WrapText(Text, ClientWidth, resource);
		fullHeight = textLines.Count * resource.LineSpacing + 4;
		Height = fullHeight;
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

	protected override void DrawControl(Renderer renderer, Rectangle rect, GameTime gameTime)
	{
		SkinLayer skinLayer = new SkinLayer(Skin.Layers[0]);
		skinLayer.Text.Alignment = Alignment;
		SpriteFont resource = skinLayer.Text.Font.Resource;
		int num = 0;
		foreach (string textLine in textLines)
		{
			renderer.DrawString(this, skinLayer, textLine, rect, margins: true, 0, num, ellipsis: false);
			num += resource.LineSpacing;
			if (num > Height)
			{
				break;
			}
		}
	}
}
