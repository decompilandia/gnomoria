using System.Collections.Generic;
using Game.GUI.Controls;

namespace Game.GUI;

internal class CharacterKillsUI : TabbedWindowPanel
{
	private CharacterHistory mHistory;

	public CharacterKillsUI(Manager manager, CharacterHistory history)
		: base(manager)
	{
		mHistory = history;
	}

	public override void SetupPanel()
	{
		Label label = new Label(Manager);
		label.Init();
		label.Top = label.Margins.Top;
		label.Left = label.Margins.Left;
		label.Text = $"Total Kills: {mHistory.Kills.Count}";
		label.Width = 200;
		Add(label);
		LoweredPanel loweredPanel = new LoweredPanel(Manager);
		loweredPanel.Init();
		loweredPanel.Top = label.Top + label.Height + label.Margins.Bottom;
		loweredPanel.Left = loweredPanel.Margins.Left;
		loweredPanel.Width = 200;
		loweredPanel.Height = ClientHeight - loweredPanel.Top - loweredPanel.Margins.Bottom;
		loweredPanel.AutoScroll = true;
		loweredPanel.HorizontalScrollBarEnabled = false;
		loweredPanel.Passive = true;
		loweredPanel.CanFocus = false;
		Add(loweredPanel);
		Label label2 = new Label(Manager);
		label2.Init();
		label2.Top = label2.Margins.Top;
		label2.Left = label.Left + label.Width + label.Margins.Right + label2.Margins.Left;
		label2.Width = 250;
		Add(label2);
		LoweredPanel loweredPanel2 = new LoweredPanel(Manager);
		loweredPanel2.Init();
		loweredPanel2.Top = label2.Top + label2.Height + label2.Margins.Bottom;
		loweredPanel2.Left = label2.Left;
		loweredPanel2.Width = ClientWidth - loweredPanel2.Left - loweredPanel2.Margins.Right;
		loweredPanel2.Height = ClientHeight - loweredPanel2.Top - loweredPanel2.Margins.Bottom;
		loweredPanel2.AutoScroll = true;
		loweredPanel2.HorizontalScrollBarEnabled = false;
		loweredPanel2.VerticalScrollBarShow = true;
		loweredPanel2.Passive = true;
		loweredPanel2.CanFocus = false;
		Add(loweredPanel2);
		int num = 0;
		Dictionary<string, uint> dictionary = new Dictionary<string, uint>();
		List<CharacterHistory> list = new List<CharacterHistory>();
		foreach (KeyValuePair<uint, CharacterHistory> kill in mHistory.Kills)
		{
			if (dictionary.TryGetValue(kill.Value.RaceID, out var value))
			{
				dictionary[kill.Value.RaceID] = value + 1;
			}
			else
			{
				dictionary[kill.Value.RaceID] = 1u;
			}
			if (kill.Value.HasUniqueName())
			{
				list.Add(kill.Value);
			}
		}
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		foreach (KeyValuePair<string, uint> item in dictionary)
		{
			Label label3 = new Label(Manager);
			label3.Init();
			label3.Margins = new Margins(4, 0, 4, 0);
			label3.Width = loweredPanel.ClientWidth - label3.Margins.Horizontal;
			label3.Left = label3.Margins.Left;
			num = (label3.Top = num + label3.Margins.Top);
			num += label3.Height + label3.Margins.Bottom;
			label3.Text = $"{item.Value}x {gameDefs.RaceDef(item.Key).Name}";
			loweredPanel.Add(label3);
		}
		num = 0;
		label2.Text = $"Notable Kills: {list.Count}";
		foreach (CharacterHistory item2 in list)
		{
			Button button = new Button(Manager);
			button.Init();
			button.Margins = new Margins(4, 0, 4, 0);
			button.Width = loweredPanel2.ClientWidth - button.Margins.Horizontal;
			button.Left = button.Margins.Left;
			num += button.Margins.Top;
			button.Top = num;
			num += button.Height + button.Margins.Bottom;
			button.Text = item2.Name();
			button.Tag = item2;
			button.Click += delegate
			{
				GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ViewCharacterHistoryUI(Manager, (CharacterHistory)button.Tag));
			};
			loweredPanel2.Add(button);
		}
	}
}
