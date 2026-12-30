using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class Hospital : CommunityRoom
{
	private int mPriority;

	private bool mSuspended;

	public int Priority
	{
		get
		{
			return mPriority;
		}
		set
		{
			mPriority = value;
		}
	}

	public bool Suspended
	{
		get
		{
			return mSuspended;
		}
		set
		{
			Suspend(value);
		}
	}

	public Hospital(RoomType type, int level)
		: base(type, level)
	{
		mPriority = 5;
		mSuspended = false;
	}

	public Hospital(BinaryReader reader)
		: base(reader)
	{
		mPriority = reader.ReadInt32();
		mSuspended = reader.ReadBoolean();
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mPriority);
		writer.Write(mSuspended);
	}

	protected override bool ShouldDraw()
	{
		return mMouseHovered || GnomanEmpire.Instance.Region.TileSelectionManager.NextJob == JobType.CreateHospital || GnomanEmpire.Instance.Settings.ShowHospital;
	}

	public override void ShowUI()
	{
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new HospitalUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	private void RemoveJobs()
	{
		Map map = GnomanEmpire.Instance.Map;
		foreach (Rectangle mArea in mAreas)
		{
			for (int i = mArea.Top; i <= mArea.Bottom; i++)
			{
				for (int j = mArea.Left; j <= mArea.Right; j++)
				{
					Vector3 pos = new Vector3(j, i, mLevel);
					MapCell cell = map.GetCell(pos);
					if (cell.ProposedJob != null)
					{
						cell.ProposedJob.RemoveJob();
					}
				}
			}
		}
	}

	private void Suspend(bool suspend)
	{
		if (suspend && !mSuspended)
		{
			RemoveJobs();
		}
		mSuspended = suspend;
	}
}
