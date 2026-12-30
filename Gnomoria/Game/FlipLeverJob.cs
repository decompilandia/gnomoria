using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class FlipLeverJob : Job
{
	public FlipLeverJob(Vector3 position, ToggleSwitchJobData data)
		: base(JobType.FlipLever, position, adjacent: true, 1f, data)
	{
	}

	public FlipLeverJob(BinaryReader reader)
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
		GetData().ToggleSwitch.Toggle();
		GnomanEmpire.Instance.AudioManager.FireSFXEvent3D("FLIP_LEVER", Position);
	}

	private ToggleSwitchJobData GetData()
	{
		return base.Data as ToggleSwitchJobData;
	}
}
