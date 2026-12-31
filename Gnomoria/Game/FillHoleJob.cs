using System;
using System.Collections.Generic;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class FillHoleJob : Job
{
	public FillHoleJob(Vector3 position, BuildConstructionJobData data)
		: base(JobType.FillHole, position, adjacent: true, 3f, data)
	{
		mAdjacentComponents = true;
		mAttributeUsed = CharacterAttributeType.Focus;
		MapCell cell = GnomanEmpire.Instance.Map.GetCell((int)mPosition.Z + 1, (int)mPosition.Y, (int)mPosition.X);
		if (cell.ProposedJob != null)
		{
			cell.ProposedJob.RemoveJob();
		}
		cell.ProposedJob = this;
	}

	public FillHoleJob(BinaryReader reader)
		: base(reader)
	{
		mData = new BuildConstructionJobData(reader);
		GnomanEmpire.Instance.Map.GetCell((int)mPosition.Z + 1, (int)mPosition.Y, (int)mPosition.X).ProposedJob = this;
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		mData.Serialize(writer);
	}

	public override bool Progress(Character character, float dt)
	{
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell((int)mPosition.Z + 1, (int)mPosition.Y, (int)mPosition.X);
		if (cell.Characters.Count > 0)
		{
			return false;
		}
		return base.Progress(character, dt);
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		Vector3 vector = new Vector3((int)mPosition.X, (int)mPosition.Y, (int)mPosition.Z + 1);
		MapCell cell2 = map.GetCell(vector);
		if (cell2 != null)
		{
			cell2.ProposedJob = null;
		}
		if (!cell.IsAir() || cell2 == null || cell2.HasWall() || !cell2.HasFloor() || cell2.HasRamp() || cell2.HasDesignation() || !map.IsWalkable(vector))
		{
			return;
		}
		BuildConstructionJobData data = GetData();
		if (data == null)
		{
			Console.WriteLine("BuildConstructionJobData is missing it's JobData");
		}
		if (cell2.Characters.Count != 0)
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
			if (cell2.HasEmbeddedFloor() && cell2.EmbeddedFloor is FarmPlot)
			{
				GnomanEmpire.Instance.EntityManager.DeleteEntity(cell2.EmbeddedFloor);
			}
			GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
			ConstructionSettings constructionSettings = gameDefs.ConstructionSettings;
			if (constructionSettings.ConvertsToNaturalTerrainIDs(data.ConstructionID))
			{
				cell2.Wall = gameDefs.IndexOfMaterial(base.ClaimedComponents[0].MaterialID);
				foreach (Item claimedComponent2 in base.ClaimedComponents)
				{
					claimedComponent2.Destroy();
				}
			}
			else
			{
				List<Item> components = new List<Item>(base.ClaimedComponents);
				entityManager.SpawnEntityImmediate(new ConstructedTerrain(vector, data.ConstructionID, components, ConstructedTerrainType.Wall));
			}
			character.IncreaseAttribute(CharacterAttributeType.Fitness, 0.3f * mDifficulty);
			IncreaseSkills(character);
			map.NavGraph.RemoveTile(vector);
			if (cell2.EmbeddedFloor is Grass)
			{
				entityManager.DeleteEntity(cell2.EmbeddedFloor);
			}
		}
		if (character == null)
		{
			return;
		}
		int loopGuard = 0;
		while (cell2.Objects.Count > 0)
		{
			if (++loopGuard > 4096)
			{
				FreezeWatchdog.BoundHit("FillHoleJob.MoveObjects", loopGuard, "remaining=" + cell2.Objects.Count);
				break;
			}
			int before = cell2.Objects.Count;
			if (vector != cell2.Objects[0].Position)
			{
				cell2.RemoveObject(cell2.Objects[0]);
			}
			else
			{
				cell2.Objects[0].MoveTo(character.Position);
			}
			if (cell2.Objects.Count >= before)
			{
				FreezeWatchdog.BoundHit("FillHoleJob.MoveObjects.stuck", loopGuard, "remaining=" + cell2.Objects.Count);
				break;
			}
		}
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
		if (position.Z > mPosition.Z)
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
			GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
			ConstructionDef constructionDef = gameDefs.ConstructionDef(GetData().ConstructionID);
			SpriteDesc[] spriteIDs = constructionDef.SpriteIDs;
			foreach (SpriteDesc spriteDesc in spriteIDs)
			{
				entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, color);
			}
		}
		else
		{
			base.Draw(spriteBatch, position);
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
			return "Fill hole";
		}
		return $"Fill hole with {Construction.GroupName(data.ConstructionID)}";
	}

	public override string JobActionName()
	{
		BuildConstructionJobData data = GetData();
		if (data == null)
		{
			return "Fill hole";
		}
		return $"Fill hole with {Construction.GroupName(data.ConstructionID)}";
	}

	private BuildConstructionJobData GetData()
	{
		return base.Data as BuildConstructionJobData;
	}
}
