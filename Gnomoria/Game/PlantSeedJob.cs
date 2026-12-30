using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class PlantSeedJob : Job
{
	public PlantSeedJob(Vector3 position)
		: base(JobType.PlantSeed, position, adjacent: false, 3f)
	{
	}

	public PlantSeedJob(BinaryReader reader)
		: base(reader)
	{
	}

	public override void Cancel()
	{
		base.Cancel();
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		cell.ProposedJob = null;
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		if (cell.EmbeddedFloor is FarmPlot && cell.EmbeddedFloor is FarmPlot farmPlot && AreComponentsGathered())
		{
			List<Item> list = new List<Item>(base.ClaimedComponents);
			farmPlot.PlantSeed(list[0]);
			character.IncreaseAttribute(CharacterAttributeType.Fitness, 0.3f * mDifficulty);
			IncreaseSkills(character);
			Fortress fortress = GnomanEmpire.Instance.Fortress;
			cell.RemoveObject(list[0]);
			fortress.RemoveItem(list[0]);
		}
	}
}
