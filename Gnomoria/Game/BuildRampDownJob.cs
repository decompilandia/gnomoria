using System;
using System.Collections.Generic;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class BuildRampDownJob : Job
{
	public BuildRampDownJob(Vector3 position, BuildConstructionJobData data)
		: base(JobType.BuildRampDown, position, adjacent: true, 3f, data)
	{
		mAdjacentComponents = true;
		mAttributeUsed = CharacterAttributeType.Focus;
	}

	public BuildRampDownJob(BinaryReader reader)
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
		Vector3 vector = new Vector3((int)Position.X, (int)Position.Y, (int)Position.Z + 1);
		MapCell cell2 = map.GetCell(vector);
		if (!cell.IsAir() || cell2.HasWall() || !cell2.HasFloor())
		{
			return;
		}
		int num = (int)Position.X;
		int num2 = (int)Position.Y;
		MapCell[][] array = map.Levels[(int)Position.Z + 1];
		MapCell[] array2 = array[(int)Position.Y];
		bool flag = num > 0 && array2[num - 1].HasNaturalWall();
		bool flag2 = num2 > 0 && array[num2 - 1][num].HasNaturalWall();
		bool flag3 = num2 < map.mMapHeight - 1 && array[num2 + 1][num].HasNaturalWall();
		bool flag4 = num < map.mMapWidth - 1 && array2[num + 1].HasNaturalWall();
		if (!flag && !flag2 && !flag3 && !flag4)
		{
			return;
		}
		BuildConstructionJobData data = GetData();
		if (data == null)
		{
			Console.WriteLine("BuildRampJobData is missing it's JobData");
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
		entityManager.SpawnEntityImmediate(new Ramp(vector, data.ConstructionID, components));
		character.IncreaseAttribute(CharacterAttributeType.Focus, 0.3f * mDifficulty);
		character.IncreaseAttribute(CharacterAttributeType.Fitness, 0.3f * mDifficulty);
		IncreaseSkills(character);
		if (cell2.EmbeddedFloor is Grass || cell2.EmbeddedFloor is FarmPlot)
		{
			entityManager.DeleteEntity(cell2.EmbeddedFloor);
		}
	}

	public override void ShowUI()
	{
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ViewBuildJobUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		if (position.Z > mPosition.Z)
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
			MapCell cell = map.GetCell(position + camera.RotateMapVector3(new Vector2(-1f, 0f)));
			MapCell cell2 = map.GetCell(position + camera.RotateMapVector3(new Vector2(0f, -1f)));
			MapCell cell3 = map.GetCell(position + camera.RotateMapVector3(new Vector2(0f, 1f)));
			MapCell cell4 = map.GetCell(position + camera.RotateMapVector3(new Vector2(1f, 0f)));
			bool flag = cell?.HasSupport() ?? false;
			bool flag2 = cell2?.HasSupport() ?? false;
			bool flag3 = cell3?.HasSupport() ?? false;
			bool flag4 = cell4?.HasSupport() ?? false;
			string key;
			if (flag && flag2)
			{
				key = "TopLeftAndRightRamp";
			}
			else if (flag && flag3)
			{
				key = "TopAndBottomLeftRamp";
			}
			else if (flag2 && flag4)
			{
				key = "TopAndBottomRightRamp";
			}
			else if (flag3 && flag4)
			{
				key = "BottomLeftAndRightRamp";
			}
			else if (flag && flag4)
			{
				key = "TopLeftAndBottomRightRamp";
			}
			else if (flag2 && flag3)
			{
				key = "TopRightAndBottomLeftRamp";
			}
			else if (flag)
			{
				key = "TopLeftRamp";
			}
			else if (flag2)
			{
				key = "TopRightRamp";
			}
			else if (flag3)
			{
				key = "BottomLeftRamp";
			}
			else
			{
				if (!flag4)
				{
					return;
				}
				key = "BottomRightRamp";
			}
			SpriteDesc[] array = constructionDef.StateSprites[key];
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
