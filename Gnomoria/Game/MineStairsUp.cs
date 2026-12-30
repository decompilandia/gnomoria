using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class MineStairsUp : Job
{
	public MineStairsUp(Vector3 position, BuildConstructionJobData data)
		: base(JobType.MineStairsUp, position, adjacent: true, 3f, data)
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

	public MineStairsUp(BinaryReader reader)
		: base(reader)
	{
		mData = new BuildConstructionJobData(reader);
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

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		mData.Serialize(writer);
	}

	public override bool Progress(Character character, float dt)
	{
		return base.Progress(character, dt);
	}

	public override void Cancel()
	{
		base.Cancel();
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
		Map map = GnomanEmpire.Instance.Map;
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		MapCell cell = map.GetCell(Position);
		if (cell == null || !cell.HasWall())
		{
			return;
		}
		Item item = map.RemoveWall(Position, spawnResource: false);
		if (item == null)
		{
			return;
		}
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
			if (cell2.HasNaturalFloor())
			{
				map.RemoveFloor(pos);
			}
			else if (cell2.HasEmbeddedFloor())
			{
				GnomanEmpire.Instance.Fortress.AddItem(item);
				return;
			}
			cell2.OnFloorRemoved(cell2);
			cell.OnFloorRemoved(cell2);
		}
		cell.RemoveObject(item);
		BuildConstructionJobData data = GetData();
		Stairs stairs = new Stairs(Position, data.ConstructionID, list);
		stairs.Orientation = data.Orientation;
		entityManager.SpawnEntityImmediate(stairs);
		character.IncreaseAttribute(CharacterAttributeType.Fitness, 0.3f * mDifficulty);
		IncreaseSkills(character);
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Vector2 pos = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(position);
		Color color = new Color(0.75f, 0.75f, 0f, 0.5f);
		if (base.Claimed)
		{
			color = new Color(0f, 0.75f, 0f, 0.5f);
		}
		else if (IsSuspended())
		{
			color = new Color(0.75f, 0f, 0f, 0.5f);
		}
		BuildConstructionJobData data = GetData();
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		ConstructionDef constructionDef = gameDefs.ConstructionDef(data.ConstructionID);
		SpriteDesc[] spriteIDs = constructionDef.SpriteIDs;
		foreach (SpriteDesc spriteDesc in spriteIDs)
		{
			string text = spriteDesc.SpriteID;
			if (constructionDef.Rotates)
			{
				text += GnomanEmpire.Instance.Camera.RotationSpriteSuffix(data.Orientation);
			}
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(text), pos, color);
		}
	}

	private BuildConstructionJobData GetData()
	{
		return base.Data as BuildConstructionJobData;
	}
}
