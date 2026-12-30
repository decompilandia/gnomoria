using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class ToggleEngineJob : Job
{
	public ToggleEngineJob(Vector3 position, PowersourceJobData data)
		: base(JobType.ToggleEngine, position, adjacent: true, 0f, data)
	{
	}

	public ToggleEngineJob(BinaryReader reader)
		: base(reader)
	{
		mData = new PowersourceJobData(reader);
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		mData.Serialize(writer);
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		SteamEngine steamEngine = GetData().Powersource as SteamEngine;
		steamEngine.ToggleEngine();
	}

	private PowersourceJobData GetData()
	{
		return base.Data as PowersourceJobData;
	}
}
