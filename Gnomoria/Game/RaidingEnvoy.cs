using System.IO;

namespace Game;

public class RaidingEnvoy : Envoy
{
	private bool mReturningEmptyHanded;

	private uint mCollectedValue;

	public bool IsReturningEmptyHanded => mReturningEmptyHanded;

	public uint CollectedValue => mCollectedValue;

	public RaidingEnvoy(float time, float strength, EnvoyState state = EnvoyState.Departing)
		: base(EnvoyType.Raid, time, strength, state)
	{
		mReturningEmptyHanded = false;
		mCollectedValue = 0u;
	}

	public RaidingEnvoy(BinaryReader reader)
		: base(reader)
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 54)
		{
			mReturningEmptyHanded = reader.ReadBoolean();
			if (GnomanEmpire.Instance.LoadingSaveVersion < 55)
			{
				mCollectedValue = 0u;
			}
			else
			{
				mCollectedValue = reader.ReadUInt32();
			}
		}
		else
		{
			mReturningEmptyHanded = false;
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mReturningEmptyHanded);
		writer.Write(mCollectedValue);
	}

	public void ReturningEmptyHanded()
	{
		mReturningEmptyHanded = true;
	}

	public void Collected(Item item)
	{
		if (item != null)
		{
			mCollectedValue += item.Value();
		}
	}

	public bool FinishedRaiding()
	{
		return mReturningEmptyHanded || mCollectedValue >= DesiredRaidValue();
	}

	public uint DesiredRaidValue()
	{
		return GoblinFaction.DesiredRaidValue(base.Strength);
	}

	public void RecalculateStrength()
	{
		mStrength = GoblinFaction.AdjustedGoblinStrength();
	}
}
