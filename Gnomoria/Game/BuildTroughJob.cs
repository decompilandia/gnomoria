using System;
using System.Collections.Generic;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class BuildTroughJob : Job
{
	public BuildTroughJob(Vector3 position, BuildConstructionJobData data)
		: base(JobType.BuildTrough, position, adjacent: false, 3f, data)
	{
		ConstructionDef constructionDef = GnomanEmpire.Instance.GameDefs.ConstructionDef(GetData().ConstructionID);
		mAdjacent = constructionDef.BuildAdjacent;
		mAttributeUsed = CharacterAttributeType.Focus;
	}

	public BuildTroughJob(BinaryReader reader)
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
			Console.WriteLine("BuildTroughJob is missing it's JobData");
		}
		else
		{
			if (cell.HasWall() || !cell.HasFloor())
			{
				return;
			}
			GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
			if (!AreComponentsGathered())
			{
				return;
			}
			Fortress fortress = GnomanEmpire.Instance.Fortress;
			foreach (Item claimedComponent in base.ClaimedComponents)
			{
				cell.RemoveObject(claimedComponent);
				fortress.RemoveItem(claimedComponent);
			}
			if (cell.HasEmbeddedFloor() && cell.EmbeddedFloor is FarmPlot)
			{
				GnomanEmpire.Instance.EntityManager.DeleteEntity(cell.EmbeddedFloor);
			}
			List<Item> components = new List<Item>(base.ClaimedComponents);
			if (cell.Designation is Pasture)
			{
				Trough trough = new Trough(Position, data.ConstructionID, components);
				trough.Orientation = data.Orientation;
				Pasture pasture = cell.Designation as Pasture;
				pasture.AddTrough(trough);
				GnomanEmpire.Instance.EntityManager.SpawnEntity(trough);
			}
			character.IncreaseAttribute(CharacterAttributeType.Focus, 0.3f * mDifficulty);
			character.IncreaseAttribute(CharacterAttributeType.Fitness, 0.3f * mDifficulty);
			IncreaseSkills(character);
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

	private BuildConstructionJobData GetData()
	{
		return base.Data as BuildConstructionJobData;
	}
}
