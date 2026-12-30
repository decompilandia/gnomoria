using System;
using System.Collections.Generic;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class BuildStairsDownJob : Job
{
	public BuildStairsDownJob(Vector3 position, BuildConstructionJobData data)
		: base(JobType.BuildStairsDown, position, adjacent: true, 3f, data)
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

	public BuildStairsDownJob(BinaryReader reader)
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

	public override void Complete(Character character)
	{
		base.Complete(character);
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		Vector3 vector = new Vector3((int)Position.X, (int)Position.Y, (int)Position.Z + 1);
		MapCell cell2 = map.GetCell(vector);
		if (!cell.IsAir() || cell2 == null || cell2.HasWall() || !cell2.HasFloor())
		{
			return;
		}
		cell2.ProposedJob = null;
		BuildConstructionJobData data = GetData();
		if (data == null)
		{
			Console.WriteLine("BuildConstructionJobData is missing it's JobData");
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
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
		List<Item> components = new List<Item>(base.ClaimedComponents);
		Stairs stairs = new Stairs(vector, data.ConstructionID, components);
		stairs.Orientation = GetData().Orientation;
		entityManager.SpawnEntityImmediate(stairs);
		character.IncreaseAttribute(CharacterAttributeType.Focus, 0.3f * mDifficulty);
		character.IncreaseAttribute(CharacterAttributeType.Fitness, 0.3f * mDifficulty);
		IncreaseSkills(character);
		if (cell2.EmbeddedFloor is Grass || cell2.EmbeddedFloor is FarmPlot)
		{
			entityManager.DeleteEntity(cell2.EmbeddedFloor);
		}
		if (cell2 != null && cell2.HasRamp() && cell2.Ramp.Position == vector)
		{
			cell2.Ramp.Deconstruct();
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
			GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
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
			return "Build stairs";
		}
		return $"Build {Construction.GroupName(data.ConstructionID)}";
	}

	public override string JobActionName()
	{
		BuildConstructionJobData data = GetData();
		if (data == null)
		{
			return "Building stairs";
		}
		return $"Building {Construction.GroupName(data.ConstructionID)}";
	}

	private BuildConstructionJobData GetData()
	{
		return base.Data as BuildConstructionJobData;
	}
}
