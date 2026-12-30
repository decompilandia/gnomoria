using System.Collections.Generic;
using Game.GUI.Controls;

namespace Game.GUI;

public class MilitaryOverviewUI : TabbedWindowPanel
{
	private Label mSoldierLabel;

	private Label mSquadLabel;

	private LoweredPanel mSquadStatusPanel;

	private List<Label> mSquadNames;

	private List<Label> mSquadStatus;

	private List<Button> mStationList;

	private ComboBox mStationBox;

	public MilitaryOverviewUI(Manager manager)
		: base(manager)
	{
	}

	public override void SetupPanel()
	{
		Dictionary<uint, Character> members = GnomanEmpire.Instance.World.AIDirector.PlayerFaction.Members;
		int num = 0;
		foreach (KeyValuePair<uint, Character> item in members)
		{
			if (item.Value.Squad != null)
			{
				num++;
			}
		}
		Military military = GnomanEmpire.Instance.Fortress.Military;
		mSquadLabel = new Label(Manager);
		mSquadLabel.Init();
		mSquadLabel.Margins = new Margins(4, 0, 4, 0);
		mSquadLabel.Height = 20;
		mSquadLabel.Text = $"Squads: {military.Squads.Count}";
		mSquadLabel.Left = mSquadLabel.Margins.Left;
		mSquadLabel.Top = mSquadLabel.Margins.Top;
		mSquadLabel.Width = 125;
		Add(mSquadLabel);
		mSoldierLabel = new Label(Manager);
		mSoldierLabel.Init();
		mSoldierLabel.Margins = new Margins(4, 0, 4, 0);
		mSoldierLabel.Text = $"Soldiers: {num}";
		mSoldierLabel.Left = mSquadLabel.Left + mSquadLabel.Width + mSquadLabel.Margins.Right + mSoldierLabel.Margins.Left;
		mSoldierLabel.Top = mSoldierLabel.Margins.Top;
		mSoldierLabel.Width = 125;
		mSoldierLabel.Height = 20;
		Add(mSoldierLabel);
		mSquadStatusPanel = new LoweredPanel(Manager);
		mSquadStatusPanel.Init();
		mSquadStatusPanel.AutoScroll = true;
		mSquadStatusPanel.Top = mSquadLabel.Top + mSquadLabel.Height + mSquadLabel.Margins.Bottom + mSquadStatusPanel.Margins.Top;
		mSquadStatusPanel.Left = mSquadStatusPanel.Margins.Left;
		mSquadStatusPanel.Width = ClientWidth - mSquadStatusPanel.Left - mSquadStatusPanel.Margins.Right;
		mSquadStatusPanel.Height = 100;
		Add(mSquadStatusPanel);
		mSquadNames = new List<Label>();
		mSquadStatus = new List<Label>();
		UpdateSquadStatus();
		mStationBox = new ComboBox(Manager);
		mStationBox.Init();
		mStationBox.Margins = new Margins(4, 0, 4, 0);
		mStationBox.Left = mStationBox.Margins.Left;
		mStationBox.Top = mStationBox.Margins.Top + mSquadStatusPanel.Top + mSquadStatusPanel.Height + mSquadStatusPanel.Margins.Bottom;
		mStationBox.Width = 200;
		Add(mStationBox);
		int num2 = military.GuardStations.Count + military.PatrolRoutes.Count;
		mStationBox.Items.Add($"Total ({num2})");
		mStationBox.Items.Add($"Guard Station ({military.GuardStations.Count})");
		mStationBox.Items.Add($"Patrol Route ({military.PatrolRoutes.Count})");
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Label assignedLabel = new Label(Manager);
		assignedLabel.Init();
		assignedLabel.Margins = new Margins(4, 0, 4, 0);
		assignedLabel.Text = $"Assigned: {0}";
		assignedLabel.Left = mStationBox.Left + mStationBox.Width + mStationBox.Margins.Right + assignedLabel.Margins.Left;
		assignedLabel.Top = mStationBox.Top;
		assignedLabel.Width = 150;
		Add(assignedLabel);
		LoweredPanel stationPanel = new LoweredPanel(Manager);
		stationPanel.Init();
		stationPanel.Top = mStationBox.Top + mStationBox.Height + mStationBox.Margins.Bottom + stationPanel.Margins.Top;
		stationPanel.Left = stationPanel.Margins.Left;
		stationPanel.Width = ClientWidth - stationPanel.Left - stationPanel.Margins.Right;
		stationPanel.Height = Height - stationPanel.Top - stationPanel.Margins.Bottom;
		stationPanel.AutoScroll = true;
		stationPanel.HorizontalScrollBarEnabled = false;
		stationPanel.VerticalScrollBarShow = true;
		stationPanel.ScrollTo(0, 0);
		Add(stationPanel);
		mStationList = new List<Button>();
		mStationBox.ItemIndexChanged += delegate
		{
			if (mStationBox.ItemIndex != -1)
			{
				foreach (Button mStation in mStationList)
				{
					mStation.Dispose();
					stationPanel.Remove(mStation);
				}
				mStationList.Clear();
				uint stationCount = 0u;
				int num3 = 0;
				if (mStationBox.ItemIndex == 0 || mStationBox.ItemIndex == 1)
				{
					foreach (GuardStation guardStation in military.GuardStations)
					{
						CreateStationButton(guardStation, stationPanel, ref num3, ref stationCount);
					}
				}
				if (mStationBox.ItemIndex == 0 || mStationBox.ItemIndex == 2)
				{
					foreach (PatrolRoute patrolRoute in military.PatrolRoutes)
					{
						CreateStationButton(patrolRoute, stationPanel, ref num3, ref stationCount);
					}
				}
				assignedLabel.Text = $"Assigned: {stationCount}";
			}
		};
		mStationBox.ItemIndex = 0;
	}

	public override void OnActivate()
	{
		Dictionary<uint, Character> members = GnomanEmpire.Instance.World.AIDirector.PlayerFaction.Members;
		int num = 0;
		foreach (KeyValuePair<uint, Character> item in members)
		{
			if (item.Value.Squad != null)
			{
				num++;
			}
		}
		Military military = GnomanEmpire.Instance.Fortress.Military;
		mSoldierLabel.Text = $"Soldiers: {num}";
		mSquadLabel.Text = $"Squads: {military.Squads.Count}";
		UpdateSquadStatus();
		mStationBox.ItemIndex = 0;
	}

	private void UpdateSquadStatus()
	{
		foreach (Label mSquadName in mSquadNames)
		{
			mSquadName.Dispose();
			mSquadStatusPanel.Remove(mSquadName);
		}
		foreach (Label item in mSquadStatus)
		{
			item.Dispose();
			mSquadStatusPanel.Remove(item);
		}
		mSquadNames.Clear();
		mSquadStatus.Clear();
		int num = 0;
		List<Squad> squads = GnomanEmpire.Instance.Fortress.Military.Squads;
		foreach (Squad item2 in squads)
		{
			Label label = new Label(Manager);
			label.Init();
			label.Text = item2.Name;
			label.Height = 16;
			label.Margins = new Margins(4, 4, 4, 0);
			num = (label.Top = num + label.Margins.Top);
			num += label.Height + label.Margins.Bottom;
			label.Left = label.Margins.Left;
			label.Width = 408;
			mSquadStatusPanel.Add(label);
			mSquadNames.Add(label);
			Label label2 = new Label(Manager);
			label2.Init();
			label2.Margins = new Margins(4, 0, 4, 4);
			label2.Height = 16;
			label2.Text = SquadStatusText(item2);
			num = (label2.Top = num + label2.Margins.Top);
			num += label2.Height + label2.Margins.Bottom;
			label2.Left = label.Left;
			label2.Width = 408;
			mSquadStatusPanel.Add(label2);
			mSquadStatus.Add(label2);
		}
	}

	private string SquadStatusText(Squad squad)
	{
		bool flag = true;
		bool flag2 = false;
		Character[] members = squad.Members;
		foreach (Character character in members)
		{
			if (character != null)
			{
				flag = false;
				if (character.CurrentTarget != null)
				{
					flag2 = true;
				}
			}
		}
		if (flag)
		{
			return "No members";
		}
		if (flag2)
		{
			return "In combat";
		}
		if (squad.Station == null)
		{
			return "Idle";
		}
		if (squad.Station is GuardStation)
		{
			return $"Guarding {squad.Station.Name}";
		}
		if (squad.Station is PatrolRoute)
		{
			return $"Patrolling {squad.Station.Name}";
		}
		return "Idle";
	}

	private Button CreateStationButton(MilitaryStation station, Panel roomPanel, ref int top, ref uint stationCount)
	{
		Button stationButton = new Button(Manager);
		stationButton.Init();
		stationButton.Margins = new Margins(4, 1, 4, 1);
		stationButton.Text = station.Name;
		stationButton.Height = 20;
		stationButton.Left = stationButton.Margins.Left;
		stationButton.Width = roomPanel.ClientWidth - stationButton.Margins.Horizontal;
		stationButton.Tag = station;
		stationButton.Click += delegate
		{
			(stationButton.Tag as MilitaryStation).ShowUI();
		};
		top += stationButton.Margins.Top;
		stationButton.Top = top;
		top += stationButton.Height + stationButton.Margins.Bottom;
		roomPanel.Add(stationButton);
		mStationList.Add(stationButton);
		if (station.AssignedSquad != null)
		{
			stationCount++;
		}
		return stationButton;
	}
}
