using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class MineRampUp : Job
{
	public MineRampUp(Vector3 position)
		: base(JobType.MineRampUp, position, adjacent: true, 3f)
	{
		mAttributeUsed = CharacterAttributeType.Fitness;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		if (gameDefs.MaterialDef(cell.Wall).Type == MaterialType.Stone)
		{
			mSFX = new SFXEvent("MINE_HARD", mPosition);
		}
		else
		{
			mSFX = new SFXEvent("MINE_SOFT", mPosition);
		}
	}

	public MineRampUp(BinaryReader reader)
		: base(reader)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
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
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Map map = GnomanEmpire.Instance.Map;
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		MapCell cell = map.GetCell(Position);
		string materialID = gameDefs.MaterialFromIndex(cell.Wall);
		if (!cell.HasWall())
		{
			return;
		}
		Item item = map.RemoveWall(Position, spawnResource: false);
		List<Item> list = new List<Item>();
		list.Add(item);
		Vector3 pos = new Vector3(Position.X, Position.Y, Position.Z - 1f);
		MapCell cell2 = GnomanEmpire.Instance.Map.GetCell(pos);
		if (cell2 != null)
		{
			if (cell2.HasWall())
			{
				if (cell2.HasNaturalWall())
				{
					map.RemoveWall(pos);
				}
				else if (cell2.HasEmbeddedWall())
				{
					GnomanEmpire.Instance.Fortress.AddItem(item);
					return;
				}
			}
			if (cell2.Designation != null)
			{
				GnomanEmpire.Instance.Fortress.AddItem(item);
				return;
			}
			map.RemoveFloor(pos);
		}
		cell.RemoveObject(item);
		string constructionID = gameDefs.TerrainSettings.MaterialToRampID(materialID);
		entityManager.SpawnEntityImmediate(new Ramp(Position, constructionID, list));
		character.IncreaseAttribute(CharacterAttributeType.Fitness, 0.3f * mDifficulty);
		IncreaseSkills(character);
	}
}
