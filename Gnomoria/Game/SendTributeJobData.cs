using System.IO;

namespace Game;

public class SendTributeJobData : JobData
{
	private uint mFactionID;

	public uint FactionID => mFactionID;

	public SendTributeJobData(uint factionID)
	{
		mFactionID = factionID;
	}

	public SendTributeJobData(BinaryReader reader)
	{
		mFactionID = reader.ReadUInt32();
	}

	public override void Serialize(BinaryWriter writer)
	{
		writer.Write(mFactionID);
	}
}
