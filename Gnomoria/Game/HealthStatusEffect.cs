using System.IO;

namespace Game;

public class HealthStatusEffect
{
	private HealthStatusAilment mAilment;

	private float mAmount;

	private float mRecoveryRate;

	public HealthStatusAilment Ailment => mAilment;

	public float Amount
	{
		get
		{
			return mAmount;
		}
		set
		{
			mAmount = value;
		}
	}

	public float RecoveryRate
	{
		get
		{
			return mRecoveryRate;
		}
		set
		{
			mRecoveryRate = value;
		}
	}

	public HealthStatusEffect(HealthStatusAilment ailment, float amount, float recoveryrate)
	{
		mAilment = ailment;
		mAmount = amount;
		mRecoveryRate = recoveryrate;
	}

	public HealthStatusEffect(BinaryReader reader)
	{
		mAilment = (HealthStatusAilment)reader.ReadInt32();
		mAmount = reader.ReadSingle();
		mRecoveryRate = reader.ReadSingle();
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write((int)mAilment);
		writer.Write(mAmount);
		writer.Write(mRecoveryRate);
	}

	public bool Update(float dt)
	{
		mAmount -= mRecoveryRate * dt;
		if (mAmount < 0f)
		{
			return true;
		}
		return false;
	}
}
