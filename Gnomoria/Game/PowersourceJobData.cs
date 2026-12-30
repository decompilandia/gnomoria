using System.IO;

namespace Game;

public class PowersourceJobData : JobData
{
	private Powersource mPowersource;

	public Powersource Powersource => mPowersource;

	public PowersourceJobData(Powersource powersource)
	{
		mPowersource = powersource;
	}

	public PowersourceJobData(BinaryReader reader)
	{
		mPowersource = GnomanEmpire.Instance.EntityManager.Entity(reader.ReadUInt32()) as Powersource;
	}

	public override void Serialize(BinaryWriter writer)
	{
		writer.Write(mPowersource.ID);
	}
}
