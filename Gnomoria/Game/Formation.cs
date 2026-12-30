using System.IO;

namespace Game;

public class Formation
{
	public const uint NumberOfPositions = 5u;

	private string mName;

	private SquadPosition[] mPositions;

	private FormationPerk mPerk;

	private bool mDefendGnomes;

	private bool mCarryOutAttackOrders;

	private bool mAvoidEnemies;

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

	public SquadPosition[] Positions => mPositions;

	public FormationPerk Perk
	{
		get
		{
			return mPerk;
		}
		set
		{
			mPerk = value;
		}
	}

	public bool DefendGnomes
	{
		get
		{
			return mDefendGnomes;
		}
		set
		{
			mDefendGnomes = value;
		}
	}

	public bool CarryOutAttackOrders
	{
		get
		{
			return mCarryOutAttackOrders;
		}
		set
		{
			mCarryOutAttackOrders = value;
		}
	}

	public bool AvoidEnemies
	{
		get
		{
			return mAvoidEnemies;
		}
		set
		{
			mAvoidEnemies = value;
		}
	}

	public Formation(string name)
	{
		mName = name;
		mPositions = new SquadPosition[5];
		mPerk = FormationPerk.None;
		mDefendGnomes = false;
		mCarryOutAttackOrders = true;
		mAvoidEnemies = false;
	}

	public Formation(BinaryReader reader, Military military)
	{
		mName = reader.ReadString();
		mPositions = new SquadPosition[5];
		for (int i = 0; i < mPositions.Length; i++)
		{
			int num = reader.ReadInt32();
			if (num > -1)
			{
				mPositions[i] = military.Positions[num];
			}
			else
			{
				mPositions[i] = null;
			}
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 11)
		{
			mPerk = FormationPerk.None;
			mDefendGnomes = false;
			mCarryOutAttackOrders = true;
			mAvoidEnemies = false;
			return;
		}
		mPerk = (FormationPerk)reader.ReadInt32();
		mDefendGnomes = reader.ReadBoolean();
		mCarryOutAttackOrders = reader.ReadBoolean();
		mAvoidEnemies = reader.ReadBoolean();
		if (GnomanEmpire.Instance.LoadingSaveVersion < 48 && mPerk > FormationPerk.None)
		{
			mPerk--;
		}
	}

	public void Serialize(BinaryWriter writer)
	{
		Military military = GnomanEmpire.Instance.Fortress.Military;
		writer.Write(mName);
		for (int i = 0; i < mPositions.Length; i++)
		{
			writer.Write(military.Positions.IndexOf(mPositions[i]));
		}
		writer.Write((int)mPerk);
		writer.Write(mDefendGnomes);
		writer.Write(mCarryOutAttackOrders);
		writer.Write(mAvoidEnemies);
	}

	public void SetPosition(uint positionIndex, SquadPosition position)
	{
		if (positionIndex < 5)
		{
			mPositions[positionIndex] = position;
		}
	}

	public void RemovePosition(uint positionIndex)
	{
		if (positionIndex < 5)
		{
			mPositions[positionIndex] = null;
		}
	}

	public static string PerkName(FormationPerk perk)
	{
		return perk switch
		{
			FormationPerk.None => "None", 
			FormationPerk.KeepYourEyesOpen => "Keep Your Eyes Open", 
			FormationPerk.ShieldWall => "Shield Wall", 
			FormationPerk.BestDefense => "The Best Defense...", 
			FormationPerk.FiringSquad => "Firing Squad", 
			FormationPerk.FireAtWill => "Fire At Will", 
			FormationPerk.SuppressiveFire => "Suppressive Fire", 
			_ => "", 
		};
	}

	public static string PerkDescription(FormationPerk perk)
	{
		return perk switch
		{
			FormationPerk.KeepYourEyesOpen => "Increased vision range for each active position", 
			FormationPerk.ShieldWall => "Increased block chance and block rate\nfor each member with a shield", 
			FormationPerk.BestDefense => "Increased melee weapon damage\nfor each member with a melee weapon", 
			FormationPerk.FiringSquad => "Increased ranged weapon damage\nfor each member with a ranged weapon", 
			FormationPerk.FireAtWill => "Increased ranged attack speed\nfor each member with a melee weapon", 
			FormationPerk.SuppressiveFire => "Decreased enemy defense in melee combat\nfor each member with a ranged weapon", 
			_ => "", 
		};
	}
}
