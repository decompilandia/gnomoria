using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class ButcherShop : Workshop
{
	private List<GameEntity> mButcherList;

	private List<uint> mButcherIDs;

	private ButcherJob mButcherJob;

	private int mButcherJobIndex;

	private bool mButcherJobIsOpen;

	private ButcherLiveAnimalJob mButcherAnimalJob;

	private int mButcherAnimalJobIndex;

	private bool mButcherAnimalJobIsOpen;

	private bool mAutoButcherLivestock;

	private bool mAutoButcherCorpses;

	public List<GameEntity> ButcherList => mButcherList;

	public bool AutoButcherLivestock
	{
		get
		{
			return mAutoButcherLivestock;
		}
		set
		{
			mAutoButcherLivestock = value;
		}
	}

	public bool AutoButcherCorpses
	{
		get
		{
			return mAutoButcherCorpses;
		}
		set
		{
			mAutoButcherCorpses = value;
		}
	}

	public ButcherShop(Vector3 pos, List<Item> components)
		: base(pos, GnomanEmpire.Instance.GameDefs.WorkshopSettings.ButcherShopID, components)
	{
		mButcherList = new List<GameEntity>();
		mButcherIDs = null;
		mButcherJob = null;
		mButcherAnimalJob = null;
		mAutoButcherLivestock = false;
		mAutoButcherCorpses = false;
	}

	public ButcherShop(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		int num = reader.ReadInt32();
		mButcherIDs = new List<uint>(num);
		mButcherList = new List<GameEntity>(num);
		for (int i = 0; i < num; i++)
		{
			mButcherIDs.Add(reader.ReadUInt32());
		}
		mButcherJob = null;
		mButcherAnimalJob = null;
		if (GnomanEmpire.Instance.LoadingSaveVersion < 12)
		{
			mButcherJobIsOpen = reader.ReadBoolean();
			mButcherJobIndex = reader.ReadInt32();
			mButcherAnimalJobIsOpen = reader.ReadBoolean();
			mButcherAnimalJobIndex = reader.ReadInt32();
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 20)
		{
			mAutoButcherLivestock = false;
			mAutoButcherCorpses = false;
		}
		else
		{
			mAutoButcherLivestock = reader.ReadBoolean();
			mAutoButcherCorpses = reader.ReadBoolean();
		}
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		bool flag = false;
		for (int i = 0; i < mButcherIDs.Count; i++)
		{
			uint id = mButcherIDs[i];
			GameEntity gameEntity = entityManager.Entity(id);
			if (gameEntity != null)
			{
				mButcherList.Add(gameEntity);
			}
			else if (i == 0)
			{
				flag = true;
			}
		}
		mButcherIDs = null;
		if (GnomanEmpire.Instance.LoadingSaveVersion < 12)
		{
			if (mButcherJobIsOpen)
			{
				JobBoard jobBoard = GnomanEmpire.Instance.Fortress.JobBoard;
				jobBoard.RemoveJob(jobBoard.Jobs[mButcherJobIndex]);
			}
			else if (mButcherJobIndex <= -1)
			{
			}
			if (mButcherAnimalJobIsOpen)
			{
				JobBoard jobBoard = GnomanEmpire.Instance.Fortress.JobBoard;
				jobBoard.RemoveJob(jobBoard.Jobs[mButcherAnimalJobIndex]);
			}
			else if (mButcherAnimalJobIndex <= -1)
			{
			}
		}
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(CraftPos());
		if (cell.ProposedJob is ButcherLiveAnimalJob)
		{
			mButcherAnimalJob = cell.ProposedJob as ButcherLiveAnimalJob;
		}
		else
		{
			mButcherJob = cell.ProposedJob as ButcherJob;
		}
		if (flag)
		{
			if (mButcherJob != null)
			{
				mButcherJob.RemoveJob();
				mButcherJob = null;
			}
			if (mButcherAnimalJob != null)
			{
				mButcherAnimalJob.RemoveJob();
				mButcherAnimalJob = null;
			}
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mButcherList.Count);
		foreach (GameEntity mButcher in mButcherList)
		{
			writer.Write(mButcher.ID);
		}
		writer.Write(mAutoButcherLivestock);
		writer.Write(mAutoButcherCorpses);
	}

	public override int TypeID()
	{
		return 28;
	}

	public override void ShowBuildMenu()
	{
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ButcherShopUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	protected override Color FloorColor()
	{
		if ((mButcherJob != null && mButcherJob.Claimed) || (mButcherAnimalJob != null && mButcherAnimalJob.Claimed))
		{
			return new Color(0f, 0.75f, 0f, 0.25f);
		}
		return new Color(0.75f, 0.75f, 0f, 0.25f);
	}

	public void Butcher(BodyPartItem bodyPartItem)
	{
		bodyPartItem.ButcherShop = this;
		mButcherList.Add(bodyPartItem);
	}

	public void Butcher(Character animal)
	{
		mButcherList.Add(animal);
	}

	public override Job GetJob(Character character)
	{
		if (base.Suspended)
		{
			return null;
		}
		if (mButcherAnimalJob != null)
		{
			if (mButcherAnimalJob.Claimed)
			{
				return null;
			}
			if (mButcherAnimalJob.RequiredCharacter == null || mButcherAnimalJob.RequiredCharacter.Body == null || mButcherAnimalJob.RequiredCharacter.Body.IsDead)
			{
				RemoveAnimalJob(mButcherAnimalJob);
				mButcherAnimalJob.RemoveJob();
				mButcherAnimalJob = null;
			}
			else
			{
				if (!mButcherAnimalJob.RequiredCharacter.Claimed)
				{
					return mButcherAnimalJob;
				}
				mButcherAnimalJob.RemoveJob();
				mButcherAnimalJob = null;
			}
		}
		else if (mButcherJob != null)
		{
			if (mButcherJob.Claimed)
			{
				return null;
			}
			if (mButcherJob.ClaimedComponents.Count != 0 && !mButcherJob.ClaimedComponents[0].Claimed)
			{
				return mButcherJob;
			}
			mButcherJob.RemoveJob();
			mButcherJob = null;
		}
		if (CraftPos() == Position)
		{
			MapCell mapCell = Cell();
			if (mapCell.ProposedJob != null && !(mapCell.ProposedJob is ButcherJob) && !(mapCell.ProposedJob is ButcherLiveAnimalJob))
			{
				return null;
			}
		}
		if (mButcherList.Count > 0)
		{
			Job job = CreateJob();
			if (job != null)
			{
				if (character.Mind.IsSkillAllowed(job.SkillUsed) && job.PathTo(character))
				{
					return job;
				}
				job.RemoveJob();
				mButcherAnimalJob = null;
			}
		}
		if (mAutoButcherLivestock)
		{
			Job job = FindUnpasturedAnimal();
			if (job != null)
			{
				if (character.Mind.IsSkillAllowed(job.SkillUsed) && job.PathTo(character))
				{
					return job;
				}
				job.RemoveJob();
				mButcherAnimalJob = null;
			}
		}
		if (mAutoButcherCorpses)
		{
			Job job = FindCorpse();
			if (job != null)
			{
				if (character.Mind.IsSkillAllowed(job.SkillUsed) && job.PathTo(character))
				{
					return job;
				}
				job.Clear();
			}
		}
		return null;
	}

	public void JobComplete(ButcherJob job)
	{
		if (mButcherJob != job)
		{
			return;
		}
		mButcherJob = null;
		for (int i = 0; i < mButcherList.Count; i++)
		{
			if (job.ClaimedComponents.Contains(mButcherList[i] as Item))
			{
				mButcherList.RemoveAt(i);
				break;
			}
		}
	}

	private bool RemoveAnimalJob(ButcherLiveAnimalJob job)
	{
		for (int i = 0; i < mButcherList.Count; i++)
		{
			if (job.RequiredCharacter == mButcherList[i])
			{
				mButcherList.RemoveAt(i);
				return true;
			}
		}
		return false;
	}

	public bool CancelingButcherLiveAnimalJob(ButcherLiveAnimalJob job)
	{
		if (mButcherAnimalJob == job)
		{
			mButcherAnimalJob = null;
			job.RemoveJob();
			return true;
		}
		return false;
	}

	public void JobComplete(ButcherLiveAnimalJob job, BodyPartItem bodyPart)
	{
		if (mButcherAnimalJob == job)
		{
			mButcherAnimalJob = null;
			RemoveAnimalJob(job);
			bodyPart.ButcherShop = this;
			mButcherList.Insert(0, bodyPart);
		}
	}

	public override void CancelJob(int jobIndex)
	{
		if (jobIndex >= mButcherList.Count)
		{
			return;
		}
		BodyPartItem bodyPartItem = mButcherList[jobIndex] as BodyPartItem;
		Character character = null;
		if (bodyPartItem != null)
		{
			bodyPartItem.ButcherShop = null;
		}
		else
		{
			character = mButcherList[jobIndex] as Character;
		}
		mButcherList.RemoveAt(jobIndex);
		if (jobIndex != 0)
		{
			return;
		}
		if (bodyPartItem != null)
		{
			if (mButcherJob != null)
			{
				mButcherJob.RemoveJob();
			}
			mButcherJob = null;
		}
		else if (character != null)
		{
			if (mButcherAnimalJob != null)
			{
				mButcherAnimalJob.RemoveJob();
			}
			mButcherAnimalJob = null;
		}
	}

	private bool CanReach(GameEntity ent)
	{
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(CraftPos());
		if (cell == null || cell.NavGraphNode == null)
		{
			return false;
		}
		MapCell cell2 = map.GetCell(ent.Position);
		if (cell2 == null || cell2.NavGraphNode == null)
		{
			return false;
		}
		if (!cell.WillSuffocate() && !cell.HasLava() && (cell2.WillSuffocate() || cell2.HasLava()))
		{
			return false;
		}
		if (cell.NavGraphNode.NavGraphID != cell2.NavGraphNode.NavGraphID)
		{
			return false;
		}
		return true;
	}

	private Job CreateJob()
	{
		int num = 0;
		while (num < mButcherList.Count)
		{
			if (!CanReach(mButcherList[num]))
			{
				num++;
			}
			else if (mButcherList[num] is BodyPartItem)
			{
				BodyPartItem bodyPartItem = mButcherList[num] as BodyPartItem;
				if (bodyPartItem.Claimed)
				{
					num++;
					continue;
				}
				if (bodyPartItem.HarvestableItemsCount() > 0)
				{
					return CreateButcherJob(bodyPartItem);
				}
				mButcherList.RemoveAt(num);
			}
			else if (!(mButcherList[num] is Character { Body: not null } character) || character.Body.IsDead)
			{
				mButcherList.RemoveAt(num);
			}
			else
			{
				if (!character.Claimed)
				{
					return CreateSlaughterJob(character);
				}
				num++;
			}
		}
		return null;
	}

	private Job CreateButcherJob(BodyPartItem bodyPartItem)
	{
		if (bodyPartItem.HarvestableItemsCount() > 0)
		{
			return ActuallyCreateButcherJob(bodyPartItem);
		}
		mButcherList.RemoveAt(0);
		if (mButcherList.Count > 0)
		{
			return CreateJob();
		}
		return null;
	}

	private Job ActuallyCreateButcherJob(BodyPartItem bodyPartItem)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		WorkshopDef workshopDef = gameDefs.WorkshopDef(base.WorkshopID);
		mButcherJob = new ButcherJob(CraftPos(), ComponentsPos(), bodyPartItem, 1f, new ButcherJobData(ID));
		return mButcherJob;
	}

	private Job CreateSlaughterJob(Character animal)
	{
		if (animal.Body == null || animal.Body.IsDead)
		{
			mButcherList.RemoveAt(0);
			if (mButcherList.Count > 0)
			{
				return CreateJob();
			}
			return null;
		}
		return ActuallyCreateSlaughterJob(animal);
	}

	private Job ActuallyCreateSlaughterJob(Character animal)
	{
		if (animal == null || animal.Claimed)
		{
			return null;
		}
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		WorkshopDef workshopDef = gameDefs.WorkshopDef(base.WorkshopID);
		mButcherAnimalJob = new ButcherLiveAnimalJob(Position + new Vector3(workshopDef.CraftPosition, 0f), animal, 1f, new ButcherJobData(ID));
		return mButcherAnimalJob;
	}

	private Job FindUnpasturedAnimal()
	{
		PastureManager pastureManager = GnomanEmpire.Instance.Fortress.PastureManager;
		Faction neutralFaction = GnomanEmpire.Instance.World.AIDirector.NeutralFaction;
		foreach (KeyValuePair<uint, Character> member in neutralFaction.Members)
		{
			if (member.Value.Pasture == null && !member.Value.Claimed && !pastureManager.CanBePastured(member.Value) && CanReach(member.Value))
			{
				return ActuallyCreateSlaughterJob(member.Value);
			}
		}
		return null;
	}

	private Job FindCorpse()
	{
		Faction playerFaction = GnomanEmpire.Instance.World.AIDirector.PlayerFaction;
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		List<string> list = new List<string>();
		list.Add(GnomanEmpire.Instance.GameDefs.ItemSettings.CorpseItemID);
		list.Add(GnomanEmpire.Instance.GameDefs.ItemSettings.LimbItemID);
		foreach (string item in list)
		{
			Dictionary<string, List<Item>> dictionary = stockManager.ItemsByItemID(item);
			if (dictionary == null)
			{
				continue;
			}
			foreach (KeyValuePair<string, List<Item>> item2 in dictionary)
			{
				IOrderedEnumerable<Item> orderedEnumerable = item2.Value.OrderBy((Item item) => Map.DistanceSquaredWithBias(Position, item.Position));
				foreach (Item item3 in orderedEnumerable)
				{
					if (item3 is BodyPartItem { ButcherShop: null } bodyPartItem && bodyPartItem.HarvestableItemsCount() > 0 && bodyPartItem.CharacterHistory.FactionID != Faction.PlayerFactionID && playerFaction.FactionRelation(bodyPartItem.CharacterHistory.FactionID) <= 0f && CanReach(bodyPartItem))
					{
						Butcher(bodyPartItem);
						return CreateJob();
					}
				}
			}
		}
		return null;
	}

	protected override void RemoveJob()
	{
		base.RemoveJob();
		if (mButcherJob != null)
		{
			mButcherJob.RemoveJob();
		}
		if (mButcherAnimalJob != null)
		{
			mButcherAnimalJob.RemoveJob();
		}
	}

	public override void OnDelete()
	{
		base.OnDelete();
		RemoveJob();
	}
}
