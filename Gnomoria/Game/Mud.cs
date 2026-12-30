using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class Mud : FarmPlot
{
	private float mTimeToDry;

	public Mud(Vector3 position)
		: base(position)
	{
		mTimeToDry = 600f * GnomanEmpire.Instance.RandomInRange(0.1f, 0.2f);
	}

	public Mud(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		mTimeToDry = reader.ReadSingle();
		entMan.AddToSerializationFinishedCallback(this);
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mTimeToDry);
	}

	public override int TypeID()
	{
		return 44;
	}

	public override string Name()
	{
		return "mud";
	}

	public override void OnSpawn()
	{
		Cell().EmbeddedFloor = this;
		Map map = GnomanEmpire.Instance.Map;
		if (ShouldDry())
		{
			GnomanEmpire.Instance.EntityManager.AddToUpdateList(this);
		}
	}

	public override void OnDelete()
	{
	}

	public override void PrepareForDeletion(bool cleanUp = false)
	{
		MapCell mapCell = Cell();
		if (mapCell.EmbeddedFloor == this)
		{
			mapCell.SetInFloor(null);
		}
		if (mPlantedSeed != null)
		{
			mPlantedSeed.Destroy();
		}
		base.PrepareForDeletion(cleanUp);
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Map map = GnomanEmpire.Instance.Map;
		MaterialProperty materialProperty = gameDefs.MaterialDef(gameDefs.TerrainSettings.MudMaterialID);
		MapCell cell = map.GetCell(position);
		Color color = materialProperty.ConvertColor(cell.LightLevel * 0.5f);
		Vector2 pos = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(position);
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		SpriteDesc[] mudSprite = GnomanEmpire.Instance.GameDefs.DesignationSettings.MudSprite;
		SpriteDesc[] array = mudSprite;
		foreach (SpriteDesc spriteDesc in array)
		{
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, color);
		}
		if (mPlantedSeed != null)
		{
			Color color2 = GameEntity.Darken(SpriteDef.NoTintColor, cell.LightLevel);
			mudSprite = mPlantedSeed.ItemDef.StateSprites["Planted"];
			array = mudSprite;
			foreach (SpriteDesc spriteDesc in array)
			{
				entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.GetSpriteID(mPlantedSeed.MaterialID)), pos, color2);
			}
		}
		base.Draw(spriteBatch, position);
	}

	public override void Update(float dt)
	{
		base.Update(dt);
		if (ShouldDry())
		{
			MapCell mapCell = Cell();
			if (mapCell.Liquid == null || mapCell.Liquid.MaterialID != GnomanEmpire.Instance.GameDefs.TerrainSettings.WaterMaterialID)
			{
				mTimeToDry -= dt;
				if (mTimeToDry < 0f)
				{
					GnomanEmpire.Instance.EntityManager.DeleteEntity(this);
				}
			}
		}
		else if (mPlantedSeed == null)
		{
			GnomanEmpire.Instance.EntityManager.RemoveFromUpdateList(this);
		}
		else
		{
			mTimeToGrow -= dt;
			if (mTimeToGrow < 0f)
			{
				Grow();
				GnomanEmpire.Instance.EntityManager.RemoveFromUpdateList(this);
			}
		}
	}

	private bool ShouldDry()
	{
		return Cell().Outside;
	}

	public override void OnFloorRemoved(MapCell cell)
	{
		if (cell == Cell())
		{
			GnomanEmpire.Instance.EntityManager.DeleteEntity(this);
		}
		base.OnFloorRemoved(cell);
	}

	protected override void Grow()
	{
		if (mPlantedSeed != null)
		{
			GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
			MapCell mapCell = Cell();
			Farm farm = mapCell.Designation as Farm;
			if (!mapCell.HasWall() && mapCell.Ramp == null)
			{
				entityManager.SpawnEntity(new Crop(Position, mPlantedSeed.MaterialID, ShouldDry() || farm == null));
			}
			mPlantedSeed.Destroy();
			mPlantedSeed = null;
		}
	}
}
