using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class StealItemJob : Job
{
	public StealItemJob(Vector3 position)
		: base(JobType.StealItem, position, adjacent: false, 1f, null, setInCell: false)
	{
	}

	public StealItemJob(BinaryReader reader)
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
		Faction faction = GnomanEmpire.Instance.World.AIDirector.Faction(character.FactionID);
		if (faction != null && faction.StealingItem(character))
		{
			character.LeftRegion();
		}
	}
}
