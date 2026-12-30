using System;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Game.GUI;

public class PreviewGameWindow : Panel
{
	private CreateWorldOptions mWorldOptions;

	public PreviewGameWindow(Manager manager, CreateWorldOptions worldOptions)
		: base(manager)
	{
		Init();
		Width = Manager.ScreenWidth;
		Height = Manager.ScreenHeight;
		Color = Color.Transparent;
		Label label = new Label(Manager);
		label.Left = label.Margins.Left;
		label.Top = ClientHeight - ClientMargins.Bottom - label.Height - label.Margins.Bottom;
		label.Text = "Press Escape to exit preview";
		label.Width = 400;
		Add(label);
		mWorldOptions = worldOptions;
		GnomanEmpire.Instance.GuiManager.Add(this);
		GnomanEmpire.Instance.Graphics.DeviceReset += Graphics_DeviceReset;
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing)
		{
			GnomanEmpire.Instance.Graphics.DeviceReset -= Graphics_DeviceReset;
		}
	}

	protected internal override void Update(GameTime gameTime)
	{
		base.Update(gameTime);
		if (GnomanEmpire.Instance.InputManager.IsDown(Keys.Escape))
		{
			GnomanEmpire.Instance.GuiManager.MenuStack.PopWindow();
		}
	}

	private void Graphics_DeviceReset(object sender, System.EventArgs e)
	{
		Width = Manager.ScreenWidth;
		Height = Manager.ScreenHeight;
	}
}
