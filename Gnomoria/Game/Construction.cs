using System.Collections.Generic;
using System.IO;
using System.Text;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class Construction : GameEntity
{
	protected string mConstructionID;

	protected ConstructionProperties mProperties;

	protected List<Item> mComponents;

	private List<uint> mComponentIDs;

	private Character mOwnedBy;

	private uint mOwnedByID;

	private CameraOrientation mOrientation;

	private Character mCharacter;

	private uint mCharacterID;

	private float mDamageTaken;

	protected ConstructionDef mConstructionDef;

	protected Animation mAnimation;

	public string ConstructionID => mConstructionID;

	public ConstructionProperties Properties => mProperties;

	public string MaterialID
	{
		get
		{
			if (mComponents.Count > 0)
			{
				return mComponents[0].MaterialID;
			}
			return GnomanEmpire.Instance.GameDefs.TerrainSettings.AirMaterialID;
		}
	}

	public ItemQuality Quality
	{
		get
		{
			if (mComponents.Count > 0)
			{
				return mComponents[0].Quality;
			}
			return ItemQuality.Average;
		}
	}

	public CharacterHistory CrafterHistory
	{
		get
		{
			if (mComponents.Count > 0)
			{
				return mComponents[0].CrafterHistory;
			}
			return null;
		}
	}

	public Character OwnedBy => mOwnedBy;

	public CameraOrientation Orientation
	{
		get
		{
			return mOrientation;
		}
		set
		{
			mOrientation = value;
		}
	}

	public virtual bool Claimed => mCharacter != null;

	public Character ClaimedBy => mCharacter;

	public float DamageTaken => mDamageTaken;

	public Construction(Vector3 position, string constructionID, List<Item> components)
		: base(position)
	{
		mConstructionID = constructionID;
		mComponents = components;
		mComponentIDs = null;
		foreach (Item mComponent in mComponents)
		{
			mComponent.Parent = this;
		}
		mConstructionDef = GnomanEmpire.Instance.GameDefs.ConstructionDef(mConstructionID);
		mProperties = new ConstructionProperties(mConstructionDef.Properties.Flags);
		mOwnedBy = null;
		mOwnedByID = uint.MaxValue;
		mOrientation = CameraOrientation.FrontLeft;
		mCharacter = null;
		mAnimation = null;
		if (mConstructionDef.Animation.Length > 0)
		{
			mAnimation = new Animation(mConstructionDef.Animation);
		}
		mDamageTaken = 0f;
	}

	public Construction(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion < 74)
		{
			mConstructionID = ((ConstructionID)reader.ReadInt32()).ToString();
		}
		else
		{
			mConstructionID = reader.ReadString();
		}
		int num = reader.ReadInt32();
		mComponentIDs = new List<uint>(num);
		mComponents = new List<Item>(num);
		for (int i = 0; i < num; i++)
		{
			mComponentIDs.Add(reader.ReadUInt32());
		}
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		mConstructionDef = gameDefs.ConstructionDef(mConstructionID);
		mProperties = new ConstructionProperties(mConstructionDef.Properties.Flags);
		mOwnedByID = reader.ReadUInt32();
		mOrientation = (CameraOrientation)reader.ReadInt32();
		mCharacter = null;
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 9)
		{
			mCharacterID = reader.ReadUInt32();
		}
		mAnimation = null;
		if (mConstructionDef.Animation.Length > 0)
		{
			mAnimation = new Animation(mConstructionDef.Animation);
		}
		mDamageTaken = 0f;
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 13)
		{
			if (GnomanEmpire.Instance.LoadingSaveVersion < 47)
			{
				num = reader.ReadInt32();
				float[] array = ((num <= 0) ? null : new float[num]);
				for (int i = 0; i < num; i++)
				{
					array[i] = reader.ReadSingle();
				}
			}
			else
			{
				mDamageTaken = reader.ReadSingle();
			}
		}
		entMan.AddToSerializationFinishedCallback(this);
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		bool flag = false;
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		foreach (uint mComponentID in mComponentIDs)
		{
			if (!(entityManager.Entity(mComponentID) is Item item))
			{
				flag = true;
				continue;
			}
			if (GnomanEmpire.Instance.LoadingSaveVersion < 43)
			{
				item.Parent = this;
			}
			if (GnomanEmpire.Instance.LoadingSaveVersion < 57)
			{
				item.Abandon();
			}
			mComponents.Add(item);
		}
		mComponentIDs = null;
		mOwnedBy = entityManager.Entity(mOwnedByID) as Character;
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 9 && mCharacterID != uint.MaxValue)
		{
			mCharacter = entityManager.Entity(mCharacterID) as Character;
			if (mCharacter == null || mCharacter.CurrentNeedGoal != this)
			{
				Abandon();
			}
		}
		mCharacterID = uint.MaxValue;
		if (flag)
		{
			Deconstruct();
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mConstructionID);
		writer.Write(mComponents.Count);
		foreach (Item mComponent in mComponents)
		{
			writer.Write(mComponent.ID);
		}
		if (mOwnedBy == null)
		{
			writer.Write(uint.MaxValue);
		}
		else
		{
			writer.Write(mOwnedBy.ID);
		}
		writer.Write((int)mOrientation);
		if (mCharacter == null)
		{
			writer.Write(uint.MaxValue);
		}
		else
		{
			writer.Write(mCharacter.ID);
		}
		writer.Write(mDamageTaken);
	}

	public override int TypeID()
	{
		return 5;
	}

	public override string Name()
	{
		return Name(mConstructionID, MaterialID, this);
	}

	public static string Name(string constructionID, string materialID, Construction construction = null)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		ConstructionDef constructionDef = gameDefs.ConstructionDef(constructionID);
		MaterialProperty materialProperty = gameDefs.MaterialDef(materialID);
		StringBuilder stringBuilder = new StringBuilder();
		if (constructionDef.Prefix != null)
		{
			stringBuilder.AppendFormat("{0} ", constructionDef.Prefix);
		}
		if (construction != null && construction.mComponents.Count > 0)
		{
			stringBuilder.Append(construction.mComponents[0].MaterialName());
		}
		else
		{
			stringBuilder.Append(materialProperty.Name);
		}
		if (constructionDef.Name != null)
		{
			stringBuilder.AppendFormat(" {0}", constructionDef.Name);
		}
		return stringBuilder.ToString();
	}

	public static string GroupName(string constructionID)
	{
		ConstructionDef constructionDef = GnomanEmpire.Instance.GameDefs.ConstructionDef(constructionID);
		StringBuilder stringBuilder = new StringBuilder();
		if (constructionDef.Prefix != null)
		{
			stringBuilder.AppendFormat("{0} ", constructionDef.Prefix);
		}
		if (constructionDef.GroupName != null)
		{
			stringBuilder.AppendFormat("{0}", constructionDef.GroupName);
		}
		else if (constructionDef.Name != null)
		{
			stringBuilder.AppendFormat("{0}", constructionDef.Name);
		}
		return stringBuilder.ToString();
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Map map = GnomanEmpire.Instance.Map;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		float lightLevel = Cell().LightLevel;
		Color color = GameEntity.Darken(SpriteDef.NoTintColor, lightLevel);
		Vector2 pos = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(Position);
		SpriteDesc[] array = mConstructionDef.SpriteIDs;
		if (mAnimation != null)
		{
			array = mAnimation.TileDescs();
		}
		SpriteDesc[] array2 = array;
		foreach (SpriteDesc spriteDesc in array2)
		{
			string text = MaterialAtIndex(spriteDesc.MaterialIndex);
			string text2 = spriteDesc.GetSpriteID(text);
			if (mConstructionDef.Rotates)
			{
				text2 += GnomanEmpire.Instance.Camera.RotationSpriteSuffix(Orientation);
			}
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(text2), pos, (spriteDesc.MaterialIndex == -1) ? color : gameDefs.MaterialDef(text).ConvertColor(lightLevel));
		}
		base.Draw(spriteBatch, position);
	}

	protected virtual string MaterialAtIndex(int index)
	{
		if (index < 0)
		{
			return MaterialID;
		}
		if (index >= mComponents.Count)
		{
			if (mComponents.Count == 1)
			{
				return MaterialAtIndex(mComponents[0].History.Components, index);
			}
			return MaterialID;
		}
		return MaterialAtIndex(mComponents, index);
	}

	protected virtual string MaterialAtIndex(List<Item> components, int index)
	{
		if (index < 0)
		{
			return MaterialID;
		}
		if (index == 0)
		{
			return components[index].MaterialID;
		}
		if (index >= components.Count)
		{
			return components[components.Count - 1].MaterialID;
		}
		int i = 0;
		for (int j = 0; j < index; j++)
		{
			for (i++; i < components.Count && components[i].ItemID == components[i - 1].ItemID; i++)
			{
			}
		}
		return components[i].MaterialID;
	}

	public override void OnSpawn()
	{
		if (mAnimation != null)
		{
			GnomanEmpire.Instance.EntityManager.AddToUpdateList(this);
		}
		MapCell mapCell = Cell();
		mapCell.SetInWall(this);
		if (mProperties.HasFlag(ConstructionProperty.BlocksMovement))
		{
			GnomanEmpire.Instance.Map.NavGraph.RemoveTile(Position);
			if (mapCell.Liquid != null)
			{
				GnomanEmpire.Instance.EntityManager.DeleteEntity(mapCell.Liquid);
			}
		}
		if (mapCell.Designation is Room)
		{
			Room room = mapCell.Designation as Room;
			room.AddFurniture(this);
		}
		GnomanEmpire.Instance.Fortress.TrackConstruction(this);
	}

	public override void OnDelete()
	{
		MapCell mapCell = Cell();
		if (mapCell.Designation is Room)
		{
			Room room = mapCell.Designation as Room;
			room.RemoveFurniture(this);
		}
		GnomanEmpire.Instance.Fortress.StopTrackingConstruction(this);
	}

	public override void PrepareForDeletion(bool cleanUp = false)
	{
		MapCell mapCell = Cell();
		if (mapCell.EmbeddedWall == this)
		{
			mapCell.SetInWall(null);
			if (!cleanUp && mProperties.HasFlag(ConstructionProperty.BlocksMovement))
			{
				Map map = GnomanEmpire.Instance.Map;
				map.NavGraph.AddTile(Position);
				map.NotifyAdjacentOfRemovedWall(Position);
			}
		}
	}

	public override void Update(float dt)
	{
		base.Update(dt);
		if (mAnimation != null)
		{
			mAnimation.Update(dt);
		}
	}

	public virtual void Deconstruct()
	{
		Deconstruct(Position);
	}

	public virtual void Deconstruct(Vector3 componentPos, bool deleteImmediate = false)
	{
		if (!IsValid())
		{
			return;
		}
		if (Claimed)
		{
			if (ClaimedBy.CurrentNeedGoal == this)
			{
				ClaimedBy.CurrentNeedGoal = null;
			}
			else
			{
				ClaimedBy.Abandon();
			}
		}
		if (deleteImmediate)
		{
			GnomanEmpire.Instance.EntityManager.DeleteEntityImmediate(this);
		}
		else
		{
			GnomanEmpire.Instance.EntityManager.DeleteEntity(this);
		}
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		foreach (Item mComponent in mComponents)
		{
			mComponent.Parent = null;
			mComponent.MoveTo(componentPos);
			fortress.AddItem(mComponent);
		}
		MapCell cell = Cell();
		Map map = GnomanEmpire.Instance.Map;
		int col = (int)Position.X;
		int row = (int)Position.Y;
		int level = (int)Position.Z;
		int num = 12;
		for (int i = 0; i <= num; i++)
		{
			TileSet.TileSection tileSection = (TileSet.TileSection)i;
			map.GetCell(level, row, col, tileSection)?.OnWallRemoved(cell);
		}
	}

	public virtual uint Value()
	{
		float num = 0f;
		foreach (Item mComponent in mComponents)
		{
			num += (float)mComponent.Value();
		}
		return (uint)(num * GnomanEmpire.Instance.GameDefs.ConstructionDef(mConstructionID).Value + 0.5f);
	}

	public override void ShowDetailsUI()
	{
#if ANDROID
		if (Game.GUI.Mobile.MobileUI.Instance?.OpenObjectDetail(this) == true) return;
#endif
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ViewConstructionUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	public override float EffectAmount(ItemEffectType effectType)
	{
		return mConstructionDef.EffectAmount(effectType) * ItemDef.EffectModifier(Quality);
	}

	public void SetOwner(Character owner)
	{
		mOwnedBy = owner;
	}

	public virtual void Claim(Character owner)
	{
		mCharacter = owner;
	}

	public virtual void Abandon()
	{
		mCharacter = null;
	}

	public virtual void Damage(Attack attack, ref List<string> hitEffects)
	{
		if (mConstructionDef.Destructible)
		{
			GnomanEmpire.Instance.AudioManager.FireSFXEvent3D(BuildHitSFXEventString(attack), Position);
			DamageConstruction(attack, 0, ref hitEffects);
		}
	}

	private string BuildHitSFXEventString(Attack attack)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(attack.Damages[0].mType.ToString().ToUpper());
		stringBuilder.Append("_");
		stringBuilder.Append(GnomanEmpire.Instance.GameDefs.MaterialDef(MaterialID).Type.ToString().ToUpper());
		return stringBuilder.ToString();
	}

	protected virtual void DamageConstruction(Attack attack, int damageTypeIndex, ref List<string> hitEffects)
	{
		DamageType mType = attack.Damages[damageTypeIndex].mType;
		int num = (int)mType;
		float mDamage = attack.Damages[damageTypeIndex].mDamage;
		MaterialProperty materialProperty = GnomanEmpire.Instance.GameDefs.MaterialDef(MaterialID);
		DamageProperty damageProperty = materialProperty.DamageProperties[num];
		float num2 = materialProperty.Sustains * mConstructionDef.Thickness * EquipmentQualityModifier();
		if (mDamageTaken >= num2)
		{
			return;
		}
		if (mDamage >= damageProperty.Blocks)
		{
			float num3 = mDamage - damageProperty.Blocks;
			float num4 = num3 * damageProperty.PercentReceived;
			mDamageTaken += num4;
			if (num4 >= damageProperty.Break)
			{
				mDamageTaken = num2 + num4;
			}
			if (mDamageTaken >= num2)
			{
				hitEffects.Add($"{AttackDef.DestroyString(attack.Damages[damageTypeIndex].mType)} the {Name()}");
				attack.Damages[damageTypeIndex].mDamage = mDamageTaken - num2;
				Deconstruct();
				return;
			}
			hitEffects.Add($"{AttackDef.DamageString(attack.Damages[damageTypeIndex].mType)} the {Name()}");
			if (++damageTypeIndex < attack.Damages.Count)
			{
				DamageConstruction(attack, damageTypeIndex, ref hitEffects);
			}
		}
		else if (++damageTypeIndex < attack.Damages.Count)
		{
			DamageConstruction(attack, damageTypeIndex, ref hitEffects);
		}
	}

	protected float EquipmentQualityModifier()
	{
		return Quality switch
		{
			ItemQuality.Poor => 0.9f, 
			ItemQuality.Fine => 1.1f, 
			ItemQuality.Superior => 1.2f, 
			ItemQuality.Masterful => 1.4f, 
			ItemQuality.Legendary => 1.8f, 
			_ => 1f, 
		};
	}
}
