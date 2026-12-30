using System.IO;
using System.Text;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class ResourcePile : StorageContainer
{
	public ResourcePile(Vector3 position, Item item)
		: base(position, GnomanEmpire.Instance.GameDefs.ItemSettings.ItemIDToPileID(item.ItemID), item.MaterialID)
	{
		item.Cell().RemoveObject(item);
		base.AddItem(item);
	}

	public ResourcePile(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		DeleteSelfCheck();
	}

	public override int TypeID()
	{
		return 25;
	}

	public override void OnSpawn()
	{
		base.OnSpawn();
		if (mContainedResources.Count == 0)
		{
			GnomanEmpire.Instance.Fortress.RemoveItem(this);
			GnomanEmpire.Instance.EntityManager.DeleteEntity(this);
		}
	}

	public override void OnDelete()
	{
		base.OnDelete();
	}

	public override void PrepareForDeletion(bool cleanUp = false)
	{
		base.PrepareForDeletion(cleanUp);
	}

	public override string Name()
	{
		if (mContainedResources.Count == 0)
		{
			return "";
		}
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		ItemDef itemDef = gameDefs.ItemDef(mContainedResources[0].ItemID);
		ItemDef itemDef2 = gameDefs.ItemDef(base.ItemID);
		MaterialProperty materialProperty = gameDefs.MaterialDef(base.MaterialID);
		StringBuilder stringBuilder = new StringBuilder();
		if (itemDef.Prefix != null)
		{
			stringBuilder.AppendFormat("{0} ", itemDef.Prefix);
		}
		stringBuilder.Append(materialProperty.Name);
		if (mContainedResources.Count == 1)
		{
			if (itemDef.Name != null)
			{
				stringBuilder.AppendFormat(" {0}", itemDef.Name);
			}
			if (itemDef.Suffix != null)
			{
				stringBuilder.AppendFormat(" {0}", itemDef.Suffix);
			}
		}
		else
		{
			stringBuilder.AppendFormat(" {0} ({1}/{2})", itemDef2.Name, mContainedResources.Count, (int)itemDef2.EffectAmount(ItemEffectType.Storage));
		}
		return stringBuilder.ToString();
	}

	public override void ShowDetailsUI()
	{
		if (mContainedResources.Count == 1)
		{
			mContainedResources[0].ShowDetailsUI();
		}
		else
		{
			base.ShowDetailsUI();
		}
	}

	public override bool AddItem(Item item)
	{
		return base.AddItem(item);
	}

	public override void RemoveItem(Item item)
	{
		base.RemoveItem(item);
		DeleteSelfCheck();
	}

	public override void CompleteStockJob(Job job)
	{
		base.CompleteStockJob(job);
		DeleteSelfCheck();
	}

	private void DeleteSelfCheck()
	{
		if (mContainedResources.Count == 0 && mStockJobs.Count == 0)
		{
			if (Cell().Designation is Stockpile stockpile)
			{
				stockpile.RemoveItem(this);
				base.InStockpile = false;
			}
			GnomanEmpire.Instance.EntityManager.DeleteEntity(this);
			GnomanEmpire.Instance.Fortress.RemoveItem(this);
		}
	}
}
