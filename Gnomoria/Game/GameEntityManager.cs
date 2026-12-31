using System;
using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class GameEntityManager
{
	private uint mNextGameObjectID;

	private List<GameEntity> mSpawnList;

	private List<GameEntity> mUpdateList;

	private List<GameEntity> mUpdateAddList;

	private List<GameEntity> mUpdateRemoveList;

	private List<GameEntity> mMoveList;

	private List<GameEntity> mDeleteList;

	private Dictionary<uint, GameEntity> mActiveList;

	private List<GameEntity> mOnSerializationCompleteList;

	private HelpTopic[] mHelpTopics;

	public HelpTopic[] HelpTopics => mHelpTopics;

	public Dictionary<uint, GameEntity> Entities => mActiveList;

	public GameEntityManager()
	{
		mNextGameObjectID = 0u;
		mSpawnList = new List<GameEntity>();
		mUpdateList = new List<GameEntity>();
		mUpdateAddList = new List<GameEntity>();
		mUpdateRemoveList = new List<GameEntity>();
		mMoveList = new List<GameEntity>();
		mDeleteList = new List<GameEntity>();
		mActiveList = new Dictionary<uint, GameEntity>();
		ReadXMLFiles();
	}

	public GameEntityManager(BinaryReader reader)
	{
		ReadXMLFiles();
		mOnSerializationCompleteList = new List<GameEntity>();
		mNextGameObjectID = reader.ReadUInt32();
		int num = reader.ReadInt32();
		mActiveList = new Dictionary<uint, GameEntity>(num);
		for (int i = 0; i < num; i++)
		{
			GameEntity gameEntity = CreateEntity(reader);
			if (gameEntity != null)
			{
				if (gameEntity.IsValid())
				{
					if (!mActiveList.ContainsKey(gameEntity.ID))
					{
						mActiveList.Add(gameEntity.ID, gameEntity);
					}
					else
					{
						Console.WriteLine($"Adding ent with ID: {gameEntity.ID} when it already exists");
					}
				}
			}
			else
			{
				Console.WriteLine("Error reading GameEntity type");
			}
		}
		num = reader.ReadInt32();
		mSpawnList = new List<GameEntity>(num);
		for (int i = 0; i < num; i++)
		{
			mSpawnList.Add(mActiveList[reader.ReadUInt32()]);
		}
		num = reader.ReadInt32();
		mUpdateList = new List<GameEntity>(num);
		for (int i = 0; i < num; i++)
		{
			GameEntity gameEntity = Entity(reader.ReadUInt32());
			if (gameEntity != null)
			{
				mUpdateList.Add(gameEntity);
			}
		}
		num = reader.ReadInt32();
		mUpdateAddList = new List<GameEntity>(num);
		for (int i = 0; i < num; i++)
		{
			mUpdateAddList.Add(mActiveList[reader.ReadUInt32()]);
		}
		num = reader.ReadInt32();
		mUpdateRemoveList = new List<GameEntity>(num);
		for (int i = 0; i < num; i++)
		{
			GameEntity gameEntity = Entity(reader.ReadUInt32());
			if (gameEntity != null)
			{
				mUpdateRemoveList.Add(gameEntity);
			}
		}
		num = reader.ReadInt32();
		mMoveList = new List<GameEntity>(num);
		for (int i = 0; i < num; i++)
		{
			mMoveList.Add(mActiveList[reader.ReadUInt32()]);
		}
		num = reader.ReadInt32();
		mDeleteList = new List<GameEntity>(num);
		for (int i = 0; i < num; i++)
		{
			mDeleteList.Add(mActiveList[reader.ReadUInt32()]);
		}
	}

	private void ReadXMLFiles()
	{
		mHelpTopics = GnomanEmpire.Instance.Content.Load<HelpTopic[]>("Data/help");
	}

	private GameEntity CreateEntity(BinaryReader reader)
	{
		return (GameEntityType)reader.ReadInt32() switch
		{
			GameEntityType.Base => new GameEntity(reader, this), 
			GameEntityType.Ramp => new Ramp(reader, this), 
			GameEntityType.Stairs => new Stairs(reader, this), 
			GameEntityType.Door => new Door(reader, this), 
			GameEntityType.Well => new Well(reader, this), 
			GameEntityType.Construction => new Construction(reader, this), 
			GameEntityType.Torch => new Torch(reader, this), 
			GameEntityType.ConstructedTerrain => new ConstructedTerrain(reader, this), 
			GameEntityType.Mechanism => new Mechanism(reader, this), 
			GameEntityType.Axle => new Axle(reader, this), 
			GameEntityType.Trap => new Trap(reader, this), 
			GameEntityType.ToggleSwitch => new ToggleSwitch(reader, this), 
			GameEntityType.FloodGate => new FloodGate(reader, this), 
			GameEntityType.Hatch => new Hatch(reader, this), 
			GameEntityType.Powersource => new Powersource(reader, this), 
			GameEntityType.Handcrank => new Handcrank(reader, this), 
			GameEntityType.SteamEngine => new SteamEngine(reader, this), 
			GameEntityType.Mineral => new Mineral(reader, this), 
			GameEntityType.Tree => new Tree(reader, this), 
			GameEntityType.Crop => new Crop(reader, this), 
			GameEntityType.Sapling => new Sapling(reader, this), 
			GameEntityType.Grass => new Grass(reader, this), 
			GameEntityType.TilledSoil => new TilledSoil(reader, this), 
			GameEntityType.Item => new Item(reader, this), 
			GameEntityType.StorageContainer => new StorageContainer(reader, this), 
			GameEntityType.ResourcePile => new ResourcePile(reader, this), 
			GameEntityType.Liquid => new Liquid(reader, this), 
			GameEntityType.Workshop => new Workshop(reader, this), 
			GameEntityType.Butchershop => new ButcherShop(reader, this), 
			GameEntityType.TinkerBench => new TinkerBench(reader, this), 
			GameEntityType.MarketStall => new MarketStall(reader, this), 
			GameEntityType.Character => new Character(reader, this), 
			GameEntityType.Merchant => new Merchant(reader, this), 
			GameEntityType.BodyPartItem => new BodyPartItem(reader, this), 
			GameEntityType.Blood => new Blood(reader, this), 
			GameEntityType.ConstructedContainer => new ConstructedContainer(reader, this), 
			GameEntityType.TrainingGrounds => new TrainingGrounds(reader, this), 
			GameEntityType.Cocoon => new Cocoon(reader, this), 
			GameEntityType.Beetle => new Beetle(reader, this), 
			GameEntityType.Zombie => new Zombie(reader, this), 
			GameEntityType.Fence => new Fence(reader, this), 
			GameEntityType.Pump => new Pump(reader, this), 
			GameEntityType.Smelter => new Smelter(reader, this), 
			GameEntityType.Trough => new Trough(reader, this), 
			GameEntityType.Mud => new Mud(reader, this), 
			GameEntityType.Prospector => new Prospector(reader, this), 
			GameEntityType.AlarmBell => new AlarmBell(reader, this), 
			GameEntityType.Ambassador => new Ambassador(reader, this), 
			GameEntityType.GoblinTunnel => new GoblinTunnel(reader, this), 
			GameEntityType.Tunneler => new Tunneler(reader, this), 
			GameEntityType.Scaffolding => new Scaffolding(reader, this), 
			GameEntityType.Golem => new Golem(reader, this), 
			GameEntityType.Automaton => new Automaton(reader, this), 
			GameEntityType.AutomatonCore => new AutomatonCore(reader, this), 
			_ => null, 
		};
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mNextGameObjectID);
		writer.Write(mActiveList.Count);
		foreach (KeyValuePair<uint, GameEntity> mActive in mActiveList)
		{
			writer.Write(mActive.Value.TypeID());
			mActive.Value.Serialize(writer);
		}
		writer.Write(mSpawnList.Count);
		foreach (GameEntity mSpawn in mSpawnList)
		{
			writer.Write(mSpawn.ID);
		}
		writer.Write(mUpdateList.Count);
		foreach (GameEntity mUpdate in mUpdateList)
		{
			writer.Write(mUpdate.ID);
		}
		writer.Write(mUpdateAddList.Count);
		foreach (GameEntity mUpdateAdd in mUpdateAddList)
		{
			writer.Write(mUpdateAdd.ID);
		}
		writer.Write(mUpdateRemoveList.Count);
		foreach (GameEntity mUpdateRemove in mUpdateRemoveList)
		{
			writer.Write(mUpdateRemove.ID);
		}
		writer.Write(mMoveList.Count);
		foreach (GameEntity mMove in mMoveList)
		{
			writer.Write(mMove.ID);
		}
		writer.Write(mDeleteList.Count);
		foreach (GameEntity mDelete in mDeleteList)
		{
			writer.Write(mDelete.ID);
		}
	}

	public void OnSerializationComplete()
	{
		foreach (GameEntity mOnSerializationComplete in mOnSerializationCompleteList)
		{
			mOnSerializationComplete.OnSerializationComplete();
		}
		mOnSerializationCompleteList.Clear();
		mOnSerializationCompleteList = null;
	}

	public void Update(float dt)
	{
		if (Perf.Enabled)
		{
			long t = Perf.Now();
			long a = Perf.Alloc();
			ProcessSpawnList();
			ProcessUpdateAddList();
			ProcessUpdateList(dt);
			ProcessMoveList();
			ProcessUpdateRemoveList();
			ProcessDeletionList();
			Perf.sEntityUpdate += Perf.Now() - t;
			Perf.sEntityAlloc += Perf.Alloc() - a;
			Perf.cEntityUpdates++;
		}
		else
		{
			ProcessSpawnList();
			ProcessUpdateAddList();
			ProcessUpdateList(dt);
			ProcessMoveList();
			ProcessUpdateRemoveList();
			ProcessDeletionList();
		}
	}

	public void SpawnEntity(GameEntity gameEnt)
	{
		uint num = mNextGameObjectID++;
		mActiveList.Add(num, gameEnt);
		gameEnt.ID = num;
		mSpawnList.Add(gameEnt);
	}

	public void SpawnEntityImmediate(GameEntity gameEnt)
	{
		uint num = mNextGameObjectID++;
		mActiveList.Add(num, gameEnt);
		gameEnt.ID = num;
		Spawn(gameEnt);
	}

	public void AddToUpdateList(GameEntity gameEnt)
	{
		if (!mUpdateAddList.Contains(gameEnt))
		{
			mUpdateAddList.Add(gameEnt);
		}
	}

	public void RemoveFromUpdateList(GameEntity gameEnt)
	{
		if (!mUpdateRemoveList.Contains(gameEnt))
		{
			mUpdateRemoveList.Add(gameEnt);
		}
	}

	public void AddToMoveList(GameEntity gameEnt)
	{
		if (!mMoveList.Contains(gameEnt))
		{
			mMoveList.Add(gameEnt);
		}
	}

	public void RemoveFromMoveList(GameEntity gameEnt)
	{
		mMoveList.Remove(gameEnt);
	}

	public void AddToSerializationFinishedCallback(GameEntity gameEnt)
	{
		mOnSerializationCompleteList.Add(gameEnt);
	}

	public void DeleteEntity(GameEntity gameEnt)
	{
		if (!mDeleteList.Contains(gameEnt))
		{
			gameEnt.PrepareForDeletion();
			mDeleteList.Add(gameEnt);
			mUpdateAddList.Remove(gameEnt);
		}
	}

	public void DeleteEntityImmediate(GameEntity gameEnt)
	{
		if (!mDeleteList.Contains(gameEnt))
		{
			gameEnt.PrepareForDeletion();
			Delete(gameEnt);
		}
	}

	public GameEntity Entity(uint id)
	{
		GameEntity value = null;
		mActiveList.TryGetValue(id, out value);
		return value;
	}

	private void ProcessSpawnList()
	{
		List<GameEntity> list = new List<GameEntity>(mSpawnList);
		mSpawnList.Clear();
		foreach (GameEntity item in list)
		{
			Spawn(item);
		}
	}

	private void ProcessUpdateList(float dt)
	{
		if (Perf.Enabled)
		{
			foreach (GameEntity mUpdate in mUpdateList)
			{
				if (mUpdate.IsValid())
				{
					long t = Perf.Now();
					mUpdate.Update(dt);
					Perf.AddType(mUpdate.TypeID(), Perf.Now() - t);
				}
			}
			return;
		}
		foreach (GameEntity mUpdate in mUpdateList)
		{
			if (mUpdate.IsValid())
			{
				mUpdate.Update(dt);
			}
		}
	}

	private void ProcessMoveList()
	{
		foreach (GameEntity mMove in mMoveList)
		{
			mMove.Move();
		}
	}

	private void ProcessUpdateAddList()
	{
		foreach (GameEntity mUpdateAdd in mUpdateAddList)
		{
			if (!mUpdateList.Contains(mUpdateAdd))
			{
				mUpdateList.Add(mUpdateAdd);
			}
		}
		mUpdateAddList.Clear();
	}

	private void ProcessUpdateRemoveList()
	{
		foreach (GameEntity mUpdateRemove in mUpdateRemoveList)
		{
			mUpdateList.Remove(mUpdateRemove);
		}
		mUpdateRemoveList.Clear();
	}

	private void ProcessDeletionList()
	{
		Map map = GnomanEmpire.Instance.Map;
		foreach (GameEntity mDelete in mDeleteList)
		{
			Delete(mDelete);
		}
		mDeleteList.Clear();
	}

	private void Spawn(GameEntity ent)
	{
		ent.OnSpawn();
	}

	private void Delete(GameEntity ent)
	{
		mActiveList.Remove(ent.ID);
		RemoveFromUpdateList(ent);
		mMoveList.Remove(ent);
		mUpdateAddList.Remove(ent);
		ent.OnDelete();
	}

	public void ClearAll()
	{
		foreach (KeyValuePair<uint, GameEntity> mActive in mActiveList)
		{
			mActive.Value.PrepareForDeletion(cleanUp: true);
		}
		mActiveList.Clear();
		mSpawnList.Clear();
		mUpdateList.Clear();
		mUpdateAddList.Clear();
		mUpdateRemoveList.Clear();
		mMoveList.Clear();
		mDeleteList.Clear();
		mNextGameObjectID = 0u;
	}

	public void DrawObjectIsoTile(SpriteBatch spriteBatch, SpriteDef tileDef, Vector2 pos, Color color, SpriteEffects spriteEffect, float rotation = 0f)
	{
		if (tileDef != null)
		{
			Vector2 offset = tileDef.Offset;
			if (spriteEffect == SpriteEffects.FlipHorizontally)
			{
				offset.X = 0f - offset.X;
			}
			spriteBatch.Draw(GnomanEmpire.Instance.Map.TileSet.mTexture, pos + offset, tileDef.SourceRectangle, color, rotation, new Vector2((int)((float)tileDef.SourceRectangle.Width * 0.5f), (int)((float)tileDef.SourceRectangle.Height * 0.5f)), 1f, spriteEffect, 0f);
		}
	}

	public void DrawObjectIsoTile(SpriteBatch spriteBatch, SpriteDef tileDef, Vector2 pos, Color color)
	{
		DrawObjectIsoTile(spriteBatch, tileDef, pos, color, tileDef.SpriteEffect);
	}

	public void SettleLiquids()
	{
		float dt = 1f / 30f;
		int num = 501;
		int passes = 0;
		long started = Environment.TickCount64;
		while (num > 500)
		{
			if (++passes > 20000 || Environment.TickCount64 - started > 30000L)
			{
				FreezeWatchdog.BoundHit("GameEntityManager.SettleLiquids", passes, "liquids=" + num + " elapsedMs=" + (Environment.TickCount64 - started));
				break;
			}
			ProcessSpawnList();
			ProcessUpdateAddList();
			num = 0;
			foreach (GameEntity mUpdate in mUpdateList)
			{
				if (mUpdate is Liquid)
				{
					num++;
					mUpdate.Update(dt);
				}
			}
			ProcessMoveList();
			ProcessUpdateRemoveList();
			ProcessDeletionList();
		}
	}
}
