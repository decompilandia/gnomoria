using System.Collections.Generic;
using System.IO;
using System.Text;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class BodySection
{
	private string mName;

	private Body mBody;

	private BodyPart mBodyPart;

	private string mBodyPartID;

	private BodyPart mArtificialPart;

	private BodySectionStatus mStatus;

	private string mMaterialID;

	private int mTempMaterialIndex;

	private uint mTemplatePartsQuantity;

	private float mToHitWeight;

	private bool mLimb;

	private bool mConnection;

	private EquipmentType mEquipType;

	private Item mEquippedItem;

	private uint mEquippedItemID;

	private bool mHasGrip;

	private Item mHeldItem;

	private uint mHeldItemID;

	private List<BodySection> mConnectsTo;

	private float mBloodLossRate;

	private BodySectionTiles mSectionTile;

	private bool mRemoveArtificialLimb;

	public string Name => mName;

	public Body Body => mBody;

	public BodyPart BodyPart => GetBodyPart();

	public string BodyPartID => mBodyPartID;

	public BodySectionStatus Status => mStatus;

	public string MaterialID => mMaterialID;

	public float ToHitWeight => mToHitWeight;

	public bool IsConnection => mConnection;

	public EquipmentType EquipType => mEquipType;

	public Item EquippedItem => mEquippedItem;

	public bool HasGrip
	{
		get
		{
			return mHasGrip;
		}
		set
		{
			mHasGrip = value;
		}
	}

	public Item HeldItem => mHeldItem;

	public List<BodySection> ConnectsTo => mConnectsTo;

	public float BloodLossRate => mBloodLossRate;

	public BodySectionTiles SectionTile => mSectionTile;

	public BodySection(Body body, BodySectionDef sectionDef, string nameModifier = "")
	{
		mName = nameModifier + ((nameModifier == "") ? "" : " ") + sectionDef.Name;
		mBody = body;
		mSectionTile = null;
		if (sectionDef.Tile != null)
		{
			BodySectionTiles rightTiles = null;
			bool flag = nameModifier == "left";
			if (flag)
			{
				BodySection bodySection = body.FindRightSection(sectionDef.Name);
				if (bodySection != null)
				{
					rightTiles = bodySection.mSectionTile;
				}
			}
			mSectionTile = new BodySectionTiles(sectionDef.Tile, mBody, flag, rightTiles);
		}
		mHasGrip = false;
		mBodyPartID = sectionDef.BodyPartID;
		mBodyPart = new BodyPart(this, GnomanEmpire.Instance.GameDefs.BodyPartDef(mBodyPartID));
		if (sectionDef.TemplateMaterialIndex >= 0)
		{
			mMaterialID = Body.Character.TemplateMaterialIDs[sectionDef.TemplateMaterialIndex];
		}
		else
		{
			mMaterialID = sectionDef.MaterialID;
		}
		mTemplatePartsQuantity = sectionDef.TemplatePartsQuantity;
		mToHitWeight = sectionDef.ToHitWeight;
		mLimb = sectionDef.Limb;
		mConnection = sectionDef.Connection;
		mEquipType = sectionDef.EquipType;
		mBody.AddSection(this);
		if (sectionDef.Hand)
		{
			if (nameModifier == "left")
			{
				mBody.AddEquipmentSlot(this, EquipmentType.LeftHand);
			}
			else
			{
				mBody.AddEquipmentSlot(this, EquipmentType.RightHand);
			}
		}
		mHeldItem = null;
		mHeldItemID = uint.MaxValue;
		mBloodLossRate = 0f;
		mRemoveArtificialLimb = false;
		mConnectsTo = new List<BodySection>();
		foreach (BodySectionDef connectedSection in sectionDef.ConnectedSections)
		{
			if (connectedSection.Symmetrical)
			{
				mConnectsTo.Add(new BodySection(mBody, connectedSection, "right"));
				mConnectsTo.Add(new BodySection(mBody, connectedSection, "left"));
			}
			else
			{
				mConnectsTo.Add(new BodySection(mBody, connectedSection, nameModifier));
			}
		}
	}

	public BodySection(Body body, BodySectionDef sectionDef, string nameModifier, BinaryReader reader)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		mName = reader.ReadString();
		mBody = body;
		mBodyPartID = sectionDef.BodyPartID;
		mBodyPart = new BodyPart(this, sectionDef.BodyPartID, gameDefs.BodyPartDef(mBodyPartID), reader);
		mStatus = (BodySectionStatus)reader.ReadUInt32();
		mTempMaterialIndex = sectionDef.TemplateMaterialIndex;
		mMaterialID = sectionDef.MaterialID;
		mTemplatePartsQuantity = sectionDef.TemplatePartsQuantity;
		mToHitWeight = sectionDef.ToHitWeight;
		mLimb = sectionDef.Limb;
		mConnection = sectionDef.Connection;
		mEquipType = sectionDef.EquipType;
		mEquippedItemID = reader.ReadUInt32();
		mHeldItem = null;
		mHeldItemID = reader.ReadUInt32();
		mHasGrip = reader.ReadBoolean();
		mBloodLossRate = reader.ReadSingle();
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 67)
		{
			mRemoveArtificialLimb = reader.ReadBoolean();
		}
		if (reader.ReadBoolean())
		{
			mSectionTile = new BodySectionTiles(reader);
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 65 && reader.ReadBoolean())
		{
			string text = ((GnomanEmpire.Instance.LoadingSaveVersion >= 83) ? reader.ReadString() : ((BodyPartType)reader.ReadUInt32()).ToString());
			mArtificialPart = new BodyPart(this, text, gameDefs.BodyPartDef(text), reader);
		}
		mBody.AddSection(this);
		if (sectionDef.Hand)
		{
			if (nameModifier == "left")
			{
				mBody.AddEquipmentSlot(this, EquipmentType.LeftHand);
			}
			else
			{
				mBody.AddEquipmentSlot(this, EquipmentType.RightHand);
			}
		}
		mConnectsTo = new List<BodySection>();
		foreach (BodySectionDef connectedSection in sectionDef.ConnectedSections)
		{
			if (connectedSection.Symmetrical)
			{
				mConnectsTo.Add(new BodySection(mBody, connectedSection, "right", reader));
				mConnectsTo.Add(new BodySection(mBody, connectedSection, "left", reader));
			}
			else
			{
				mConnectsTo.Add(new BodySection(mBody, connectedSection, nameModifier, reader));
			}
		}
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mName);
		mBodyPart.Serialize(writer);
		writer.Write((uint)mStatus);
		if (mEquippedItem == null)
		{
			writer.Write(uint.MaxValue);
		}
		else
		{
			writer.Write(mEquippedItem.ID);
		}
		if (mHeldItem == null)
		{
			writer.Write(uint.MaxValue);
		}
		else
		{
			writer.Write(mHeldItem.ID);
		}
		writer.Write(mHasGrip);
		writer.Write(mBloodLossRate);
		writer.Write(mRemoveArtificialLimb);
		if (mSectionTile != null)
		{
			writer.Write(value: true);
			mSectionTile.Serialize(writer);
		}
		else
		{
			writer.Write(value: false);
		}
		if (mArtificialPart == null)
		{
			writer.Write(value: false);
			return;
		}
		writer.Write(value: true);
		writer.Write(GnomanEmpire.Instance.GameDefs.ItemSettings.ItemIDToArtificialLimb(mArtificialPart.ProstheticPart.ItemID));
		mArtificialPart.Serialize(writer);
	}

	public void OnSerializationComplete()
	{
		if (mHeldItemID != uint.MaxValue)
		{
			mHeldItem = GnomanEmpire.Instance.EntityManager.Entity(mHeldItemID) as Item;
		}
		else
		{
			mHeldItem = null;
		}
		if (mEquippedItemID != uint.MaxValue)
		{
			mEquippedItem = GnomanEmpire.Instance.EntityManager.Entity(mEquippedItemID) as Item;
		}
		else
		{
			mEquippedItem = null;
		}
		if (mTempMaterialIndex >= 0)
		{
			mMaterialID = Body.Character.TemplateMaterialIDs[mTempMaterialIndex];
		}
		mBodyPart.OnSerializationComplete();
		if (mArtificialPart != null)
		{
			mArtificialPart.OnSerializationComplete();
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 67 && mStatus.HasFlag(BodySectionStatus.Artificial) && mEquippedItem != null)
		{
			mBody.Unequip(mEquippedItem);
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 70 && mBodyPartID == BodyPartType.AutomatonHead.ToString())
		{
			mBody.RemoveFunction(BodyFunction.Thought);
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 80 && mBody.Character is Automaton && mSectionTile != null)
		{
			mSectionTile.FixAutomatonDecorationTiles();
		}
	}

	public void OnDelete()
	{
		mBody = null;
		mBodyPart.OnDelete();
		if (mArtificialPart != null)
		{
			mArtificialPart.OnDelete();
		}
	}

	public void AddFunction(BodyPart bodyPart)
	{
		if (bodyPart.Function == BodyFunction.Grip)
		{
			HasGrip = true;
		}
		mBody.AddFunction(bodyPart);
	}

	public void RegainFunction(BodyPart bodyPart)
	{
		if (bodyPart.Function == BodyFunction.Grip)
		{
			HasGrip = true;
		}
		mBody.RegainFunction(bodyPart);
	}

	public void LostFunction(BodyPart bodyPart)
	{
		if (bodyPart.Function == BodyFunction.Grip)
		{
			HasGrip = false;
		}
		mBody.LostFunction(bodyPart);
		if (bodyPart.Function != BodyFunction.Structure && bodyPart.Function != BodyFunction.Motor)
		{
			return;
		}
		foreach (BodySection item in mConnectsTo)
		{
			item.mBodyPart.DependantPartLost(bodyPart);
		}
	}

	public void DamageFunction(BodyPart bodyPart)
	{
		mBody.DamageFunction(bodyPart);
		if (bodyPart.Function != BodyFunction.Structure && bodyPart.Function != BodyFunction.Motor)
		{
			return;
		}
		foreach (BodySection item in mConnectsTo)
		{
			item.BodyPart.DependantPartDamaged(bodyPart);
		}
	}

	public bool HasFunction(BodyFunction function)
	{
		if (mStatus.HasFlag(BodySectionStatus.Missing) || mStatus.HasFlag(BodySectionStatus.Destroyed))
		{
			return false;
		}
		return BodyPart.HasFunction(function);
	}

	public bool DirectlyConnectsToFunction(BodyFunction function)
	{
		if (mStatus.HasFlag(BodySectionStatus.Missing) || mStatus.HasFlag(BodySectionStatus.Destroyed))
		{
			return false;
		}
		foreach (BodySection item in mConnectsTo)
		{
			if (item.HasFunction(function))
			{
				return true;
			}
		}
		return false;
	}

	public void Damage(Attack attack, ref List<string> hitEffects)
	{
		if (mBody != null && mBody.Character != null)
		{
			GnomanEmpire.Instance.AudioManager.FireSFXEvent3D(BuildHitSFXEventString(attack), mBody.Character.Position);
		}
		hitEffects.Add($"hitting the {mName}");
		if (mEquippedItem != null)
		{
			DamageEquipment(attack, 0, ref hitEffects);
		}
		else
		{
			BodyPart.Damage(attack, 0, ref hitEffects);
		}
		CheckStatus();
	}

	private string BuildHitSFXEventString(Attack attack)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(attack.Damages[0].mType.ToString().ToUpper());
		stringBuilder.Append("_");
		if (mEquippedItem != null)
		{
			stringBuilder.Append(GnomanEmpire.Instance.GameDefs.MaterialDef(mEquippedItem.MaterialID).Type.ToString().ToUpper());
		}
		else
		{
			stringBuilder.Append(BodyPart.MaterialProperty.Type.ToString().ToUpper());
		}
		return stringBuilder.ToString();
	}

	public void DamageEquipment(Attack attack, int damageTypeIndex, ref List<string> hitEffects)
	{
		DamageType mType = attack.Damages[damageTypeIndex].mType;
		int num = (int)mType;
		float mDamage = attack.Damages[damageTypeIndex].mDamage;
		MaterialProperty materialProperty = GnomanEmpire.Instance.GameDefs.MaterialDef(mEquippedItem.MaterialID);
		DamageProperty damageProperty = materialProperty.DamageProperties[num];
		float num2 = materialProperty.Sustains * mEquippedItem.ItemDef.Thickness * EquipmentQualityModifier();
		if (mEquippedItem.DamageTaken >= num2)
		{
			BodyPart.Damage(attack, damageTypeIndex, ref hitEffects);
		}
		else if (mDamage >= damageProperty.Blocks)
		{
			float num3 = mDamage - damageProperty.Blocks;
			float num4 = num3 * damageProperty.PercentReceived;
			mEquippedItem.DamageTaken += num4;
			if (num4 >= damageProperty.Break)
			{
				mEquippedItem.DamageTaken = num2 + num4;
			}
			if (mEquippedItem.DamageTaken >= num2)
			{
				hitEffects.Add($"{AttackDef.DestroyString(attack.Damages[damageTypeIndex].mType)} the {mEquippedItem.Name()}");
				attack.Damages[damageTypeIndex].mDamage = mEquippedItem.DamageTaken - num2;
				BodyPart.Damage(attack, damageTypeIndex, ref hitEffects);
				mEquippedItem.Deconstruct();
				mBody.Unequip(mEquippedItem);
				return;
			}
			BodyPart.DamageFunctionThroughArmor(num3);
			hitEffects.Add($"{AttackDef.DamageString(attack.Damages[damageTypeIndex].mType)} the {mEquippedItem.Name()}");
			if (damageProperty.PercentTransfered > 0f)
			{
				attack.Damages[damageTypeIndex].mDamage = num3 * damageProperty.PercentTransfered;
				BodyPart.Damage(attack, damageTypeIndex, ref hitEffects);
			}
			else if (++damageTypeIndex < attack.Damages.Count)
			{
				DamageEquipment(attack, damageTypeIndex, ref hitEffects);
			}
		}
		else if (++damageTypeIndex < attack.Damages.Count)
		{
			DamageEquipment(attack, damageTypeIndex, ref hitEffects);
		}
		else
		{
			hitEffects.Add($"stopping at the {mEquippedItem.Name()}");
		}
	}

	private float EquipmentQualityModifier()
	{
		if (mEquippedItem == null)
		{
			return 1f;
		}
		return mEquippedItem.Quality switch
		{
			ItemQuality.Poor => 0.9f, 
			ItemQuality.Fine => 1.1f, 
			ItemQuality.Superior => 1.2f, 
			ItemQuality.Masterful => 1.4f, 
			ItemQuality.Legendary => 1.8f, 
			_ => 1f, 
		};
	}

	public void RepairEquipment()
	{
		if (mArtificialPart != null)
		{
			mArtificialPart.HealWound();
		}
		if (mEquippedItem != null)
		{
			mEquippedItem.Repair();
		}
	}

	private void CheckStatus()
	{
		if (mLimb && BodyPart.IsSevered() && !mStatus.HasFlag(BodySectionStatus.Missing))
		{
			SetMissing();
			if (BodyPart.ProstheticPart != null)
			{
				mBody.RemoveArtificialLimb(BodyPart.ProstheticPart);
			}
			GnomanEmpire.Instance.AudioManager.FireSFXEvent3D("SEVER_LIMB", mBody.Character.Position);
		}
		if (BodyPart.IsBleeding())
		{
			mStatus |= BodySectionStatus.Bleeding;
		}
		if (BodyPart.HasInternalBleeding())
		{
			mStatus |= BodySectionStatus.InternalBleeding;
		}
		if (BodyPart.IsArteryStruck())
		{
			mStatus |= BodySectionStatus.StruckArtery;
		}
		if (BodyPart.IsCompletelyDestroyed() && !mStatus.HasFlag(BodySectionStatus.Missing))
		{
			mStatus |= BodySectionStatus.Destroyed;
			BodyPart.Disable();
			mBody.Character.Mind.AdjustHappiness(-50f);
			if (BodyPart.ProstheticPart != null)
			{
				mBody.RemoveArtificialLimb(BodyPart.ProstheticPart);
			}
		}
		mBloodLossRate = 0.2f * (float)BodyPart.BleedingCount() + 1f * (float)BodyPart.DamagedArteriesCount();
	}

	public void SetMissing()
	{
		mStatus |= BodySectionStatus.Missing;
		mBody.Character.Mind.AdjustHappiness(-50f);
		BodyPart.Disable();
		if (mEquipType != EquipmentType.None)
		{
			mBody.Remove(mEquippedItem);
		}
		foreach (BodySection item in mConnectsTo)
		{
			item.SetMissing();
		}
	}

	public void AddWeapon(Weapon weapon)
	{
		mBody.AddNaturalWeapon(weapon);
	}

	public void LoseWeapon(Weapon weapon)
	{
		mBody.LoseNaturalWeapon(weapon);
	}

	public bool CanCarry()
	{
		if (!mHasGrip)
		{
			return false;
		}
		if (mStatus.HasFlag(BodySectionStatus.Missing) || mStatus.HasFlag(BodySectionStatus.Destroyed))
		{
			return false;
		}
		if (mHeldItem != null)
		{
			return false;
		}
		return true;
	}

	public void CarryItem(Item item)
	{
		if (CanCarry())
		{
			mHeldItem = item;
		}
	}

	public void DropItem()
	{
		mHeldItem = null;
	}

	public bool CanEquip(Item item)
	{
		if (mStatus.HasFlag(BodySectionStatus.Missing) || mStatus.HasFlag(BodySectionStatus.Destroyed) || mStatus.HasFlag(BodySectionStatus.Artificial))
		{
			return false;
		}
		if (mEquippedItem != null)
		{
			return false;
		}
		ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(item.ItemID);
		if (itemDef.EquipSlot == EquipmentType.None)
		{
			return false;
		}
		if (EquipType != itemDef.EquipSlot)
		{
			return false;
		}
		return true;
	}

	public void Equip(Item item)
	{
		if (mEquippedItem == item)
		{
			return;
		}
		mEquippedItem = item;
		foreach (BodySection item2 in mConnectsTo)
		{
			if (item2.EquipType == mEquipType)
			{
				item2.Equip(item);
			}
		}
	}

	public void Unequip(Item item)
	{
		if (mEquippedItem != item)
		{
			return;
		}
		mEquippedItem = null;
		foreach (BodySection item2 in mConnectsTo)
		{
			if (item2.EquipType == mEquipType)
			{
				item2.Unequip(item);
			}
		}
	}

	public void Unequip()
	{
		foreach (BodySection item in mConnectsTo)
		{
			if (item.EquipType == mEquipType)
			{
				item.Unequip(mEquippedItem);
			}
		}
		mEquippedItem = null;
	}

	public List<Item> UnequipAllAttached()
	{
		List<Item> unequippedItems = new List<Item>();
		Unequip(ref unequippedItems);
		return unequippedItems;
	}

	private void Unequip(ref List<Item> unequippedItems)
	{
		if (mEquippedItem != null)
		{
			mBody.Remove(mEquippedItem);
			unequippedItems.Add(mEquippedItem);
			Unequip(mEquippedItem);
		}
		foreach (BodySection item in mConnectsTo)
		{
			item.Unequip(ref unequippedItems);
		}
	}

	public int CountSections()
	{
		int num = 1;
		foreach (BodySection item in mConnectsTo)
		{
			if (!item.Status.HasFlag(BodySectionStatus.Missing))
			{
				num += item.CountSections();
			}
		}
		return num;
	}

	public bool NeedsBandage()
	{
		if (mStatus.HasFlag(BodySectionStatus.Artificial))
		{
			int num = 0;
			num++;
		}
		if (mStatus.HasFlag(BodySectionStatus.Bleeding) || mStatus.HasFlag(BodySectionStatus.StruckArtery) || mStatus.HasFlag(BodySectionStatus.InternalBleeding))
		{
			return true;
		}
		if (mStatus.HasFlag(BodySectionStatus.Missing) || mStatus.HasFlag(BodySectionStatus.Destroyed))
		{
			return false;
		}
		return BodyPart.NeedsBandage();
	}

	public bool NeedsCast()
	{
		return mStatus.HasFlag(BodySectionStatus.Destroyed);
	}

	public bool NeedsArtificialLimb()
	{
		if (mStatus.HasFlag(BodySectionStatus.Bleeding) || mStatus.HasFlag(BodySectionStatus.StruckArtery) || mStatus.HasFlag(BodySectionStatus.InternalBleeding))
		{
			return false;
		}
		if (mStatus.HasFlag(BodySectionStatus.Missing) && !mStatus.HasFlag(BodySectionStatus.Artificial))
		{
			return GnomanEmpire.Instance.GameDefs.ItemSettings.BodyPartToItemID(mBodyPartID) != "ITEMID_NONE";
		}
		return false;
	}

	public bool NeedsArtificialLimbRemoved()
	{
		return mRemoveArtificialLimb;
	}

	public void SetArtificialLimbToBeRemoved()
	{
		mRemoveArtificialLimb = true;
	}

	public void UseBandage()
	{
		mBloodLossRate = 0f;
		if (mStatus.HasFlag(BodySectionStatus.Bleeding) || mStatus.HasFlag(BodySectionStatus.StruckArtery) || mStatus.HasFlag(BodySectionStatus.InternalBleeding))
		{
			mStatus &= ~(BodySectionStatus.Bleeding | BodySectionStatus.StruckArtery | BodySectionStatus.InternalBleeding);
		}
		if (!mStatus.HasFlag(BodySectionStatus.Missing) && !mStatus.HasFlag(BodySectionStatus.Destroyed))
		{
			mStatus = BodySectionStatus.Good;
			BodyPart.HealWound();
		}
	}

	public void RepairDestroyedBodySection()
	{
		mStatus &= ~BodySectionStatus.Destroyed;
		if (mStatus.HasFlag(BodySectionStatus.Bleeding) || mStatus.HasFlag(BodySectionStatus.StruckArtery) || mStatus.HasFlag(BodySectionStatus.InternalBleeding))
		{
			mStatus &= ~(BodySectionStatus.Bleeding | BodySectionStatus.StruckArtery | BodySectionStatus.InternalBleeding);
		}
		mBloodLossRate = 0f;
		BodyPart.HealWound();
	}

	public bool GetOffset(ref Vector2 offset)
	{
		if (mSectionTile != null)
		{
			offset = mSectionTile.Offset;
			return true;
		}
		foreach (BodySection item in mConnectsTo)
		{
			if (item.GetOffset(ref offset))
			{
				return true;
			}
		}
		return false;
	}

	public void GetTiles(ref List<BodySectionTiles> tiles, bool getMissing = false)
	{
		if (!getMissing && mStatus.HasFlag(BodySectionStatus.Missing))
		{
			return;
		}
		if (mSectionTile != null)
		{
			if (mStatus.HasFlag(BodySectionStatus.Artificial) && mArtificialPart != null)
			{
				ItemDef itemDef = mArtificialPart.ProstheticPart.ItemDef;
				if (itemDef.EquippedSpriteID != "SPRITEID_NONE")
				{
					MaterialProperty materialProperty = GnomanEmpire.Instance.GameDefs.MaterialDef(mArtificialPart.ProstheticPart.MaterialID);
					BodySectionTiles bodySectionTiles = new BodySectionTiles(color: new Color((int)materialProperty.Color.X, (int)materialProperty.Color.Y, (int)materialProperty.Color.Z, (int)materialProperty.Color.W), tile: itemDef.EquippedSpriteID, left: mName.Contains("left"));
					bodySectionTiles.DrawOrder = mSectionTile.DrawOrder;
					bodySectionTiles.Offset = mSectionTile.Offset;
					tiles.Add(bodySectionTiles);
					if (itemDef.EquippedDetailSpriteID != "SPRITEID_NONE")
					{
						bodySectionTiles = new BodySectionTiles(itemDef.EquippedDetailSpriteID, SpriteDef.NoTintColor, mName.Contains("left"));
						bodySectionTiles.DrawOrder = mSectionTile.DrawOrder;
						bodySectionTiles.Offset = mSectionTile.Offset;
						tiles.Add(bodySectionTiles);
					}
				}
			}
			else
			{
				mSectionTile.DrawDecorations = mEquippedItem == null;
				tiles.Add(mSectionTile);
			}
		}
		foreach (BodySection item in mConnectsTo)
		{
			item.GetTiles(ref tiles, getMissing);
		}
	}

	public void GetEquipmentTiles(ref List<BodySectionTiles> tiles, bool getMissing = false)
	{
		if (!getMissing && mStatus.HasFlag(BodySectionStatus.Missing))
		{
			return;
		}
		if (mSectionTile != null && mEquippedItem != null)
		{
			GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
			ItemDef itemDef = gameDefs.ItemDef(mEquippedItem.ItemID);
			if (itemDef.EquippedSpriteID != "SPRITEID_NONE")
			{
				MaterialProperty materialProperty = gameDefs.MaterialDef(mEquippedItem.MaterialID);
				BodySectionTiles bodySectionTiles = new BodySectionTiles(color: new Color((int)materialProperty.Color.X, (int)materialProperty.Color.Y, (int)materialProperty.Color.Z, (int)materialProperty.Color.W), tile: itemDef.EquippedSpriteID, left: mName.Contains("left"));
				bodySectionTiles.DrawOrder = mSectionTile.DrawOrder;
				bodySectionTiles.Offset = mSectionTile.Offset;
				tiles.Add(bodySectionTiles);
				if (itemDef.EquippedDetailSpriteID != "SPRITEID_NONE")
				{
					bodySectionTiles = new BodySectionTiles(itemDef.EquippedDetailSpriteID, SpriteDef.NoTintColor, mName.Contains("left"));
					bodySectionTiles.DrawOrder = mSectionTile.DrawOrder;
					bodySectionTiles.Offset = mSectionTile.Offset;
					tiles.Add(bodySectionTiles);
				}
			}
		}
		foreach (BodySection item in mConnectsTo)
		{
			item.GetEquipmentTiles(ref tiles, getMissing);
		}
	}

	public void GetCorpseTiles(ref List<BodyPartEquipmentTile> tiles)
	{
		if (mStatus.HasFlag(BodySectionStatus.Missing))
		{
			return;
		}
		if (mSectionTile != null && mEquippedItem != null)
		{
			mSectionTile.DrawDecorations = mEquippedItem == null;
			tiles.Add(new BodyPartEquipmentTile(mEquippedItem, mSectionTile, mName.Contains("left")));
		}
		foreach (BodySection item in mConnectsTo)
		{
			item.GetCorpseTiles(ref tiles);
		}
	}

	public uint TemplatePartsQuantity(bool includeMissing = false)
	{
		if (!includeMissing && mStatus.HasFlag(BodySectionStatus.Missing))
		{
			return 0u;
		}
		uint num = mTemplatePartsQuantity;
		foreach (BodySection item in mConnectsTo)
		{
			num += item.TemplatePartsQuantity(includeMissing);
		}
		return num;
	}

	public bool InstallArtificialPart(BodyPartDef bodyPartDef, Item item)
	{
		if (!mStatus.HasFlag(BodySectionStatus.Missing) || mStatus.HasFlag(BodySectionStatus.Artificial))
		{
			return false;
		}
		mStatus &= ~BodySectionStatus.Missing;
		mStatus |= BodySectionStatus.Artificial;
		mMaterialID = item.MaterialID;
		mArtificialPart = new BodyPart(this, bodyPartDef, "", null, item);
		if (item.Parent == null)
		{
			item.Parent = mBody.Character;
		}
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		ItemSettings itemSettings = GnomanEmpire.Instance.GameDefs.ItemSettings;
		foreach (BodySection item2 in mConnectsTo)
		{
			string text = itemSettings.BodyPartToItemID(item2.BodyPartID);
			if (!(text != "ITEMID_NONE"))
			{
				continue;
			}
			foreach (Item component in item.History.Components)
			{
				if (component.ItemID == text)
				{
					item2.InstallArtificialPart(gameDefs.BodyPartDef(gameDefs.ItemSettings.ItemIDToArtificialLimb(text)), component);
					break;
				}
			}
		}
		return true;
	}

	public Item RemoveArtificialPart()
	{
		if (mArtificialPart == null)
		{
			return null;
		}
		Item item = mArtificialPart.RemoveProstheticPart();
		mStatus &= ~BodySectionStatus.Artificial;
		mStatus |= BodySectionStatus.Missing;
		mArtificialPart.OnDelete();
		mArtificialPart = null;
		mRemoveArtificialLimb = false;
		if (mHeldItem != null)
		{
			mBody.Character.DropItem(mHeldItem);
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		ItemSettings itemSettings = GnomanEmpire.Instance.GameDefs.ItemSettings;
		foreach (BodySection item2 in mConnectsTo)
		{
			string text = itemSettings.BodyPartToItemID(item2.BodyPartID);
			if (!(text != "ITEMID_NONE"))
			{
				continue;
			}
			foreach (Item component in item.History.Components)
			{
				if (component == item2.BodyPart.ProstheticPart)
				{
					item2.RemoveArtificialPart();
					break;
				}
			}
		}
		return item;
	}

	private BodyPart GetBodyPart()
	{
		if (mStatus.HasFlag(BodySectionStatus.Artificial))
		{
			return mArtificialPart;
		}
		return mBodyPart;
	}
}
