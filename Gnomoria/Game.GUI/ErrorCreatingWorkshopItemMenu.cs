using System;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class ErrorCreatingWorkshopItemMenu : Panel
{
	private Panel mControlPanel;

	public ErrorCreatingWorkshopItemMenu(Manager manager, string error)
		: base(manager)
	{
		Init();
		Width = Manager.ScreenWidth;
		Height = Manager.ScreenHeight;
		Color = Color.Transparent;
		mControlPanel = new RaisedPanel(Manager);
		mControlPanel.Width = 400;
		mControlPanel.Height = 0;
		Add(mControlPanel);
		Label label = new Label(Manager);
		label.Init();
		label.Top = label.Margins.Top;
		label.Left = label.Margins.Left;
		label.Text = error;
		label.Width = mControlPanel.ClientWidth - label.Margins.Horizontal;
		label.Alignment = Alignment.MiddleCenter;
		mControlPanel.Add(label);
		Button button = new Button(Manager);
		button.Top = label.Top + label.Height + label.Margins.Bottom + button.Margins.Top;
		button.Left = mControlPanel.ClientWidth / 2 - button.Width / 2;
		button.Text = "Ok";
		button.Click += delegate
		{
			GnomanEmpire.Instance.GuiManager.MenuStack.PopWindow();
		};
		mControlPanel.Add(button);
		mControlPanel.Height = button.Top + button.Height + button.Margins.Bottom + mControlPanel.ClientMargins.Vertical;
		GnomanEmpire.Instance.GuiManager.Add(this);
		CenterPanel();
	}

	private void CenterPanel()
	{
#if ANDROID
		int width = Math.Min(Manager.TargetWidth - 8, 420);
		int height = Math.Min(Manager.TargetHeight - 12, Math.Max(mControlPanel.Height, 132));
		mControlPanel.Width = width;
		mControlPanel.Height = height;
		mControlPanel.Left = (Manager.TargetWidth - width) / 2;
		mControlPanel.Top = (Manager.TargetHeight - height) / 2;
		mControlPanel.AutoScroll = true;
		mControlPanel.HorizontalScrollBarEnabled = false;
		MobileLayout.Reflow(mControlPanel);
#else
		mControlPanel.Left = (Width - mControlPanel.Width) / 2;
		mControlPanel.Top = (Height - mControlPanel.Height) / 2;
#endif
	}
}
