using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;

namespace Game;

public class Handcrank : Powersource
{
	protected float mTurnCrankProgression;

	public float TurnCrankProgression
	{
		get
		{
			return mTurnCrankProgression;
		}
		set
		{
			mTurnCrankProgression = value;
		}
	}

	public Handcrank(Vector3 position, string mechanismID, List<Item> components)
		: base(position, mechanismID, components)
	{
		mTurnCrankProgression = 0f;
		mSFX = new SFXEvent("HAND_CRANK_RUNNING", Position);
	}

	public Handcrank(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		mTurnCrankProgression = reader.ReadSingle();
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		mSFX = new SFXEvent("HAND_CRANK_RUNNING", Position);
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mTurnCrankProgression);
	}

	public override int TypeID()
	{
		return 15;
	}

	public override void OnDelete()
	{
		base.OnDelete();
	}

	public override void Update(float dt)
	{
		if (!(mMechanismJob is TurnCrankJob turnCrankJob))
		{
			mSFX.Paused = true;
			mTurnCrankProgression = 0f;
			GnomanEmpire.Instance.EntityManager.RemoveFromUpdateList(this);
			return;
		}
		mSFX.Update();
		if (GnomanEmpire.Instance.World.Paused.Value)
		{
			mSFX.Paused = true;
		}
		else if (mSFX.Paused)
		{
			mSFX.Paused = false;
		}
		SetPowered(turnCrankJob.Progression > mTurnCrankProgression);
		mTurnCrankProgression = turnCrankJob.Progression;
	}

	public void ToggleCrank()
	{
		if (mMechanismJob == null)
		{
			TurnCrankProgression = 0f;
			mMechanismJob = new TurnCrankJob(Position, new PowersourceJobData(this));
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(mMechanismJob);
			GnomanEmpire.Instance.EntityManager.AddToUpdateList(this);
		}
		else
		{
			SetPowered(powered: false);
			mMechanismJob.RemoveJob();
			mMechanismJob = null;
		}
	}
}
