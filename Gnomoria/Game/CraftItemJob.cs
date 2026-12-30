using System;
using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class CraftItemJob : Job
{
	protected Vector3 mComponentPosition;

	public override Vector3 ComponentPosition => mComponentPosition;

	public CraftItemJob(Vector3 position, Vector3 componentPosition, float difficulty, string skillID, int requiredSkill, CraftItemJobData data)
		: base(JobType.CraftItem, position, adjacent: false, difficulty, data)
	{
		mSkillUsed = skillID;
		mRequiredSkillLevel = requiredSkill;
		mComponentPosition = componentPosition;
		mAttributeUsed = data.CraftableItem.AttributeUsed[0];
	}

	public CraftItemJob(BinaryReader reader)
		: base(reader)
	{
		mData = new CraftItemJobData(reader);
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
		bool flag = data.CraftableItem.ConversionMaterial != "MATERIALID_NONE";
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		foreach (Item claimedComponent in base.ClaimedComponents)
		{
			cell.RemoveObject(claimedComponent);
			fortress.RemoveItem(claimedComponent);
			if (flag)
			{
				claimedComponent.Destroy();
			}
		}
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Workshop workshop = entityManager.Entity(data.WorkshopID) as Workshop;
		ItemDef itemDef = gameDefs.ItemDef(data.CraftableItem.ItemID);
		List<Item> components = new List<Item>(base.ClaimedComponents);
		bool flag2 = gameDefs.ItemSettings.ConvertsToResourcePile(data.CraftableItem.ItemID);
		ResourcePile resourcePile = null;
		for (int i = 0; i < data.CraftableItem.Quantity; i++)
		{
			Item item;
			if (itemDef.HasEffect(ItemEffectType.Storage))
			{
				item = new StorageContainer(workshop.NewItemPos(), data.CraftableItem.ItemID, components);
				item.CrafterHistory = character.History;
			}
			else
			{
				WorkshopDef workshopDef = gameDefs.WorkshopDef(workshop.WorkshopID);
				if (data.CraftableItem.ConversionMaterial != "MATERIALID_NONE")
				{
					item = new Item(workshop.NewItemPos(), data.CraftableItem.ItemID, data.CraftableItem.ConversionMaterial);
				}
				else
				{
					item = new Item(workshop.NewItemPos(), data.CraftableItem.ItemID, components);
					item.CrafterHistory = character.History;
				}
			}
			if (itemDef.HasQuality)
			{
				float num = 7.5f * character.SkillModifier(mSkillUsed) / mDifficulty;
				double num2 = GnomanEmpire.MappedNormalDistribution(0f, 6f, num, Math.Max(num - 0f, 6f - num) * 0.25f);
				int quality = (int)MathHelper.Clamp((float)num2, 0f, 5f);
				item.Quality = (ItemQuality)quality;
				if (item.Quality == ItemQuality.Legendary)
				{
					GnomanEmpire.Instance.World.NotificationManager.AddNotification($"{character.Name()} has created a {ItemDef.CraftedText(item.Quality)} {item.GenericName()}");
				}
				character.Mind.AdjustHappiness(ItemDef.ValueModifier(item.Quality));
			}
			if (flag2)
			{
				entityManager.SpawnEntityImmediate(item);
				fortress.AddItem(item);
				item.Cell().RemoveObject(item);
				if (resourcePile == null)
				{
					resourcePile = new ResourcePile(item.Position, item);
					entityManager.SpawnEntityImmediate(resourcePile);
					fortress.AddItem(resourcePile);
				}
				else
				{
					resourcePile.AddItem(item);
				}
			}
			else if (data.CraftableItem.ItemID == GnomanEmpire.Instance.GameDefs.AutomatonSettings.AutomatonItemID)
			{
				entityManager.SpawnEntityImmediate(item);
				fortress.AddItem(item);
				item.Cell().RemoveObject(item);
				Automaton automaton = GnomanEmpire.Instance.World.AIDirector.PlayerFaction.SpawnAutomaton(workshop.NewItemPos(), item);
			}
			else
			{
				fortress.CreateItem(item);
			}
			foreach (Byproduct byproduct in data.CraftableItem.Byproducts)
			{
				for (int j = 0; j < byproduct.Quantity; j++)
				{
					Item item2;
					if (byproduct.ConversionMaterial != "MATERIALID_NONE")
					{
						item2 = new Item(workshop.NewItemPos(), byproduct.ItemID, byproduct.ConversionMaterial);
					}
					else
					{
						item2 = new Item(workshop.NewItemPos(), byproduct.ItemID, item.History.MaterialAtIndex(byproduct.MaterialIndex));
						item2.CrafterHistory = character.History;
					}
					fortress.CreateItem(item2);
				}
			}
		}
		CharacterAttributeType[] attributeUsed = data.CraftableItem.AttributeUsed;
		foreach (CharacterAttributeType attribute in attributeUsed)
		{
			character.IncreaseAttribute(attribute, 0.3f * mDifficulty);
		}
		character.IncreaseSkill(mSkillUsed, 0.3f * mDifficulty);
		workshop.JobComplete(this);
	}

	private CraftItemJobData GetData()
	{
		return base.Data as CraftItemJobData;
	}
}
