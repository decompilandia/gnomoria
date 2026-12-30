using System.IO;

namespace Game;

public abstract class MilitaryStation : Designation
{
	private Squad[] mAssignedSquads;

	protected MilitaryStationType mType;

	public Squad AssignedSquad => mAssignedSquads[CurrentShift()];

	public MilitaryStationType Type => mType;

	public MilitaryStation(int level)
		: base(level)
	{
		mAssignedSquads = new Squad[3];
		for (int i = 0; i < mAssignedSquads.Length; i++)
		{
			mAssignedSquads[i] = null;
		}
	}

	public MilitaryStation(BinaryReader reader)
		: base(reader)
	{
		mAssignedSquads = new Squad[3];
		for (int i = 0; i < mAssignedSquads.Length; i++)
		{
			mAssignedSquads[i] = null;
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 4)
		{
			mType = (MilitaryStationType)reader.ReadInt32();
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write((int)mType);
	}

	public virtual Squad GetAssignedSquad(int shift)
	{
		if (shift < 0 || shift >= mAssignedSquads.Length)
		{
			return null;
		}
		return mAssignedSquads[shift];
	}

	public virtual void AssignSquad(Squad squad, int shift)
	{
		if (shift >= 0 && shift < mAssignedSquads.Length)
		{
			UnassignSquad(shift);
			mAssignedSquads[shift] = squad;
			if (mAssignedSquads[shift] != null)
			{
				mAssignedSquads[shift].AssignStation(this, shift);
			}
		}
	}

	public virtual void UnassignSquad(int shift)
	{
		if (shift >= 0 && shift < mAssignedSquads.Length)
		{
			if (mAssignedSquads[shift] != null)
			{
				mAssignedSquads[shift].UnassignStation(shift);
			}
			mAssignedSquads[shift] = null;
		}
	}

	public virtual void RemoveSquad(int shift)
	{
		if (shift >= 0 && shift < mAssignedSquads.Length)
		{
			mAssignedSquads[shift] = null;
		}
	}

	public override void Remove()
	{
		UnassignSquad(0);
		UnassignSquad(1);
		UnassignSquad(2);
		base.Remove();
	}

	public static int CurrentShift()
	{
		float value = GnomanEmpire.Instance.Region.Time.Value;
		float num = value / 600f;
		float num2 = num * 24f;
		if (num2 >= 6f && num2 < 14f)
		{
			return 0;
		}
		if (num2 >= 14f && num2 < 22f)
		{
			return 1;
		}
		return 2;
	}
}
