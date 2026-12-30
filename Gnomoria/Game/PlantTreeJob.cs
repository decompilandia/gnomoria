using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class PlantTreeJob : Job
{
	public PlantTreeJob(Vector3 position)
		: base(JobType.PlantTree, position, adjacent: false, 3f)
	{
	}

	public PlantTreeJob(BinaryReader reader)
		: base(reader)
	{
	}

	public override void Cancel()
	{
		base.Cancel();
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		if (cell.HasDesignation())
		{
			cell.ProposedJob = null;
		}
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		if (cell.HasWall() || !cell.HasFloor() || !AreComponentsGathered())
		{
			return;
		}
		GnomanEmpire.Instance.AudioManager.FireSFXEvent3D("PLANT_TREE_END", mPosition);
		List<Item> list = new List<Item>(base.ClaimedComponents);
		string materialID = list[0].MaterialID;
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		foreach (Item item in list)
		{
			cell.RemoveObject(item);
			item.Destroy();
		}
		GnomanEmpire.Instance.EntityManager.SpawnEntityImmediate(new Sapling(Position, materialID));
		character.IncreaseAttribute(CharacterAttributeType.Charm, 0.3f * mDifficulty);
		IncreaseSkills(character);
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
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
		SpriteDesc[] array = gameDefs.JobSettings.GetJobSetting(mType).Sprites;
		if (base.ClaimedComponents.Count > 0)
		{
			List<Item> list = new List<Item>(base.ClaimedComponents);
			string materialID = list[0].MaterialID;
			PlantDef plantDef = gameDefs.PlantDefFromMaterial(materialID);
			array = plantDef.StateSprites["Sapling"];
		}
		SpriteDesc[] array2 = array;
		foreach (SpriteDesc spriteDesc in array2)
		{
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, color);
		}
	}
}
