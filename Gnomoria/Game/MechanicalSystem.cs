using System.Collections.Generic;
using System.IO;

namespace Game;

public class MechanicalSystem
{
	private List<Mechanism> mMechanisms;

	private float mTotalPower;

	private float mRequiredPower;

	public float Power => mTotalPower;

	public float PowerRequired => mRequiredPower;

	public bool IsActive => mTotalPower >= mRequiredPower;

	public MechanicalSystem()
	{
		mMechanisms = new List<Mechanism>();
		mTotalPower = 0f;
	}

	public MechanicalSystem(BinaryReader reader)
	{
		mMechanisms = new List<Mechanism>();
		mTotalPower = 0f;
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		int num = reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			uint id = reader.ReadUInt32();
			Mechanism mechanism = entityManager.Entity(id) as Mechanism;
			mechanism.SetSystem(this);
		}
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mMechanisms.Count);
		foreach (Mechanism mMechanism in mMechanisms)
		{
			writer.Write(mMechanism.ID);
		}
	}

	public void OnSerializationComplete()
	{
		Update();
	}

	public void AddMechanism(Mechanism mechanism)
	{
		if (!mMechanisms.Contains(mechanism))
		{
			mMechanisms.Add(mechanism);
			if (mechanism.IsPowersource())
			{
				mTotalPower += mechanism.Power();
			}
			else
			{
				mRequiredPower += 0f - mechanism.Power();
			}
		}
	}

	public void RemoveMechanism(Mechanism mechanism)
	{
		if (mMechanisms.Remove(mechanism))
		{
			if (mechanism.IsPowersource())
			{
				mTotalPower -= mechanism.Power();
			}
			else
			{
				mRequiredPower -= 0f - mechanism.Power();
			}
		}
		if (mMechanisms.Count == 0)
		{
			GnomanEmpire.Instance.Fortress.RemoveMechanicalSystem(this);
		}
	}

	public void PowerChanged(float deltaPower)
	{
		mTotalPower += deltaPower;
		Update();
	}

	public void Update()
	{
		foreach (Mechanism mMechanism in mMechanisms)
		{
			mMechanism.OnSystemUpdate();
		}
	}
}
