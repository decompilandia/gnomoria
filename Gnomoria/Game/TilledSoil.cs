using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class TilledSoil : FarmPlot
{
	private bool mDecaying;

	private float mDecayTime;

	public bool Decayed => mDecaying && mDecayTime < 0f;

	public TilledSoil(Vector3 position)
		: base(position)
	{
		mDecaying = false;
		mDecayTime = GnomanEmpire.Instance.RandomInRange(50f, 75f);
	}

	public TilledSoil(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		mDecaying = reader.ReadBoolean();
		mDecayTime = reader.ReadSingle();
		entMan.AddToSerializationFinishedCallback(this);
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mDecaying);
		writer.Write(mDecayTime);
	}

	public override int TypeID()
	{
		return 22;
	}

	public override string Name()
	{
		return "tilled";
	}

	public override void OnSpawn()
	{
		Cell().EmbeddedFloor = this;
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
		Map map = GnomanEmpire.Instance.Map;
		Vector3[] array = new Vector3[4]
		{
			new Vector3((int)Position.X - 1, (int)Position.Y, (int)Position.Z),
			new Vector3((int)Position.X, (int)Position.Y - 1, (int)Position.Z),
			new Vector3((int)Position.X + 1, (int)Position.Y, (int)Position.Z),
			new Vector3((int)Position.X, (int)Position.Y + 1, (int)Position.Z)
		};
		Vector3[] array2 = array;
		foreach (Vector3 pos in array2)
		{
			MapCell cell = map.GetCell(pos);
			if (cell != null && cell.HasEmbeddedFloor() && cell.EmbeddedFloor is Grass gameEnt)
			{
				GnomanEmpire.Instance.EntityManager.AddToUpdateList(gameEnt);
			}
		}
		base.PrepareForDeletion(cleanUp);
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(position);
		Color color = gameDefs.MaterialDef(cell.Floor).ConvertColor(cell.LightLevel);
		Vector2 pos = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(position);
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		if (!Decayed)
		{
			SpriteDesc[] tilledSoilSprite = GnomanEmpire.Instance.GameDefs.DesignationSettings.TilledSoilSprite;
			SpriteDesc[] array = tilledSoilSprite;
			foreach (SpriteDesc spriteDesc in array)
			{
				entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, color);
			}
		}
		if (mPlantedSeed != null)
		{
			Color color2 = GameEntity.Darken(SpriteDef.NoTintColor, cell.LightLevel);
			SpriteDesc[] tilledSoilSprite = mPlantedSeed.ItemDef.StateSprites["Planted"];
			SpriteDesc[] array = tilledSoilSprite;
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
		if (mPlantedSeed == null && !mDecaying)
		{
			GnomanEmpire.Instance.EntityManager.RemoveFromUpdateList(this);
		}
		if (Cell().Outside && GnomanEmpire.Instance.Region.OutsideLight > 0.75f && mPlantedSeed != null)
		{
			if (GnomanEmpire.Instance.Region.Season() == Season.Winter)
			{
				return;
			}
			mTimeToGrow -= dt;
			if (mTimeToGrow < 0f)
			{
				Grow();
				GnomanEmpire.Instance.EntityManager.RemoveFromUpdateList(this);
			}
		}
		if (mDecaying && !Decayed)
		{
			mDecayTime -= dt;
			if (mDecayTime < 0f && mPlantedSeed == null)
			{
				GnomanEmpire.Instance.EntityManager.DeleteEntity(this);
			}
		}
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
			if (!mapCell.HasWall() && mapCell.Ramp == null)
			{
				entityManager.SpawnEntity(new Crop(Position, mPlantedSeed.MaterialID, mDecaying));
			}
			mPlantedSeed.Destroy();
			mPlantedSeed = null;
			if (Decayed)
			{
				GnomanEmpire.Instance.EntityManager.DeleteEntity(this);
			}
		}
	}

	public void Decay()
	{
		mDecaying = true;
		GnomanEmpire.Instance.EntityManager.AddToUpdateList(this);
	}

	public void StopDecaying()
	{
		mDecaying = false;
		mDecayTime = 50f + (float)GnomanEmpire.Instance.Rand.NextDouble() * 25f;
	}
}
