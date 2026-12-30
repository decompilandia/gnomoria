using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class TurnCrankJob : Job
{
	public TurnCrankJob(Vector3 position, PowersourceJobData data)
		: base(JobType.TurnCrank, position, adjacent: false, 1f, data)
	{
	}

	public TurnCrankJob(BinaryReader reader)
		: base(reader)
	{
		mData = new PowersourceJobData(reader);
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		mData.Serialize(writer);
	}

	public override bool Progress(Character character, float dt)
	{
		mProgression += ((dt == 0f) ? 0.01f : dt);
		return false;
	}

	private PowersourceJobData GetData()
	{
		return base.Data as PowersourceJobData;
	}
}
