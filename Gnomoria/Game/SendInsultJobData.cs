using System.IO;

namespace Game;

public class SendInsultJobData : JobData
{
	private uint mFactionID;

	public uint FactionID => mFactionID;

	public SendInsultJobData(uint factionID)
	{
		mFactionID = factionID;
	}

	public SendInsultJobData(BinaryReader reader)
	{
		mFactionID = reader.ReadUInt32();
	}

	public override void Serialize(BinaryWriter writer)
	{
		writer.Write(mFactionID);
	}
}
