using System.Collections.Generic;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class BuildStairsUpJob : Job
{
	public BuildStairsUpJob(Vector3 position, BuildConstructionJobData data, bool setInCell = true)
		: base(JobType.BuildStairsUp, position, adjacent: false, 3f, data, setInCell)
	{
		mAttributeUsed = CharacterAttributeType.Focus;
	}

	public BuildStairsUpJob(BinaryReader reader)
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
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Vector3 pos = new Vector3(Position.X, Position.Y, Position.Z - 1f);
		MapCell cell2 = GnomanEmpire.Instance.Map.GetCell(pos);
		if (cell2 == null)
		{
			return;
		}
		if (cell2.HasWall())
		{
			if (cell2.HasNaturalWall())
			{
				map.RemoveWall(pos);
			}
			else if (cell2.HasEmbeddedWall())
			{
				return;
			}
		}
		if (cell2.HasNaturalFloor())
		{
			map.RemoveFloor(pos);
		}
		else if (cell2.HasEmbeddedFloor() && cell2.EmbeddedFloor is Construction)
		{
			Construction construction = cell2.EmbeddedFloor as Construction;
			construction.Deconstruct(character.Position);
			cell2.OnFloorRemoved(cell2);
			cell.OnFloorRemoved(cell2);
			map.PropagateOutside(character.Position, cell2.Outside);
		}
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
		List<Item> components = new List<Item>(base.ClaimedComponents);
		Stairs stairs = new Stairs(Position, GetData().ConstructionID, components);
		stairs.Orientation = GetData().Orientation;
		entityManager.SpawnEntityImmediate(stairs);
		character.IncreaseAttribute(CharacterAttributeType.Focus, 0.3f * mDifficulty);
		character.IncreaseAttribute(CharacterAttributeType.Fitness, 0.3f * mDifficulty);
		IncreaseSkills(character);
		if (cell.EmbeddedFloor is Grass || cell.EmbeddedFloor is FarmPlot)
		{
			entityManager.DeleteEntity(cell.EmbeddedFloor);
		}
		if (cell.HasRamp() && cell.Ramp.Position == Position)
		{
			cell.Ramp.Deconstruct();
		}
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
