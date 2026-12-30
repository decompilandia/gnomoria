using Game.GUI.Controls;

namespace Game.GUI;

public class DeleteConfirmationDialog : Window
{
	private bool mDelete;

	public bool Delete => mDelete;

	public DeleteConfirmationDialog(Manager manager, string worldName)
		: base(manager)
	{
		Init();
		Text = "Are you sure?";
		Width = 450;
		Height = 150;
		Resizable = false;
		Center();
		mDelete = false;
		Label label = new Label(Manager);
		label.Init();
		label.Top = label.Margins.Top;
		label.Left = label.Margins.Left;
		label.Text = "Do you want to delete this kingdom?";
		label.Width = ClientWidth - label.Margins.Horizontal;
		label.Alignment = Alignment.MiddleCenter;
		Add(label);
		Label label2 = new Label(Manager);
		label2.Init();
		label2.Top = label.Top + label.Height + label.Margins.Bottom + label2.Margins.Top;
		label2.Left = label2.Margins.Left;
		label2.Text = worldName;
		label2.Width = ClientWidth - label2.Margins.Horizontal;
		label2.Alignment = Alignment.MiddleCenter;
		Add(label2);
		Button button = new Button(Manager);
		button.Top = label2.Top + label2.Height + label2.Margins.Bottom + button.Margins.Top;
		button.Left = ClientWidth / 2 - button.Width - button.Margins.Left;
		button.Text = "No";
		EventHandler value = delegate
		{
			Close();
		};
		button.Click += value;
		Add(button);
		Button button2 = new Button(Manager);
		button2.Top = label2.Top + label2.Height + label2.Margins.Bottom + button2.Margins.Top;
		button2.Left = ClientWidth / 2 + button2.Margins.Right;
		button2.Text = "Yes";
		button2.Click += delegate
		{
			mDelete = true;
			Close();
		};
		Add(button2);
		GnomanEmpire.Instance.GuiManager.Add(this);
	}
}
