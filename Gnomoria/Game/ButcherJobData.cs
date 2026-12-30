using System.IO;

namespace Game;

public class ButcherJobData : JobData
{
	private uint mWorkshopID;

	public uint WorkshopID => mWorkshopID;

	public ButcherJobData(uint workshopID)
	{
		mWorkshopID = workshopID;
	}

	public ButcherJobData(BinaryReader reader)
	{
		mWorkshopID = reader.ReadUInt32();
	}

	public override void Serialize(BinaryWriter writer)
	{
		writer.Write(mWorkshopID);
	}
}
