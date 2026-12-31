using System;
using System.Collections.Generic;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class BuildWallJob : OrderedJob
{
	public BuildWallJob(Vector3 position, BuildConstructionJobData data, bool setInCell = true)
		: base(JobType.BuildWall, position, adjacent: true, 3f, data, setInCell)
	{
		mAttributeUsed = CharacterAttributeType.Fitness;
		mAdjacentComponents = true;
	}

	public BuildWallJob(BinaryReader reader)
		: base(reader)
	{
		mData = new BuildConstructionJobData(reader);
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		mData.Serialize(writer);
	}

	public override bool Progress(Character character, float dt)
	{
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		for (int i = 0; i < cell.Characters.Count; i++)
		{
			if (cell.Characters[i].Pathfinder.Pathing)
			{
				return false;
			}
			cell.Characters[i].MoveTo(character.Position);
		}
		return base.Progress(character, dt);
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		if (cell.HasWall() || !cell.HasFloor())
		{
			return;
		}
		BuildConstructionJobData data = GetData();
		if (data == null)
		{
			Console.WriteLine("BuildConstructionJobData is missing it's JobData");
		}
		if (cell.Characters.Count != 0)
		{
			return;
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		if (AreComponentsGathered())
		{
			Fortress fortress = GnomanEmpire.Instance.Fortress;
			foreach (Item claimedComponent in base.ClaimedComponents)
			{
				claimedComponent.Cell().RemoveObject(claimedComponent);
				fortress.RemoveItem(claimedComponent);
			}
			if (cell.HasEmbeddedFloor() && cell.EmbeddedFloor is FarmPlot)
			{
				GnomanEmpire.Instance.EntityManager.DeleteEntity(cell.EmbeddedFloor);
			}
			GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
			ConstructionSettings constructionSettings = gameDefs.ConstructionSettings;
			if (constructionSettings.ConvertsToNaturalTerrainIDs(data.ConstructionID))
			{
				cell.Wall = gameDefs.IndexOfMaterial(base.ClaimedComponents[0].MaterialID);
				if (cell.Liquid != null)
				{
					entityManager.DeleteEntity(cell.Liquid);
				}
				foreach (Item claimedComponent2 in base.ClaimedComponents)
				{
					claimedComponent2.Destroy();
				}
				CheckForNeighboringRooms(Position);
			}
			else
			{
				List<Item> components = new List<Item>(base.ClaimedComponents);
				entityManager.SpawnEntityImmediate(new ConstructedTerrain(Position, data.ConstructionID, components, ConstructedTerrainType.Wall));
			}
			character.IncreaseAttribute(CharacterAttributeType.Fitness, 0.3f * mDifficulty);
			IncreaseSkills(character);
			map.NavGraph.RemoveTile(Position);
			if (cell.EmbeddedFloor is Grass)
			{
				entityManager.DeleteEntity(cell.EmbeddedFloor);
			}
		}
		if (character != null)
		{
			int loopGuard = 0;
			while (cell.Objects.Count > 0)
			{
				if (++loopGuard > 4096)
				{
					FreezeWatchdog.BoundHit("BuildWallJob.MoveObjects", loopGuard, "remaining=" + cell.Objects.Count);
					break;
				}
				int before = cell.Objects.Count;
				if (Position != cell.Objects[0].Position)
				{
					cell.RemoveObject(cell.Objects[0]);
				}
				else
				{
					cell.Objects[0].MoveTo(character.Position);
				}
				if (cell.Objects.Count >= before)
				{
					FreezeWatchdog.BoundHit("BuildWallJob.MoveObjects.stuck", loopGuard, "remaining=" + cell.Objects.Count);
					break;
				}
			}
		}
		UpdateNeighbours();
	}

	protected void CheckForNeighboringRooms(Vector3 position)
	{
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(position);
		if (cell == null)
		{
			return;
		}
		Vector3[] array = new Vector3[8]
		{
			new Vector3(-1f, -1f, 0f),
			new Vector3(0f, -1f, 0f),
			new Vector3(1f, -1f, 0f),
			new Vector3(-1f, 0f, 0f),
			new Vector3(1f, 0f, 0f),
			new Vector3(-1f, 1f, 0f),
			new Vector3(0f, 1f, 0f),
			new Vector3(1f, 1f, 0f)
		};
		Vector3[] array2 = array;
		foreach (Vector3 vector in array2)
		{
			MapCell cell2 = map.GetCell(position + vector);
			if (cell2 != null && cell2.Designation is Room)
			{
				(cell2.Designation as Room).UpdatePrivacyStatus();
			}
		}
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		Camera camera = GnomanEmpire.Instance.Camera;
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Vector2 pos = camera.MapIndexToScreenCoords(position);
		Color color = new Color(0.75f, 0.75f, 0f, 0.5f);
		if (base.Claimed)
		{
			color = new Color(0f, 0.75f, 0f, 0.5f);
		}
		else if (IsSuspended())
		{
			color = new Color(0.75f, 0f, 0f, 0.5f);
		}
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		ConstructionDef constructionDef = gameDefs.ConstructionDef(GetData().ConstructionID);
		SpriteDesc[] spriteIDs = constructionDef.SpriteIDs;
		foreach (SpriteDesc spriteDesc in spriteIDs)
		{
			string spriteID = spriteDesc.SpriteID;
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteID), pos, color);
		}
	}

	public override void ShowUI()
	{
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ViewBuildJobUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	public override string JobName()
	{
		BuildConstructionJobData data = GetData();
		if (data == null)
		{
			return "Build wall";
		}
		return $"Build {Construction.GroupName(data.ConstructionID)}";
	}

	public override string JobActionName()
	{
		BuildConstructionJobData data = GetData();
		if (data == null)
		{
			return "Building wall";
		}
		return $"Building {Construction.GroupName(data.ConstructionID)}";
	}

	private BuildConstructionJobData GetData()
	{
		return base.Data as BuildConstructionJobData;
	}
}
