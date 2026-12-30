using System.Collections.Generic;
using System.IO;
using GameLibrary;

namespace Game;

public class Squad
{
	private string mName;

	private Formation mFormation;

	private Character[] mMembers;

	private MilitaryStation[] mStations;

	private List<Character> mAttackTargets;

	private List<Character> mDontDefendTargets;

	public string Name
	{
		get
		{
			return mName;
		}
		set
		{
			mName = value;
		}
	}

	public Formation Formation => mFormation;

	public Character[] Members => mMembers;

	public Character SquadLeader => mMembers[0];

	public MilitaryStation Station => mStations[MilitaryStation.CurrentShift()];

	public Squad(string name)
	{
		mName = name;
		mFormation = null;
		mMembers = new Character[5];
		mStations = new MilitaryStation[3];
		for (int i = 0; i < mStations.Length; i++)
		{
			mStations[i] = null;
		}
		mAttackTargets = new List<Character>();
		mDontDefendTargets = new List<Character>();
	}

	public Squad(BinaryReader reader, Military military)
	{
		mName = reader.ReadString();
		int num = reader.ReadInt32();
		mFormation = null;
		if (num >= 0 && num < military.Formations.Count)
		{
			mFormation = military.Formations[num];
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		mMembers = new Character[5];
		for (uint num2 = 0u; num2 < mMembers.Length; num2++)
		{
			AddMember(num2, entityManager.Entity(reader.ReadUInt32()) as Character);
		}
		mStations = new MilitaryStation[3];
		for (int i = 0; i < mStations.Length; i++)
		{
			mStations[i] = null;
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 4)
		{
			bool flag = reader.ReadBoolean();
			int num3 = reader.ReadInt32();
			if (num3 > -1)
			{
				MilitaryStation militaryStation = ((!flag) ? ((MilitaryStation)military.GuardStations[num3]) : ((MilitaryStation)military.PatrolRoutes[num3]));
				militaryStation.AssignSquad(this, 0);
				militaryStation.AssignSquad(this, 1);
				militaryStation.AssignSquad(this, 2);
			}
		}
		else
		{
			int num4 = ((GnomanEmpire.Instance.LoadingSaveVersion < 55) ? 1 : 3);
			for (int i = 0; i < num4; i++)
			{
				int num5 = reader.ReadInt32();
				if (num5 <= -1)
				{
					continue;
				}
				MilitaryStationType militaryStationType = (MilitaryStationType)num5;
				int num3 = reader.ReadInt32();
				if (num3 <= -1)
				{
					continue;
				}
				MilitaryStation militaryStation = null;
				switch (militaryStationType)
				{
				case MilitaryStationType.GuardArea:
					militaryStation = military.GuardStations[num3];
					break;
				case MilitaryStationType.PatrolRoute:
					militaryStation = military.PatrolRoutes[num3];
					break;
				case MilitaryStationType.TrainingStation:
					militaryStation = military.TrainingStations[num3];
					break;
				}
				if (militaryStation != null)
				{
					militaryStation.AssignSquad(this, i);
					if (num4 == 1)
					{
						militaryStation.AssignSquad(this, 1);
						militaryStation.AssignSquad(this, 2);
					}
				}
			}
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 37)
		{
			int num6 = reader.ReadInt32();
			mAttackTargets = new List<Character>(num6);
			for (int i = 0; i < num6; i++)
			{
				if (entityManager.Entity(reader.ReadUInt32()) is Character item)
				{
					mAttackTargets.Add(item);
				}
			}
			num6 = reader.ReadInt32();
			mDontDefendTargets = new List<Character>(num6);
			for (int i = 0; i < num6; i++)
			{
				if (entityManager.Entity(reader.ReadUInt32()) is Character item2)
				{
					mDontDefendTargets.Add(item2);
				}
			}
		}
		else
		{
			mAttackTargets = new List<Character>();
			mDontDefendTargets = new List<Character>();
		}
	}

	public void Serialize(BinaryWriter writer)
	{
		Military military = GnomanEmpire.Instance.Fortress.Military;
		writer.Write(mName);
		writer.Write(military.Formations.IndexOf(mFormation));
		for (int i = 0; i < mMembers.Length; i++)
		{
			if (mMembers[i] == null)
			{
				writer.Write(uint.MaxValue);
			}
			else
			{
				writer.Write(mMembers[i].ID);
			}
		}
		MilitaryStation[] array = mStations;
		foreach (MilitaryStation militaryStation in array)
		{
			if (militaryStation == null)
			{
				writer.Write(-1);
				continue;
			}
			writer.Write((int)militaryStation.Type);
			switch (militaryStation.Type)
			{
			case MilitaryStationType.GuardArea:
				writer.Write(military.GuardStations.IndexOf(militaryStation as GuardStation));
				break;
			case MilitaryStationType.PatrolRoute:
				writer.Write(military.PatrolRoutes.IndexOf(militaryStation as PatrolRoute));
				break;
			case MilitaryStationType.TrainingStation:
				writer.Write(military.TrainingStations.IndexOf(militaryStation as TrainingStation));
				break;
			}
		}
		writer.Write(mAttackTargets.Count);
		foreach (Character mAttackTarget in mAttackTargets)
		{
			writer.Write(mAttackTarget.ID);
		}
		writer.Write(mDontDefendTargets.Count);
		foreach (Character mDontDefendTarget in mDontDefendTargets)
		{
			writer.Write(mDontDefendTarget.ID);
		}
	}

	public void SetFormation(Formation formation)
	{
		mFormation = formation;
	}

	public void RemoveFormation()
	{
		mFormation = null;
	}

	public void AddMember(uint positionIndex, Character member)
	{
		if (positionIndex < 5 && mMembers[positionIndex] != member)
		{
			if (mMembers[positionIndex] != null)
			{
				mMembers[positionIndex].LeaveSquad();
			}
			if (member.Squad != null)
			{
				member.LeaveSquad();
			}
			mMembers[positionIndex] = member;
			member.JoinSquad(this);
		}
	}

	public void RemoveMember(Character member)
	{
		if (member == null)
		{
			return;
		}
		for (int i = 0; i < mMembers.Length; i++)
		{
			if (mMembers[i] == member)
			{
				mMembers[i].LeaveSquad();
				mMembers[i] = null;
				break;
			}
		}
	}

	public void RemoveMember(uint positionIndex)
	{
		if (positionIndex < 5)
		{
			if (mMembers[positionIndex] != null)
			{
				mMembers[positionIndex].LeaveSquad();
			}
			mMembers[positionIndex] = null;
		}
	}

	public void LeavingSquad(Character member)
	{
		if (member == null)
		{
			return;
		}
		for (int i = 0; i < mMembers.Length; i++)
		{
			if (mMembers[i] == member)
			{
				mMembers[i] = null;
			}
		}
	}

	public void Disband()
	{
		Character[] array = mMembers;
		foreach (Character member in array)
		{
			RemoveMember(member);
		}
	}

	public SquadPosition Position(Character member)
	{
		return Position(PositionIndex(member));
	}

	public uint PositionIndex(Character member)
	{
		if (member == null)
		{
			return uint.MaxValue;
		}
		for (uint num = 0u; num < mMembers.Length; num++)
		{
			if (mMembers[num] == member)
			{
				return num;
			}
		}
		return uint.MaxValue;
	}

	public SquadPosition Position(uint positionIndex)
	{
		if (mFormation == null || positionIndex >= mFormation.Positions.Length)
		{
			return null;
		}
		return mFormation.Positions[positionIndex];
	}

	public MilitaryStation GetStation(int shift)
	{
		if (shift < 0 || shift >= mStations.Length)
		{
			return null;
		}
		return mStations[shift];
	}

	public void AssignStation(MilitaryStation station, int shift)
	{
		if (shift >= 0 && shift < mStations.Length)
		{
			GetStation(shift)?.RemoveSquad(shift);
			mStations[shift] = station;
		}
	}

	public void UnassignStation(int shift)
	{
		if (shift >= 0 && shift < mStations.Length)
		{
			GetStation(shift)?.RemoveSquad(shift);
			mStations[shift] = null;
		}
	}

	public Character SquadLeaderTarget()
	{
		if (SquadLeader != null)
		{
			return SquadLeader.CurrentTarget;
		}
		return null;
	}

	public void AddAttackTarget(Character enemy)
	{
		if (!mAttackTargets.Contains(enemy))
		{
			mAttackTargets.Add(enemy);
			mDontDefendTargets.Remove(enemy);
		}
	}

	public void RemoveAttackTarget(Character enemy)
	{
		if (mAttackTargets.Remove(enemy))
		{
			if (!mDontDefendTargets.Contains(enemy))
			{
				mDontDefendTargets.Add(enemy);
			}
			Character[] array = mMembers;
			for (int i = 0; i < array.Length; i++)
			{
				array[i]?.RemovingAttackTarget(enemy);
			}
		}
	}

	public void RemoveDefendTarget(Character enemy)
	{
		mDontDefendTargets.Remove(enemy);
	}

	public bool IsAttackTarget(Character enemy)
	{
		return mAttackTargets.Contains(enemy);
	}

	public bool DontDefendTarget(Character enemy)
	{
		return mDontDefendTargets.Contains(enemy);
	}

	public Character FindAttackTarget(Character character)
	{
		foreach (Character mAttackTarget in mAttackTargets)
		{
			if (!character.ShouldRunFromTarget(mAttackTarget) && character.CanTarget(mAttackTarget))
			{
				return mAttackTarget;
			}
		}
		return null;
	}

	public float FormationMoveSpeedBonus()
	{
		return 1f;
	}

	public float FormationVisionBonus()
	{
		if (mFormation == null || mFormation.Perk != FormationPerk.KeepYourEyesOpen)
		{
			return 1f;
		}
		float num = 0f;
		Character[] array = mMembers;
		foreach (Character character in array)
		{
			if (character != null)
			{
				num += 5f;
			}
		}
		return 1f + num * 0.01f;
	}

	public float FormationRangedDamageBonus()
	{
		if (mFormation == null || mFormation.Perk != FormationPerk.FiringSquad)
		{
			return 1f;
		}
		float num = 0f;
		Character[] array = mMembers;
		foreach (Character character in array)
		{
			if (character != null && character.Body.MaxRange() > 2f)
			{
				num += 2f;
			}
		}
		return 1f + num * 0.01f;
	}

	public float FormationMeleeDamageBonus()
	{
		if (mFormation == null || mFormation.Perk != FormationPerk.BestDefense)
		{
			return 1f;
		}
		float num = 0f;
		Character[] array = mMembers;
		foreach (Character character in array)
		{
			if (character != null && character.Body.MaxRange() <= 2f)
			{
				num += 2f;
			}
		}
		return 1f + num * 0.01f;
	}

	public float FormationAttackSpeedBonus()
	{
		if (mFormation == null || mFormation.Perk != FormationPerk.FireAtWill)
		{
			return 1f;
		}
		float num = 0f;
		Character[] array = mMembers;
		foreach (Character character in array)
		{
			if (character != null && character.Body.MaxRange() <= 2f)
			{
				num += 8.33333f;
			}
		}
		return 1f + num * 0.01f;
	}

	public float FormationAttackSkillBonus()
	{
		if (mFormation == null || mFormation.Perk != FormationPerk.SuppressiveFire)
		{
			return 1f;
		}
		float num = 0f;
		Character[] array = mMembers;
		foreach (Character character in array)
		{
			if (character != null && character.Body.MaxRange() > 2f)
			{
				num += 8.33333f;
			}
		}
		return 1f + num * 0.01f;
	}

	public float FormationBlockChanceBonus()
	{
		if (mFormation == null || mFormation.Perk != FormationPerk.ShieldWall)
		{
			return 1f;
		}
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		UniformSettings uniformSettings = GnomanEmpire.Instance.GameDefs.UniformSettings;
		float num = 0f;
		Character[] array = mMembers;
		foreach (Character character in array)
		{
			if (character == null)
			{
				continue;
			}
			foreach (Item heldItem in character.Body.HeldItems)
			{
				if (uniformSettings.IsShield(heldItem.ItemID))
				{
					num += 2f;
					break;
				}
			}
		}
		return 1f + num * 0.01f;
	}

	public float FormationBlockRateBonus()
	{
		if (mFormation == null || mFormation.Perk != FormationPerk.ShieldWall)
		{
			return 1f;
		}
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		UniformSettings uniformSettings = GnomanEmpire.Instance.GameDefs.UniformSettings;
		float num = 0f;
		Character[] array = mMembers;
		foreach (Character character in array)
		{
			if (character == null)
			{
				continue;
			}
			foreach (Item heldItem in character.Body.HeldItems)
			{
				if (uniformSettings.IsShield(heldItem.ItemID))
				{
					num += 2f;
					break;
				}
			}
		}
		return 1f - num * 0.01f;
	}

	public float CommanderDamageBonus(Character squadMember)
	{
		Character[] array = mMembers;
		foreach (Character character in array)
		{
			if (character == squadMember || character == null || squadMember.CurrentTarget != character.CurrentTarget)
			{
				continue;
			}
			SquadPosition squadPosition = character.SquadPosition();
			if (squadPosition != null && squadPosition.Perk == SquadPositionPerk.Commander)
			{
				List<Item> list = character.Body.EquippedItemsInSlot(EquipmentType.Head);
				if (list.Count == 0)
				{
					return 1.1f;
				}
			}
		}
		return 1f;
	}
}
