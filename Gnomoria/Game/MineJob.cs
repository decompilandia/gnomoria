using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class MineJob : Job
{
	public MineJob(Vector3 position)
		: base(JobType.Mine, position, adjacent: true, 2f)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		float num = gameDefs.MaterialDef(cell.Wall).Strength;
		if (cell.HasEmbeddedWall() && cell.EmbeddedWall is Mineral mineral)
		{
			num += gameDefs.MaterialDef(mineral.MaterialID).Strength;
		}
		mDifficulty *= num;
		mAttributeUsed = CharacterAttributeType.Fitness;
		if (gameDefs.MaterialDef(cell.Wall).Type == MaterialType.Stone)
		{
			mSFX = new SFXEvent("MINE_HARD", mPosition);
		}
		else
		{
			mSFX = new SFXEvent("MINE_SOFT", mPosition);
		}
	}

	public MineJob(BinaryReader reader)
		: base(reader)
	{
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		if (gameDefs.MaterialDef(cell.Wall).Type == MaterialType.Stone)
		{
			mSFX = new SFXEvent("MINE_HARD", mPosition);
		}
		else
		{
			mSFX = new SFXEvent("MINE_SOFT", mPosition);
		}
	}

	public override Item FindTool()
	{
		if (!ToolRequired())
		{
			return null;
		}
		return GnomanEmpire.Instance.Fortress.StockManager.FindClosestItem(mClaimedBy.Position, mRequiredTool, "MATERIALID_NONE");
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		GnomanEmpire.Instance.Map.RemoveWall(Position);
		if (character != null)
		{
			character.IncreaseAttribute(CharacterAttributeType.Fitness, 0.3f * mDifficulty);
			IncreaseSkills(character);
		}
	}
}
