using System.IO;
using GameLibrary;

namespace Game;

public class BuildWorkshopJobData : JobData
{
	private string mWorkshopID;

	private CameraOrientation mOrientation;

	public string WorkshopID => mWorkshopID;

	public CameraOrientation Orientation
	{
		get
		{
			return mOrientation;
		}
		set
		{
			mOrientation = value;
		}
	}

	public BuildWorkshopJobData(string workshopID, CameraOrientation orientation = CameraOrientation.FrontLeft)
	{
		mWorkshopID = workshopID;
		mOrientation = orientation;
	}

	public BuildWorkshopJobData(BinaryReader reader)
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion < 74)
		{
			mWorkshopID = ((WorkshopID)reader.ReadInt32()).ToString();
		}
		else
		{
			mWorkshopID = reader.ReadString();
		}
		mOrientation = (CameraOrientation)reader.ReadInt32();
	}

	public override void Serialize(BinaryWriter writer)
	{
		writer.Write(mWorkshopID);
		writer.Write((int)mOrientation);
	}
}
