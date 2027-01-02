using System.Collections.Generic;
using System.IO;
using Game.GUI;
using Microsoft.Xna.Framework;

namespace Game;

public class AlarmBell : Construction
{
	private SoundAlarm mAlarmJob;

	public AlarmBell(Vector3 position, string constructionID, List<Item> components)
		: base(position, constructionID, components)
	{
	}

	public AlarmBell(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(Position);
		if (cell != null && cell.ProposedJob is SoundAlarm)
		{
			mAlarmJob = cell.ProposedJob as SoundAlarm;
		}
	}

	public override int TypeID()
	{
		return 46;
	}

	public override void ShowDetailsUI()
	{
#if ANDROID
		if (Game.GUI.Mobile.MobileUI.Instance?.OpenObjectDetail(this) == true) return;
#endif
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ViewAlarmBellUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	public void ToggleAlarm()
	{
		if (mAlarmJob == null)
		{
			mAlarmJob = new SoundAlarm(Position, !GnomanEmpire.Instance.Fortress.LockDown);
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(mAlarmJob);
		}
		else
		{
			mAlarmJob.RemoveJob();
		}
	}

	public void RemovingJob(SoundAlarm job)
	{
		if (mAlarmJob == job)
		{
			mAlarmJob = null;
		}
	}
}
