using System.Collections.Generic;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class BuildWellJob : Job
{
	public BuildWellJob(Vector3 position, BuildConstructionJobData data)
		: base(JobType.BuildWell, position, adjacent: true, 3f, data)
	{
		mAttributeUsed = CharacterAttributeType.Focus;
		mAdjacentComponents = true;
	}

	public BuildWellJob(BinaryReader reader)
		: base(reader)
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion < 74)
		{
			mData = new BuildConstructionJobData(ConstructionID.Well.ToString());
		}
		else
		{
			mData = new BuildConstructionJobData(reader);
		}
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
		if (!cell.IsAir())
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
			claimedComponent.Cell().RemoveObject(claimedComponent);
			fortress.RemoveItem(claimedComponent);
		}
		List<Item> components = new List<Item>(base.ClaimedComponents);
		GnomanEmpire.Instance.EntityManager.SpawnEntity(new Well(Position, GetData().ConstructionID, components));
		character.IncreaseAttribute(CharacterAttributeType.Focus, 0.3f * mDifficulty);
		character.IncreaseAttribute(CharacterAttributeType.Fitness, 0.3f * mDifficulty);
		IncreaseSkills(character);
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
