using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class MapCell
{
	private int mWall;

	private int mFloor;

	private GameEntity mEmbeddedWall;

	private GameEntity mEmbeddedFloor;

	private Axle mAxle;

	private List<GameEntity> mObjects;

	private List<Character> mCharacters;

	private Ramp mRamp;

	private Liquid mLiquid;

	private Designation mDesignation;

	private NavGraphNode mNavGraphNode;

	private Job mProposedJob;

	private bool mIsVisible;

	private int mHasBeenDrawn;

	public float LightLevel;

	public float Visibility;

	public bool Outside;

	public int Wall
	{
		get
		{
			return mWall;
		}
		set
		{
			mWall = value;
		}
	}

	public int Floor
	{
		get
		{
			return mFloor;
		}
		set
		{
			mFloor = value;
		}
	}

	public GameEntity EmbeddedWall
	{
		get
		{
			return mEmbeddedWall;
		}
		set
		{
			mEmbeddedWall = value;
		}
	}

	public GameEntity EmbeddedFloor
	{
		get
		{
			return mEmbeddedFloor;
		}
		set
		{
			mEmbeddedFloor = value;
		}
	}

	public Axle Axle
	{
		get
		{
			return mAxle;
		}
		set
		{
			mAxle = value;
		}
	}

	public List<GameEntity> Objects => mObjects;

	public List<Character> Characters => mCharacters;

	public Ramp Ramp => mRamp;

	public Liquid Liquid => mLiquid;

	public Designation Designation
	{
		get
		{
			return mDesignation;
		}
		set
		{
			mDesignation = value;
		}
	}

	public NavGraphNode NavGraphNode
	{
		get
		{
			return mNavGraphNode;
		}
		set
		{
			mNavGraphNode = value;
		}
	}

	public Job ProposedJob
	{
		get
		{
			return mProposedJob;
		}
		set
		{
			mProposedJob = value;
		}
	}

	public bool IsVisible
	{
		get
		{
			return mIsVisible;
		}
		set
		{
			mIsVisible = value;
		}
	}

	public bool HasBeenDrawn
	{
		get
		{
			return Volatile.Read(ref mHasBeenDrawn) != 0;
		}
		set
		{
			Volatile.Write(ref mHasBeenDrawn, value ? 1 : 0);
		}
	}

	/// <summary>Atomically claims this cell for the current render task.</summary>
	public bool TryMarkDrawn()
	{
		return Interlocked.Exchange(ref mHasBeenDrawn, 1) == 0;
	}

	public MapCell(string type)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		mWall = gameDefs.IndexOfMaterial(type);
		mFloor = gameDefs.IndexOfMaterial(type);
		mEmbeddedWall = null;
		mEmbeddedFloor = null;
		mAxle = null;
		mObjects = new List<GameEntity>();
		mCharacters = new List<Character>();
		mRamp = null;
		mLiquid = null;
		mIsVisible = false;
		LightLevel = 0f;
		Visibility = 0f;
		Outside = false;
		mDesignation = null;
	}

	public MapCell(BinaryReader reader)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		if (GnomanEmpire.Instance.LoadingSaveVersion < 75)
		{
			mWall = gameDefs.IndexOfMaterial(((Material)reader.ReadInt32()).ToString());
		}
		else
		{
			mWall = gameDefs.IndexOfMaterial(reader.ReadString());
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 75)
		{
			reader.ReadByte();
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 75)
		{
			mFloor = gameDefs.IndexOfMaterial(((Material)reader.ReadInt32()).ToString());
		}
		else
		{
			mFloor = gameDefs.IndexOfMaterial(reader.ReadString());
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 75)
		{
			reader.ReadByte();
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		mEmbeddedWall = entityManager.Entity(reader.ReadUInt32());
		mEmbeddedFloor = entityManager.Entity(reader.ReadUInt32());
		mAxle = entityManager.Entity(reader.ReadUInt32()) as Axle;
		int num = reader.ReadInt32();
		mObjects = new List<GameEntity>(num);
		for (int i = 0; i < num; i++)
		{
			GameEntity gameEntity = entityManager.Entity(reader.ReadUInt32());
			if (gameEntity != null)
			{
				mObjects.Add(gameEntity);
			}
		}
		num = reader.ReadInt32();
		mCharacters = new List<Character>(num);
		for (int i = 0; i < num; i++)
		{
			mCharacters.Add(entityManager.Entity(reader.ReadUInt32()) as Character);
		}
		mRamp = entityManager.Entity(reader.ReadUInt32()) as Ramp;
		mLiquid = entityManager.Entity(reader.ReadUInt32()) as Liquid;
		mNavGraphNode = null;
		mIsVisible = reader.ReadBoolean();
		Outside = reader.ReadBoolean();
		mDesignation = null;
	}

	public void Serialize(BinaryWriter writer)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		writer.Write(gameDefs.MaterialFromIndex(mWall));
		writer.Write(gameDefs.MaterialFromIndex(mFloor));
		if (mEmbeddedWall != null)
		{
			writer.Write(mEmbeddedWall.ID);
		}
		else
		{
			writer.Write(uint.MaxValue);
		}
		if (mEmbeddedFloor != null)
		{
			writer.Write(mEmbeddedFloor.ID);
		}
		else
		{
			writer.Write(uint.MaxValue);
		}
		if (mAxle != null)
		{
			writer.Write(mAxle.ID);
		}
		else
		{
			writer.Write(uint.MaxValue);
		}
		writer.Write(mObjects.Count);
		foreach (GameEntity mObject in mObjects)
		{
			writer.Write(mObject.ID);
		}
		writer.Write(mCharacters.Count);
		foreach (Character mCharacter in mCharacters)
		{
			writer.Write(mCharacter.ID);
		}
		if (mRamp != null)
		{
			writer.Write(mRamp.ID);
		}
		else
		{
			writer.Write(uint.MaxValue);
		}
		if (mLiquid != null)
		{
			writer.Write(mLiquid.ID);
		}
		else
		{
			writer.Write(uint.MaxValue);
		}
		if (mNavGraphNode != null)
		{
			mNavGraphNode.AssignID();
		}
		writer.Write(mIsVisible);
		writer.Write(Outside);
	}

	public string GetWallMaterialID()
	{
		return GnomanEmpire.Instance.GameDefs.MaterialFromIndex(mWall);
	}

	public string GetFloorMaterialID()
	{
		return GnomanEmpire.Instance.GameDefs.MaterialFromIndex(mFloor);
	}

	public void SetWallFromMaterialID(string id)
	{
		mWall = GnomanEmpire.Instance.GameDefs.IndexOfMaterial(id);
	}

	public void SetFloorFromMaterialID(string id)
	{
		mFloor = GnomanEmpire.Instance.GameDefs.IndexOfMaterial(id);
	}

	public void SetWallFloor(int type)
	{
		mWall = type;
		mFloor = type;
	}

	public string TerrainPropertyIndex()
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		if (mWall != gameDefs.IndexOfMaterial(gameDefs.TerrainSettings.AirMaterialID))
		{
			return gameDefs.MaterialFromIndex(mWall);
		}
		return gameDefs.MaterialFromIndex(mFloor);
	}

	public bool IsAir()
	{
		return !HasWall() && !HasFloor();
	}

	public bool HasWall()
	{
		return HasNaturalWall() || HasEmbeddedWall();
	}

	public bool HasFloor()
	{
		return HasNaturalFloor() || (HasEmbeddedFloor() && !HasGrassRampTop());
	}

	public bool HasNaturalWall()
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		return mWall != gameDefs.IndexOfMaterial(gameDefs.TerrainSettings.AirMaterialID);
	}

	public bool HasNaturalFloor()
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		return mFloor != gameDefs.IndexOfMaterial(gameDefs.TerrainSettings.AirMaterialID);
	}

	public bool HasEmbeddedWall()
	{
		return mEmbeddedWall != null;
	}

	public bool HasEmbeddedFloor()
	{
		return mEmbeddedFloor != null;
	}

	public bool HasAxle()
	{
		return mAxle != null;
	}

	public bool HasGrassRampTop()
	{
		return mEmbeddedFloor is Grass && mRamp != null && mRamp.Cell() != this;
	}

	public bool HasDesignation()
	{
		return mDesignation != null;
	}

	public bool HasRamp()
	{
		return mRamp != null && mRamp.Cell() == this;
	}

	public bool HasRampTop()
	{
		return mRamp != null && mRamp.Cell() != this;
	}

	public bool HasStairs()
	{
		if (mEmbeddedWall != null && mEmbeddedWall is Stairs && mEmbeddedWall.Cell() == this)
		{
			return true;
		}
		return false;
	}

	public Stairs GetStairs()
	{
		return mEmbeddedWall as Stairs;
	}

	public bool BlocksMovement()
	{
		if (HasNaturalWall())
		{
			return true;
		}
		if (!HasEmbeddedWall())
		{
			return false;
		}
		if (mEmbeddedWall is Construction construction && construction.Properties.HasFlag(ConstructionProperty.BlocksMovement))
		{
			return true;
		}
		return false;
	}

	public bool BlocksLOS()
	{
		if (HasNaturalWall())
		{
			return true;
		}
		if (!HasEmbeddedWall())
		{
			return false;
		}
		if (mEmbeddedWall is Construction construction && construction.Properties.HasFlag(ConstructionProperty.BlocksLOS) && !(construction is Hatch))
		{
			return true;
		}
		return false;
	}

	public bool BlocksVerticalLOS()
	{
		if (BlocksLOS())
		{
			return true;
		}
		if (HasAxle() && GnomanEmpire.Instance.Map.ShowAxles)
		{
			return false;
		}
		if (HasNaturalFloor())
		{
			return true;
		}
		if (!HasEmbeddedFloor())
		{
			return false;
		}
		if (HasGrassRampTop())
		{
			return false;
		}
		if (mEmbeddedFloor is Construction construction && construction.Properties.HasFlag(ConstructionProperty.BlocksLOS))
		{
			return true;
		}
		return false;
	}

	public bool HasSupport()
	{
		if (HasNaturalWall())
		{
			return true;
		}
		if (!HasEmbeddedWall())
		{
			return false;
		}
		if (mEmbeddedWall is ConstructedTerrain)
		{
			return true;
		}
		return false;
	}

	public void SetInWall(GameEntity ent)
	{
		mEmbeddedWall = ent;
	}

	public void SetInFloor(GameEntity ent)
	{
		mEmbeddedFloor = ent;
	}

	public void AddObject(GameEntity ent)
	{
		mObjects.Add(ent);
	}

	public void AddBlood(GameEntity ent)
	{
		mObjects.Insert(0, ent);
	}

	public bool HasBlood()
	{
		if (mObjects.Count > 0)
		{
			return mObjects[0] is Blood;
		}
		return false;
	}

	public void RemoveObject(GameEntity ent)
	{
		mObjects.Remove(ent);
	}

	public void AddCharacter(Character character)
	{
		mCharacters.Add(character);
		if (mEmbeddedWall == null)
		{
			return;
		}
		if (EmbeddedWall is ToggleSwitch toggleSwitch && mCharacters.Count == 1)
		{
			MechanismDef mechanismDef = GnomanEmpire.Instance.GameDefs.MechanismDef(toggleSwitch.MechanismID);
			if (mechanismDef.PressureSwitch)
			{
				toggleSwitch.Engage();
				GnomanEmpire.Instance.AudioManager.FireSFXEvent3D("PRESSURE_PLATE_TRIGGER", character.Position);
			}
		}
		else if (EmbeddedWall is Trap trap)
		{
			trap.Trigger(character);
		}
	}

	public void RemoveCharacter(Character character)
	{
		mCharacters.Remove(character);
		if (mCharacters.Count == 0 && mEmbeddedWall != null && EmbeddedWall is ToggleSwitch toggleSwitch)
		{
			MechanismDef mechanismDef = GnomanEmpire.Instance.GameDefs.MechanismDef(toggleSwitch.MechanismID);
			if (mechanismDef.PressureSwitch)
			{
				toggleSwitch.Disengage();
			}
		}
	}

	public void AddRamp(Ramp ramp)
	{
		mRamp = ramp;
	}

	public void RemoveRamp()
	{
		mRamp = null;
	}

	public void AddLiquid(Liquid liquid)
	{
		if (liquid == null || !liquid.IsValid())
		{
			Console.WriteLine("Adding invalid liquid");
		}
		mLiquid = liquid;
	}

	public void RemoveLiquid()
	{
		mLiquid = null;
	}

	public bool WillSuffocate()
	{
		if (mLiquid != null && mLiquid.Amount > 0.75f)
		{
			return true;
		}
		return false;
	}

	public bool HasLava()
	{
		if (mLiquid != null && mLiquid.MaterialID == GnomanEmpire.Instance.GameDefs.TerrainSettings.LavaMaterialID)
		{
			return true;
		}
		return false;
	}

	public bool HasStuffToDraw()
	{
		return mRamp != null || mObjects.Count > 0 || mCharacters.Count > 0 || mLiquid != null || mProposedJob != null || HasEmbeddedWall() || HasEmbeddedFloor() || HasAxle();
	}

	public void DrawObjects(SpriteBatch spriteBatch, Vector3 position, Vector2 pos)
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		bool flag = false;
		if (IsVisible || flag)
		{
			GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
			Map map = GnomanEmpire.Instance.Map;
			if (!HasNaturalWall() && mEmbeddedFloor != null && (!map.ShowAxles || !HasAxle()))
			{
				mEmbeddedFloor.Draw(spriteBatch, position);
			}
			if (HasNaturalWall() || HasNaturalFloor())
			{
				map.DrawBorders(spriteBatch, (int)position.X, (int)position.Y, (int)position.Z, pos, HasNaturalWall());
			}
			if (mRamp != null)
			{
				mRamp.Draw(spriteBatch, position);
			}
			if (HasDesignation())
			{
				mDesignation.Draw(spriteBatch, position, LightLevel);
			}
			if (map.ShowDarkness && !AreEnemiesVisible() && !BlocksLOS())
			{
				TerrainSettings terrainSettings = gameDefs.TerrainSettings;
				Vector2 pos2 = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(position);
				entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(terrainSettings.DarknessIndicatorSpriteID), pos2, terrainSettings.DarknessIndicatorColor);
			}
			if (mEmbeddedWall != null)
			{
				mEmbeddedWall.Draw(spriteBatch, position);
			}
			foreach (GameEntity mObject in mObjects)
			{
				if (mObject != null)
				{
					mObject.Draw(spriteBatch, position);
				}
				else
				{
					Console.WriteLine("Object does not exist");
				}
			}
			if (mCharacters.Count > 0 && (AreEnemiesVisible() || !GnomanEmpire.Instance.World.AIDirector.PlayerFaction.IsHostile(mCharacters[0].FactionID)))
			{
				mCharacters[0].Draw(spriteBatch, position);
			}
			if (mLiquid != null)
			{
				if (mLiquid.IsValid())
				{
					mLiquid.Draw(spriteBatch, position);
				}
				else
				{
					Console.WriteLine("Liquid is invalid");
				}
			}
		}
		if (ProposedJob != null)
		{
			ProposedJob.Draw(spriteBatch, position);
		}
	}

	public void OnWallRemoved(MapCell cell)
	{
		foreach (GameEntity @object in cell.Objects)
		{
			if (@object == null)
			{
				Console.WriteLine("Object does not exist");
			}
			else
			{
				@object.OnWallRemoved(cell);
			}
		}
		if (HasEmbeddedWall())
		{
			EmbeddedWall.OnWallRemoved(cell);
		}
		if (HasEmbeddedFloor())
		{
			EmbeddedFloor.OnWallRemoved(cell);
		}
		if (Ramp != null)
		{
			Ramp.OnWallRemoved(cell);
		}
		if (Liquid != null)
		{
			Liquid.OnWallRemoved(cell);
		}
		if (Designation is Room)
		{
			(Designation as Room).UpdatePrivacyStatus();
		}
	}

	public void OnFloorRemoved(MapCell cell)
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		foreach (GameEntity @object in Objects)
		{
			if (@object == null)
			{
				Console.WriteLine("Object does not exist");
			}
			else
			{
				@object.OnFloorRemoved(cell);
			}
		}
		if (HasEmbeddedWall())
		{
			EmbeddedWall.OnFloorRemoved(cell);
		}
		if (HasEmbeddedFloor())
		{
			EmbeddedFloor.OnFloorRemoved(cell);
		}
		if (Ramp != null)
		{
			Ramp.OnFloorRemoved(cell);
		}
		if (Liquid != null)
		{
			Liquid.OnFloorRemoved(cell);
		}
	}

	public void OnFloorAdded(MapCell cell)
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		foreach (GameEntity @object in Objects)
		{
			if (@object == null)
			{
				Console.WriteLine("Object does not exist");
			}
			else
			{
				@object.OnFloorAdded(cell);
			}
		}
		if (HasEmbeddedWall())
		{
			EmbeddedWall.OnFloorAdded(cell);
		}
		if (HasEmbeddedFloor())
		{
			EmbeddedFloor.OnFloorAdded(cell);
		}
		if (Ramp != null)
		{
			Ramp.OnFloorAdded(cell);
		}
		if (Liquid != null)
		{
			Liquid.OnFloorAdded(cell);
		}
	}

	private float AmbientLight()
	{
		return Outside ? GnomanEmpire.Instance.Region.OutsideLight : GnomanEmpire.Instance.Region.InsideLight;
	}

	private float TotalVisibility()
	{
		return AmbientLight() + Visibility;
	}

	public bool AreEnemiesVisible()
	{
		return TotalVisibility() > 0.75f;
	}

	public void SetLightLevel(int depth)
	{
		LightLevel = AmbientLight();
		LightLevel = Math.Max(Math.Min(LightLevel + MathHelper.Clamp(Visibility, 0f, 1f), 1f) - (float)(depth - (int)GnomanEmpire.Instance.Camera.Level) / 20f * 0.5f, 0f);
	}
}
