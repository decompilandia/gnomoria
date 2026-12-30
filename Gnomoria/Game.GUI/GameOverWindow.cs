using Game.GUI.Controls;

namespace Game.GUI;

public class GameOverWindow : Window
{
	public GameOverWindow(Manager manager)
		: base(manager)
	{
		Init();
		Text = "Congratulations!";
		Height = 100;
		Width = 400;
		Resizable = false;
		Center();
		BuildWindow();
	}

	private void BuildWindow()
	{
		Label label = new Label(Manager);
		label.Init();
		label.Text = $"{GnomanEmpire.Instance.World.AIDirector.PlayerFaction.Name} has fallen!";
		label.Alignment = Alignment.MiddleCenter;
		label.Left = label.Margins.Left;
		label.Top = label.Margins.Top;
		label.Width = ClientWidth - label.Left - label.Margins.Right;
		Add(label);
		Button button = new Button(GnomanEmpire.Instance.GuiManager.Manager);
		button.Init();
		button.Text = "Ok";
		button.Margins = new Margins(20, 1, 20, 1);
		button.Width = 50;
		button.Top = label.Top + label.Height + label.Margins.Bottom + button.Margins.Top;
		button.Left = (ClientWidth - button.Width) / 2;
		button.Click += delegate
		{
			Close();
		};
		Add(button);
		GnomanEmpire.Instance.GuiManager.Add(this);
	}
}
