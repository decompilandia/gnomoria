using System;
using System.Text;
using Game.GUI.Controls;
using GameLibrary;

namespace Game.GUI;

public class AlarmBellOverviewUI : TabbedWindowPanel
{
	private AlarmBell mAlarmBell;

	public AlarmBellOverviewUI(Manager manager, AlarmBell construction)
		: base(manager)
	{
		mAlarmBell = construction;
	}

	public override void SetupPanel()
	{
		int num = 0;
		if (mAlarmBell.CrafterHistory != null)
		{
			Label label = new Label(Manager);
			label.Init();
			label.Text = "Crafted by:";
			label.Height = 20;
			label.Width = 100;
			label.Top = label.Margins.Top;
			label.Left = label.Margins.Left;
			num = label.Top + label.Height + label.Margins.Bottom;
			Add(label);
			Character character = mAlarmBell.CrafterHistory.Character();
			Button button = ((character != null) ? CreateDetailsButton(mAlarmBell.CrafterHistory.Name(), character) : CreateDetailsButton(mAlarmBell.CrafterHistory.Name(), mAlarmBell.CrafterHistory));
			button.Top = label.Margins.Top;
			button.Left = label.Margins.Left + label.Width + label.Margins.Right + button.Margins.Left;
			Add(button);
		}
		Label label2 = new Label(Manager);
		label2.Init();
		label2.Text = $"Worth: {mAlarmBell.Value()}";
		label2.Height = 20;
		label2.Width = 200;
		label2.Top = num + label2.Margins.Top;
		label2.Left = label2.Margins.Left;
		Add(label2);
		ConstructionDef constructionDef = GnomanEmpire.Instance.GameDefs.ConstructionDef(mAlarmBell.ConstructionID);
		string[] array = constructionDef.Description.Split(new char[2] { '[', ']' }, StringSplitOptions.RemoveEmptyEntries);
		StringBuilder stringBuilder = new StringBuilder();
		if (array.Length > 0)
		{
			stringBuilder.Append(LanguageSettings.UppercaseFirst(ReplaceIdentifiers(array[0])));
		}
		for (int i = 1; i < array.Length; i++)
		{
			stringBuilder.Append(ReplaceIdentifiers(array[i]));
		}
		Label label3 = new Label(Manager);
		label3.Init();
		label3.Text = stringBuilder.ToString();
		label3.Height = 20;
		label3.Width = 400;
		label3.Top = label2.Top + label2.Height + label2.Margins.Bottom + label3.Margins.Top;
		label3.Left = label3.Margins.Left;
		Add(label3);
		Button button2 = new Button(Manager);
		button2.Init();
		button2.Margins = new Margins(4);
		button2.Left = button2.Margins.Left;
		button2.Top = label3.Top + label3.Height + label3.Margins.Bottom + button2.Margins.Top;
		button2.Text = "Move To";
		button2.Width = 125;
		button2.Click += delegate
		{
			GnomanEmpire.Instance.Camera.MoveTo(mAlarmBell.Position);
		};
		Add(button2);
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(mAlarmBell.Position);
		Button toggleButton = new Button(Manager);
		toggleButton.Init();
		toggleButton.Margins = new Margins(4);
		toggleButton.Left = toggleButton.Margins.Left;
		toggleButton.Top = button2.Top + button2.Height + button2.Margins.Bottom + toggleButton.Margins.Top;
		if (cell.ProposedJob == null)
		{
			if (!GnomanEmpire.Instance.Fortress.LockDown)
			{
				toggleButton.Text = "Sound the Alarm";
			}
			else
			{
				toggleButton.Text = "Sound the All Clear signal";
			}
		}
		else
		{
			toggleButton.Text = "Cancel Job";
		}
		toggleButton.Width = 250;
		toggleButton.Click += delegate
		{
			mAlarmBell.ToggleAlarm();
			if (cell.ProposedJob == null)
			{
				if (!GnomanEmpire.Instance.Fortress.LockDown)
				{
					toggleButton.Text = "Sound the Alarm";
				}
				else
				{
					toggleButton.Text = "Sound the All Clear signal";
				}
			}
			else
			{
				toggleButton.Text = "Cancel Job";
			}
		};
		Add(toggleButton);
	}

	private Button CreateDetailsButton(string name, GameEntity ent)
	{
		Button button = new Button(Manager);
		button.Init();
		button.Text = name;
		button.Height = 20;
		button.Width = 150;
		button.Margins = new Margins(0, 1, 0, 1);
		button.Left = button.Margins.Left;
		button.Tag = ent;
		button.Click += delegate
		{
			((GameEntity)button.Tag).ShowDetailsUI();
		};
		return button;
	}

	private Button CreateDetailsButton(string name, CharacterHistory history)
	{
		Button button = new Button(Manager);
		button.Init();
		button.Text = name;
		button.Height = 20;
		button.Width = 150;
		button.Margins = new Margins(0, 1, 0, 1);
		button.Left = button.Margins.Left;
		button.Tag = history;
		button.Click += delegate
		{
			GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ViewCharacterHistoryUI(Manager, (CharacterHistory)button.Tag));
		};
		return button;
	}

	private string ReplaceIdentifiers(string token)
	{
		switch (token)
		{
		case "AN_CONSTRUCTION_NAME":
		{
			string text = mAlarmBell.Name();
			return (!LanguageSettings.IsLowerCaseVowel(text[0])) ? ("a " + text) : ("an " + text);
		}
		case "CONSTRUCTION_NAME":
			return mAlarmBell.Name();
		default:
			return token;
		}
	}
}
