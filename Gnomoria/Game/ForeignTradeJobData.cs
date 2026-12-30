using System.IO;

namespace Game;

public class ForeignTradeJobData : JobData
{
	private uint mFactionID;

	public uint FactionID => mFactionID;

	public ForeignTradeJobData(uint factionID)
	{
		mFactionID = factionID;
	}

	public ForeignTradeJobData(BinaryReader reader)
	{
		mFactionID = reader.ReadUInt32();
	}

	public override void Serialize(BinaryWriter writer)
	{
		writer.Write(mFactionID);
	}
}
