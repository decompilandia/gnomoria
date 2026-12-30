using Game.GUI.Controls;
using GameLibrary;
using Microsoft.Xna.Framework.Graphics;

namespace Game.GUI;

public class CharacterHistoryOverviewUI : TabbedWindowPanel
{
	private CharacterHistory mHistory;

	public CharacterHistoryOverviewUI(Manager manager, CharacterHistory history)
		: base(manager)
	{
		mHistory = history;
	}

	public override void SetupPanel()
	{
		Label label = CreateLabel($"Name: {mHistory.Name()}", 0, 0);
		label.Width = 200;
		Add(label);
		int num = label.Top + label.Height + label.Margins.Bottom;
		Faction faction = GnomanEmpire.Instance.World.AIDirector.Faction(mHistory.FactionID);
		if (faction.IsKingdom())
		{
			if (faction.FactionDef.Type == FactionType.FriendlyCiv)
			{
				SpriteFont resource = Skin.Layers[0].Text.Font.Resource;
				Button button = new Button(Manager);
				button.Init();
				button.Margins = new Margins(4, 0, 4, 0);
				button.Left = button.Margins.Left;
				button.Top = num + button.Margins.Top;
				button.Text = faction.Name;
				button.Width = (int)resource.MeasureString(faction.Name).X + 12;
				button.Height = 20;
				button.Click += delegate
				{
					faction.ShowDetailsUI();
				};
				Add(button);
				num += button.Height + button.Margins.Bottom;
			}
			else
			{
				Label label2 = CreateLabel($"Kingdom: {faction.Name}", 0, num);
				label2.Width = 300;
				Add(label2);
				num += label2.Height + label2.Margins.Bottom;
			}
			if (faction.FactionDef.Type == FactionType.PlayerCiv)
			{
				Label label3 = CreateLabel($"Joined: {Region.DayString(mHistory.JoinDate)}", 0, num);
				label3.Width = 300;
				Add(label3);
				num += label3.Height + label3.Margins.Bottom;
			}
		}
		Label label4 = CreateLabel($"Died: {Region.DayString(mHistory.DiedDate)}", 0, num);
		label4.Width = 300;
		Add(label4);
		num += label4.Height + label4.Margins.Bottom;
		Label label5 = CreateLabel($"Race: {mHistory.RaceDef.Name}", 0, num);
		label5.Width = 200;
		Add(label5);
		num += label5.Height + label5.Margins.Bottom;
		Label label6 = CreateLabel($"Gender: {mHistory.Gender.ToString()}", 0, num);
		label6.Width = 200;
		Add(label6);
	}

	private Label CreateLabel(string text, int left, int top)
	{
		Label label = new Label(Manager);
		label.Init();
		label.Margins = new Margins(4, 0, 4, 0);
		label.Left = left + label.Margins.Left;
		label.Top = top + label.Margins.Top;
		label.Text = text;
		label.Width = 125;
		label.Height = 20;
		return label;
	}
}
