using System;
using System.Collections.Generic;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class BuildWorkshopJob : Job
{
	public BuildWorkshopJob(Vector3 position, BuildWorkshopJobData data)
		: base(JobType.BuildWorkshop, position, adjacent: false, 3f, data)
	{
		mAttributeUsed = CharacterAttributeType.Focus;
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(GetData().WorkshopID);
		Rectangle rotatedRect = GnomanEmpire.Instance.Camera.GetRotatedRect(workshopDef.Bounds, GetData().Orientation);
		for (int i = rotatedRect.Left; i <= rotatedRect.Right; i++)
		{
			for (int j = rotatedRect.Top; j <= rotatedRect.Bottom; j++)
			{
				MapCell cell = GnomanEmpire.Instance.Map.GetCell((int)mPosition.Z, (int)mPosition.Y + i, (int)mPosition.X + j);
				if (cell.ProposedJob != null && cell.ProposedJob != this)
				{
					cell.ProposedJob.RemoveJob();
				}
				cell.ProposedJob = this;
			}
		}
	}

	public BuildWorkshopJob(BinaryReader reader)
		: base(reader)
	{
		mData = new BuildWorkshopJobData(reader);
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(GetData().WorkshopID);
		Rectangle rotatedRect = GnomanEmpire.Instance.Camera.GetRotatedRect(workshopDef.Bounds, GetData().Orientation);
		for (int i = rotatedRect.Left; i <= rotatedRect.Right; i++)
		{
			for (int j = rotatedRect.Top; j <= rotatedRect.Bottom; j++)
			{
				GnomanEmpire.Instance.Map.GetCell((int)mPosition.Z, (int)mPosition.Y + i, (int)mPosition.X + j).ProposedJob = this;
			}
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		mData.Serialize(writer);
	}

	public override void RemoveJob()
	{
		base.RemoveJob();
		Map map = GnomanEmpire.Instance.Map;
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(GetData().WorkshopID);
		Rectangle rotatedRect = GnomanEmpire.Instance.Camera.GetRotatedRect(workshopDef.Bounds, GetData().Orientation);
		for (int i = rotatedRect.Left; i <= rotatedRect.Right; i++)
		{
			for (int j = rotatedRect.Top; j <= rotatedRect.Bottom; j++)
			{
				map.GetCell((int)mPosition.Z, (int)mPosition.Y + i, (int)mPosition.X + j).ProposedJob = null;
			}
		}
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(Position);
		BuildWorkshopJobData data = GetData();
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(data.WorkshopID);
		if (data == null)
		{
			Console.WriteLine("BuildWorkShopJob is missing it's JobData");
		}
		else
		{
			GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
			if (AreComponentsGathered())
			{
				Fortress fortress = GnomanEmpire.Instance.Fortress;
				foreach (Item claimedComponent in base.ClaimedComponents)
				{
					if (claimedComponent is StorageContainer)
					{
						(claimedComponent as StorageContainer).DropAllItems();
					}
					cell.RemoveObject(claimedComponent);
					fortress.RemoveItem(claimedComponent);
				}
				WorkshopSettings workshopSettings = GnomanEmpire.Instance.GameDefs.WorkshopSettings;
				List<Item> components = new List<Item>(base.ClaimedComponents);
				Workshop workshop = ((data.WorkshopID == workshopSettings.ButcherShopID) ? new ButcherShop(Position, components) : ((workshopDef.ResearchID != "RESEARCHID_NONE") ? new TinkerBench(Position, data.WorkshopID, components) : ((data.WorkshopID == workshopSettings.MarketStallID) ? new MarketStall(Position, components) : ((data.WorkshopID == workshopSettings.TrainingGroundsID) ? new TrainingGrounds(Position, data.WorkshopID, GetData().Orientation, components) : ((data.WorkshopID == workshopSettings.SmelterID) ? new Smelter(Position, components) : ((!(data.WorkshopID == workshopSettings.ProspectorID)) ? new Workshop(Position, data.WorkshopID, components) : new Prospector(Position, components)))))));
				workshop.Orientation = GetData().Orientation;
				GnomanEmpire.Instance.EntityManager.SpawnEntity(workshop);
				character.IncreaseAttribute(CharacterAttributeType.Focus, 0.3f * mDifficulty);
				character.IncreaseAttribute(CharacterAttributeType.Fitness, 0.3f * mDifficulty);
				IncreaseSkills(character);
			}
		}
		Rectangle rotatedRect = GnomanEmpire.Instance.Camera.GetRotatedRect(workshopDef.Bounds, GetData().Orientation);
		for (int i = rotatedRect.Left; i <= rotatedRect.Right; i++)
		{
			for (int j = rotatedRect.Top; j <= rotatedRect.Bottom; j++)
			{
				GnomanEmpire.Instance.Map.GetCell((int)mPosition.Z, (int)mPosition.Y + i, (int)mPosition.X + j).ProposedJob = null;
			}
		}
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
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
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		CameraOrientation orientation = GetData().Orientation;
		Vector2 vector = camera.RotateMapVector(new Vector2(position.X - Position.X, position.Y - Position.Y), orientation);
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		WorkshopDef workshopDef = gameDefs.WorkshopDef(GetData().WorkshopID);
		WorkshopTile[] tiles = workshopDef.Tiles;
		foreach (WorkshopTile workshopTile in tiles)
		{
			if (!(workshopTile.Position == vector))
			{
				continue;
			}
			WorkshopTilePart[] tileParts = workshopTile.TileParts;
			foreach (WorkshopTilePart workshopTilePart in tileParts)
			{
				string text = workshopTilePart.SpriteID;
				if (workshopTilePart.Orientation != CameraOrientation.Count)
				{
					text += GnomanEmpire.Instance.Camera.RotationSpriteSuffix((int)orientation + (int)workshopTilePart.Orientation);
				}
				entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(text), camera.MapIndexToScreenCoords(position) + workshopTilePart.Offset, color);
			}
			break;
		}
	}

	public override void ShowUI()
	{
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ViewBuildJobUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	public override string JobName()
	{
		BuildWorkshopJobData data = GetData();
		if (data == null)
		{
			return "Build Workshop";
		}
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(data.WorkshopID);
		return $"Build {workshopDef.Name}";
	}

	public override string JobActionName()
	{
		BuildWorkshopJobData data = GetData();
		if (data == null)
		{
			return "Building Workshop";
		}
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(data.WorkshopID);
		return $"Building {workshopDef.Name}";
	}

	private BuildWorkshopJobData GetData()
	{
		return base.Data as BuildWorkshopJobData;
	}
}
