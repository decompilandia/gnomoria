using System.IO;

namespace Game;

public class SquadPosition
{
	private string mName;

	private Uniform mUniform;

	private SquadPositionPerk mPerk;

	private bool mAttackSquadLeaderTarget;

	private bool mPursueEnemies;

	private bool mStayAtMaxRange;

	private bool mRetreatWhenBleeding;

	private bool mRetreatToEquip;

	private bool mRetreatToFillAmmo;

	private float mPerkTimer;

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

	public Uniform Uniform => mUniform;

	public SquadPositionPerk Perk
	{
		get
		{
			return mPerk;
		}
		set
		{
			SetPerk(value);
		}
	}

	public bool AttackSquadLeaderTarget
	{
		get
		{
			return mAttackSquadLeaderTarget;
		}
		set
		{
			mAttackSquadLeaderTarget = value;
		}
	}

	public bool PursueEnemies
	{
		get
		{
			return mPursueEnemies;
		}
		set
		{
			mPursueEnemies = value;
		}
	}

	public bool StayAtMaxRange
	{
		get
		{
			return mStayAtMaxRange;
		}
		set
		{
			mStayAtMaxRange = value;
		}
	}

	public bool RetreatWhenBleeding
	{
		get
		{
			return mRetreatWhenBleeding;
		}
		set
		{
			mRetreatWhenBleeding = value;
		}
	}

	public bool RetreatToEquip
	{
		get
		{
			return mRetreatToEquip;
		}
		set
		{
			mRetreatToEquip = value;
		}
	}

	public bool RetreatToFillAmmo
	{
		get
		{
			return mRetreatToFillAmmo;
		}
		set
		{
			mRetreatToFillAmmo = value;
		}
	}

	public bool IsPerkReady => mPerkTimer <= 0f;

	public SquadPosition(string name)
	{
		mName = name;
		mUniform = null;
		mPerk = SquadPositionPerk.None;
		mAttackSquadLeaderTarget = false;
		mPursueEnemies = true;
		mStayAtMaxRange = false;
		mRetreatWhenBleeding = false;
		mRetreatToEquip = false;
		mRetreatToFillAmmo = false;
		mPerkTimer = 0f;
	}

	public SquadPosition(BinaryReader reader, Military military)
	{
		mName = reader.ReadString();
		int num = reader.ReadInt32();
		if (num >= 0 && num < military.Uniforms.Count)
		{
			mUniform = military.Uniforms[num];
		}
		else
		{
			mUniform = null;
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 11)
		{
			mPerk = SquadPositionPerk.None;
			mAttackSquadLeaderTarget = false;
			mPursueEnemies = true;
			mStayAtMaxRange = false;
			mRetreatWhenBleeding = false;
			mRetreatToEquip = false;
			mRetreatToFillAmmo = false;
		}
		else
		{
			mPerk = (SquadPositionPerk)reader.ReadInt32();
			mAttackSquadLeaderTarget = reader.ReadBoolean();
			mPursueEnemies = reader.ReadBoolean();
			mStayAtMaxRange = reader.ReadBoolean();
			mRetreatWhenBleeding = reader.ReadBoolean();
			if (GnomanEmpire.Instance.LoadingSaveVersion < 31 && mPerk == SquadPositionPerk.Taunt)
			{
				mPerk = SquadPositionPerk.None;
			}
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 37)
		{
			mRetreatToEquip = reader.ReadBoolean();
			mRetreatToFillAmmo = reader.ReadBoolean();
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 47)
		{
			mPerkTimer = reader.ReadSingle();
		}
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mName);
		writer.Write(GnomanEmpire.Instance.Fortress.Military.Uniforms.IndexOf(mUniform));
		writer.Write((int)mPerk);
		writer.Write(mAttackSquadLeaderTarget);
		writer.Write(mPursueEnemies);
		writer.Write(mStayAtMaxRange);
		writer.Write(mRetreatWhenBleeding);
		writer.Write(mRetreatToEquip);
		writer.Write(mRetreatToFillAmmo);
		writer.Write(mPerkTimer);
	}

	public bool Update(float dt)
	{
		if (mPerkTimer > 0f)
		{
			mPerkTimer -= dt;
			if (mPerkTimer < 0f)
			{
				ResetPerk();
				return true;
			}
		}
		return false;
	}

	private void ResetPerk()
	{
		if (mPerk == SquadPositionPerk.Taunt)
		{
			mPerkTimer = 2f;
		}
	}

	public void SetUniform(Uniform uniform)
	{
		mUniform = uniform;
	}

	public void RemoveUniform()
	{
		mUniform = null;
	}

	private void SetPerk(SquadPositionPerk perk)
	{
		if (perk != mPerk)
		{
			mPerk = perk;
			ResetPerk();
		}
	}

	public static string PerkName(SquadPositionPerk perk)
	{
		return perk switch
		{
			SquadPositionPerk.None => "None", 
			SquadPositionPerk.Highlander => "Highlander", 
			SquadPositionPerk.Frenzy => "Frenzy", 
			SquadPositionPerk.WayOfTheGnome => "Way of the Gnome", 
			SquadPositionPerk.Scout => "Scout", 
			SquadPositionPerk.Guard => "Guard", 
			SquadPositionPerk.Marksgnome => "Marksgnome", 
			SquadPositionPerk.Sharpshooter => "Sharpshooter", 
			SquadPositionPerk.FinishHim => "Finish Him", 
			SquadPositionPerk.Cripple => "Knock 'em Down", 
			SquadPositionPerk.Disarm => "Disarm", 
			SquadPositionPerk.Blind => "Aim for the Eyes", 
			SquadPositionPerk.Taunt => "Taunt", 
			SquadPositionPerk.Commander => "Commander", 
			SquadPositionPerk.SurvivalInstinct => "Survival Instinct", 
			SquadPositionPerk.Sneaky => "Sneaky", 
			SquadPositionPerk.Conservationist => "Conservationist", 
			SquadPositionPerk.Swashbuckler => "Swasbuckler", 
			_ => "", 
		};
	}

	public static string PerkDescription(SquadPositionPerk perk)
	{
		return perk switch
		{
			SquadPositionPerk.Highlander => "Increased 2 handed melee damage and chance to decapitate when no armor is equipped", 
			SquadPositionPerk.Frenzy => "Increased attack speed when wielding 2 weapons\nbut decreased chance to defend", 
			SquadPositionPerk.WayOfTheGnome => "Increased attack speed, attack damage, dodge chance and dodge rate\nwhen no armor or weapon is equipped", 
			SquadPositionPerk.Scout => "Increased move speed and vision range with torch", 
			SquadPositionPerk.Guard => "Increased block chance and rate", 
			SquadPositionPerk.Marksgnome => "Increased ranged weapon range and accuracy", 
			SquadPositionPerk.Sharpshooter => "Ranged damage increases with distance", 
			SquadPositionPerk.FinishHim => "Target nearby fallen enemies and do additional damage", 
			SquadPositionPerk.Cripple => "Higher chance to hit legs and feet", 
			SquadPositionPerk.Disarm => "Higher chance to hit hands and arms", 
			SquadPositionPerk.Blind => "Higher chance to hit eyes with ranged weapons", 
			SquadPositionPerk.Taunt => "Nearby enemies have a chance to change target to you", 
			SquadPositionPerk.Commander => "Target takes increased damage from other Squad members\nwhen no helmet is equipped", 
			SquadPositionPerk.SurvivalInstinct => "Increased move speed and dodge chance while bleeding", 
			SquadPositionPerk.Sneaky => "With a melee weapon equipped and wearing leather or no armor,\nthis gnome decreases enemy vision range and has bonus melee damage\nwhen target has a different target", 
			SquadPositionPerk.Conservationist => "Chance to not consume ammo when firing", 
			SquadPositionPerk.Swashbuckler => "Increased parry chance and increased pistol damage while in melee range", 
			_ => "", 
		};
	}
}
