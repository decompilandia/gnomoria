using System.IO;
using GameLibrary;

namespace Game;

public class BuildConstructionJobData : JobData
{
	private string mConstructionID;

	private CameraOrientation mOrientation;

	public string ConstructionID => mConstructionID;

	public CameraOrientation Orientation => mOrientation;

	public BuildConstructionJobData(string constructionID, CameraOrientation orientation = CameraOrientation.FrontLeft)
	{
		mConstructionID = constructionID;
		mOrientation = orientation;
	}

	public BuildConstructionJobData(BinaryReader reader)
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion < 74)
		{
			mConstructionID = ((ConstructionID)reader.ReadInt32()).ToString();
		}
		else
		{
			mConstructionID = reader.ReadString();
		}
		mOrientation = (CameraOrientation)reader.ReadInt32();
	}

	public override void Serialize(BinaryWriter writer)
	{
		writer.Write(mConstructionID);
		writer.Write((int)mOrientation);
	}
}
