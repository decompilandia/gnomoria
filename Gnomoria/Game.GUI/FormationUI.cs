using System;
using Game.GUI.Controls;

namespace Game.GUI;

public class FormationUI : TabbedWindowPanel
{
	private ComboBox mSquadBox;

	private PositionSlotUI[] mPositions;

	public FormationUI(Manager manager)
		: base(manager)
	{
	}

	public override void SetupPanel()
	{
		mSquadBox = new ComboBox(Manager);
		mSquadBox.Init();
		mSquadBox.ReadOnly = false;
		mSquadBox.Left = mSquadBox.Margins.Left;
		mSquadBox.Top = mSquadBox.Margins.Top;
		mSquadBox.Width = 300;
		mSquadBox.TextChanged += delegate
		{
			if (mSquadBox.ItemIndex != -1)
			{
				Formation formation6 = GnomanEmpire.Instance.Fortress.Military.Formations[mSquadBox.ItemIndex];
				string value = (formation6.Name = ((mSquadBox.Text == "") ? " " : mSquadBox.Text));
				mSquadBox.Items[mSquadBox.ItemIndex] = value;
			}
		};
		foreach (Formation formation7 in GnomanEmpire.Instance.Fortress.Military.Formations)
		{
			mSquadBox.Items.Add(formation7.Name);
		}
		Add(mSquadBox);
		Button button = new Button(Manager);
		button.Init();
		button.Text = "New";
		button.Left = mSquadBox.Left + mSquadBox.Width + mSquadBox.Margins.Right + button.Margins.Left;
		button.Top = mSquadBox.Top;
		button.Height = mSquadBox.Height;
		button.Width = 100;
		button.Click += delegate
		{
			mSquadBox.Items.Clear();
			GnomanEmpire.Instance.Fortress.Military.AddFormation(new Formation("New Formation"));
			foreach (Formation formation8 in GnomanEmpire.Instance.Fortress.Military.Formations)
			{
				mSquadBox.Items.Add(formation8.Name);
			}
			mSquadBox.ItemIndex = mSquadBox.Items.Count - 1;
		};
		Add(button);
		Button button2 = new Button(Manager);
		button2.Init();
		button2.Text = "Remove";
		button2.Left = button.Left + button.Width + button.Margins.Right + button2.Margins.Left;
		button2.Top = button.Top;
		button2.Height = mSquadBox.Height;
		button2.Width = 100;
		button2.Click += delegate
		{
			if (mSquadBox.ItemIndex != -1)
			{
				GnomanEmpire.Instance.Fortress.Military.RemoveFormation(mSquadBox.ItemIndex);
				mSquadBox.Items.RemoveAt(mSquadBox.ItemIndex);
				if (mSquadBox.Items.Count > 0)
				{
					mSquadBox.ItemIndex = 0;
				}
				else
				{
					mSquadBox.ItemIndex = -1;
				}
			}
		};
		Add(button2);
		Label label = new Label(Manager);
		label.Init();
		label.Left = label.Margins.Left;
		label.Top = mSquadBox.Top + mSquadBox.Height + mSquadBox.Margins.Bottom + label.Margins.Top;
		label.Text = "Perk";
		label.Width = 75;
		Add(label);
		ComboBox perkBox = new ComboBox(Manager);
		perkBox.Init();
		perkBox.Left = label.Left + label.Width + label.Margins.Right + perkBox.Margins.Left;
		perkBox.Top = mSquadBox.Top + mSquadBox.Height + mSquadBox.Margins.Bottom + label.Margins.Top;
		perkBox.Width = 300;
		foreach (FormationPerk value2 in Enum.GetValues(typeof(FormationPerk)))
		{
			perkBox.Items.Add(new ListItem(Formation.PerkName(value2), Formation.PerkDescription(value2)));
		}
		Military military = GnomanEmpire.Instance.Fortress.Military;
		perkBox.ItemIndexChanged += delegate
		{
			Formation formation5 = null;
			if (mSquadBox.ItemIndex >= 0 && mSquadBox.ItemIndex < military.Formations.Count)
			{
				formation5 = military.Formations[mSquadBox.ItemIndex];
			}
			if (formation5 != null)
			{
				formation5.Perk = (FormationPerk)perkBox.ItemIndex;
			}
		};
		Add(perkBox);
		mPositions = new PositionSlotUI[5];
		Label label2 = new Label(Manager);
		label2.Init();
		label2.Left = label2.Margins.Left;
		label2.Top = label.Top + label.Height + label.Margins.Bottom + label2.Margins.Top;
		label2.Text = "Leader";
		label2.Width = 75;
		Add(label2);
		mPositions[0] = new PositionSlotUI(Manager);
		mPositions[0].mPositionBox.Width = 300;
		mPositions[0].mPositionBox.Left = label2.Left + label2.Width + label2.Margins.Right + mPositions[0].mPositionBox.Margins.Left;
		mPositions[0].mPositionBox.Top = label.Top + label.Height + label.Margins.Bottom + mPositions[0].mPositionBox.Margins.Top;
		Add(mPositions[0].mPositionBox);
		int yPos = mPositions[0].mPositionBox.Top + mPositions[0].mPositionBox.Height + mPositions[0].mPositionBox.Margins.Bottom;
		for (int i = 1; i < mPositions.Length; i += 2)
		{
			PositionSlotUI positionSlotUI = CreatePositionBox(i, 0, yPos);
			CreatePositionBox(i + 1, positionSlotUI.mPositionBox.Left + positionSlotUI.mPositionBox.Width + positionSlotUI.mPositionBox.Margins.Right, yPos);
			yPos = positionSlotUI.mPositionBox.Top + positionSlotUI.mPositionBox.Height + positionSlotUI.mPositionBox.Margins.Bottom;
		}
		Control mPositionBox = mPositions[mPositions.Length - 1].mPositionBox;
		CheckBox attackBox = new CheckBox(Manager);
		attackBox.Init();
		attackBox.Left = attackBox.Margins.Left;
		attackBox.Top = mPositionBox.Top + mPositionBox.Height + mPositionBox.Margins.Bottom + attackBox.Margins.Top;
		attackBox.Width = 250;
		attackBox.Text = "Perform attack orders";
		attackBox.ToolTip.Text = "Attack targets that you have called out";
		attackBox.Click += delegate
		{
			Formation formation4 = null;
			if (mSquadBox.ItemIndex >= 0 && mSquadBox.ItemIndex < military.Formations.Count)
			{
				formation4 = military.Formations[mSquadBox.ItemIndex];
			}
			if (formation4 != null)
			{
				formation4.CarryOutAttackOrders = attackBox.Checked;
			}
		};
		Add(attackBox);
		CheckBox defendBox = new CheckBox(Manager);
		defendBox.Init();
		defendBox.Left = defendBox.Margins.Left;
		defendBox.Top = attackBox.Top + attackBox.Height + attackBox.Margins.Bottom + defendBox.Margins.Top;
		defendBox.Width = 250;
		defendBox.Text = "Defend gnomes";
		defendBox.ToolTip.Text = "Attack enemies that have been spotted by other gnomes";
		defendBox.Click += delegate
		{
			Formation formation3 = null;
			if (mSquadBox.ItemIndex >= 0 && mSquadBox.ItemIndex < military.Formations.Count)
			{
				formation3 = military.Formations[mSquadBox.ItemIndex];
			}
			if (formation3 != null)
			{
				formation3.DefendGnomes = defendBox.Checked;
			}
		};
		Add(defendBox);
		CheckBox avoidBox = new CheckBox(Manager);
		avoidBox.Init();
		avoidBox.Left = avoidBox.Margins.Left;
		avoidBox.Top = defendBox.Top + defendBox.Height + defendBox.Margins.Bottom + avoidBox.Margins.Top;
		avoidBox.Width = 250;
		avoidBox.Text = "Avoid enemies";
		avoidBox.ToolTip.Text = "Attempt to avoid combat if possible";
		avoidBox.Click += delegate
		{
			Formation formation2 = null;
			if (mSquadBox.ItemIndex >= 0 && mSquadBox.ItemIndex < military.Formations.Count)
			{
				formation2 = military.Formations[mSquadBox.ItemIndex];
			}
			if (formation2 != null)
			{
				formation2.AvoidEnemies = avoidBox.Checked;
			}
		};
		Add(avoidBox);
		mSquadBox.ItemIndexChanged += delegate
		{
			if (mSquadBox.ItemIndex == -1)
			{
				mSquadBox.Text = "";
				PositionSlotUI[] array = mPositions;
				foreach (PositionSlotUI positionSlotUI2 in array)
				{
					positionSlotUI2.mPositionBox.Items.Clear();
					positionSlotUI2.mPositionBox.ItemIndex = -1;
					positionSlotUI2.mPositionBox.Text = "";
				}
				perkBox.ItemIndex = 0;
				attackBox.Checked = false;
				defendBox.Checked = false;
				avoidBox.Checked = false;
			}
			else
			{
				Formation formation = GnomanEmpire.Instance.Fortress.Military.Formations[mSquadBox.ItemIndex];
				for (uint num = 0u; num < formation.Positions.Length; num++)
				{
					mPositions[num].SelectPosition(mSquadBox.ItemIndex, num);
				}
				perkBox.ItemIndex = (int)formation.Perk;
				attackBox.Checked = formation.CarryOutAttackOrders;
				defendBox.Checked = formation.DefendGnomes;
				avoidBox.Checked = formation.AvoidEnemies;
			}
		};
		mSquadBox.ItemIndex = 0;
	}

	private PositionSlotUI CreatePositionBox(int index, int xPos, int yPos)
	{
		mPositions[index] = new PositionSlotUI(Manager);
		mPositions[index].mPositionBox.Left = xPos + mPositions[index].mPositionBox.Margins.Left;
		mPositions[index].mPositionBox.Top = yPos + mPositions[index].mPositionBox.Margins.Top;
		Add(mPositions[index].mPositionBox);
		return mPositions[index];
	}

	public override void OnActivate()
	{
		PositionSlotUI[] array = mPositions;
		foreach (PositionSlotUI positionSlotUI in array)
		{
			positionSlotUI.PopulatePositions();
		}
		mSquadBox.ItemIndex = 0;
	}
}
