using System;
using System.Collections.Generic;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class ReplaceFloorJob : Job
{
	public ReplaceFloorJob(Vector3 position, BuildConstructionJobData data)
		: base(JobType.ReplaceFloor, position, adjacent: true, 3f, data)
	{
		mAdjacentComponents = true;
		mAttributeUsed = CharacterAttributeType.Fitness;
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		float num = gameDefs.MaterialDef(cell.Floor).Strength;
		if (cell.HasEmbeddedFloor() && cell.EmbeddedFloor is ConstructedTerrain constructedTerrain)
		{
			num += gameDefs.MaterialDef(constructedTerrain.MaterialID).Strength;
		}
		mDifficulty *= num;
	}

	public ReplaceFloorJob(BinaryReader reader)
		: base(reader)
	{
		mData = new BuildConstructionJobData(reader);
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
		if (!cell.HasFloor())
		{
			return;
		}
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
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		if (cell.HasNaturalFloor())
		{
			Item item = null;
			string text = gameDefs.MaterialFromIndex(cell.Floor);
			string text2 = gameDefs.ItemSettings.MaterialTypeToItemID(gameDefs.MaterialDef(text).Type);
			if (text2 != null)
			{
				item = new Item(character.Position, text2, text);
				GnomanEmpire.Instance.Fortress.CreateItem(item);
			}
			cell.Floor = gameDefs.IndexOfMaterial(gameDefs.TerrainSettings.AirMaterialID);
		}
		if (cell.HasEmbeddedFloor())
		{
			if (cell.EmbeddedFloor is ConstructedTerrain constructedTerrain)
			{
				constructedTerrain.Deconstruct(character.Position);
			}
			if (cell.EmbeddedFloor is Grass || cell.EmbeddedFloor is FarmPlot)
			{
				entityManager.DeleteEntity(cell.EmbeddedFloor);
			}
		}
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		foreach (Item claimedComponent in base.ClaimedComponents)
		{
			claimedComponent.Cell().RemoveObject(claimedComponent);
			fortress.RemoveItem(claimedComponent);
		}
		ConstructionSettings constructionSettings = gameDefs.ConstructionSettings;
		if (constructionSettings.ConvertsToNaturalTerrainIDs(data.ConstructionID))
		{
			cell.Floor = gameDefs.IndexOfMaterial(base.ClaimedComponents[0].MaterialID);
			foreach (Item claimedComponent2 in base.ClaimedComponents)
			{
				claimedComponent2.Destroy();
			}
		}
		else
		{
			List<Item> components = new List<Item>(base.ClaimedComponents);
			entityManager.SpawnEntityImmediate(new ConstructedTerrain(Position, data.ConstructionID, components, ConstructedTerrainType.Floor));
		}
		map.AddFloor(Position);
		if (cell.BlocksMovement())
		{
			map.NavGraph.RemoveTile(Position);
		}
		character.IncreaseAttribute(CharacterAttributeType.Fitness, 0.3f * mDifficulty);
		IncreaseSkills(character);
		Vector3 vector = new Vector3((int)Position.X, (int)Position.Y, (int)Position.Z + 1);
		MapCell cell2 = map.GetCell(vector);
		if (cell2 != null && cell2.HasRamp() && cell2.Ramp.Position == vector)
		{
			cell2.Ramp.Deconstruct();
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
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, color);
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
