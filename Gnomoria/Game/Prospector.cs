using System;
using System.Collections.Generic;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class Prospector : Workshop
{
	private int mCurrentJobIndex;

	private ProspectJob mProspectJob;

	public Prospector(Vector3 pos, List<Item> components)
		: base(pos, GnomanEmpire.Instance.GameDefs.WorkshopSettings.ProspectorID, components)
	{
		mCurrentJobIndex = -1;
		mProspectJob = null;
	}

	public Prospector(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		mCurrentJobIndex = reader.ReadInt32();
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(CraftPos());
		mProspectJob = cell.ProposedJob as ProspectJob;
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mCurrentJobIndex);
	}

	public override int TypeID()
	{
		return 45;
	}

	public override void ShowBuildMenu()
	{
#if ANDROID
		if (Game.GUI.Mobile.MobileUI.Instance?.OpenObjectDetail(this) == true) return;
#endif
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new WorkshopUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	protected override Color FloorColor()
	{
		return (mProspectJob == null || !mProspectJob.Claimed) ? new Color(0.75f, 0.75f, 0f, 0.25f) : new Color(0f, 0.75f, 0f, 0.25f);
	}

	public override Job GetJob(Character character)
	{
		if (IsCluttered() || base.Suspended)
		{
			return null;
		}
		if (mProspectJob != null)
		{
			if (mProspectJob.Claimed)
			{
				return null;
			}
			if (AreComponentsAvailable())
			{
				return mProspectJob;
			}
			mProspectJob.RemoveJob();
			mProspectJob = null;
			mCurrentJobIndex = -1;
		}
		if (CraftPos() == Position)
		{
			MapCell mapCell = Cell();
			if (mapCell.ProposedJob != null && !(mapCell.ProposedJob is ProspectJob))
			{
				return null;
			}
		}
		for (int i = 0; i < base.JobQueue.Count; i++)
		{
			WorkshopJob workshopJob = base.JobQueue[i];
			if (workshopJob.CraftTo != 0)
			{
				string materialID = workshopJob.MaterialIDs[0];
				if (workshopJob.CraftableItem.ConversionMaterial != "MATERIALID_NONE")
				{
					materialID = workshopJob.CraftableItem.ConversionMaterial;
				}
				if (GnomanEmpire.Instance.Fortress.StockManager.QuantityInStock(workshopJob.CraftableItem.ItemID, materialID) > workshopJob.CraftTo)
				{
					CreateJob(workshopJob);
				}
			}
			else
			{
				CreateJob(workshopJob);
			}
			if (mProspectJob != null)
			{
				mCurrentJobIndex = i;
				return mProspectJob;
			}
		}
		return null;
	}

	public override bool IsIdle()
	{
		return mProspectJob == null || !mProspectJob.Claimed;
	}

	public void JobComplete(ProspectJob job)
	{
		if (job != mProspectJob)
		{
			return;
		}
		if (mCurrentJobIndex >= 0 && mCurrentJobIndex < base.JobQueue.Count)
		{
			WorkshopJob workshopJob = base.JobQueue[mCurrentJobIndex];
			if (!workshopJob.Repeat && workshopJob.CraftTo == 0)
			{
				base.JobQueue.RemoveAt(mCurrentJobIndex);
			}
		}
		mProspectJob = null;
		mCurrentJobIndex = -1;
	}

	public override void MoveJob(int jobIndex, bool moveUp)
	{
		if (jobIndex >= base.JobQueue.Count || jobIndex < 0 || (moveUp && jobIndex == 0) || (!moveUp && jobIndex == base.JobQueue.Count - 1))
		{
			return;
		}
		WorkshopJob item = base.JobQueue[jobIndex];
		int num = (moveUp ? (jobIndex - 1) : (jobIndex + 1));
		base.JobQueue.RemoveAt(jobIndex);
		base.JobQueue.Insert(num, item);
		if (jobIndex == mCurrentJobIndex || num == mCurrentJobIndex)
		{
			if (mProspectJob != null)
			{
				mProspectJob.RemoveJob();
			}
			mProspectJob = null;
			mCurrentJobIndex = -1;
		}
	}

	public override void CancelJob(int jobIndex)
	{
		if (jobIndex >= base.JobQueue.Count)
		{
			return;
		}
		base.JobQueue.RemoveAt(jobIndex);
		if (jobIndex == mCurrentJobIndex)
		{
			if (mProspectJob != null)
			{
				mProspectJob.RemoveJob();
			}
			mProspectJob = null;
			mCurrentJobIndex = -1;
		}
		else if (jobIndex < mCurrentJobIndex)
		{
			mCurrentJobIndex--;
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

	private void CreateJob(WorkshopJob jobDesc)
	{
		CraftableItem craftableItem = jobDesc.CraftableItem;
		List<string> materialIDs = jobDesc.MaterialIDs;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		WorkshopDef workshopDef = gameDefs.WorkshopDef(base.WorkshopID);
		ItemDef itemDef = gameDefs.ItemDef(craftableItem.ItemID);
		if (craftableItem.Components.Length != materialIDs.Count)
		{
			return;
		}
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		mProspectJob = new ProspectJob(CraftPos(), ComponentsPos(), craftableItem.Difficulty, craftableItem.SkillUsed, craftableItem.RequiredSkillLevel, new CraftItemJobData(ID, craftableItem));
		ItemQuality itemQuality = ((!jobDesc.AtMostQuality) ? jobDesc.Quality : ItemQuality.Poor);
		bool flag = false;
		for (; itemQuality <= jobDesc.Quality; itemQuality++)
		{
			if (stockManager.AreItemsAvailable(CraftPos(), craftableItem.Components[0].ItemID, craftableItem.Components[0].Quantity, materialIDs[0], itemQuality, atLeastQuality: false))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			mProspectJob.RemoveJob();
			mProspectJob = null;
			mCurrentJobIndex = -1;
			return;
		}
		for (int i = 0; i < craftableItem.Components[0].Quantity; i++)
		{
			mProspectJob.RequiredComponents.Add(new JobComponent(craftableItem.Components[0].ItemID, materialIDs[0]));
		}
		for (int j = 1; j < craftableItem.Components.Length; j++)
		{
			if (!stockManager.AreItemsAvailable(CraftPos(), craftableItem.Components[j].ItemID, craftableItem.Components[j].Quantity, materialIDs[j]))
			{
				mProspectJob.RemoveJob();
				mProspectJob = null;
				mCurrentJobIndex = -1;
				break;
			}
			for (int i = 0; i < craftableItem.Components[j].Quantity; i++)
			{
				mProspectJob.RequiredComponents.Add(new JobComponent(craftableItem.Components[j].ItemID, materialIDs[j]));
			}
		}
	}

	private bool AreComponentsAvailable()
	{
		if (mProspectJob == null)
		{
			return false;
		}
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		int i = 0;
		while (i < mProspectJob.RequiredComponents.Count)
		{
			uint num = 1u;
			JobComponent jobComponent;
			for (jobComponent = mProspectJob.RequiredComponents[i++]; i < mProspectJob.RequiredComponents.Count && jobComponent.ItemID == mProspectJob.RequiredComponents[i].ItemID && jobComponent.MaterialID == mProspectJob.RequiredComponents[i].MaterialID; i++)
			{
				num++;
			}
			if (!stockManager.AreItemsAvailable(mProspectJob.Position, jobComponent.ItemID, num, jobComponent.MaterialID))
			{
				return false;
			}
		}
		return true;
	}

	protected override void RemoveJob()
	{
		if (mProspectJob != null)
		{
			mProspectJob.RemoveJob();
		}
		mProspectJob = null;
		mCurrentJobIndex = -1;
	}

	public override void OnDelete()
	{
		RemoveJob();
		base.OnDelete();
	}

	public override bool IsActiveJob(Job job)
	{
		return mProspectJob == job && job != null;
	}

	public static bool ProspectForSilica(int skill)
	{
		double num = GnomanEmpire.Instance.Rand.NextDouble();
		float amount = Math.Min((float)skill / 100f, 1f);
		float num2 = 0.5f + MathHelper.Lerp(0f, 1f, amount) * 0.4f;
		return num >= (double)num2;
	}

	public static void Prospect(MaterialType materialType, out string prospectedMaterial)
	{
		prospectedMaterial = Prospect(materialType);
	}

	public static string Prospect(MaterialType materialType)
	{
		if (!GnomanEmpire.Instance.GameDefs.ProspectorSettings.WeightedMaterialIDsByMaterialType.TryGetValue(materialType, out var value))
		{
			return "MATERIALID_NONE";
		}
		float num = 0f;
		foreach (WeightedMaterial item in value)
		{
			num += item.Weight;
		}
		float num2 = (float)GnomanEmpire.Instance.Rand.NextDouble() * num;
		float num3 = 0f;
		foreach (WeightedMaterial item2 in value)
		{
			num3 += item2.Weight;
			if (num2 < num3)
			{
				return item2.MaterialID;
			}
		}
		return "MATERIALID_NONE";
	}
}
