using Game.GUI.Controls;

namespace Game.GUI;

public class DemoOverWindow : Window
{
	public DemoOverWindow(Manager manager)
		: base(manager)
	{
		Init();
		Text = "Just the beginning";
		Height = 175;
		Width = 400;
		Resizable = false;
		Center();
		BuildWindow();
	}

	private void BuildWindow()
	{
		MultilineLabel multilineLabel = new MultilineLabel(Manager);
		multilineLabel.Init();
		multilineLabel.Text = "Thanks for playing the demo of Gnomoria!";
		multilineLabel.Alignment = Alignment.TopCenter;
		multilineLabel.Left = multilineLabel.Margins.Left;
		multilineLabel.Top = multilineLabel.Margins.Top;
		multilineLabel.Width = ClientWidth - multilineLabel.Left - multilineLabel.Margins.Right;
		Add(multilineLabel);
		MultilineLabel multilineLabel2 = new MultilineLabel(Manager);
		multilineLabel2.Init();
		multilineLabel2.Text = "If you decide to purchase the full version, you will be able to load this kingdom and continue where you left off.";
		multilineLabel2.Alignment = Alignment.TopCenter;
		multilineLabel2.Left = multilineLabel2.Margins.Left;
		multilineLabel2.Top = multilineLabel.Top + multilineLabel.Height + multilineLabel.Margins.Bottom + multilineLabel2.Margins.Top + 20;
		multilineLabel2.Width = ClientWidth - multilineLabel2.Left - multilineLabel2.Margins.Right;
		Add(multilineLabel2);
		Button button = new Button(GnomanEmpire.Instance.GuiManager.Manager);
		button.Init();
		button.Text = "Ok";
		button.Margins = new Margins(20, 1, 20, 1);
		button.Width = 50;
		button.Top = multilineLabel2.Top + multilineLabel2.Height + multilineLabel2.Margins.Bottom + button.Margins.Top;
		button.Left = (ClientWidth - button.Width) / 2;
		button.Click += delegate
		{
			Close();
		};
		Add(button);
		GnomanEmpire.Instance.GuiManager.Add(this);
	}
}
