using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class FellTreeJob : Job
{
	public FellTreeJob(Vector3 position)
		: base(JobType.FellTree, position, adjacent: false, 3f)
	{
		mAttributeUsed = CharacterAttributeType.Fitness;
		mSFX = new SFXEvent("FELL_TREE", mPosition);
	}

	public FellTreeJob(BinaryReader reader)
		: base(reader)
	{
		mSFX = new SFXEvent("FELL_TREE", mPosition);
	}

	public override void Cancel()
	{
		base.Cancel();
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		if (cell.HasDesignation())
		{
			cell.ProposedJob = null;
		}
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		GnomanEmpire.Instance.AudioManager.FireSFXEvent3D("FELL_TREE_END", mPosition);
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		if (cell.EmbeddedWall is Tree tree)
		{
			if (tree.HasClipping && GnomanEmpire.Instance.Rand.NextDouble() < 0.25)
			{
				tree.SpawnClipping();
				tree.SpawnFruit();
			}
			PlantDef plantDef = GnomanEmpire.Instance.GameDefs.PlantDefFromMaterial(tree.MaterialID);
			PlantDef.HarvestedItem[] harvestedItems = plantDef.HarvestedItems;
			foreach (PlantDef.HarvestedItem harvestedItem in harvestedItems)
			{
				GnomanEmpire.Instance.Fortress.CreateItem(new Item(Position, harvestedItem.ItemID, harvestedItem.MaterialID));
			}
			entityManager.DeleteEntityImmediate(tree);
			character.IncreaseAttribute(CharacterAttributeType.Fitness, 0.3f * mDifficulty);
			IncreaseSkills(character);
		}
	}
}
