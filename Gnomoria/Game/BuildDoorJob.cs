using System.Collections.Generic;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class BuildDoorJob : Job
{
	private string mConstructionID;

	public BuildDoorJob(Vector3 position, string constructionID)
		: base(JobType.BuildDoor, position, adjacent: true, 3f)
	{
		mAttributeUsed = CharacterAttributeType.Focus;
		mConstructionID = constructionID;
	}

	public BuildDoorJob(BinaryReader reader)
		: base(reader)
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion < 74)
		{
			mConstructionID = mRequiredComponents[0].ItemID;
		}
		else
		{
			mConstructionID = reader.ReadString();
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mConstructionID);
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		if (cell.HasWall() || !cell.HasFloor())
		{
			return;
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		if (!AreComponentsGathered())
		{
			return;
		}
		MapCell cell2 = map.GetCell((int)Position.Z, (int)Position.Y, (int)Position.X - 1);
		MapCell cell3 = map.GetCell((int)Position.Z, (int)Position.Y, (int)Position.X + 1);
		MapCell cell4 = map.GetCell((int)Position.Z, (int)Position.Y - 1, (int)Position.X);
		MapCell cell5 = map.GetCell((int)Position.Z, (int)Position.Y + 1, (int)Position.X);
		if ((cell2 == null || !cell2.HasWall()) && (cell3 == null || !cell3.HasWall()) && (cell4 == null || !cell4.HasWall()) && (cell5 == null || !cell5.HasWall()))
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
		GnomanEmpire.Instance.EntityManager.SpawnEntity(new Door(Position, mConstructionID, components));
		character.IncreaseAttribute(CharacterAttributeType.Focus, 0.3f * mDifficulty);
		character.IncreaseAttribute(CharacterAttributeType.Fitness, 0.3f * mDifficulty);
		IncreaseSkills(character);
	}

	public override void ShowUI()
	{
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ViewBuildJobUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		Map map = GnomanEmpire.Instance.Map;
		Camera camera = GnomanEmpire.Instance.Camera;
		MapCell cell = map.GetCell(position + camera.RotateMapVector3(new Vector2(-1f, 0f)));
		MapCell cell2 = map.GetCell(position + camera.RotateMapVector3(new Vector2(1f, 0f)));
		MapCell cell3 = map.GetCell(position + camera.RotateMapVector3(new Vector2(0f, -1f)));
		MapCell cell4 = map.GetCell(position + camera.RotateMapVector3(new Vector2(0f, 1f)));
		bool flag = cell?.HasSupport() ?? false;
		bool flag2 = cell2?.HasSupport() ?? false;
		bool flag3 = cell3?.HasSupport() ?? false;
		bool flag4 = cell4?.HasSupport() ?? false;
		string key = ((flag && flag2) ? "Left" : ((flag3 && flag4) ? "Right" : ((!flag && !flag2) ? ((!flag3 && !flag4) ? "Left" : "Right") : "Left")));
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
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		ConstructionDef constructionDef = gameDefs.ConstructionDef(mConstructionID);
		SpriteDesc[] array = constructionDef.StateSprites[key];
		SpriteDesc[] array2 = array;
		foreach (SpriteDesc spriteDesc in array2)
		{
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, color);
		}
	}
}
