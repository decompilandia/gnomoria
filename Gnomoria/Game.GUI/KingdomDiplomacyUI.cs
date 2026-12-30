using System.Collections.Generic;
using Game.GUI.Controls;
using GameLibrary;

namespace Game.GUI;

public class KingdomDiplomacyUI : TabbedWindowPanel
{
	public KingdomDiplomacyUI(Manager manager)
		: base(manager)
	{
	}

	public override void SetupPanel()
	{
		LoweredPanel loweredPanel = new LoweredPanel(Manager);
		loweredPanel.Init();
		loweredPanel.AutoScroll = true;
		loweredPanel.VerticalScrollBarShow = true;
		loweredPanel.Top = loweredPanel.Margins.Top;
		loweredPanel.Left = loweredPanel.Margins.Left;
		loweredPanel.Width = ClientWidth - loweredPanel.Margins.Horizontal;
		loweredPanel.Height = ClientHeight - loweredPanel.Margins.Vertical;
		loweredPanel.Anchor = Anchors.All;
		Add(loweredPanel);
		DifficultySetting difficultySettings = GnomanEmpire.Instance.World.DifficultySettings;
		int num = 0;
		foreach (KeyValuePair<uint, Faction> faction in GnomanEmpire.Instance.World.AIDirector.Factions)
		{
			Faction value = faction.Value;
			if ((value.FactionDef.Type == FactionType.FriendlyCiv || value.FactionDef.Type == FactionType.EnemyCiv) && (value.FactionDef.Type != FactionType.EnemyCiv || (difficultySettings.Difficulty != GameMode.Peaceful && value.IsAnyRaceAllowed() && GnomanEmpire.Instance.Region.Day > 12)))
			{
				FactionInfoUI factionInfoUI = new FactionInfoUI(Manager, value);
				factionInfoUI.Width = loweredPanel.ClientWidth - factionInfoUI.Margins.Horizontal;
				num = (factionInfoUI.Top = num + factionInfoUI.Margins.Top);
				factionInfoUI.Left = factionInfoUI.Margins.Left;
				loweredPanel.Add(factionInfoUI);
				num += factionInfoUI.Height + factionInfoUI.Margins.Bottom;
			}
		}
	}

	public override void OnActivate()
	{
		base.OnActivate();
	}
}
