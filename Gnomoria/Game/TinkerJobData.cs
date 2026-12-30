using System.IO;

namespace Game;

public class TinkerJobData : JobData
{
	private uint mWorkshopID;

	public uint WorkshopID => mWorkshopID;

	public TinkerJobData(uint workshopID)
	{
		mWorkshopID = workshopID;
	}

	public TinkerJobData(BinaryReader reader)
	{
		mWorkshopID = reader.ReadUInt32();
	}

	public override void Serialize(BinaryWriter writer)
	{
		writer.Write(mWorkshopID);
	}
}
