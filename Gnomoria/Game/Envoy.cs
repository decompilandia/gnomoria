using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;

namespace Game;

public class Envoy
{
	private EnvoyType mType;

	private EnvoyState mState;

	private float mChangeStateTime;

	protected float mStrength;

	private HashSet<uint> mMemberIDs;

	private Vector3 mExitPos;

	private uint mDeathCount;

	public EnvoyType Type => mType;

	public EnvoyState State => mState;

	public float Strength => mStrength;

	public int MemberCount => mMemberIDs.Count;

	public Vector3 ExitPos
	{
		get
		{
			return mExitPos;
		}
		set
		{
			mExitPos = value;
		}
	}

	public Envoy(EnvoyType type, float time, float strength, EnvoyState state = EnvoyState.Departing)
	{
		mType = type;
		mState = state;
		mChangeStateTime = time;
		mStrength = strength;
		mMemberIDs = new HashSet<uint>();
		mExitPos = new Vector3(-1f);
		mDeathCount = 0u;
	}

	public Envoy(BinaryReader reader)
	{
		mType = (EnvoyType)reader.ReadUInt32();
		mState = (EnvoyState)reader.ReadUInt32();
		mChangeStateTime = reader.ReadSingle();
		mStrength = reader.ReadSingle();
		int num = reader.ReadInt32();
		mMemberIDs = new HashSet<uint>();
		for (int i = 0; i < num; i++)
		{
			mMemberIDs.Add(reader.ReadUInt32());
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 54)
		{
			mExitPos = -Vector3.One;
			mDeathCount = 0u;
		}
		else
		{
			mExitPos = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
			mDeathCount = reader.ReadUInt32();
		}
	}

	public virtual void Serialize(BinaryWriter writer)
	{
		writer.Write((uint)mType);
		writer.Write((uint)mState);
		writer.Write(mChangeStateTime);
		writer.Write(mStrength);
		writer.Write(mMemberIDs.Count);
		foreach (uint mMemberID in mMemberIDs)
		{
			writer.Write(mMemberID);
		}
		writer.Write(mExitPos.X);
		writer.Write(mExitPos.Y);
		writer.Write(mExitPos.Z);
		writer.Write(mDeathCount);
	}

	public bool Update(float dt)
	{
		switch (mState)
		{
		case EnvoyState.Departing:
		{
			float num = GnomanEmpire.Instance.Region.TotalTime();
			if (num > mChangeStateTime)
			{
				mState = EnvoyState.OnLocation;
				return true;
			}
			return false;
		}
		case EnvoyState.Returning:
		{
			float num = GnomanEmpire.Instance.Region.TotalTime();
			if (num > mChangeStateTime)
			{
				mState = EnvoyState.Finished;
				return true;
			}
			return false;
		}
		default:
			return false;
		}
	}

	public void StallArrival(float stallAmount)
	{
		if (mState == EnvoyState.OnLocation)
		{
			mChangeStateTime += stallAmount;
			mState = EnvoyState.Departing;
		}
	}

	public void AddMember(uint id)
	{
		if (!mMemberIDs.Contains(id))
		{
			mMemberIDs.Add(id);
		}
	}

	public virtual bool MemberReturning(uint id)
	{
		return mMemberIDs.Remove(id);
	}

	public virtual bool MemberDied(uint id)
	{
		if (mMemberIDs.Remove(id))
		{
			mDeathCount++;
			return true;
		}
		return false;
	}

	public bool ContainsMember(uint id)
	{
		return mMemberIDs.Contains(id);
	}

	public void Return(float distance)
	{
		if (mMemberIDs.Count == 0 && mState == EnvoyState.OnLocation)
		{
			mState = EnvoyState.Returning;
			mChangeStateTime = distance + GnomanEmpire.Instance.Region.TotalTime();
		}
	}
}
