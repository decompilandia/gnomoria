using Game.GUI.Controls;
using GameLibrary;

namespace Game.GUI;

public class BodyPartOverviewUI : TabbedWindowPanel
{
	private BodyPartItem mBodyPart;

	public BodyPartOverviewUI(Manager manager, BodyPartItem bodyPart)
		: base(manager)
	{
		mBodyPart = bodyPart;
	}

	public override void SetupPanel()
	{
		int num = 0;
		if (mBodyPart.CrafterHistory != null)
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
			Character character = mBodyPart.CrafterHistory.Character();
			Button button = ((character != null) ? CreateDetailsButton(mBodyPart.CrafterHistory.Name(), character) : CreateDetailsButton(mBodyPart.CrafterHistory.Name(), mBodyPart.CrafterHistory));
			button.Top = label.Margins.Top;
			button.Left = label.Margins.Left + label.Width + label.Margins.Right + button.Margins.Left;
			Add(button);
		}
		Button button2 = new Button(Manager);
		button2.Init();
		button2.Margins = new Margins(4);
		button2.Left = button2.Margins.Left;
		button2.Top = num + button2.Margins.Top;
		button2.Text = "Move To";
		button2.Width = 125;
		button2.Click += delegate
		{
			GnomanEmpire.Instance.Camera.MoveTo(mBodyPart.Position);
		};
		Add(button2);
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
		case "AN_ITEM_NAME":
		{
			string text = mBodyPart.GenericName();
			string text2 = ItemDef.CraftedText(mBodyPart.Quality);
			if (text2 != null)
			{
				text = $"{text2} {text}";
			}
			return (!LanguageSettings.IsLowerCaseVowel(text[0])) ? ("a " + text) : ("an " + text);
		}
		case "ITEM_NAME":
			return mBodyPart.Name();
		default:
			return token;
		}
	}
}
