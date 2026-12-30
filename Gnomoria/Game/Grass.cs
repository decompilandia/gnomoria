using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class Grass : GameEntity
{
	private float mTimeToGrow;

	private SpriteDesc[] mSpriteID;

	private SpriteDesc[] mDetailTile;

	private SpriteEffects mSpriteEffect;

	public Grass(Vector3 position)
		: base(position)
	{
		mTimeToGrow = 60f;
		mSpriteEffect = SpriteEffects.None;
		if (GnomanEmpire.Instance.Rand.NextDouble() > 0.5)
		{
			mSpriteEffect = SpriteEffects.FlipHorizontally;
		}
		GrassSettings grassSettings = GnomanEmpire.Instance.GameDefs.GrassSettings;
		mSpriteID = SelectWeightedSprite(grassSettings.SpriteIDs);
		mDetailTile = SelectWeightedSprite(grassSettings.Details);
	}

	public Grass(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		mTimeToGrow = reader.ReadSingle();
		if (GnomanEmpire.Instance.LoadingSaveVersion < 74)
		{
			GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
			mSpriteID = null;
			string text = ((TileID)reader.ReadInt32()).ToString();
			foreach (WeightedSprite spriteID in gameDefs.GrassSettings.SpriteIDs)
			{
				SpriteDesc[] sprites = spriteID.Sprites;
				foreach (SpriteDesc spriteDesc in sprites)
				{
					if (spriteDesc.SpriteID == text)
					{
						mSpriteID = spriteID.Sprites;
						break;
					}
				}
				if (mSpriteID != null)
				{
					break;
				}
			}
		}
		else
		{
			int num = reader.ReadInt32();
			mSpriteID = new SpriteDesc[num];
			for (int j = 0; j < num; j++)
			{
				mSpriteID[j] = new SpriteDesc(reader, GnomanEmpire.Instance.LoadingSaveVersion);
			}
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 74)
		{
			GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
			mDetailTile = null;
			int num2 = reader.ReadInt32();
			string text2 = ((num2 != -1) ? ((TileID)num2).ToString() : "SPRITEID_NONE");
			foreach (WeightedSprite detail in gameDefs.GrassSettings.Details)
			{
				SpriteDesc[] sprites = detail.Sprites;
				foreach (SpriteDesc spriteDesc in sprites)
				{
					if (spriteDesc.SpriteID == text2)
					{
						mDetailTile = detail.Sprites;
						break;
					}
				}
				if (mDetailTile != null)
				{
					break;
				}
			}
		}
		else
		{
			int num = reader.ReadInt32();
			mDetailTile = new SpriteDesc[num];
			for (int j = 0; j < num; j++)
			{
				mDetailTile[j] = new SpriteDesc(reader, GnomanEmpire.Instance.LoadingSaveVersion);
			}
		}
		if (GnomanEmpire.Instance.Rand.NextDouble() > 0.5)
		{
			mSpriteEffect = SpriteEffects.FlipHorizontally;
		}
		entMan.AddToSerializationFinishedCallback(this);
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		if (Cell().EmbeddedFloor != this)
		{
			GnomanEmpire.Instance.EntityManager.DeleteEntityImmediate(this);
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mTimeToGrow);
		writer.Write(mSpriteID.Length);
		SpriteDesc[] array = mSpriteID;
		foreach (SpriteDesc spriteDesc in array)
		{
			spriteDesc.Serialize(writer);
		}
		writer.Write(mDetailTile.Length);
		array = mDetailTile;
		foreach (SpriteDesc spriteDesc in array)
		{
			spriteDesc.Serialize(writer);
		}
	}

	public override int TypeID()
	{
		return 21;
	}

	public override string Name()
	{
		return "grass";
	}

	public override void OnSpawn()
	{
		Cell().EmbeddedFloor = this;
		Map map = GnomanEmpire.Instance.Map;
		if (map.GetCell(Position).HasRamp())
		{
			map.GetCell((int)Position.Z - 1, (int)Position.Y, (int)Position.X).EmbeddedFloor = this;
		}
		if (CanGrow())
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
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell((int)Position.Z - 1, (int)Position.Y, (int)Position.X);
		if (cell != null && cell.EmbeddedFloor == this)
		{
			cell.SetInFloor(null);
		}
		base.PrepareForDeletion(cleanUp);
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		if (Cell().HasRamp())
		{
			return;
		}
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Map map = GnomanEmpire.Instance.Map;
		MaterialProperty materialProperty = gameDefs.MaterialDef(gameDefs.GrassSettings.GrassMaterialID);
		float lightLevel = map.GetCell(position).LightLevel;
		Color color = materialProperty.ConvertColor(lightLevel);
		Color color2 = GameEntity.Darken(SpriteDef.NoTintColor, lightLevel);
		Vector2 pos = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(position);
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		SpriteDesc[] array = mSpriteID;
		foreach (SpriteDesc spriteDesc in array)
		{
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, color);
		}
		array = mDetailTile;
		foreach (SpriteDesc spriteDesc in array)
		{
			if (!(spriteDesc.SpriteID == "SPRITEID_NONE"))
			{
				entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, color2, mSpriteEffect);
			}
		}
		base.Draw(spriteBatch, position);
	}

	public void DrawGrassRamp(SpriteBatch spriteBatch, Vector3 position)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Map map = GnomanEmpire.Instance.Map;
		MaterialProperty materialProperty = gameDefs.MaterialDef(gameDefs.GrassSettings.GrassMaterialID);
		float lightLevel = map.GetCell(position).LightLevel;
		Color color = materialProperty.ConvertColor(lightLevel);
		Color color2 = GameEntity.Darken(SpriteDef.NoTintColor, lightLevel);
		Vector2 pos = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(position);
		string text = SelectRampTile(position);
		if (!(text == ""))
		{
			GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
			SpriteDesc[] array = gameDefs.GrassSettings.StateSprites[text];
			SpriteDesc[] array2 = array;
			foreach (SpriteDesc spriteDesc in array2)
			{
				entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, (spriteDesc.MaterialIndex == -1) ? color2 : color);
			}
		}
	}

	public override void Update(float dt)
	{
		base.Update(dt);
		if (!CanGrow())
		{
			GnomanEmpire.Instance.EntityManager.RemoveFromUpdateList(this);
		}
		else if (GnomanEmpire.Instance.Region.Season() != Season.Winter && GnomanEmpire.Instance.Region.OutsideLight > 0.75f)
		{
			mTimeToGrow -= dt;
			if (mTimeToGrow < 0f)
			{
				Grow();
				GnomanEmpire.Instance.EntityManager.RemoveFromUpdateList(this);
			}
		}
	}

	private SpriteDesc[] SelectWeightedSprite(List<WeightedSprite> weightedSprites)
	{
		if (weightedSprites.Count == 0)
		{
			return null;
		}
		float num = 0f;
		foreach (WeightedSprite weightedSprite in weightedSprites)
		{
			num += weightedSprite.Weight;
		}
		float num2 = (float)GnomanEmpire.Instance.Rand.NextDouble() * num;
		float num3 = 0f;
		foreach (WeightedSprite weightedSprite2 in weightedSprites)
		{
			num3 += weightedSprite2.Weight;
			if (num2 < num3)
			{
				return weightedSprite2.Sprites;
			}
		}
		return null;
	}

	private bool CanHaveGrass(MapCell cell)
	{
		if (cell == null)
		{
			return false;
		}
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		if (cell.Floor != gameDefs.IndexOfMaterial(gameDefs.GrassSettings.GrownOnMaterialID) || cell.HasEmbeddedFloor())
		{
			return false;
		}
		if (cell.HasNaturalWall())
		{
			return false;
		}
		if (cell.HasEmbeddedWall() && !(cell.EmbeddedWall is Tree) && !(cell.EmbeddedWall is Crop))
		{
			return false;
		}
		if (cell.HasRamp() && cell.Ramp.MaterialID != gameDefs.GrassSettings.GrownOnMaterialID)
		{
			return false;
		}
		if (cell.Liquid != null)
		{
			return false;
		}
		return true;
	}

	private bool CanGrow()
	{
		if (!Cell().Outside)
		{
			return false;
		}
		Map map = GnomanEmpire.Instance.Map;
		Vector3[] array = new Vector3[4]
		{
			new Vector3(-1f, 0f, 0f),
			new Vector3(1f, 0f, 0f),
			new Vector3(0f, -1f, 0f),
			new Vector3(0f, 1f, 0f)
		};
		bool flag = map.GetCell(Position - Vector3.UnitZ)?.IsAir() ?? false;
		Vector3[] array2 = array;
		foreach (Vector3 vector in array2)
		{
			MapCell cell = map.GetCell(Position + vector);
			if (cell != null)
			{
				if (CanHaveGrass(cell))
				{
					return true;
				}
				if (cell.IsAir() && CanHaveGrass(map.GetCell(Position + vector + Vector3.UnitZ)))
				{
					return true;
				}
				if (flag && CanHaveGrass(map.GetCell(Position + vector - Vector3.UnitZ)))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void Grow()
	{
		mTimeToGrow = 60f;
		Map map = GnomanEmpire.Instance.Map;
		Vector3[] array = new Vector3[4]
		{
			new Vector3(-1f, 0f, 0f),
			new Vector3(1f, 0f, 0f),
			new Vector3(0f, -1f, 0f),
			new Vector3(0f, 1f, 0f)
		};
		bool flag = map.GetCell(Position - Vector3.UnitZ)?.IsAir() ?? false;
		Vector3[] array2 = array;
		foreach (Vector3 vector in array2)
		{
			MapCell cell = map.GetCell(Position + vector);
			if (cell != null)
			{
				if (CanHaveGrass(cell))
				{
					GnomanEmpire.Instance.EntityManager.SpawnEntityImmediate(new Grass(Position + vector));
				}
				if (cell.IsAir() && CanHaveGrass(map.GetCell(Position + vector + Vector3.UnitZ)))
				{
					GnomanEmpire.Instance.EntityManager.SpawnEntityImmediate(new Grass(Position + vector + Vector3.UnitZ));
				}
				if (flag && CanHaveGrass(map.GetCell(Position + vector - Vector3.UnitZ)))
				{
					GnomanEmpire.Instance.EntityManager.SpawnEntityImmediate(new Grass(Position + vector - Vector3.UnitZ));
				}
			}
		}
	}

	public override void OnWallRemoved(MapCell cell)
	{
		base.OnWallRemoved(cell);
		if (CanHaveGrass(cell))
		{
			GnomanEmpire.Instance.EntityManager.AddToUpdateList(this);
		}
	}

	private string SelectRampTile(Vector3 position)
	{
		Map map = GnomanEmpire.Instance.Map;
		Camera camera = GnomanEmpire.Instance.Camera;
		Vector2 vector = camera.MapIndexToScreenCoords(position);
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
				return "";
			}
			text = "BottomRightRamp";
		}
		if (position.Z < Position.Z)
		{
			text += "Top";
		}
		return text;
	}

	public override void OnFloorRemoved(MapCell cell)
	{
		if (cell == Cell())
		{
			GnomanEmpire.Instance.EntityManager.DeleteEntity(this);
		}
		else
		{
			GnomanEmpire.Instance.EntityManager.AddToUpdateList(this);
		}
		base.OnFloorRemoved(cell);
	}

	public override void OnFloorAdded(MapCell cell)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		if (cell.Floor == gameDefs.IndexOfMaterial(gameDefs.GrassSettings.GrownOnMaterialID))
		{
			GnomanEmpire.Instance.EntityManager.AddToUpdateList(this);
		}
		base.OnFloorAdded(cell);
	}
}
