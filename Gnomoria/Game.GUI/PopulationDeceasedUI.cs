using System.Collections.Generic;
using Game.GUI.Controls;

namespace Game.GUI;

public class PopulationDeceasedUI : TabbedWindowPanel
{
	private uint mFactionID;

	public PopulationDeceasedUI(Manager manager, uint factionID)
		: base(manager)
	{
		mFactionID = factionID;
	}

	public override void SetupPanel()
	{
		Faction faction = GnomanEmpire.Instance.World.AIDirector.Factions[mFactionID];
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Label label = new Label(Manager);
		label.Init();
		label.Text = $"Deceased: {faction.DeceasedMembers.Count}";
		label.Left = label.Margins.Left;
		label.Top = label.Margins.Top;
		label.Width = 150;
		Add(label);
		LoweredPanel loweredPanel = new LoweredPanel(Manager);
		loweredPanel.Init();
		loweredPanel.Anchor = Anchors.All;
		loweredPanel.Top = label.Top + label.Height + label.Margins.Bottom;
		loweredPanel.Left = label.Left;
		loweredPanel.Width = ClientWidth - loweredPanel.Left - loweredPanel.Margins.Right;
		loweredPanel.Height = ClientHeight - loweredPanel.Top - loweredPanel.Margins.Bottom;
		loweredPanel.AutoScroll = true;
		loweredPanel.HorizontalScrollBarEnabled = false;
		loweredPanel.VerticalScrollBarShow = true;
		loweredPanel.Passive = true;
		loweredPanel.CanFocus = false;
		Add(loweredPanel);
		int num = 0;
		foreach (KeyValuePair<uint, CharacterHistory> deceasedMember in faction.DeceasedMembers)
		{
			Button history = new Button(Manager);
			history.Init();
			history.Anchor = Anchors.Horizontal | Anchors.Top;
			history.Left = history.Margins.Left;
			history.Width = loweredPanel.ClientWidth - history.Margins.Horizontal;
			history.Text = deceasedMember.Value.Name();
			history.Top = num;
			num += history.Height;
			history.Tag = deceasedMember.Value;
			history.Click += delegate
			{
				GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ViewCharacterHistoryUI(Manager, (CharacterHistory)history.Tag));
			};
			loweredPanel.Add(history);
		}
	}
}
