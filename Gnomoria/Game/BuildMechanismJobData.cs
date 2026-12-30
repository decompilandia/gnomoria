using System.IO;
using GameLibrary;

namespace Game;

public class BuildMechanismJobData : JobData
{
	private string mMechanismID;

	private CameraOrientation mOrientation;

	public string MechanismID => mMechanismID;

	public CameraOrientation Orientation => mOrientation;

	public BuildMechanismJobData(string mechanismID, CameraOrientation orientation = CameraOrientation.FrontLeft)
	{
		mMechanismID = mechanismID;
		mOrientation = orientation;
	}

	public BuildMechanismJobData(BinaryReader reader)
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion < 79)
		{
			mMechanismID = ((MechanismID)reader.ReadInt32()).ToString();
		}
		else
		{
			mMechanismID = reader.ReadString();
		}
		mOrientation = (CameraOrientation)reader.ReadInt32();
	}

	public override void Serialize(BinaryWriter writer)
	{
		writer.Write(mMechanismID);
		writer.Write((int)mOrientation);
	}
}
