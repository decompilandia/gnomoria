using System.Collections.Generic;
using System.IO;
using System.Linq;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class Automaton : Character
{
	private Item mAutomatonItem;

	private uint mItemID;

	private int mFuel;

	private float mBurnTimer;

	private bool mDisassemble;

	public int Fuel => mFuel;

	public Automaton(Vector3 position, Item automatonPart, RaceClassDef raceClass, uint factionID)
		: base(position, raceClass, factionID)
	{
		mAutomatonItem = automatonPart;
		mAutomatonItem.Parent = this;
		mAutomatonItem.Claim(this);
		mFuel = 0;
		mBurnTimer = 0f;
		mDisassemble = false;
	}

	public Automaton(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		mItemID = reader.ReadUInt32();
		mFuel = reader.ReadInt32();
		mBurnTimer = reader.ReadSingle();
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 71)
		{
			mDisassemble = reader.ReadBoolean();
		}
		else
		{
			mDisassemble = false;
		}
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		mAutomatonItem = entityManager.Entity(mItemID) as Item;
		if (GnomanEmpire.Instance.LoadingSaveVersion < 70)
		{
			mAutomatonItem.Parent = this;
			mAutomatonItem.Claim(this);
			GnomanEmpire.Instance.Fortress.AddItem(mAutomatonItem);
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 72)
		{
			Fortress fortress = GnomanEmpire.Instance.Fortress;
			fortress.RemoveItem(mAutomatonItem);
			mAutomatonItem.Quality = ItemQuality.Average;
			fortress.AddItem(mAutomatonItem);
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mAutomatonItem.ID);
		writer.Write(mFuel);
		writer.Write(mBurnTimer);
		writer.Write(mDisassemble);
	}

	public override void OnSpawn()
	{
		base.OnSpawn();
		CreateRefuelJob();
	}

	public override int TypeID()
	{
		return 52;
	}

	public bool IsPowered()
	{
		return mFuel > 0 || mBurnTimer > 0f;
	}

	public bool IsLowPower()
	{
		return mFuel == 0;
	}

	public float FuelPercent()
	{
		return ((float)mFuel + mBurnTimer * 4f / 600f) / 9f;
	}

	public void BurnFuel(float dt)
	{
		mBurnTimer -= dt;
		if (mBurnTimer < 0f)
		{
			ConsumeFuel();
		}
	}

	private void ConsumeFuel()
	{
		if (mFuel <= 0)
		{
			mBurnTimer = 0f;
			CreateRefuelJob();
			return;
		}
		mFuel--;
		mBurnTimer += 150f;
		if (mFuel < 0)
		{
			FindFuel();
		}
	}

	public void AddFuel(Item fuel)
	{
		if (fuel == null)
		{
			return;
		}
		AutomatonSettings automatonSettings = GnomanEmpire.Instance.GameDefs.AutomatonSettings;
		if (!(fuel.ItemID != automatonSettings.FuelItemID))
		{
			fuel.Destroy();
			mFuel++;
			if (mFuel < 8)
			{
				FindFuel();
			}
		}
	}

	public void FindFuelIfLow()
	{
		if (IsLowPower())
		{
			FindFuel();
		}
	}

	private void FindFuel()
	{
		if (base.CurrentNeedGoal == null)
		{
			AutomatonSettings automatonSettings = GnomanEmpire.Instance.GameDefs.AutomatonSettings;
			Item item = GnomanEmpire.Instance.Fortress.StockManager.FindClosestItem(Position, automatonSettings.FuelItemID, "MATERIALID_NONE");
			TryToUseItem(item);
		}
	}

	private void CreateRefuelJob()
	{
		if (!IsPowered())
		{
			AutomatonSettings automatonSettings = GnomanEmpire.Instance.GameDefs.AutomatonSettings;
			RefuelAutomatonJob refuelAutomatonJob = new RefuelAutomatonJob(Position, this);
			refuelAutomatonJob.RequiredComponents.Add(new JobComponent(automatonSettings.FuelItemID, "MATERIALID_NONE"));
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(refuelAutomatonJob);
		}
	}

	public bool FindEngineerShop()
	{
		AutomatonSettings settings = GnomanEmpire.Instance.GameDefs.AutomatonSettings;
		List<Workshop> list = (from shop in GnomanEmpire.Instance.Fortress.Workshops
			where shop.WorkshopID == settings.RepairWorkshopID
			orderby Map.DistanceSquaredWithBias(Position, shop.ComponentsPos())
			select shop).ToList();
		foreach (Workshop item in list)
		{
			if (item.Suspended || !CanReach(item.ComponentsPos(), adjacent: false))
			{
				continue;
			}
			base.CurrentNeedGoal = item;
			return true;
		}
		return false;
	}

	public override BodyPartItem Killed()
	{
		List<BodyPart> bodyParts = new List<BodyPart>();
		base.Body.GetBodyPartsWithFuction(BodyFunction.Thought, ref bodyParts);
		if (bodyParts.Count == 0)
		{
			return null;
		}
		Faction faction = GnomanEmpire.Instance.World.AIDirector.Faction(base.FactionID);
		if (faction == null || faction.DeceasedMembers.ContainsKey(ID))
		{
			return null;
		}
		float num = bodyParts[0].DamageLevel(DamageType.Blunt);
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		foreach (Item component in mAutomatonItem.History.Components)
		{
			component.Parent = null;
			if (gameDefs.IsGolemOrAutomatonCore(component.ItemID) && num < 1f)
			{
				AutomatonCore item = new AutomatonCore(Position, component.MaterialID, this);
				fortress.CreateItem(item);
				component.Destroy();
			}
			else if (GnomanEmpire.Instance.Rand.NextDouble() <= 0.25)
			{
				component.MoveTo(Position);
				fortress.AddItem(component);
			}
			else
			{
				component.Destroy();
			}
		}
		mAutomatonItem.History.Components.Clear();
		mAutomatonItem.Destroy();
		faction.MemberDied(this);
		LeaveCombat();
		GnomanEmpire.Instance.EntityManager.DeleteEntity(this);
		return null;
	}

	public void Disassemble()
	{
		Faction faction = GnomanEmpire.Instance.World.AIDirector.Faction(base.FactionID);
		if (faction == null || faction.DeceasedMembers.ContainsKey(ID))
		{
			return;
		}
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		foreach (Item component in mAutomatonItem.History.Components)
		{
			component.Parent = null;
			if (gameDefs.IsGolemOrAutomatonCore(component.ItemID))
			{
				AutomatonCore item = new AutomatonCore(Position, component.MaterialID, this);
				fortress.CreateItem(item);
				component.Destroy();
			}
			else
			{
				component.MoveTo(Position);
				fortress.AddItem(component);
			}
		}
		AutomatonSettings automatonSettings = gameDefs.AutomatonSettings;
		for (int i = 0; i < mFuel; i++)
		{
			Item item2 = new Item(Position, automatonSettings.FuelItemID, automatonSettings.FuelMaterialID);
			fortress.CreateItem(item2);
		}
		mAutomatonItem.History.Components.Clear();
		mAutomatonItem.Destroy();
		faction.MemberDied(this);
		LeaveCombat();
		GnomanEmpire.Instance.EntityManager.DeleteEntity(this);
	}

	public override void PrepareForDeletion(bool cleanUp = false)
	{
		base.PrepareForDeletion(cleanUp);
		List<Job> jobs = GnomanEmpire.Instance.Fortress.JobBoard.Jobs;
		foreach (Job item in jobs)
		{
			if (item is RefuelAutomatonJob && (item as RefuelAutomatonJob).Automaton == this)
			{
				item.RemoveJob();
				return;
			}
		}
		jobs = GnomanEmpire.Instance.Fortress.JobBoard.InProgressJobs;
		foreach (Job item2 in jobs)
		{
			if (item2 is RefuelAutomatonJob && (item2 as RefuelAutomatonJob).Automaton == this)
			{
				item2.RemoveJob();
				break;
			}
		}
	}

	public float Value()
	{
		return mAutomatonItem.Value();
	}

	public void RequestDisassemble()
	{
		mDisassemble = true;
	}

	public bool WaitingToDisassemble()
	{
		return mDisassemble;
	}
}
