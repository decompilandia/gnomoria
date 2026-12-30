using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class ReversePressurePlateJob : Job
{
	public ReversePressurePlateJob(Vector3 position, ToggleSwitchJobData data)
		: base(JobType.ReversePressurePlate, position, adjacent: true, 0f, data)
	{
	}

	public ReversePressurePlateJob(BinaryReader reader)
		: base(reader)
	{
		mData = new ToggleSwitchJobData(reader);
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		mData.Serialize(writer);
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		GetData().ToggleSwitch.ToggleReversed();
	}

	private ToggleSwitchJobData GetData()
	{
		return base.Data as ToggleSwitchJobData;
	}
}
