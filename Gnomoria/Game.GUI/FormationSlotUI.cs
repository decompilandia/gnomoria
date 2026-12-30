using Game.GUI.Controls;

namespace Game.GUI;

public class FormationSlotUI
{
	public int SquadIndex;

	public ComboBox mFormationBox;

	public Label[] mPositionLabels;

	public FormationSlotUI(Manager manager)
	{
		SquadIndex = -1;
		mFormationBox = new ComboBox(manager);
		mFormationBox.Init();
		mFormationBox.Width = 300;
		ComboBox comboBox = mFormationBox;
		EventHandler value = delegate
		{
			if (mFormationBox.ItemIndex != -1)
			{
				Squad squad = GnomanEmpire.Instance.Fortress.Military.Squads[SquadIndex];
				if (mFormationBox.ItemIndex == 0)
				{
					squad.RemoveFormation();
					for (uint num = 0u; num < mPositionLabels.Length; num++)
					{
						mPositionLabels[num].Text = "";
					}
				}
				else
				{
					squad.SetFormation(GnomanEmpire.Instance.Fortress.Military.Formations[mFormationBox.ItemIndex - 1]);
					for (uint num = 0u; num < squad.Formation.Positions.Length; num++)
					{
						if (squad.Formation.Positions[num] == null)
						{
							mPositionLabels[num].Text = "EMPTY";
						}
						else
						{
							mPositionLabels[num].Text = squad.Formation.Positions[num].Name;
						}
					}
				}
			}
		};
		comboBox.ItemIndexChanged += value;
	}

	public void SelectFormation(int squadIndex)
	{
		SquadIndex = squadIndex;
		if (mFormationBox.Items.Count == 0)
		{
			PopulateFormations();
		}
		Squad squad = GnomanEmpire.Instance.Fortress.Military.Squads[SquadIndex];
		SetFormation(squad.Formation);
	}

	public void SetFormation(Formation formation)
	{
		if (formation == null)
		{
			mFormationBox.ItemIndex = 0;
			return;
		}
		Military military = GnomanEmpire.Instance.Fortress.Military;
		for (int i = 0; i < military.Formations.Count; i++)
		{
			if (formation == military.Formations[i])
			{
				mFormationBox.ItemIndex = i + 1;
				break;
			}
		}
	}

	public void PopulateFormations()
	{
		mFormationBox.Items.Clear();
		mFormationBox.Items.Add("NONE");
		foreach (Formation formation in GnomanEmpire.Instance.Fortress.Military.Formations)
		{
			mFormationBox.Items.Add(formation.Name);
		}
	}

	public void Clear()
	{
		mFormationBox.Items.Clear();
		mFormationBox.ItemIndex = -1;
		mFormationBox.Text = "";
		for (int i = 0; i < mPositionLabels.Length; i++)
		{
			mPositionLabels[i].Text = "";
		}
	}
}
