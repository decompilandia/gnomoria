using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class DigRampDownJob : Job
{
	public DigRampDownJob(Vector3 position)
		: base(JobType.DigRampDown, position, adjacent: true, 3f)
	{
		mAttributeUsed = CharacterAttributeType.Fitness;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		if (gameDefs.MaterialDef(cell.Floor).Type == MaterialType.Stone)
		{
			mSFX = new SFXEvent("MINE_HARD", mPosition);
		}
		else
		{
			mSFX = new SFXEvent("MINE_SOFT", mPosition);
		}
	}

	public DigRampDownJob(BinaryReader reader)
		: base(reader)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		if (gameDefs.MaterialDef(cell.Floor).Type == MaterialType.Stone)
		{
			mSFX = new SFXEvent("MINE_HARD", mPosition);
		}
		else
		{
			mSFX = new SFXEvent("MINE_SOFT", mPosition);
		}
	}

	public override bool CanReach(Character character)
	{
		if (!character.CanReach(mPosition, adjacent: true))
		{
			mAdjacent = false;
			return character.CanReach(mPosition, adjacent: false);
		}
		mAdjacent = true;
		return true;
	}

	public override bool PathTo(Character character)
	{
		if (!character.PathTo(mPosition, adjacent: true))
		{
			mAdjacent = false;
			return character.PathTo(mPosition, adjacent: false);
		}
		mAdjacent = true;
		return true;
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		if (cell.HasDesignation())
		{
			return;
		}
		if (cell.HasNaturalWall())
		{
			map.RemoveWall(Position, spawnResource: true);
		}
		else if (cell.EmbeddedWall is ConstructedTerrain && cell.EmbeddedWall is ConstructedTerrain constructedTerrain)
		{
			constructedTerrain.Deconstruct();
		}
		Vector3 vector = new Vector3(Position.X, Position.Y, Position.Z + 1f);
		MapCell cell2 = map.GetCell(vector);
		if (cell2 != null)
		{
			if (cell2.HasNaturalWall())
			{
				if (map.NeighbourHasSupport((int)vector.Z, (int)vector.Y, (int)vector.X))
				{
					Item item = map.RemoveWall(vector, spawnResource: false);
					List<Item> list = new List<Item>();
					list.Add(item);
					cell2.RemoveObject(item);
					string constructionID = GnomanEmpire.Instance.GameDefs.TerrainSettings.MaterialToRampID(item.MaterialID);
					GnomanEmpire.Instance.EntityManager.SpawnEntity(new Ramp(vector, constructionID, list));
				}
			}
			else if (cell2.HasEmbeddedWall() && cell2.EmbeddedWall is ConstructedTerrain constructedTerrain2)
			{
				constructedTerrain2.Deconstruct();
			}
		}
		Item item2 = map.RemoveFloor(Position, !mAdjacent);
		if (item2 != null && mAdjacent)
		{
			if (item2.Parent != null)
			{
				item2.Parent.MoveTo(character.Position);
			}
			else
			{
				item2.MoveTo(character.Position);
			}
			GnomanEmpire.Instance.Fortress.AddItem(item2);
		}
		if (character != null)
		{
			character.IncreaseAttribute(CharacterAttributeType.Fitness, 0.3f * mDifficulty);
			IncreaseSkills(character);
		}
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(position);
		if (cell.HasNaturalWall())
		{
			Camera camera = GnomanEmpire.Instance.Camera;
			GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
			Color color = new Color(0.75f, 0.75f, 0f, 0.5f);
			if (base.Claimed)
			{
				color = new Color(0f, 0.75f, 0f, 0.5f);
			}
			else if (IsSuspended())
			{
				color = new Color(0.75f, 0f, 0f, 0.5f);
			}
			Vector2 pos = camera.MapIndexToScreenCoords(position);
			JobSetting jobSetting = GnomanEmpire.Instance.GameDefs.JobSettings.GetJobSetting(mType);
			SpriteDesc[] array = jobSetting.StateSprites["Wall"];
			SpriteDesc[] array2 = array;
			foreach (SpriteDesc spriteDesc in array2)
			{
				entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, color);
			}
		}
		else
		{
			base.Draw(spriteBatch, position);
		}
	}
}
