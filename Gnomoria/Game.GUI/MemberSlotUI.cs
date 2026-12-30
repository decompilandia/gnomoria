using System.Collections.Generic;
using System.Linq;
using Game.GUI.Controls;

namespace Game.GUI;

public class MemberSlotUI
{
	public int SquadIndex;

	public uint PositionSlot;

	public ComboBox mPositionBox;

	private Dictionary<int, Character> mIndexToCharacter;

	public Dictionary<int, Character> IndexToCharacter => mIndexToCharacter;

	public MemberSlotUI(Manager manager)
	{
		SquadIndex = -1;
		PositionSlot = uint.MaxValue;
		mIndexToCharacter = new Dictionary<int, Character>();
		mPositionBox = new ComboBox(manager);
		mPositionBox.Init();
		mPositionBox.Width = 300;
		mPositionBox.ListBox.Width = 300;
		mPositionBox.MaxItems = 9;
		ComboBox comboBox = mPositionBox;
		EventHandler value = delegate
		{
			if (mPositionBox.ItemIndex != -1)
			{
				Squad squad = GnomanEmpire.Instance.Fortress.Military.Squads[SquadIndex];
				if (mPositionBox.ItemIndex == 0)
				{
					squad.RemoveMember(PositionSlot);
				}
				else
				{
					squad.AddMember(PositionSlot, mIndexToCharacter[mPositionBox.ItemIndex - 1]);
				}
			}
		};
		comboBox.ItemIndexChanged += value;
	}

	public void SelectMember(int squadIndex, uint positionSlot)
	{
		SquadIndex = squadIndex;
		PositionSlot = positionSlot;
		if (mPositionBox.Items.Count == 0)
		{
			PopulateMembers();
		}
		Squad squad = GnomanEmpire.Instance.Fortress.Military.Squads[SquadIndex];
		Character member = squad.Members[PositionSlot];
		SetMember(member);
	}

	public void SetMember(Character member)
	{
		if (member == null)
		{
			mPositionBox.ItemIndex = 0;
			return;
		}
		int num = 0;
		Faction playerFaction = GnomanEmpire.Instance.World.AIDirector.PlayerFaction;
		IOrderedEnumerable<KeyValuePair<uint, Character>> orderedEnumerable = playerFaction.Members.OrderBy((KeyValuePair<uint, Character> kv) => kv.Key);
		foreach (KeyValuePair<uint, Character> item in orderedEnumerable)
		{
			if (item.Value == member)
			{
				mPositionBox.ItemIndex = num + 1;
			}
			num++;
		}
	}

	public void PopulateMembers()
	{
		mIndexToCharacter.Clear();
		mPositionBox.Items.Clear();
		mPositionBox.Items.Add("Vacant");
		int num = 0;
		Faction playerFaction = GnomanEmpire.Instance.World.AIDirector.PlayerFaction;
		IOrderedEnumerable<KeyValuePair<uint, Character>> orderedEnumerable = playerFaction.Members.OrderBy((KeyValuePair<uint, Character> kv) => kv.Key);
		foreach (KeyValuePair<uint, Character> item in orderedEnumerable)
		{
			mIndexToCharacter[num++] = item.Value;
			if (item.Value.Squad == null)
			{
				mPositionBox.Items.Add(new ListItem(item.Value.NameAndTitle(), item.Value.FormattedCombatSkills()));
			}
			else
			{
				mPositionBox.Items.Add(new ListItem($"{item.Value.NameAndTitle()} (S)", item.Value.FormattedCombatSkills()));
			}
		}
	}

	public void RepopulateMembers()
	{
		if (mPositionBox.Items.Count == 0)
		{
			return;
		}
		int num = 1;
		Faction playerFaction = GnomanEmpire.Instance.World.AIDirector.PlayerFaction;
		IOrderedEnumerable<KeyValuePair<uint, Character>> orderedEnumerable = playerFaction.Members.OrderBy((KeyValuePair<uint, Character> kv) => kv.Key);
		foreach (KeyValuePair<uint, Character> item in orderedEnumerable)
		{
			if (item.Value.Squad == null)
			{
				mPositionBox.Items[num++] = new ListItem(item.Value.NameAndTitle(), item.Value.FormattedCombatSkills());
			}
			else
			{
				mPositionBox.Items[num++] = new ListItem($"{item.Value.NameAndTitle()} (S)", item.Value.FormattedCombatSkills());
			}
		}
	}
}
