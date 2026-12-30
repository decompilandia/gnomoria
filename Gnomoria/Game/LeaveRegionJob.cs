using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class LeaveRegionJob : Job
{
	public LeaveRegionJob(Vector3 position)
		: base(JobType.LeaveRegion, position, adjacent: false, 1f, null, setInCell: false)
	{
	}

	public LeaveRegionJob(BinaryReader reader)
		: base(reader)
	{
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(Position);
		if (cell.ProposedJob == this)
		{
			cell.ProposedJob = null;
		}
	}

	public override bool Progress(Character character, float dt)
	{
		return true;
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		character.LeftRegion();
	}
}
