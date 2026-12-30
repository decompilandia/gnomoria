using System.IO;
using System.Linq;
using Game.GUI.Controls;

namespace Game.GUI;

public class ExportProfessionDialog : TabbedWindowPanel
{
	public ExportProfessionDialog(Manager manager)
		: base(manager)
	{
	}

	public override void SetupPanel()
	{
		Label label = new Label(Manager);
		label.Init();
		label.Top = label.Margins.Top;
		label.Left = label.Margins.Left;
		label.Text = "Save Profession settings as:";
		label.Width = ClientWidth - label.Margins.Horizontal;
		Add(label);
		TextBox nameBox = new TextBox(Manager);
		nameBox.Init();
		nameBox.Top = label.Top + label.Height;
		nameBox.Left = nameBox.Margins.Left;
		nameBox.Width = ClientWidth - nameBox.Left - nameBox.Margins.Right;
		nameBox.Text = "professions";
		Add(nameBox);
		Button button = new Button(Manager);
		button.Top = nameBox.Top + nameBox.Height + nameBox.Margins.Bottom + button.Margins.Top + 10;
		button.Left = button.Margins.Left;
		button.Text = "Save";
		button.Click += delegate
		{
			string text = CleanFileName(nameBox.Text);
			if (nameBox.Text != text)
			{
				nameBox.Text = text;
			}
			else if (!(nameBox.Text == ""))
			{
				GnomanEmpire.Instance.Fortress.ExportProfessions(nameBox.Text);
				GnomanEmpire.Instance.GuiManager.MenuStack.PopWindow();
			}
		};
		Add(button);
		Button button2 = new Button(Manager);
		button2.Top = button.Top;
		button2.Left = button.Left + button.Width + button.Margins.Right + button2.Margins.Left;
		button2.Text = "Back";
		button2.Click += delegate
		{
			GnomanEmpire.Instance.GuiManager.MenuStack.PopWindow();
		};
		Add(button2);
	}

	private static string CleanFileName(string fileName)
	{
		return Path.GetInvalidFileNameChars().Aggregate(fileName, (string current, char c) => current.Replace(c.ToString(), ""));
	}
}
