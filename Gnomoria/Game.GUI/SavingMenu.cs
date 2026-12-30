using System;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class SavingMenu : Panel
{
	private Panel mControlsPanel;

	public SavingMenu(Manager manager)
		: base(manager)
	{
		Init();
		Width = Manager.ScreenWidth;
		Height = Manager.ScreenHeight;
		Anchor = Anchors.All;
		Color = Color.Transparent;
		GnomanEmpire.Instance.World.Paused.Value = true;
		mControlsPanel = new Panel(Manager);
		mControlsPanel.Init();
		mControlsPanel.Anchor = Anchors.None;
		mControlsPanel.Color = Color.Transparent;
		mControlsPanel.Passive = true;
		mControlsPanel.CanFocus = false;
		Add(mControlsPanel);
		Label label = new Label(Manager);
		label.Init();
		label.Width = 200;
		label.Text = "Saving";
		label.Alignment = Alignment.MiddleCenter;
		mControlsPanel.Add(label);
		ProgressBar progressBar = new ProgressBar(Manager);
		progressBar.Init();
		progressBar.Width = 200;
		progressBar.Mode = ProgressBarMode.Infinite;
		progressBar.Top = label.Top + label.Height + label.Margins.Bottom + progressBar.Margins.Top;
		mControlsPanel.Add(progressBar);
		mControlsPanel.Width = 200;
		mControlsPanel.Height = progressBar.Top + progressBar.Height;
		Center();
		GnomanEmpire.Instance.GuiManager.Add(this);
		GnomanEmpire.Instance.Graphics.DeviceReset += Graphics_DeviceReset;
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing)
		{
			GnomanEmpire.Instance.Graphics.DeviceReset -= Graphics_DeviceReset;
			mControlsPanel = null;
		}
	}

	private void Center()
	{
		Width = Manager.ScreenWidth;
		Height = Manager.ScreenHeight;
		mControlsPanel.Left = (Width - mControlsPanel.Width) / 2;
		mControlsPanel.Top = (Height - mControlsPanel.Height) / 2;
	}

	private void Graphics_DeviceReset(object sender, System.EventArgs e)
	{
		Center();
	}
}
