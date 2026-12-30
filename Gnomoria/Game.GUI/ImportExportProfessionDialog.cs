using System;
using System.Collections.Generic;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class ImportExportProfessionDialog : Panel
{
	protected TabControl mTabControl;

	private List<TabbedWindowPanel> mPanels;

	public ImportExportProfessionDialog(Manager manager)
		: base(manager)
	{
		Init();
		Width = Manager.ScreenWidth;
		Height = Manager.ScreenHeight;
		Color = Color.Transparent;
		mTabControl = new TabControl(Manager);
		mTabControl.Init();
		mTabControl.Width = 480;
		mTabControl.Height = 200;
		mTabControl.PageChanged += PageChanged;
		Add(mTabControl);
		mPanels = new List<TabbedWindowPanel>();
		GnomanEmpire.Instance.GuiManager.Add(this);
		CenterPanel();
		GnomanEmpire.Instance.Graphics.DeviceReset += Graphics_DeviceReset;
		AddPage("Import", new ImportProfessionDialog(Manager));
		AddPage("Export", new ExportProfessionDialog(Manager));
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
#if ANDROID
		MobileLayout.Reflow(panel);
#endif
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
#if ANDROID
		panel.HorizontalScrollBarEnabled = false;
#endif
	}

	private void CenterPanel()
	{
#if ANDROID
		int width = Math.Min(ClientWidth - 8, 520);
		width = Math.Max(220, width);
		mTabControl.Width = width;
		mTabControl.Height = Math.Max(180, ClientHeight - 12);
		mTabControl.Left = (ClientWidth - width) / 2;
		mTabControl.Top = 4;
		mTabControl.RefreshMobileLayout();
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
