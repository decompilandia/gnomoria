using System;
using System.Text;
using Game.GUI.Controls;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class ItemOverviewUI : TabbedWindowPanel
{
	private Item mItem;

	public ItemOverviewUI(Manager manager, Item item)
		: base(manager)
	{
		mItem = item;
	}

	public override void SetupPanel()
	{
		int num = 0;
		if (mItem.CrafterHistory != null)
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
			Character character = mItem.CrafterHistory.Character();
			Button button = ((character != null) ? CreateDetailsButton(mItem.CrafterHistory.Name(), character) : CreateDetailsButton(mItem.CrafterHistory.Name(), mItem.CrafterHistory));
			button.Top = label.Margins.Top;
			button.Left = label.Margins.Left + label.Width + label.Margins.Right + button.Margins.Left;
			Add(button);
		}
		Label label2 = new Label(Manager);
		label2.Init();
		label2.Text = $"Worth: {mItem.Value()}";
		label2.Height = 20;
		label2.Width = 200;
		label2.Top = num + label2.Margins.Top;
		label2.Left = label2.Margins.Left;
		Add(label2);
		ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(mItem.ItemID);
		string[] array = itemDef.Description.Split(new char[2] { '[', ']' }, StringSplitOptions.RemoveEmptyEntries);
		StringBuilder stringBuilder = new StringBuilder();
		if (array.Length > 0)
		{
			stringBuilder.Append(LanguageSettings.UppercaseFirst(ReplaceIdentifiers(array[0])));
		}
		for (int i = 1; i < array.Length; i++)
		{
			stringBuilder.Append(ReplaceIdentifiers(array[i]));
		}
		MultilineLabel multilineLabel = new MultilineLabel(Manager);
		multilineLabel.Init();
		multilineLabel.Height = 20;
		multilineLabel.Text = stringBuilder.ToString();
		multilineLabel.Alignment = Alignment.TopLeft;
		multilineLabel.Width = 400;
		multilineLabel.Top = label2.Top + label2.Height + label2.Margins.Bottom + multilineLabel.Margins.Top;
		multilineLabel.Left = multilineLabel.Margins.Left;
		Add(multilineLabel);
		int num2 = multilineLabel.Top + multilineLabel.Height + multilineLabel.Margins.Bottom;
		if (mItem.Position != -Vector3.One)
		{
			Button button2 = new Button(Manager);
			button2.Init();
			button2.Margins = new Margins(4);
			button2.Left = button2.Margins.Left;
			button2.Top = num2 + button2.Margins.Top;
			button2.Text = "Move To";
			button2.Width = 125;
			button2.Click += delegate
			{
				GnomanEmpire.Instance.Camera.MoveTo(mItem.Position);
			};
			Add(button2);
			num2 = button2.Top + button2.Height + button2.Margins.Bottom;
		}
		if (mItem.Parent is Character && GnomanEmpire.Instance.GameDefs.ItemSettings.IsArtificialLimb(mItem.ItemID))
		{
			Button button3 = new Button(Manager);
			button3.Init();
			button3.Margins = new Margins(4);
			button3.Left = button3.Margins.Left;
			button3.Top = num2 + button3.Margins.Top;
			button3.Text = "Remove";
			button3.Width = 125;
			button3.Click += delegate
			{
				(mItem.Parent as Character).Body.SetArtificialLimbToBeRemoved(mItem);
			};
			Add(button3);
			num2 = button3.Top + button3.Height + button3.Margins.Bottom;
		}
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
			string text = mItem.GenericName();
			string text2 = ItemDef.CraftedText(mItem.Quality);
			if (text2 != null)
			{
				text = $"{text2} {text}";
			}
			return (!LanguageSettings.IsLowerCaseVowel(text[0])) ? ("a " + text) : ("an " + text);
		}
		case "ITEM_NAME":
			return mItem.Name();
		default:
			return token;
		}
	}
}
