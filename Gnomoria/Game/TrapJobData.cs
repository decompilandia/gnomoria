using System.IO;

namespace Game;

public class TrapJobData : JobData
{
	private Trap mTrap;

	public Trap Trap => mTrap;

	public TrapJobData(Trap trap)
	{
		mTrap = trap;
	}

	public TrapJobData(BinaryReader reader)
	{
		mTrap = GnomanEmpire.Instance.EntityManager.Entity(reader.ReadUInt32()) as Trap;
	}

	public override void Serialize(BinaryWriter writer)
	{
		writer.Write(mTrap.ID);
	}
}
