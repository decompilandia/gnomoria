using System.IO;
using Game.GUI.Controls;

namespace Game.GUI;

public class ImportProfessionDialog : TabbedWindowPanel
{
	public ImportProfessionDialog(Manager manager)
		: base(manager)
	{
	}

	public override void SetupPanel()
	{
		Label label = new Label(Manager);
		label.Init();
		label.Top = label.Margins.Top;
		label.Left = label.Margins.Left;
		label.Text = "Import Profession settings:";
		label.Width = ClientWidth - label.Margins.Horizontal;
		Add(label);
		ListBox gameSaveList = new ListBox(Manager);
		gameSaveList.Init();
		gameSaveList.Top = label.Top + label.Height;
		gameSaveList.Left = gameSaveList.Margins.Left;
		gameSaveList.Width = 300;
		gameSaveList.Height = ClientHeight - gameSaveList.Top - gameSaveList.Margins.Bottom;
		gameSaveList.HideSelection = false;
		string[] files = Directory.GetFiles(GnomanEmpire.SaveFolderPath("Professions\\"), "*.ini");
		string[] array = files;
		foreach (string text in array)
		{
			gameSaveList.Items.Add(text.Replace(GnomanEmpire.SaveFolderPath("Professions\\"), "").Replace(".ini", ""));
		}
		Add(gameSaveList);
		Button button = new Button(Manager);
		button.Top = gameSaveList.Top;
		button.Left = gameSaveList.Left + gameSaveList.Width + gameSaveList.Margins.Right + button.Margins.Left;
		button.Width = ClientWidth - button.Left - button.Margins.Right;
		button.Text = "Import";
		button.Click += delegate
		{
			if (gameSaveList.ItemIndex >= 0 && gameSaveList.ItemIndex < gameSaveList.Items.Count)
			{
				GnomanEmpire.Instance.Fortress.ImportProfessions(gameSaveList.Items[gameSaveList.ItemIndex].ToString());
			}
			GnomanEmpire.Instance.GuiManager.MenuStack.PopWindow();
		};
		Add(button);
		Button button2 = new Button(Manager);
		button2.Top = button.Top + button.Height + button.Margins.Bottom + button2.Margins.Top;
		button2.Left = button.Left;
		button2.Width = ClientWidth - button2.Left - button2.Margins.Right;
		button2.Text = "Back";
		button2.Click += delegate
		{
			GnomanEmpire.Instance.GuiManager.MenuStack.PopWindow();
		};
		Add(button2);
	}
}
