using System;
using System.Collections.Generic;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class OptionsMenu : Panel
{
	protected TabControl mTabControl;

	private List<TabbedWindowPanel> mPanels;

#if ANDROID
	private Button mMobileBackButton;
#endif

	public OptionsMenu(Manager manager)
		: base(manager)
	{
		Init();
		Width = Manager.TargetWidth;
		Height = Manager.TargetHeight;
		Color = Color.Transparent;
		mTabControl = new TabControl(Manager);
		mTabControl.Init();
		mTabControl.Width = 480;
		mTabControl.Height = 360;
		mTabControl.PageChanged += PageChanged;
		Add(mTabControl);
		mPanels = new List<TabbedWindowPanel>();
		GnomanEmpire.Instance.GuiManager.Add(this);
#if ANDROID
		mMobileBackButton = new Button(Manager);
		mMobileBackButton.Init();
		mMobileBackButton.Text = "Back";
		mMobileBackButton.Click += delegate
		{
			GnomanEmpire.Instance.GuiManager.MenuStack.PopWindow();
		};
		Add(mMobileBackButton);
#endif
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
#if ANDROID
		MobileLayout.HideBackButtons(panel);
		MobileLayout.FitChildren(panel);
#endif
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
#if ANDROID
		panel.HorizontalScrollBarEnabled = false;
#endif
	}

	private void CenterPanel()
	{
#if ANDROID
		int width = Math.Min(ClientWidth - 8, 560);
		width = Math.Max(220, width);
		mTabControl.Width = width;
		int backHeight = 40;
		int bottomReserve = backHeight + 14;
		mTabControl.Height = Math.Min(560, Math.Max(180, ClientHeight - bottomReserve - 4));
		mTabControl.Left = (ClientWidth - mTabControl.Width) / 2;
		mTabControl.Top = 4;
		mTabControl.RefreshMobileLayout();
		if (mMobileBackButton != null)
		{
			mMobileBackButton.Anchor = Anchors.Top | Anchors.Left;
			mMobileBackButton.Width = Math.Min(width, 280);
			mMobileBackButton.Height = backHeight;
			mMobileBackButton.Left = (ClientWidth - mMobileBackButton.Width) / 2;
			mMobileBackButton.Top = ClientHeight - backHeight - 4;
		}
		foreach (TabbedWindowPanel panel in mPanels)
		{
			panel.Width = mTabControl.ClientWidth - panel.Margins.Horizontal;
			panel.Height = mTabControl.ClientHeight - panel.Margins.Vertical;
		}
#else
		mTabControl.Left = (Width - mTabControl.Width) / 2;
		mTabControl.Top = (Height - mTabControl.Height) / 2;
#endif
	}

	private void Graphics_DeviceReset(object sender, System.EventArgs e)
	{
		Width = Manager.ScreenWidth;
		Height = Manager.ScreenHeight;
		CenterPanel();
#if ANDROID
		foreach (TabbedWindowPanel panel in mPanels)
		{
			MobileLayout.Reflow(panel);
		}
#endif
	}
}
