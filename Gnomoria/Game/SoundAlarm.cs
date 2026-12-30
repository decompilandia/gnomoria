using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class SoundAlarm : Job
{
	private bool mAlarmStatus;

	public bool AlarmStatus => mAlarmStatus;

	public SoundAlarm(Vector3 position, bool alarmStatus)
		: base(JobType.SoundAlarm, position, adjacent: true, 1f)
	{
		mAttributeUsed = CharacterAttributeType.Fitness;
		mAlarmStatus = alarmStatus;
	}

	public SoundAlarm(BinaryReader reader)
		: base(reader)
	{
		mAlarmStatus = reader.ReadBoolean();
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mAlarmStatus);
	}

	public override void Clear()
	{
		base.Clear();
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(Position);
		if (cell.EmbeddedWall is AlarmBell)
		{
			AlarmBell alarmBell = cell.EmbeddedWall as AlarmBell;
			alarmBell.RemovingJob(this);
		}
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		GnomanEmpire.Instance.Fortress.LockDown.Value = mAlarmStatus;
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(Position);
		if (cell.EmbeddedWall is AlarmBell)
		{
			AlarmBell alarmBell = cell.EmbeddedWall as AlarmBell;
			alarmBell.RemovingJob(this);
		}
	}
}
