using System.Collections.Generic;
using System.Linq;
using Game.GUI.Controls;

namespace Game.GUI;

public class PopulationPermissionUI : TabbedWindowPanel
{
	private List<ComboBox> mProfessionBoxes;

	public PopulationPermissionUI(Manager manager)
		: base(manager)
	{
	}

	public override void SetupPanel()
	{
		List<Control> list = new List<Control>();
		int num = 0;
		mProfessionBoxes = new List<ComboBox>();
		Faction playerFaction = GnomanEmpire.Instance.World.AIDirector.PlayerFaction;
		IOrderedEnumerable<KeyValuePair<uint, Character>> orderedEnumerable = playerFaction.Members.OrderBy((KeyValuePair<uint, Character> kv) => kv.Key);
		foreach (KeyValuePair<uint, Character> item in orderedEnumerable)
		{
			Button button = CreateDetailsButton(item.Value.Name(), item.Value);
			num = (button.Top = num + button.Margins.Top);
			list.Add(button);
			ComboBox professionBox = new ComboBox(Manager);
			professionBox.Init();
			professionBox.Margins = new Margins(2, 1, 2, 1);
			professionBox.Left = button.Left + button.Width + button.Margins.Right + professionBox.Margins.Left;
			professionBox.Top = button.Top;
			professionBox.Width = 200;
			professionBox.Height = 24;
			button.Top += (professionBox.Height - button.Height) / 2;
			num += professionBox.Height + professionBox.Margins.Bottom;
			bool flag = !GnomanEmpire.Instance.Fortress.Professions.Contains(item.Value.Mind.Profession);
			if (flag)
			{
				professionBox.Items.Add(item.Value.Mind.Profession.Title);
			}
			foreach (Profession profession in GnomanEmpire.Instance.Fortress.Professions)
			{
				professionBox.Items.Add(profession.Title);
			}
			if (flag)
			{
				professionBox.ItemIndex = 0;
			}
			else
			{
				professionBox.ItemIndex = GnomanEmpire.Instance.Fortress.Professions.IndexOf(item.Value.Mind.Profession);
			}
			professionBox.Tag = item.Value;
			professionBox.ItemIndexChanged += delegate
			{
				if (professionBox.ItemIndex != -1)
				{
					Character character = (Character)professionBox.Tag;
					bool flag2 = !GnomanEmpire.Instance.Fortress.Professions.Contains(character.Mind.Profession);
					int itemIndex = professionBox.ItemIndex;
					if (flag2 && professionBox.ItemIndex > 0)
					{
						itemIndex = professionBox.ItemIndex - 1;
						character.Mind.Profession = GnomanEmpire.Instance.Fortress.Professions[itemIndex];
						professionBox.Items.RemoveAt(0);
					}
					else if (!flag2)
					{
						character.Mind.Profession = GnomanEmpire.Instance.Fortress.Professions[itemIndex];
					}
				}
			};
			mProfessionBoxes.Add(professionBox);
			list.Add(professionBox);
		}
		AddRange(list);
	}

	public override void OnActivate()
	{
		foreach (ComboBox mProfessionBox in mProfessionBoxes)
		{
			Character character = (Character)mProfessionBox.Tag;
			mProfessionBox.Items.Clear();
			bool flag = !GnomanEmpire.Instance.Fortress.Professions.Contains(character.Mind.Profession);
			if (flag)
			{
				mProfessionBox.Items.Add(character.Mind.Profession.Title);
			}
			foreach (Profession profession in GnomanEmpire.Instance.Fortress.Professions)
			{
				mProfessionBox.Items.Add(profession.Title);
			}
			if (flag)
			{
				mProfessionBox.ItemIndex = 0;
			}
			else
			{
				mProfessionBox.ItemIndex = GnomanEmpire.Instance.Fortress.Professions.IndexOf(character.Mind.Profession);
			}
		}
	}

	private Button CreateDetailsButton(string name, GameEntity ent)
	{
		Button button = new Button(GnomanEmpire.Instance.GuiManager.Manager);
		button.Init();
		button.Text = name;
		button.Height = 24;
		button.Width = 200;
		button.Margins = new Margins(2, 1, 2, 1);
		button.Left = button.Margins.Left;
		button.Tag = ent;
		button.Click += delegate
		{
			((GameEntity)button.Tag).ShowDetailsUI();
		};
		return button;
	}
}
