using System;
using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class ButcherJob : Job
{
	protected Vector3 mComponentPosition;

	public override Vector3 ComponentPosition => mComponentPosition;

	public ButcherJob(Vector3 position, Vector3 componentPosition, BodyPartItem bodyPartItem, float difficulty, ButcherJobData data)
		: base(JobType.Butcher, position, adjacent: false, difficulty, data)
	{
		mAttributeUsed = CharacterAttributeType.Focus;
		mComponentPosition = componentPosition;
		base.RequiredComponents.Add(new JobComponent(bodyPartItem.ItemID, bodyPartItem.MaterialID));
		base.SetNextComponent(bodyPartItem);
	}

	public ButcherJob(BinaryReader reader)
		: base(reader)
	{
		mData = new ButcherJobData(reader);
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

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
	}

	public override void Claim(Character character)
	{
		base.Claim(character);
		if (mClaimedComponents.Count == 0 || (mClaimedComponents[0].Claimed && mClaimedComponents[0].ClaimedBy != character))
		{
			mClaimedBy = null;
			RemoveJob();
		}
		else
		{
			mClaimedComponents[0].Claim(character);
		}
	}

	public override void ClearClaimedComponents()
	{
		foreach (Item mClaimedComponent in mClaimedComponents)
		{
			mClaimedComponent.Abandon();
		}
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		ButcherJobData data = GetData();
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
		List<Item> list = new List<Item>(base.ClaimedComponents);
		if (!(list[0] is BodyPartItem bodyPartItem))
		{
			return;
		}
		ButcherShop butcherShop = entityManager.Entity(data.WorkshopID) as ButcherShop;
		List<Item> harvestedItems = bodyPartItem.HarvestedItems;
		foreach (Item item in harvestedItems)
		{
			item.Position = butcherShop.NewItemPos();
			item.CrafterHistory = bodyPartItem.CharacterHistory;
			GnomanEmpire.Instance.Fortress.CreateItem(item);
		}
		bodyPartItem.DropAllItems();
		GnomanEmpire.Instance.Fortress.RemoveItem(bodyPartItem);
		GnomanEmpire.Instance.EntityManager.DeleteEntity(bodyPartItem);
		character.IncreaseAttribute(CharacterAttributeType.Curiosity, 0.3f * mDifficulty);
		character.IncreaseAttribute(CharacterAttributeType.Focus, 0.3f * mDifficulty);
		IncreaseSkills(character);
		butcherShop.JobComplete(this);
	}

	private ButcherJobData GetData()
	{
		return base.Data as ButcherJobData;
	}
}
