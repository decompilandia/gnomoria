using System.Collections.Generic;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class TabbedWindow : Window
{
	protected TabControl mTabControl;

	private List<TabbedWindowPanel> mPanels;

	public TabbedWindow(Manager manager)
		: base(manager)
	{
		Init();
		MaximumHeight = manager.TargetHeight;
		MaximumWidth = manager.TargetWidth;
		Shadow = false;
		Icon = null;
		Button button = new Button(Manager);
		button.Init();
		button.Anchor = Anchors.Left | Anchors.Bottom;
		button.Left = button.Margins.Left;
		button.Top = ClientHeight - button.Height - button.Margins.Bottom;
#if ANDROID
		button.Width = 120;
		button.Height = 40;
		button.Margins = new Margins(6, 4, 6, 6);
		button.Left = button.Margins.Left;
		button.Top = ClientHeight - button.Height - button.Margins.Bottom;
#endif
		button.Click += delegate
		{
			GnomanEmpire.Instance.GuiManager.HUD.PopActiveWindow();
		};
		button.Text = "Back";
		Add(button);
		mTabControl = new TabControl(Manager);
		mTabControl.Init();
		mTabControl.Anchor = Anchors.All;
		mTabControl.Left = mTabControl.Margins.Left;
		mTabControl.Top = mTabControl.Margins.Top;
		mTabControl.Width = ClientWidth - mTabControl.Margins.Horizontal;
		mTabControl.Height = ClientHeight - mTabControl.Margins.Vertical - button.Height - button.Margins.Top;
		mTabControl.PageChanged += PageChanged;
		Add(mTabControl);
		mPanels = new List<TabbedWindowPanel>();
		GnomanEmpire.Instance.GuiManager.Add(this);
	}

	public void OnActivate()
	{
		if (mTabControl.SelectedIndex < mPanels.Count)
		{
			mPanels[mTabControl.SelectedIndex].OnActivate();
#if ANDROID
			MobileLayout.Reflow(mPanels[mTabControl.SelectedIndex]);
#endif
		}
	}

	private void PageChanged(object sender, EventArgs e)
	{
		if (mTabControl.SelectedIndex < mPanels.Count)
		{
			mPanels[mTabControl.SelectedIndex].OnActivate();
#if ANDROID
			MobileLayout.Reflow(mPanels[mTabControl.SelectedIndex]);
#endif
		}
	}

	protected void AddPage(string name, TabbedWindowPanel panel)
	{
		TabPage tabPage = mTabControl.AddPage(name);
		SetupTabPanel(ref panel);
		panel.SetupPanel();
#if ANDROID
		tabPage.Add(panel);
		MobileLayout.Reflow(panel);
#else
		tabPage.Add(panel);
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
}
