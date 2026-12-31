using System;
using System.Collections.Generic;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class BuildConstructionJob : Job
{
	public BuildConstructionJob(Vector3 position, BuildConstructionJobData data)
		: base(JobType.BuildConstruction, position, adjacent: false, 3f, data)
	{
		ConstructionDef constructionDef = GnomanEmpire.Instance.GameDefs.ConstructionDef(GetData().ConstructionID);
		mAdjacent = constructionDef.BuildAdjacent;
		mAdjacentComponents = mAdjacent;
		mAttributeUsed = CharacterAttributeType.Focus;
	}

	public BuildConstructionJob(BinaryReader reader)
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
		BuildConstructionJobData data = GetData();
		ConstructionDef constructionDef = GnomanEmpire.Instance.GameDefs.ConstructionDef(data.ConstructionID);
		if (!constructionDef.Properties.HasFlag(ConstructionProperty.BlocksMovement))
		{
			return base.Progress(character, dt);
		}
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
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(Position);
		BuildConstructionJobData data = GetData();
		if (data == null)
		{
			Console.WriteLine("BuildConstructionJob is missing it's JobData");
		}
		else
		{
			if (cell.HasWall())
			{
				return;
			}
			GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
			GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
			ConstructionSettings constructionSettings = gameDefs.ConstructionSettings;
			if (constructionSettings.IsConstructedContainer(data.ConstructionID) && !(cell.Designation is Stockpile))
			{
				return;
			}
			ConstructionDef constructionDef = gameDefs.ConstructionDef(data.ConstructionID);
			if (constructionDef.RequiresFloor && !cell.HasFloor())
			{
				return;
			}
			if (constructionDef.RequiresSupportWall)
			{
				Vector2 value = GnomanEmpire.Instance.Camera.InverseRotateMapVector(new Vector2(-1f, 0f), data.Orientation);
				MapCell cell2 = GnomanEmpire.Instance.Map.GetCell(mPosition + new Vector3(value, 0f));
				if (cell2 == null || !cell2.HasSupport())
				{
					return;
				}
			}
			if (!AreComponentsGathered())
			{
				return;
			}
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
			List<Item> list = new List<Item>(base.ClaimedComponents);
			if (constructionSettings.IsTorch(data.ConstructionID))
			{
				Torch torch = new Torch(Position, data.ConstructionID, list);
				torch.Orientation = data.Orientation;
				entityManager.SpawnEntity(torch);
			}
			else if (constructionSettings.IsFence(data.ConstructionID))
			{
				entityManager.SpawnEntityImmediate(new Fence(Position, data.ConstructionID, list));
			}
			else if (constructionSettings.IsConstructedContainer(data.ConstructionID))
			{
				if (cell.Designation is Stockpile)
				{
					ConstructedContainer gameEnt = new ConstructedContainer(Position, data.ConstructionID, list);
					Stockpile stockpile = cell.Designation as Stockpile;
					stockpile.AddItem(list[0]);
					entityManager.SpawnEntity(gameEnt);
				}
			}
			else if (constructionSettings.IsAlarmBell(data.ConstructionID))
			{
				entityManager.SpawnEntityImmediate(new AlarmBell(Position, data.ConstructionID, list));
			}
			else
			{
				Construction construction = new Construction(Position, data.ConstructionID, list);
				construction.Orientation = GetData().Orientation;
				entityManager.SpawnEntityImmediate(construction);
			}
			character.IncreaseAttribute(CharacterAttributeType.Focus, 0.3f * mDifficulty);
			character.IncreaseAttribute(CharacterAttributeType.Fitness, 0.3f * mDifficulty);
			IncreaseSkills(character);
			ConstructionDef constructionDef2 = gameDefs.ConstructionDef(data.ConstructionID);
			if (!constructionDef2.Properties.HasFlag(ConstructionProperty.BlocksMovement) || character == null)
			{
				return;
			}
			int loopGuard = 0;
			while (cell.Objects.Count > 0)
			{
				if (++loopGuard > 4096)
				{
					FreezeWatchdog.BoundHit("BuildConstructionJob.MoveObjects", loopGuard, "remaining=" + cell.Objects.Count);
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
					FreezeWatchdog.BoundHit("BuildConstructionJob.MoveObjects.stuck", loopGuard, "remaining=" + cell.Objects.Count);
					break;
				}
			}
			loopGuard = 0;
			while (cell.Characters.Count > 0)
			{
				if (++loopGuard > 4096)
				{
					FreezeWatchdog.BoundHit("BuildConstructionJob.MoveCharacters", loopGuard, "remaining=" + cell.Characters.Count);
					break;
				}
				int before = cell.Characters.Count;
				cell.Characters[0].MoveTo(character.Position, stopPathing: true);
				if (cell.Characters.Count >= before)
				{
					FreezeWatchdog.BoundHit("BuildConstructionJob.MoveCharacters.stuck", loopGuard, "remaining=" + cell.Characters.Count);
					break;
				}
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

	public override void ShowUI()
	{
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ViewBuildJobUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	public override string JobName()
	{
		BuildConstructionJobData data = GetData();
		if (data == null)
		{
			return "Build construction";
		}
		return $"Build {Construction.GroupName(data.ConstructionID)}";
	}

	public override string JobActionName()
	{
		BuildConstructionJobData data = GetData();
		if (data == null)
		{
			return "Building construction";
		}
		return $"Building {Construction.GroupName(data.ConstructionID)}";
	}

	private BuildConstructionJobData GetData()
	{
		return base.Data as BuildConstructionJobData;
	}
}
