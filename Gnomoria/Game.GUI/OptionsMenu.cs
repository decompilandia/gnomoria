using System;
using System.Collections.Generic;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class OptionsMenu : Panel
{
	protected TabControl mTabControl;

	private List<TabbedWindowPanel> mPanels;

	public OptionsMenu(Manager manager)
		: base(manager)
	{
		Init();
		Width = Manager.ScreenWidth;
		Height = Manager.ScreenHeight;
		Color = Color.Transparent;
		mTabControl = new TabControl(Manager);
		mTabControl.Init();
		mTabControl.Width = 480;
		mTabControl.Height = 360;
		mTabControl.PageChanged += PageChanged;
		Add(mTabControl);
		mPanels = new List<TabbedWindowPanel>();
		GnomanEmpire.Instance.GuiManager.Add(this);
		CenterPanel();
		GnomanEmpire.Instance.Graphics.DeviceReset += Graphics_DeviceReset;
		AddPage("Video", new DisplayOptions(Manager));
		AddPage("Audio", new AudioOptions(Manager));
		AddPage("Gameplay", new GameplayOptions(Manager));
		AddPage("Controls", new ControlOptions(Manager));
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing)
		{
			GnomanEmpire.Instance.Graphics.DeviceReset -= Graphics_DeviceReset;
			mTabControl = null;
			mPanels.Clear();
		}
	}

	private void PageChanged(object sender, Game.GUI.Controls.EventArgs e)
	{
		if (mTabControl.SelectedIndex < mPanels.Count)
		{
			mPanels[mTabControl.SelectedIndex].OnActivate();
		}
	}

	protected void AddPage(string name, TabbedWindowPanel panel)
	{
		TabPage tabPage = mTabControl.AddPage(name);
		SetupTabPanel(ref panel);
		tabPage.Add(panel);
		panel.SetupPanel();
		mPanels.Add(panel);
	}

	protected TabbedWindowPanel CreateTabPanel()
	{
		TabbedWindowPanel panel = new TabbedWindowPanel(Manager);
		SetupTabPanel(ref panel);
		return panel;
	}

	protected void SetupTabPanel(ref TabbedWindowPanel panel)
	{
		panel.Init();
		panel.AutoScroll = true;
		panel.Passive = false;
		panel.CanFocus = true;
		panel.Top = panel.Margins.Top;
		panel.Left = panel.Margins.Left;
		panel.Width = mTabControl.ClientWidth - panel.Margins.Horizontal;
		panel.Height = mTabControl.ClientHeight - panel.Margins.Vertical;
		panel.Anchor = Anchors.All;
		panel.Color = Color.Transparent;
	}

	private void CenterPanel()
	{
		mTabControl.Left = (Width - mTabControl.Width) / 2;
		mTabControl.Top = (Height - mTabControl.Height) / 2;
#if ANDROID
		mTabControl.Width = Math.Min(480, ClientWidth);
		mTabControl.Height = Math.Min(360, ClientHeight);
		mTabControl.Left = (ClientWidth - mTabControl.Width) / 2;
		mTabControl.Top = (ClientHeight - mTabControl.Height) / 2;
#endif
	}

	private void Graphics_DeviceReset(object sender, System.EventArgs e)
	{
		Width = Manager.ScreenWidth;
		Height = Manager.ScreenHeight;
		CenterPanel();
	}
}
