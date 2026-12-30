using System;
using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class SmeltItemJob : Job
{
	protected Vector3 mComponentPosition;

	public override Vector3 ComponentPosition => mComponentPosition;

	public SmeltItemJob(Vector3 position, Vector3 componentPosition, float difficulty, string skillID, int requiredSkill, SmeltItemJobData data)
		: base(JobType.SmeltItem, position, adjacent: false, difficulty, data)
	{
		mSkillUsed = skillID;
		mRequiredSkillLevel = requiredSkill;
		mComponentPosition = componentPosition;
		mAttributeUsed = data.CraftableItem.AttributeUsed[0];
	}

	public SmeltItemJob(BinaryReader reader)
		: base(reader)
	{
		mData = new SmeltItemJobData(reader);
		mComponentPosition = new Vector3(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		mData.Serialize(writer);
		writer.Write((int)mComponentPosition.X);
		writer.Write((int)mComponentPosition.Y);
		writer.Write((int)mComponentPosition.Z);
	}

	public override bool Progress(Character character, float dt)
	{
		CraftItemJobData data = GetData();
		if (data == null)
		{
			return false;
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Workshop workshop = entityManager.Entity(data.WorkshopID) as Workshop;
		return base.Progress(character, dt * workshop.Efficiency());
	}

	public override bool IsSuspended()
	{
		CraftItemJobData data = GetData();
		if (data == null)
		{
			return false;
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		return !(entityManager.Entity(data.WorkshopID) is Workshop workshop) || workshop.IsCluttered() || base.IsSuspended();
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
	}

	protected override void ClaimAllComponents()
	{
		if (mClaimedBy == null)
		{
			return;
		}
		Vector3 vector = (AdjacentComponents ? mClaimedBy.Position : ComponentPosition);
		for (int i = 0; i < mRequiredComponents.Count; i++)
		{
			JobComponent jobComponent = mRequiredComponents[i];
			Item item = null;
			if (i == 0)
			{
				if (GetData().AtMostQuality)
				{
					for (ItemQuality itemQuality = ItemQuality.Poor; itemQuality <= GetData().Quality; itemQuality++)
					{
						item = GnomanEmpire.Instance.Fortress.StockManager.FindClosestItem(mClaimedBy.Position, jobComponent.ItemID, jobComponent.MaterialID, itemQuality, atLeastQuality: false);
						if (item != null)
						{
							break;
						}
					}
				}
				else
				{
					item = GnomanEmpire.Instance.Fortress.StockManager.FindClosestItem(mClaimedBy.Position, jobComponent.ItemID, jobComponent.MaterialID, GetData().Quality, atLeastQuality: false);
				}
			}
			else
			{
				item = GnomanEmpire.Instance.Fortress.StockManager.FindClosestItem(mClaimedBy.Position, jobComponent.ItemID, jobComponent.MaterialID);
			}
			if (item != null)
			{
				item.Claim(mClaimedBy);
				mClaimedComponents.Add(item);
				continue;
			}
			ClearClaimedComponents();
			break;
		}
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		CraftItemJobData data = GetData();
		if (data == null)
		{
			Console.WriteLine("CraftItemJobData is missing it's JobData");
			return;
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(ComponentPosition);
		if (!AreComponentsGathered())
		{
			return;
		}
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		for (int i = 1; i < base.ClaimedComponents.Count; i++)
		{
			Item item = base.ClaimedComponents[i];
			cell.RemoveObject(item);
			fortress.RemoveItem(item);
			item.Destroy();
		}
		Smelter smelter = entityManager.Entity(data.WorkshopID) as Smelter;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		ItemDef itemDef = gameDefs.ItemDef(data.CraftableItem.ItemID);
		Item item2 = base.ClaimedComponents[0];
		WornEquipmentDef wornEquipmentDef = GnomanEmpire.Instance.GameDefs.ItemSettings.GetWornEquipmentDef(item2.ItemID);
		if (wornEquipmentDef != null)
		{
			uint smeltAmount = wornEquipmentDef.SmeltAmount;
			Vector3 pos = smelter.NewItemPos();
			string materialID = item2.MaterialID;
			Random rand = GnomanEmpire.Instance.Rand;
			float num = (float)smeltAmount / 2f;
			int num2 = rand.Next((int)num - (int)(num * 0.25f), (int)(num + 0.5f) + (int)(num * 0.25f) + 1);
			for (int i = 0; i < num2; i++)
			{
				fortress.CreateItem(new Item(pos, wornEquipmentDef.SmeltIntoItemID, materialID));
			}
			item2.Destroy();
		}
		else
		{
			List<Item> bars = new List<Item>();
			BreakIntoParts(item2, ref bars);
			Vector3 pos = smelter.NewItemPos();
			Random rand = GnomanEmpire.Instance.Rand;
			float num = (float)bars.Count / 2f;
			int num2 = rand.Next((int)num - (int)(num * 0.25f), (int)(num + 0.5f) + (int)(num * 0.25f) + 1);
			for (int i = 0; i < bars.Count; i++)
			{
				if (i < num2)
				{
					bars[i].MoveTo(pos);
					fortress.AddItem(bars[i]);
				}
				else
				{
					bars[i].Destroy();
				}
			}
		}
		CharacterAttributeType[] attributeUsed = data.CraftableItem.AttributeUsed;
		foreach (CharacterAttributeType attribute in attributeUsed)
		{
			character.IncreaseAttribute(attribute, 0.3f * mDifficulty);
		}
		IncreaseSkills(character);
		smelter.JobComplete(this);
	}

	private bool HasBars(Item item)
	{
		string smeltItemID = GnomanEmpire.Instance.GameDefs.WorkshopSettings.SmeltItemID;
		if (item.ItemID == smeltItemID)
		{
			return true;
		}
		foreach (Item component in item.History.Components)
		{
			if (HasBars(component))
			{
				return true;
			}
		}
		return false;
	}

	private void BreakIntoParts(Item item, ref List<Item> bars)
	{
		string smeltItemID = GnomanEmpire.Instance.GameDefs.WorkshopSettings.SmeltItemID;
		if (!HasBars(item))
		{
			return;
		}
		List<Item> list = new List<Item>();
		foreach (Item component in item.History.Components)
		{
			if (component.ItemID == smeltItemID)
			{
				list.Add(component);
				bars.Add(component);
			}
			else
			{
				BreakIntoParts(component, ref bars);
			}
		}
		foreach (Item item2 in list)
		{
			item2.Parent = null;
			item.History.Components.Remove(item2);
		}
		item.Destroy();
	}

	private SmeltItemJobData GetData()
	{
		return base.Data as SmeltItemJobData;
	}
}
