using Game.GUI.Controls;

namespace Game.GUI;

public class ChangeDifficultyDialog : Window
{
	private bool mChange;

	public bool Change => mChange;

	public ChangeDifficultyDialog(Manager manager)
		: base(manager)
	{
		Init();
		Text = "Are you sure?";
		Width = 450;
		Height = 150;
		Resizable = false;
		Center();
		mChange = false;
		MultilineLabel multilineLabel = new MultilineLabel(Manager);
		multilineLabel.Init();
		multilineLabel.Top = multilineLabel.Margins.Top;
		multilineLabel.Left = multilineLabel.Margins.Left;
		multilineLabel.Text = "Changing difficulty is permanent and can have drastic and immediate effects.";
		multilineLabel.Alignment = Alignment.TopCenter;
		multilineLabel.Width = ClientWidth - multilineLabel.Margins.Horizontal;
		Add(multilineLabel);
		Label label = new Label(Manager);
		label.Init();
		label.Top = multilineLabel.Top + multilineLabel.Height + multilineLabel.Margins.Bottom + label.Margins.Top;
		label.Left = label.Margins.Left;
		label.Text = "Do you want to change difficulty?";
		label.Width = ClientWidth - label.Margins.Horizontal;
		label.Alignment = Alignment.MiddleCenter;
		Add(label);
		Button button = new Button(Manager);
		button.Top = label.Top + label.Height + label.Margins.Bottom + button.Margins.Top;
		button.Left = ClientWidth / 2 - button.Width - button.Margins.Left;
		button.Text = "No";
		EventHandler value = delegate
		{
			Close();
		};
		button.Click += value;
		Add(button);
		Button button2 = new Button(Manager);
		button2.Top = label.Top + label.Height + label.Margins.Bottom + button2.Margins.Top;
		button2.Left = ClientWidth / 2 + button2.Margins.Right;
		button2.Text = "Yes";
		button2.Click += delegate
		{
			mChange = true;
			Close();
		};
		Add(button2);
		GnomanEmpire.Instance.GuiManager.Add(this);
	}
}
