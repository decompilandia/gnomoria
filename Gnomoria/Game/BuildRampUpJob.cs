using System.Collections.Generic;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class BuildRampUpJob : Job
{
	public BuildRampUpJob(Vector3 position, BuildConstructionJobData data)
		: base(JobType.BuildRampUp, position, adjacent: false, 3f, data)
	{
		mAttributeUsed = CharacterAttributeType.Focus;
	}

	public BuildRampUpJob(BinaryReader reader)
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
		int num = (int)Position.X;
		int num2 = (int)Position.Y;
		MapCell[][] array = map.Levels[(int)Position.Z];
		MapCell[] array2 = array[(int)Position.Y];
		bool flag = num > 0 && array2[num - 1].HasSupport();
		bool flag2 = num2 > 0 && array[num2 - 1][num].HasSupport();
		bool flag3 = num2 < map.mMapHeight - 1 && array[num2 + 1][num].HasSupport();
		bool flag4 = num < map.mMapWidth - 1 && array2[num + 1].HasSupport();
		if (!flag && !flag2 && !flag3 && !flag4)
		{
			return;
		}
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
		entityManager.SpawnEntityImmediate(new Ramp(Position, GetData().ConstructionID, components));
		character.IncreaseAttribute(CharacterAttributeType.Focus, 0.3f * mDifficulty);
		character.IncreaseAttribute(CharacterAttributeType.Fitness, 0.3f * mDifficulty);
		IncreaseSkills(character);
		if (cell.EmbeddedFloor is Grass || cell.EmbeddedFloor is FarmPlot)
		{
			entityManager.DeleteEntity(cell.EmbeddedFloor);
		}
	}

	public override void ShowUI()
	{
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ViewBuildJobUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		Map map = GnomanEmpire.Instance.Map;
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
		MapCell cell = map.GetCell(Position + camera.RotateMapVector3(new Vector2(-1f, 0f)));
		MapCell cell2 = map.GetCell(Position + camera.RotateMapVector3(new Vector2(0f, -1f)));
		MapCell cell3 = map.GetCell(Position + camera.RotateMapVector3(new Vector2(0f, 1f)));
		MapCell cell4 = map.GetCell(Position + camera.RotateMapVector3(new Vector2(1f, 0f)));
		bool flag = cell?.HasSupport() ?? false;
		bool flag2 = cell2?.HasSupport() ?? false;
		bool flag3 = cell3?.HasSupport() ?? false;
		bool flag4 = cell4?.HasSupport() ?? false;
		string text;
		if (flag && flag2)
		{
			text = "TopLeftAndRightRamp";
		}
		else if (flag && flag3)
		{
			text = "TopAndBottomLeftRamp";
		}
		else if (flag2 && flag4)
		{
			text = "TopAndBottomRightRamp";
		}
		else if (flag3 && flag4)
		{
			text = "BottomLeftAndRightRamp";
		}
		else if (flag && flag4)
		{
			text = "TopLeftAndBottomRightRamp";
		}
		else if (flag2 && flag3)
		{
			text = "TopRightAndBottomLeftRamp";
		}
		else if (flag)
		{
			text = "TopLeftRamp";
		}
		else if (flag2)
		{
			text = "TopRightRamp";
		}
		else if (flag3)
		{
			text = "BottomLeftRamp";
		}
		else
		{
			if (!flag4)
			{
				return;
			}
			text = "BottomRightRamp";
		}
		if (position.Z < Position.Z)
		{
			text += "Top";
		}
		SpriteDesc[] array = constructionDef.StateSprites[text];
		SpriteDesc[] array2 = array;
		foreach (SpriteDesc spriteDesc in array2)
		{
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, color);
		}
	}

	public override string JobName()
	{
		BuildConstructionJobData data = GetData();
		if (data == null)
		{
			return "Build ramp";
		}
		return $"Build {Construction.GroupName(data.ConstructionID)}";
	}

	public override string JobActionName()
	{
		BuildConstructionJobData data = GetData();
		if (data == null)
		{
			return "Building ramp";
		}
		return $"Building {Construction.GroupName(data.ConstructionID)}";
	}

	private BuildConstructionJobData GetData()
	{
		return base.Data as BuildConstructionJobData;
	}
}
