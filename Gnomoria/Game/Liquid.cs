using System;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class Liquid : GameEntity
{
	private static readonly Vector3[] sNeighbors = new Vector3[4]
	{
		new Vector3(0f, -1f, 0f),
		new Vector3(-1f, 0f, 0f),
		new Vector3(1f, 0f, 0f),
		new Vector3(0f, 1f, 0f)
	};

	private static readonly Vector3[] sNeighbors6 = new Vector3[6]
	{
		new Vector3(0f, -1f, 0f),
		new Vector3(-1f, 0f, 0f),
		new Vector3(1f, 0f, 0f),
		new Vector3(0f, 1f, 0f),
		new Vector3(0f, 0f, 1f),
		new Vector3(0f, 0f, -1f)
	};

	private string mMaterialID;

	private float mAmount;

	private float mNewAmount;

	private float mMaxAmount;

	private float mCompression;

	private bool mInfinite;

	private bool mStatic;

	private bool mUpdated;

	private float mViscosity;

	private float mCounter;

	private float mFallCounter;

	public string MaterialID => mMaterialID;

	public float Amount => mAmount;

	public Liquid(Vector3 pos, string materialID, float amount, Vector3 dir, bool infinite, bool generated = false)
		: base(pos)
	{
		LiquidDef liquidDef = GnomanEmpire.Instance.GameDefs.LiquidDefFromMaterial(materialID);
		mMaterialID = materialID;
		mAmount = (generated ? amount : 0f);
		mNewAmount = amount;
		mMaxAmount = (generated ? mNewAmount : 1f);
		mCompression = liquidDef.Compression;
		mInfinite = infinite;
		mStatic = false;
		mUpdated = false;
		mViscosity = liquidDef.Viscosity;
		mCounter = 0f;
		mFallCounter = 0f;
		if (mNewAmount > mMaxAmount)
		{
			MapCell cell = GnomanEmpire.Instance.Map.GetCell(pos + dir);
			if (cell != null && !cell.BlocksMovement() && cell.Liquid == null)
			{
				Liquid gameEnt = new Liquid(pos + dir, materialID, mNewAmount - mMaxAmount, dir, infinite);
				GnomanEmpire.Instance.EntityManager.SpawnEntityImmediate(gameEnt);
				mNewAmount = mMaxAmount;
			}
		}
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		if (mMaterialID == gameDefs.TerrainSettings.WaterMaterialID && !generated)
		{
			MapCell cell = GnomanEmpire.Instance.Map.GetCell(pos);
			if (cell.Floor == gameDefs.IndexOfMaterial(gameDefs.DesignationSettings.UndergroundFarmMaterialID) && !cell.HasEmbeddedFloor())
			{
				GnomanEmpire.Instance.EntityManager.SpawnEntity(new Mud(pos));
			}
		}
	}

	public Liquid(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion < 75)
		{
			mMaterialID = Map.ConvertMaterialID(reader.ReadInt32());
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 76)
		{
			mMaterialID = Map.ConvertMaterialID_Pre76(reader.ReadString());
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 78)
		{
			mMaterialID = Map.ConvertMaterialID_Pre78(reader.ReadString());
		}
		else
		{
			mMaterialID = reader.ReadString();
		}
		mAmount = reader.ReadSingle();
		mNewAmount = reader.ReadSingle();
		mMaxAmount = reader.ReadSingle();
		mCompression = reader.ReadSingle();
		mInfinite = reader.ReadBoolean();
		mStatic = reader.ReadBoolean();
		mUpdated = reader.ReadBoolean();
		mViscosity = reader.ReadSingle();
		mCounter = reader.ReadSingle();
		mFallCounter = reader.ReadSingle();
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mMaterialID);
		writer.Write(mAmount);
		writer.Write(mNewAmount);
		writer.Write(mMaxAmount);
		writer.Write(mCompression);
		writer.Write(mInfinite);
		writer.Write(mStatic);
		writer.Write(mUpdated);
		writer.Write(mViscosity);
		writer.Write(mCounter);
		writer.Write(mFallCounter);
	}

	public override int TypeID()
	{
		return 26;
	}

	public override string Name()
	{
		return GnomanEmpire.Instance.GameDefs.MaterialDef(mMaterialID).Name;
	}

	public override void ShowDetailsUI()
	{
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ViewLiquidUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	public override void OnSpawn()
	{
		GnomanEmpire.Instance.EntityManager.AddToUpdateList(this);
		GnomanEmpire.Instance.EntityManager.AddToMoveList(this);
		Cell().AddLiquid(this);
	}

	public override void OnDelete()
	{
		Cell().RemoveLiquid();
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		LiquidDef liquidDef = gameDefs.LiquidDefFromMaterial(mMaterialID);
		Map map = GnomanEmpire.Instance.Map;
		Color color = gameDefs.MaterialDef(mMaterialID).ConvertColor(Cell().LightLevel);
		if (mStatic)
		{
			color.A = liquidDef.StaticAlpha;
		}
		Vector2 vector = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(Position);
		int num = (int)(Math.Min(1f, mAmount) * map.TileSet.mTileSize.Y);
		vector.Y -= num;
		GnomanEmpire.Instance.EntityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(liquidDef.SpriteID), vector, color);
		Camera camera = GnomanEmpire.Instance.Camera;
		Vector3 vector2 = Position + camera.RotateMapVector3(new Vector2(0f, 1f));
		Vector3 vector3 = Position + camera.RotateMapVector3(new Vector2(1f, 0f));
		MapCell cell = map.GetCell(vector2);
		MapCell cell2 = map.GetCell(vector3);
		int num2 = 0;
		if (cell != null && cell.Liquid == null)
		{
			num2 = num + 5;
			MapCell cell3 = map.GetCell(vector2 + Vector3.UnitZ);
			if (cell3 != null && cell3.Liquid != null)
			{
				if (cell3.Liquid.mAmount < 1f)
				{
					num2 += (int)((1f - cell3.Liquid.mAmount) * map.TileSet.mTileSize.Y);
				}
			}
			else
			{
				MapCell cell4 = map.GetCell((int)Position.Z + 1, (int)Position.Y, (int)Position.X);
				if (cell4 != null && cell4.Liquid != null && cell4.Liquid.mAmount < 1f)
				{
					num2 += (int)((1f - cell4.Liquid.mAmount) * map.TileSet.mTileSize.Y);
				}
			}
		}
		else if (cell != null)
		{
			if (cell.Liquid != null && cell.Liquid.mAmount < mAmount)
			{
				num2 = (int)(Math.Min(1f, mAmount) * map.TileSet.mTileSize.Y) - (int)(Math.Min(1f, cell.Liquid.mAmount) * map.TileSet.mTileSize.Y);
			}
		}
		else
		{
			num2 = (int)(Math.Min(1f, mAmount) * map.TileSet.mTileSize.Y);
		}
		SpriteDef tileDef = gameDefs.SpriteDef(liquidDef.LeftWallSpriteID);
		for (int i = 0; i < num2; i++)
		{
			GnomanEmpire.Instance.EntityManager.DrawObjectIsoTile(spriteBatch, tileDef, vector + new Vector2(0f, i + 1), color);
		}
		int num3 = 0;
		if (cell2 != null && cell2.Liquid == null)
		{
			num3 = num + 5;
			MapCell cell5 = map.GetCell(vector3 + Vector3.UnitZ);
			if (cell5 != null && cell5.Liquid != null)
			{
				if (cell5.Liquid.mAmount < 1f)
				{
					num2 += (int)((1f - cell5.Liquid.mAmount) * map.TileSet.mTileSize.Y);
				}
			}
			else
			{
				MapCell cell4 = map.GetCell((int)Position.Z + 1, (int)Position.Y, (int)Position.X);
				if (cell4 != null && cell4.Liquid != null && cell4.Liquid.mAmount < 1f)
				{
					num3 += (int)((1f - cell4.Liquid.mAmount) * map.TileSet.mTileSize.Y);
				}
			}
		}
		else if (cell2 != null)
		{
			if (cell2.Liquid != null && cell2.Liquid.mAmount < mAmount)
			{
				num3 = (int)(Math.Min(1f, mAmount) * map.TileSet.mTileSize.Y) - (int)(Math.Min(1f, cell2.Liquid.mAmount) * map.TileSet.mTileSize.Y);
			}
		}
		else
		{
			num3 = (int)(Math.Min(1f, mAmount) * map.TileSet.mTileSize.Y);
		}
		tileDef = gameDefs.SpriteDef(liquidDef.RightWallSpriteID);
		for (int i = 0; i < num3; i++)
		{
			GnomanEmpire.Instance.EntityManager.DrawObjectIsoTile(spriteBatch, tileDef, vector + new Vector2(0f, i + 1), color);
		}
		base.Draw(spriteBatch, position);
	}

	public override void Update(float dt)
	{
		if (mStatic)
		{
			GnomanEmpire.Instance.EntityManager.RemoveFromUpdateList(this);
			GnomanEmpire.Instance.EntityManager.RemoveFromMoveList(this);
			return;
		}
		Map map = GnomanEmpire.Instance.Map;
		if (!Cell().HasFloor())
		{
			Vector3 vector = Position + new Vector3(0f, 0f, 1f);
			MapCell cell = map.GetCell(vector);
			if (cell != null && cell.Liquid == null)
			{
				mFallCounter += dt;
				if (mFallCounter > 0.01f)
				{
					mFallCounter = 0f;
					Cell().RemoveLiquid();
					Position = vector;
					Cell().AddLiquid(this);
					mUpdated = false;
				}
				return;
			}
		}
		if (Cell().BlocksMovement())
		{
			GnomanEmpire.Instance.EntityManager.DeleteEntity(this);
			return;
		}
		mCounter += dt;
		if (mCounter < mViscosity)
		{
			return;
		}
		mUpdated = true;
		mCounter -= mViscosity;
		if ((bool)GnomanEmpire.Instance.World.Paused)
		{
			mCounter = 0f;
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		MapCell cell2 = GnomanEmpire.Instance.Map.GetCell((int)Position.Z - 1, (int)Position.Y, (int)Position.X);
		if (cell2 != null && cell2.Liquid != null && cell2.Liquid.IsValid())
		{
			cell2.Liquid.Activate();
		}
		float num = mAmount;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		if (!Cell().HasFloor())
		{
			Vector3 vector = Position + new Vector3(0f, 0f, 1f);
			MapCell cell = map.GetCell(vector);
			if (cell != null && cell.Liquid != null && cell.Liquid.IsValid())
			{
				if (cell.Liquid.MaterialID == MaterialID)
				{
					float num2 = MathHelper.Clamp(BottomCellAmount(num + cell.Liquid.mAmount) - cell.Liquid.mAmount, 0f, num) * 0.5f;
					if (num < 0.01f)
					{
						num2 = num;
					}
					cell.Liquid.mMaxAmount = Math.Max(cell.Liquid.mAmount + num2, 1f);
					if (cell.Liquid.mAmount < cell.Liquid.mMaxAmount)
					{
						NewAmountDelta(0f - num2);
						num -= num2;
						cell.Liquid.NewAmountDelta(num2);
						if (num <= 0f)
						{
							return;
						}
					}
				}
				else if (cell.Liquid.MaterialID == gameDefs.TerrainSettings.LavaMaterialID || MaterialID == gameDefs.TerrainSettings.LavaMaterialID)
				{
					if (vector.Z + 1f < (float)map.mMapDepth)
					{
						GnomanEmpire.Instance.EntityManager.DeleteEntity(cell.Liquid);
					}
					GnomanEmpire.Instance.EntityManager.DeleteEntity(this);
					SpawnObsidian(vector);
				}
			}
		}
		int num3 = 1;
		float num4 = num;
		float num5 = mMaxAmount;
		for (int i = 0; i < sNeighbors.Length; i++)
		{
			Vector3 pos = sNeighbors[i] + Position;
			MapCell cell3 = map.GetCell(pos);
			if (cell3 != null && !cell3.BlocksMovement())
			{
				num3++;
				if (cell3.Liquid != null && cell3.Liquid.IsValid() && cell3.Liquid.MaterialID == MaterialID)
				{
					num4 += cell3.Liquid.mAmount;
					num5 += cell3.Liquid.mMaxAmount;
				}
			}
		}
		float num6 = num4 / (float)num3;
		float val = num5 / (float)num3;
		mMaxAmount = Math.Max(val, 1f);
		for (int i = 0; i < sNeighbors.Length; i++)
		{
			Vector3 vector2 = sNeighbors[i];
			Vector3 pos = vector2 + Position;
			MapCell cell3 = map.GetCell(pos);
			if (cell3 == null || cell3.BlocksMovement())
			{
				continue;
			}
			if (cell3.Liquid != null)
			{
				if (!cell3.Liquid.IsValid())
				{
					continue;
				}
				if (cell3.Liquid.MaterialID == MaterialID)
				{
					if (mAmount - cell3.Liquid.mAmount > 0.05f)
					{
						PushObjects(Position, pos);
					}
					float num7 = (num6 - cell3.Liquid.mAmount) * 0.25f;
					cell3.Liquid.mMaxAmount = Math.Max(val, 1f);
					if (cell3.Liquid.mNewAmount < cell3.Liquid.mMaxAmount)
					{
						if (num7 + cell3.Liquid.mNewAmount > cell3.Liquid.mMaxAmount)
						{
							num7 = cell3.Liquid.mMaxAmount - cell3.Liquid.mNewAmount;
						}
						NewAmountDelta(0f - num7);
						num -= num7;
						cell3.Liquid.NewAmountDelta(num7);
					}
					else
					{
						cell3.Liquid.Activate();
					}
				}
				else if (MaterialID == gameDefs.TerrainSettings.LavaMaterialID)
				{
					GnomanEmpire.Instance.EntityManager.DeleteEntity(cell3.Liquid);
					GnomanEmpire.Instance.EntityManager.DeleteEntity(this);
					SpawnObsidian(Position);
				}
				else if (cell3.Liquid.MaterialID == gameDefs.TerrainSettings.LavaMaterialID)
				{
					GnomanEmpire.Instance.EntityManager.DeleteEntity(cell3.Liquid);
					GnomanEmpire.Instance.EntityManager.DeleteEntity(this);
					SpawnObsidian(pos);
				}
			}
			else
			{
				if (mAmount > 0.05f)
				{
					PushObjects(Position, pos);
				}
				float num7 = num6 * 0.25f;
				NewAmountDelta(0f - num7);
				num -= num7;
				if (num6 >= 0.01f)
				{
					Liquid gameEnt = new Liquid(pos, mMaterialID, num7, vector2, infinite: false);
					entityManager.SpawnEntityImmediate(gameEnt);
				}
			}
		}
		if (!(num > 1f))
		{
			return;
		}
		Vector3 pos2 = Position + new Vector3(0f, 0f, -1f);
		if (cell2.HasFloor())
		{
			return;
		}
		if (cell2.Liquid != null)
		{
			if (cell2.Liquid.IsValid())
			{
				float num2 = MathHelper.Clamp(num - BottomCellAmount(num + cell2.Liquid.mAmount), 0f, num) * 0.5f;
				mMaxAmount = Math.Max(num - num2, 1f);
				if (num > mMaxAmount)
				{
					cell2.Liquid.NewAmountDelta(num2);
					NewAmountDelta(0f - num2);
					num -= num2;
				}
			}
		}
		else
		{
			float num2 = MathHelper.Clamp(num - BottomCellAmount(num), 0f, num) * 0.5f;
			mMaxAmount = Math.Max(num - num2, 1f);
			if (num > mMaxAmount)
			{
				Liquid gameEnt = new Liquid(pos2, mMaterialID, num2, new Vector3(0f, 0f, -1f), infinite: false);
				entityManager.SpawnEntityImmediate(gameEnt);
				NewAmountDelta(0f - num2);
				num -= num2;
			}
		}
	}

	public override void Move()
	{
		if (!mUpdated)
		{
			return;
		}
		mUpdated = false;
		if (mInfinite)
		{
			mNewAmount = 1f;
		}
		else
		{
			float num = 0.0001f;
			if (Math.Abs(mNewAmount - mAmount) < num)
			{
				mStatic = true;
			}
		}
		mAmount = mNewAmount;
		EvaporateCheck();
	}

	private void EvaporateCheck()
	{
		if (mAmount >= 0.01f)
		{
			return;
		}
		if (mAmount > 0f && !Cell().HasFloor())
		{
			Vector3 pos = Position + new Vector3(0f, 0f, 1f);
			MapCell cell = GnomanEmpire.Instance.Map.GetCell(pos);
			if (cell != null && cell.Liquid != null && cell.Liquid.IsValid())
			{
				return;
			}
		}
		GnomanEmpire.Instance.EntityManager.DeleteEntity(this);
	}

	public void RemoveAmount(float amount)
	{
		if (mNewAmount >= amount)
		{
			if (Position.Z < (float)(GnomanEmpire.Instance.Map.mMapDepth - 1))
			{
				mNewAmount -= amount;
			}
			Activate();
		}
	}

	public void AddAmount(float amount)
	{
		float num = 0.0001f;
		if (!(Math.Abs(amount) < num))
		{
			mNewAmount += amount;
			Activate();
		}
	}

	private void NewAmountDelta(float amount)
	{
		float num = 0.0001f;
		if (!(Math.Abs(amount) < num))
		{
			mNewAmount += amount;
			Activate();
		}
	}

	private void SpawnObsidian(Vector3 pos)
	{
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(pos);
		if (cell.Characters.Count > 0)
		{
			return;
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		foreach (GameEntity @object in cell.Objects)
		{
			if (@object is Item)
			{
				(@object as Item).Destroy();
			}
			else
			{
				entityManager.DeleteEntity(@object);
			}
		}
		if (cell.HasRamp())
		{
			entityManager.DeleteEntity(cell.Ramp);
		}
		if (cell.HasEmbeddedWall())
		{
			entityManager.DeleteEntity(cell.EmbeddedWall);
		}
		if (cell.EmbeddedFloor is Grass || cell.EmbeddedFloor is Mud)
		{
			entityManager.DeleteEntity(cell.EmbeddedFloor);
		}
		Map map = GnomanEmpire.Instance.Map;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		if (pos.Z + 1f < (float)map.mMapDepth)
		{
			cell.SetWallFromMaterialID(gameDefs.TerrainSettings.ObsidianMaterialID);
		}
		map.NavGraph.RemoveTile(pos);
		int num = gameDefs.IndexOfMaterial(gameDefs.TerrainSettings.AirMaterialID);
		if (pos.Z + 1f < (float)map.mMapDepth && cell.Floor == num)
		{
			if (cell.HasEmbeddedFloor())
			{
				entityManager.DeleteEntity(cell.EmbeddedFloor);
			}
			cell.Floor = gameDefs.IndexOfMaterial(gameDefs.TerrainSettings.ObsidianMaterialID);
			map.AddFloor(pos);
		}
		MapCell cell2 = GnomanEmpire.Instance.Map.GetCell(pos - Vector3.UnitZ);
		if (cell2.Floor == num)
		{
			if (cell2.HasEmbeddedFloor())
			{
				entityManager.DeleteEntity(cell2.EmbeddedFloor);
			}
			cell2.Floor = gameDefs.IndexOfMaterial(gameDefs.TerrainSettings.ObsidianMaterialID);
			map.AddFloor(pos - Vector3.UnitZ);
		}
	}

	private void PushObjects(Vector3 from, Vector3 to)
	{
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(from);
		int loopGuard = 0;
		while (cell.Objects.Count > 0)
		{
			if (++loopGuard > 4096)
			{
				FreezeWatchdog.BoundHit("Liquid.PushObjects.Objects", loopGuard, "remaining=" + cell.Objects.Count);
				break;
			}
			if (cell.Objects[0] is Item)
			{
				Item item = cell.Objects[0] as Item;
				if (item.InStockpile)
				{
					item.InStockpile = false;
				}
			}
			int before = cell.Objects.Count;
			cell.Objects[0].MoveTo(to);
			if (cell.Objects.Count >= before)
			{
				FreezeWatchdog.BoundHit("Liquid.PushObjects.Objects.stuck", loopGuard, "remaining=" + cell.Objects.Count);
				break;
			}
		}
		loopGuard = 0;
		while (cell.Characters.Count > 0)
		{
			if (++loopGuard > 4096)
			{
				FreezeWatchdog.BoundHit("Liquid.PushObjects.Characters", loopGuard, "remaining=" + cell.Characters.Count);
				break;
			}
			int before = cell.Characters.Count;
			cell.Characters[0].MoveTo(to, stopPathing: true);
			if (cell.Characters.Count >= before)
			{
				FreezeWatchdog.BoundHit("Liquid.PushObjects.Characters.stuck", loopGuard, "remaining=" + cell.Characters.Count);
				break;
			}
		}
	}

	public override void OnWallRemoved(MapCell cell)
	{
		Activate();
	}

	public override void OnFloorRemoved(MapCell cell)
	{
		Activate();
		ActivateNeighbours();
	}

	public void ActivateNeighbours()
	{
		Map map = GnomanEmpire.Instance.Map;
		for (int i = 0; i < sNeighbors6.Length; i++)
		{
			MapCell cell = map.GetCell(Position + sNeighbors6[i]);
			if (cell != null && cell.Liquid != null)
			{
				cell.Liquid.Activate();
			}
		}
	}

	private void Activate()
	{
		if (mStatic)
		{
			mStatic = false;
			GnomanEmpire.Instance.EntityManager.AddToUpdateList(this);
			GnomanEmpire.Instance.EntityManager.AddToMoveList(this);
		}
	}

	private float BottomCellAmount(float total)
	{
		if (total <= 1f)
		{
			return 1f;
		}
		return (total + mCompression) / 2f;
	}
}
