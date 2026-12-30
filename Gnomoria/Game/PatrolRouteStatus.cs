using System.IO;

namespace Game;

public class PatrolRouteStatus
{
	private int mWaypointIndex = 0;

	private bool mReverse = false;

	public int WaypointIndex => mWaypointIndex;

	public PatrolRouteStatus()
	{
	}

	public PatrolRouteStatus(BinaryReader reader)
	{
		mWaypointIndex = reader.ReadInt32();
		mReverse = reader.ReadBoolean();
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mWaypointIndex);
		writer.Write(mReverse);
	}

	public void Step(int max, bool loop)
	{
		if (mReverse)
		{
			if (--mWaypointIndex < 0)
			{
				if (loop)
				{
					mWaypointIndex = max - 1;
					return;
				}
				mWaypointIndex = 1;
				mReverse = false;
			}
		}
		else if (++mWaypointIndex >= max)
		{
			if (loop)
			{
				mWaypointIndex = 0;
				return;
			}
			mWaypointIndex = max - 2;
			mReverse = true;
		}
	}
}
