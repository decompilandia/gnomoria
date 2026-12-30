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
		mControlPanel.Left = (Width - mControlPanel.Width) / 2;
		mControlPanel.Top = (Height - mControlPanel.Height) / 2;
	}
}
