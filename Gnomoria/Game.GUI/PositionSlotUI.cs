using Game.GUI.Controls;

namespace Game.GUI;

public class PositionSlotUI
{
	public int SquadIndex;

	public uint PositionSlot;

	public ComboBox mPositionBox;

	public PositionSlotUI(Manager manager)
	{
		SquadIndex = -1;
		PositionSlot = uint.MaxValue;
		mPositionBox = new ComboBox(manager);
		mPositionBox.Init();
		mPositionBox.Width = 300;
		ComboBox comboBox = mPositionBox;
		EventHandler value = delegate
		{
			if (mPositionBox.ItemIndex != -1)
			{
				Formation formation = GnomanEmpire.Instance.Fortress.Military.Formations[SquadIndex];
				if (mPositionBox.ItemIndex == 0)
				{
					formation.RemovePosition(PositionSlot);
				}
				else
				{
					formation.SetPosition(PositionSlot, GnomanEmpire.Instance.Fortress.Military.Positions[mPositionBox.ItemIndex - 1]);
				}
			}
		};
		comboBox.ItemIndexChanged += value;
		PopulatePositions();
	}

	public void SelectPosition(int squadIndex, uint positionSlot)
	{
		SquadIndex = squadIndex;
		PositionSlot = positionSlot;
		if (mPositionBox.Items.Count == 0)
		{
			PopulatePositions();
		}
		Formation formation = GnomanEmpire.Instance.Fortress.Military.Formations[SquadIndex];
		SquadPosition position = formation.Positions[PositionSlot];
		SetPosition(position);
	}

	public void SetPosition(SquadPosition position)
	{
		if (position == null)
		{
			mPositionBox.ItemIndex = 0;
			return;
		}
		Military military = GnomanEmpire.Instance.Fortress.Military;
		for (int i = 0; i < military.Positions.Count; i++)
		{
			if (position == military.Positions[i])
			{
				mPositionBox.ItemIndex = i + 1;
				break;
			}
		}
	}

	public void PopulatePositions()
	{
		mPositionBox.Items.Clear();
		mPositionBox.Items.Add("EMPTY");
		foreach (SquadPosition position in GnomanEmpire.Instance.Fortress.Military.Positions)
		{
			mPositionBox.Items.Add(position.Name);
		}
	}
}
