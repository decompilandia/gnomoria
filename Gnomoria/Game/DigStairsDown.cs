using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class DigStairsDown : Job
{
	public DigStairsDown(Vector3 position, BuildConstructionJobData data)
		: base(JobType.DigStairsDown, position, adjacent: true, 3f, data)
	{
		mAttributeUsed = CharacterAttributeType.Fitness;
		MapCell cell = GnomanEmpire.Instance.Map.GetCell((int)mPosition.Z + 1, (int)mPosition.Y, (int)mPosition.X);
		if (cell.ProposedJob != null)
		{
			cell.ProposedJob.RemoveJob();
		}
		cell.ProposedJob = this;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell2 = map.GetCell(Position);
		if (gameDefs.MaterialDef(cell2.Floor).Type == MaterialType.Stone)
		{
			mSFX = new SFXEvent("MINE_HARD", mPosition);
		}
		else
		{
			mSFX = new SFXEvent("MINE_SOFT", mPosition);
		}
	}

	public DigStairsDown(BinaryReader reader)
		: base(reader)
	{
		mData = new BuildConstructionJobData(reader);
		GnomanEmpire.Instance.Map.GetCell((int)mPosition.Z + 1, (int)mPosition.Y, (int)mPosition.X).ProposedJob = this;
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

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		mData.Serialize(writer);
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
			cell2.ProposedJob = null;
			if (cell2.HasNaturalWall())
			{
				Item item = map.RemoveWall(vector, spawnResource: false);
				List<Item> list = new List<Item>();
				list.Add(item);
				cell2.RemoveObject(item);
				BuildConstructionJobData data = GetData();
				Stairs stairs = new Stairs(vector, data.ConstructionID, list);
				stairs.Orientation = data.Orientation;
				GnomanEmpire.Instance.EntityManager.SpawnEntity(stairs);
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
		character.IncreaseAttribute(CharacterAttributeType.Fitness, 0.3f * mDifficulty);
		IncreaseSkills(character);
	}

	public override void Clear()
	{
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(mPosition);
		if (cell.ProposedJob == this)
		{
			cell.ProposedJob = null;
		}
		cell = GnomanEmpire.Instance.Map.GetCell(new Vector3(mPosition.X, mPosition.Y, mPosition.Z + 1f));
		if (cell.ProposedJob == this)
		{
			cell.ProposedJob = null;
		}
		Cancel();
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Map map = GnomanEmpire.Instance.Map;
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
		SpriteDesc[] spriteIDs;
		if (position.Z > mPosition.Z)
		{
			BuildConstructionJobData data = GetData();
			ConstructionDef constructionDef = gameDefs.ConstructionDef(data.ConstructionID);
			spriteIDs = constructionDef.SpriteIDs;
			foreach (SpriteDesc spriteDesc in spriteIDs)
			{
				string text = spriteDesc.SpriteID;
				if (constructionDef.Rotates)
				{
					text += GnomanEmpire.Instance.Camera.RotationSpriteSuffix(data.Orientation);
				}
				entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(text), pos, color);
			}
			return;
		}
		MapCell cell = map.GetCell(position);
		JobSettings jobSettings = gameDefs.JobSettings;
		SpriteDesc[] array = jobSettings.DefaultJobSprite;
		JobSetting jobSetting = jobSettings.GetJobSetting(mType);
		if (jobSetting != null)
		{
			array = jobSetting.Sprites;
		}
		if (cell.HasNaturalWall())
		{
			array = jobSetting.StateSprites["Wall"];
		}
		spriteIDs = array;
		foreach (SpriteDesc spriteDesc in spriteIDs)
		{
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, color);
		}
	}

	private BuildConstructionJobData GetData()
	{
		return base.Data as BuildConstructionJobData;
	}
}
