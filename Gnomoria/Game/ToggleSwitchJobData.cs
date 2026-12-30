using System.IO;

namespace Game;

public class ToggleSwitchJobData : JobData
{
	private ToggleSwitch mToggleSwitch;

	public ToggleSwitch ToggleSwitch => mToggleSwitch;

	public ToggleSwitchJobData(ToggleSwitch toggleSwitch)
	{
		mToggleSwitch = toggleSwitch;
	}

	public ToggleSwitchJobData(BinaryReader reader)
	{
		mToggleSwitch = GnomanEmpire.Instance.EntityManager.Entity(reader.ReadUInt32()) as ToggleSwitch;
	}

	public override void Serialize(BinaryWriter writer)
	{
		writer.Write(mToggleSwitch.ID);
	}
}
