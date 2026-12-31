using System;
using System.Collections.Generic;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class BuildMechanismJob : Job
{
	public BuildMechanismJob(Vector3 position, BuildMechanismJobData data)
		: base(JobType.BuildMechanism, position, adjacent: false, 3f, data)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		MechanismDef mechanismDef = gameDefs.MechanismDef(GetData().MechanismID);
		ConstructionDef constructionDef = gameDefs.ConstructionDef(mechanismDef.ConstructionID);
		mAdjacent = constructionDef.BuildAdjacent;
		if (!GnomanEmpire.Instance.Map.GetCell(position).HasFloor())
		{
			mAdjacentComponents = true;
		}
		mAttributeUsed = CharacterAttributeType.Curiosity;
	}

	public BuildMechanismJob(BinaryReader reader)
		: base(reader)
	{
		mData = new BuildMechanismJobData(reader);
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		mData.Serialize(writer);
	}

	public override bool Progress(Character character, float dt)
	{
		BuildMechanismJobData data = GetData();
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		MechanismDef mechanismDef = gameDefs.MechanismDef(data.MechanismID);
		ConstructionDef constructionDef = gameDefs.ConstructionDef(mechanismDef.ConstructionID);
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
		BuildMechanismJobData data = GetData();
		if (data == null)
		{
			Console.WriteLine("BuildMechanismJobData is missing it's JobData");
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
			claimedComponent.Cell().RemoveObject(claimedComponent);
			fortress.RemoveItem(claimedComponent);
		}
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		List<Item> components = new List<Item>(base.ClaimedComponents);
		MechanismDef mechanismDef = gameDefs.MechanismDef(data.MechanismID);
		MechanismSettings mechanismSettings = gameDefs.MechanismSettings;
		Mechanism mechanism = null;
		mechanism = (mechanismSettings.IsSwitch(data.MechanismID) ? new ToggleSwitch(Position, data.MechanismID, components) : (mechanismSettings.IsTrap(data.MechanismID) ? new Trap(Position, data.MechanismID, components) : (mechanismSettings.IsHandcrank(data.MechanismID) ? new Handcrank(Position, data.MechanismID, components) : (mechanismSettings.IsSteamEngine(data.MechanismID) ? new SteamEngine(Position, data.MechanismID, components) : ((mechanismDef.Power > 0f) ? new Powersource(Position, data.MechanismID, components) : (mechanismSettings.IsMechanicalWall(data.MechanismID) ? new FloodGate(Position, data.MechanismID, components) : (mechanismSettings.IsHatch(data.MechanismID) ? new Hatch(Position, data.MechanismID, components) : (mechanismSettings.IsPump(data.MechanismID) ? new Pump(Position, data.MechanismID, components) : ((!mechanismSettings.IsAxle(data.MechanismID)) ? new Mechanism(Position, data.MechanismID, components) : new Axle(Position, data.MechanismID, components))))))))));
		mechanism.Orientation = data.Orientation;
		GnomanEmpire.Instance.EntityManager.SpawnEntity(mechanism);
		character.IncreaseAttribute(CharacterAttributeType.Curiosity, 0.3f * mDifficulty);
		IncreaseSkills(character);
		ConstructionDef constructionDef = gameDefs.ConstructionDef(mechanismDef.ConstructionID);
		if ((!constructionDef.Properties.HasFlag(ConstructionProperty.BlocksMovement) && !constructionDef.BuildAdjacent) || character == null)
		{
			return;
		}
		int loopGuard = 0;
		while (cell.Objects.Count > 0)
		{
			if (++loopGuard > 4096)
			{
				FreezeWatchdog.BoundHit("BuildMechanismJob.MoveObjects", loopGuard, "remaining=" + cell.Objects.Count);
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
				FreezeWatchdog.BoundHit("BuildMechanismJob.MoveObjects.stuck", loopGuard, "remaining=" + cell.Objects.Count);
				break;
			}
		}
		loopGuard = 0;
		while (cell.Characters.Count > 0)
		{
			if (++loopGuard > 4096)
			{
				FreezeWatchdog.BoundHit("BuildMechanismJob.MoveCharacters", loopGuard, "remaining=" + cell.Characters.Count);
				break;
			}
			int before = cell.Characters.Count;
			cell.Characters[0].MoveTo(character.Position, stopPathing: true);
			if (cell.Characters.Count >= before)
			{
				FreezeWatchdog.BoundHit("BuildMechanismJob.MoveCharacters.stuck", loopGuard, "remaining=" + cell.Characters.Count);
				break;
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
		BuildMechanismJobData data = GetData();
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		MechanismDef mechanismDef = gameDefs.MechanismDef(data.MechanismID);
		ConstructionDef constructionDef = gameDefs.ConstructionDef(mechanismDef.ConstructionID);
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

	private BuildMechanismJobData GetData()
	{
		return base.Data as BuildMechanismJobData;
	}
}
