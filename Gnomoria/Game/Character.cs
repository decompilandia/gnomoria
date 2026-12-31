using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Game.BehaviorTree;
using Game.Behaviors;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class Character : GameEntity
{
	private string mRaceID;

	private CharacterHistory mHistory;

	private Mind mMind;

	private Body mBody;

	private List<Item> mPossessions;

	private List<uint> mPossessionIDs;

	private List<PersonalQuarters> mBedrooms;

	private Squad mSquad;

	private Pasture mPasture;

	private Node<Character> mRootBehavior;

	private BehaviorType mBehaviorType;

	private Pathfinder mPathfinder;

	private float mMoveTime;

	private float mLavaTimer;

	private Vector3 mStartingFallPosition;

	private Character mCurrentTarget;

	private CharacterHistory mLastAttacker;

	private uint mLastAttackerID;

	private Vector3 mLastEnemyLocation;

	private bool mTrackEnemy;

	private bool mHasBeenSpotted;

	private float mRecentlyRanTimer;

	private float mNoJobsFoundTimer;

	private float mCastLightTimer;

	private List<CombatMessage> mCombatLog;

	private Dictionary<MapCell, float> mVisibleCells;

	private static List<Character> mDrawStatusList = new List<Character>();

	private GameEntity mCurrentNeedGoal;

	private uint mNeedGoalID;

	private Character mClaimedBy;

	private uint mClaimedByID;

	private Job mJob;

	private int mJobIndex;

	protected Random mRand = new Random(GnomanEmpire.Instance.Rand.Next());

	private SpriteEffects mSpriteEffect;

	private List<Workshop> mWorkshops;

	private readonly List<HealthStatusAilment> mBodyStatusSnapshot = new List<HealthStatusAilment>();

	private readonly List<JobType> mJobTypeBuffer = new List<JobType>(20);

	private readonly List<Job> mJobGroupBuffer = new List<Job>();

	private JobCandidate[] mJobCandidates = new JobCandidate[16];

	private int mJobCandidateCount;

	private struct JobCandidate
	{
		public Job Job;

		public float Distance;

		public int Sequence;
	}

	private static readonly JobType[] MiningJobTypes = new JobType[8]
	{
		JobType.Mine,
		JobType.MineStairsUp,
		JobType.MineRampUp,
		JobType.DigHole,
		JobType.DigRampDown,
		JobType.DigStairsDown,
		JobType.RemoveFloor,
		JobType.RemoveRamp
	};

	private static readonly JobType[] AgricultureJobTypes = new JobType[4]
	{
		JobType.FellTree,
		JobType.CutClipping,
		JobType.PlantTree,
		JobType.Forage
	};

	private static readonly JobType[] BuildJobTypes = new JobType[18]
	{
		JobType.BuildWall,
		JobType.BuildFloor,
		JobType.BuildStairsUp,
		JobType.BuildFloorStairsUp,
		JobType.BuildStairsDown,
		JobType.BuildScaffolding,
		JobType.BuildRampUp,
		JobType.BuildRampDown,
		JobType.BuildDoor,
		JobType.BuildWell,
		JobType.BuildConstruction,
		JobType.Deconstruct,
		JobType.BuildWorkshop,
		JobType.BuildMechanism,
		JobType.ReplaceWall,
		JobType.ReplaceFloor,
		JobType.FillHole,
		JobType.BuildTrough
	};

	private static readonly JobType[] MechanicJobTypes = new JobType[8]
	{
		JobType.TurnCrank,
		JobType.ToggleEngine,
		JobType.Refuel,
		JobType.RefuelAutomaton,
		JobType.RepairAutomaton,
		JobType.FlipLever,
		JobType.ReversePressurePlate,
		JobType.ResetTrap
	};

	private static readonly JobType[] AlarmJobTypes = new JobType[1] { JobType.SoundAlarm };

	public static bool DrawCharacterPaths = false;

	public static bool TeleportCharacters = false;

	public string RaceID => mRaceID;

	public RaceDef RaceDef
	{
		get
		{
			if (mHistory != null)
			{
				return mHistory.RaceDef;
			}
			return GnomanEmpire.Instance.GameDefs.RaceDef(RaceID);
		}
	}

	public RaceClassDef RaceClassDef => mHistory.RaceClassDef;

	public uint FactionID => History.FactionID;

	public CharacterHistory History
	{
		get
		{
			return mHistory;
		}
		set
		{
			mHistory = value;
		}
	}

	public Mind Mind
	{
		get
		{
			return mMind;
		}
		set
		{
			mMind = value;
		}
	}

	public Body Body => mBody;

	public List<Item> Possessions => mPossessions;

	public List<PersonalQuarters> Bedrooms => mBedrooms;

	public Squad Squad => mSquad;

	public Pasture Pasture => mPasture;

	public Node<Character> Behavior => mRootBehavior;

	public Pathfinder Pathfinder => mPathfinder;

	public Vector3 DesiredPosition => mPathfinder.EndPosition;

	public bool IsFalling => mStartingFallPosition != -Vector3.One;

	public Character CurrentTarget => mCurrentTarget;

	public Vector3 LastEnemyLocation => mLastEnemyLocation;

	public bool TrackEnemy
	{
		get
		{
			return mTrackEnemy;
		}
		set
		{
			mTrackEnemy = value;
		}
	}

	public bool HasBeenSpotted => mHasBeenSpotted;

	public virtual string[] TemplateMaterialIDs => History.TemplateMaterialIDs;

	public GameEntity CurrentNeedGoal
	{
		get
		{
			return mCurrentNeedGoal;
		}
		set
		{
			AbandonNeedGoal();
			mCurrentNeedGoal = value;
		}
	}

	public bool Claimed => mClaimedBy != null;

	public Character ClaimedBy => mClaimedBy;

	public Job Job => mJob;

	public Character(Vector3 position, string raceID, uint factionID)
		: base(position)
	{
		mRaceID = raceID;
		mHistory = new CharacterHistory(mRaceID, factionID);
		if (factionID == Faction.PlayerFactionID)
		{
			RaceDef raceDef = GnomanEmpire.Instance.GameDefs.RaceDef(mRaceID);
			mHistory.SetName(GnomanEmpire.Instance.GameDefs.LanguageSettings.RandomPersonName(raceDef.LanguageID, mHistory.Gender));
		}
		mMind = new Mind(this);
		mBody = new Body(this);
		mPossessions = new List<Item>();
		mBedrooms = new List<PersonalQuarters>();
		mWorkshops = new List<Workshop>();
		mSquad = null;
		mPasture = null;
		mRootBehavior = null;
		mBehaviorType = BehaviorType.None;
		mPathfinder = new Pathfinder();
		mMoveTime = 0f;
		mLavaTimer = 0f;
		mStartingFallPosition = -Vector3.One;
		mCurrentTarget = null;
		mLastAttacker = null;
		mTrackEnemy = false;
		mHasBeenSpotted = false;
		mRecentlyRanTimer = 0f;
		mNoJobsFoundTimer = 0f;
		mCastLightTimer = 0f;
		mCombatLog = null;
		mVisibleCells = new Dictionary<MapCell, float>();
		mClaimedBy = null;
		mJob = null;
		mJobIndex = -1;
		mSpriteEffect = SpriteEffects.None;
	}

	public Character(Vector3 position, RaceClassDef raceClassDef, uint factionID)
		: base(position)
	{
		mRaceID = raceClassDef.RaceID;
		mHistory = new CharacterHistory(mRaceID, factionID, raceClassDef);
		if (factionID == Faction.PlayerFactionID)
		{
			RaceDef raceDef = GnomanEmpire.Instance.GameDefs.RaceDef(mRaceID);
			mHistory.SetName(GnomanEmpire.Instance.GameDefs.LanguageSettings.RandomPersonName(raceDef.LanguageID, mHistory.Gender));
		}
		mMind = new Mind(this);
		mBody = new Body(this);
		mPossessions = new List<Item>();
		mBedrooms = new List<PersonalQuarters>();
		mWorkshops = new List<Workshop>();
		mSquad = null;
		mPasture = null;
		mRootBehavior = null;
		mBehaviorType = BehaviorType.None;
		mPathfinder = new Pathfinder();
		mMoveTime = 0f;
		mLavaTimer = 0f;
		mStartingFallPosition = -Vector3.One;
		mCurrentTarget = null;
		mLastAttacker = null;
		mTrackEnemy = false;
		mHasBeenSpotted = false;
		mRecentlyRanTimer = 0f;
		mNoJobsFoundTimer = 0f;
		mCastLightTimer = 0f;
		mCombatLog = null;
		mVisibleCells = new Dictionary<MapCell, float>();
		mClaimedBy = null;
		mJob = null;
		mJobIndex = -1;
		mSpriteEffect = SpriteEffects.None;
	}

	public Character(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion < 82)
		{
			mRaceID = AIDirector.ConvertRaceID(reader.ReadInt32());
		}
		else
		{
			mRaceID = reader.ReadString();
		}
		mMind = new Mind(reader);
		mBody = new Body(GnomanEmpire.Instance.GameDefs.RaceDef(mRaceID).BodyID, reader);
		int num = reader.ReadInt32();
		mPossessionIDs = new List<uint>(num);
		mPossessions = new List<Item>(num);
		for (int i = 0; i < num; i++)
		{
			mPossessionIDs.Add(reader.ReadUInt32());
		}
		mBedrooms = new List<PersonalQuarters>();
		mWorkshops = new List<Workshop>();
		mSquad = null;
		mPasture = null;
		SetBehavior((BehaviorType)reader.ReadInt32());
		mPathfinder = new Pathfinder();
		mPathfinder.SetPathingInfo(new Vector3(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32()), reader.ReadBoolean(), reader.ReadBoolean());
		mMoveTime = reader.ReadSingle();
		mLavaTimer = reader.ReadSingle();
		mStartingFallPosition = new Vector3(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
		mCurrentTarget = null;
		mLastAttacker = null;
		mLastAttackerID = reader.ReadUInt32();
		mLastEnemyLocation = new Vector3(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
		mTrackEnemy = reader.ReadBoolean();
		if (GnomanEmpire.Instance.LoadingSaveVersion < 4)
		{
			mHasBeenSpotted = true;
		}
		else
		{
			mHasBeenSpotted = reader.ReadBoolean();
		}
		mRecentlyRanTimer = 0f;
		mNoJobsFoundTimer = 0f;
		mCombatLog = null;
		mVisibleCells = new Dictionary<MapCell, float>();
		mCurrentNeedGoal = null;
		mNeedGoalID = reader.ReadUInt32();
		mClaimedByID = reader.ReadUInt32();
		mJob = null;
		mJobIndex = reader.ReadInt32();
		mSpriteEffect = SpriteEffects.None;
		entMan.AddToSerializationFinishedCallback(this);
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		mMind.OnSerializationComplete();
		mBody.OnSerializationComplete();
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		mLastAttacker = GnomanEmpire.Instance.Region.Fortress.HistoryManager.History(mLastAttackerID);
		mCombatLog = GnomanEmpire.Instance.World.NotificationManager.GetLastlog(mHistory);
		foreach (uint mPossessionID in mPossessionIDs)
		{
			mPossessions.Add(entityManager.Entity(mPossessionID) as Item);
		}
		if (mPathfinder.PathingFlag)
		{
			PathTo(mPathfinder.EndPosition, mPathfinder.Adjacent);
		}
		if (mNeedGoalID != uint.MaxValue)
		{
			mCurrentNeedGoal = entityManager.Entity(mNeedGoalID);
		}
		mNeedGoalID = uint.MaxValue;
		if (mClaimedByID != uint.MaxValue)
		{
			mClaimedBy = entityManager.Entity(mClaimedByID) as Character;
		}
		mClaimedByID = uint.MaxValue;
		if (mJobIndex > -1)
		{
			mJob = GnomanEmpire.Instance.Fortress.JobBoard.InProgressJobs[mJobIndex];
			if (mJob != null && mJob.ClaimedBy == null)
			{
				mJob.Claim(this);
			}
			if (GnomanEmpire.Instance.LoadingSaveVersion < 27)
			{
				Job job = mJob;
				mJob.Cancel();
				mJob = job;
				mJob.Claim(this);
			}
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 59 && mRaceID == GameLibrary.RaceID.Golem.ToString())
		{
			Faction faction = GnomanEmpire.Instance.World.AIDirector.Faction(FactionID);
			faction.ConvertCharacterToGolem(this);
			faction.RemoveMember(ID);
			GnomanEmpire.Instance.EntityManager.DeleteEntity(this);
			GnomanEmpire.Instance.World.Region.Fortress.HistoryManager.RemoveHistory(ID);
		}
	}

	public void UnlistedJobSerializationComplete(Job job)
	{
		mJob = job;
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mRaceID);
		mMind.Serialize(writer);
		mBody.Serialize(writer);
		writer.Write(mPossessions.Count);
		foreach (Item mPossession in mPossessions)
		{
			writer.Write(mPossession.ID);
		}
		writer.Write((int)mBehaviorType);
		writer.Write((int)mPathfinder.EndPosition.X);
		writer.Write((int)mPathfinder.EndPosition.Y);
		writer.Write((int)mPathfinder.EndPosition.Z);
		writer.Write(mPathfinder.Adjacent);
		writer.Write(mPathfinder.Pathing);
		writer.Write(mMoveTime);
		writer.Write(mLavaTimer);
		writer.Write((int)mStartingFallPosition.X);
		writer.Write((int)mStartingFallPosition.Y);
		writer.Write((int)mStartingFallPosition.Z);
		if (mLastAttacker == null)
		{
			writer.Write(uint.MaxValue);
		}
		else
		{
			writer.Write(mLastAttacker.CharacterID);
		}
		writer.Write((int)mLastEnemyLocation.X);
		writer.Write((int)mLastEnemyLocation.Y);
		writer.Write((int)mLastEnemyLocation.Z);
		writer.Write(mTrackEnemy);
		writer.Write(mHasBeenSpotted);
		if (mCurrentNeedGoal == null)
		{
			writer.Write(uint.MaxValue);
		}
		else
		{
			writer.Write(mCurrentNeedGoal.ID);
		}
		if (mClaimedBy == null)
		{
			writer.Write(uint.MaxValue);
		}
		else
		{
			writer.Write(mClaimedBy.ID);
		}
		int num = GnomanEmpire.Instance.Fortress.JobBoard.InProgressIndex(mJob);
		writer.Write(num);
		if (num == -1 && mJob != null)
		{
			GnomanEmpire.Instance.Fortress.JobBoard.SerializeUnlistedJob(mJob);
		}
	}

	public override int TypeID()
	{
		return 31;
	}

	public override string Name()
	{
		return mHistory.Name();
	}

	public void SetName(string name)
	{
		mHistory.SetName(name);
	}

	public bool HasUniqueName()
	{
		return mHistory.HasUniqueName();
	}

	public override void ShowDetailsUI()
	{
#if ANDROID
		if (Game.GUI.Mobile.MobileUI.Instance != null)
		{
			Game.GUI.Mobile.MobileUI.Instance.OpenCharacterActions(this);
			return;
		}
#endif
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ViewCharacterUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	public string Title()
	{
		return mMind.Title();
	}

	public string NameAndTitle()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(Name());
		string text = Title();
		if (text != null)
		{
			stringBuilder.AppendFormat(" {0}", text);
		}
		return stringBuilder.ToString();
	}

	public string FormattedCombatSkills()
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		StringBuilder stringBuilder = new StringBuilder();
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		List<string> combatSkills = gameDefs.CharacterSettings.CombatSkills;
		foreach (string item in combatSkills)
		{
			if (stringBuilder.Length != 0)
			{
				stringBuilder.Append("\n");
			}
			stringBuilder.AppendFormat("{0}: {1}", gameDefs.SkillDef(item).Name, mHistory.SkillLevel(item));
		}
		return stringBuilder.ToString();
	}

	public string FormattedProfessionSkills(Profession profession)
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		StringBuilder stringBuilder = new StringBuilder();
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		List<string> laborSkills = gameDefs.CharacterSettings.LaborSkills;
		foreach (string item in laborSkills)
		{
			if (profession.AllowedSkills.IsSkillAllowed(item))
			{
				if (stringBuilder.Length != 0)
				{
					stringBuilder.Append("\n");
				}
				stringBuilder.AppendFormat("{0}: {1}", gameDefs.SkillDef(item).Name, mHistory.SkillLevel(item));
			}
		}
		return stringBuilder.ToString();
	}

	public string FormattedTopSkills(int numSkills)
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		IOrderedEnumerable<string> orderedEnumerable = gameDefs.CharacterSettings.CombatSkills.OrderByDescending((string skill) => mHistory.SkillLevel(skill));
		foreach (string item in orderedEnumerable)
		{
			if (stringBuilder.Length != 0)
			{
				stringBuilder.Append("\n");
			}
			stringBuilder.AppendFormat("{0}: {1}", gameDefs.SkillDef(item).Name, mHistory.SkillLevel(item));
			if (++num >= numSkills)
			{
				break;
			}
		}
		return stringBuilder.ToString();
	}

	public override void MoveTo(Vector3 position, bool stopPathing = false)
	{
		Vector2 vector = GnomanEmpire.Instance.Camera.RotateMapVector(new Vector2(position.X - Position.X, position.Y - Position.Y));
		if (GnomanEmpire.Instance.Camera.Orientation == CameraOrientation.FrontRight || GnomanEmpire.Instance.Camera.Orientation == CameraOrientation.BackLeft)
		{
			if (vector.X >= 0f && vector.Y <= 0f)
			{
				mSpriteEffect = SpriteEffects.FlipHorizontally;
			}
			else if (vector.X <= 0f && vector.Y >= 0f)
			{
				mSpriteEffect = SpriteEffects.None;
			}
		}
		else if (vector.X >= 0f && vector.Y <= 0f)
		{
			mSpriteEffect = SpriteEffects.None;
		}
		else if (vector.X <= 0f && vector.Y >= 0f)
		{
			mSpriteEffect = SpriteEffects.FlipHorizontally;
		}
		Map map = GnomanEmpire.Instance.Map;
		if (map.InBounds(position))
		{
			if (mStartingFallPosition == -Vector3.One && !map.IsWalkable(position) && !Cell().HasFloor())
			{
				mStartingFallPosition = Position;
				mPathfinder.ClearPath();
				mMoveTime = 0f;
			}
			if (stopPathing)
			{
				mPathfinder.ClearPath();
				mMoveTime = 0f;
			}
			Cell().RemoveCharacter(this);
			Position = position;
			Cell().AddCharacter(this);
		}
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		Map map = GnomanEmpire.Instance.Map;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Vector2 pos = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(Position);
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		string baseSprite = mBody.BodyDef().BaseSprite;
		if (baseSprite != "SPRITEID_NONE")
		{
			float lightLevel = Cell().LightLevel;
			IOrderedEnumerable<BodySectionTiles> orderedEnumerable = from tile in mBody.GetTiles()
				orderby tile.DrawOrder descending
				select tile;
			foreach (BodySectionTiles item in orderedEnumerable)
			{
				item.Draw(spriteBatch, pos, lightLevel, mSpriteEffect, 0f);
			}
		}
		else
		{
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(mBody.GetRaceVisual().SpriteID), pos, GameEntity.Darken(mBody.SkinColor, Cell().LightLevel), mSpriteEffect);
		}
		foreach (Item heldItem in mBody.HeldItems)
		{
			ItemDef itemDef = gameDefs.ItemDef(heldItem.ItemID);
			if (itemDef.HeldSpriteIDs.Length == 0)
			{
				heldItem.Draw(spriteBatch, position, mSpriteEffect);
				continue;
			}
			Color color = gameDefs.MaterialDef(heldItem.MaterialID).ConvertColor(Cell().LightLevel);
			Color color2 = GameEntity.Darken(SpriteDef.NoTintColor, Cell().LightLevel);
			List<Item> list = mBody.HeldItemsInSlot(EquipmentType.RightHand);
			string text = "Right";
			if (!list.Contains(heldItem))
			{
				text = "Left";
			}
			if (heldItem.ItemDef.TwoHanded)
			{
				text = "";
			}
			SpriteDesc[] heldSpriteIDs = itemDef.HeldSpriteIDs;
			foreach (SpriteDesc spriteDesc in heldSpriteIDs)
			{
				Color color3 = color2;
				if (spriteDesc.MaterialIndex != -1)
				{
					color3 = gameDefs.MaterialDef(heldItem.History.MaterialAtIndex(spriteDesc.MaterialIndex)).ConvertColor(Cell().LightLevel);
				}
				entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID + text), pos, color3, mSpriteEffect);
			}
		}
		if (FactionID == Faction.PlayerFactionID || mBody.IsSleeping)
		{
			mDrawStatusList.Add(this);
		}
		base.Draw(spriteBatch, position);
	}

	public static void DrawStatusIcons(SpriteBatch spriteBatch)
	{
		Camera camera = GnomanEmpire.Instance.Camera;
		Map map = GnomanEmpire.Instance.Map;
		foreach (Character mDrawStatus in mDrawStatusList)
		{
			mDrawStatus.DrawStatusIcon(spriteBatch, camera.MapIndexToScreenCoords(mDrawStatus.Position));
		}
		mDrawStatusList.Clear();
	}

	private void DrawStatusIcon(SpriteBatch spriteBatch, Vector2 position)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		CharacterSettings characterSettings = GnomanEmpire.Instance.GameDefs.CharacterSettings;
		string text = "";
		if (mCurrentTarget != null && (!ShouldRunFromTarget() || WithinTargetRange()))
		{
			text = characterSettings.CombatSprite;
		}
		else if (mBody.IsSleeping)
		{
			text = characterSettings.SleepingSprite;
		}
		else if (mBody.IsDyingOfThirst)
		{
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(characterSettings.ThoughtBubbleSprite), position, GameEntity.Darken(SpriteDef.NoTintColor, Cell().LightLevel), SpriteEffects.None);
			text = characterSettings.DyingOfThirstSprite;
		}
		else if (mBody.IsStarving)
		{
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(characterSettings.ThoughtBubbleSprite), position, GameEntity.Darken(SpriteDef.NoTintColor, Cell().LightLevel), SpriteEffects.None);
			text = characterSettings.StarvingSprite;
		}
		else if (mBody.IsThirsty && mCurrentNeedGoal != null && mCurrentNeedGoal.EffectAmount(ItemEffectType.Drink) > 0f)
		{
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(characterSettings.ThoughtBubbleSprite), position, GameEntity.Darken(SpriteDef.NoTintColor, Cell().LightLevel), SpriteEffects.None);
			text = characterSettings.ThirstySprite;
		}
		else if (mBody.IsHungry && mCurrentNeedGoal != null && mCurrentNeedGoal.EffectAmount(ItemEffectType.Food) > 0f)
		{
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(characterSettings.ThoughtBubbleSprite), position, GameEntity.Darken(SpriteDef.NoTintColor, Cell().LightLevel), SpriteEffects.None);
			text = characterSettings.HungrySprite;
		}
		else if (mBody.IsTired && mCurrentNeedGoal != null && mCurrentNeedGoal.EffectAmount(ItemEffectType.Sleep) > 0f)
		{
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(characterSettings.ThoughtBubbleSprite), position, GameEntity.Darken(SpriteDef.NoTintColor, Cell().LightLevel), SpriteEffects.None);
			text = characterSettings.TiredSprite;
		}
		else if (this is Automaton)
		{
			Automaton automaton = this as Automaton;
			if (!automaton.IsPowered())
			{
				text = characterSettings.SleepingSprite;
			}
		}
		if (text != "")
		{
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(text), position, GameEntity.Darken(SpriteDef.NoTintColor, Cell().LightLevel), SpriteEffects.None);
		}
	}

	public string StatusText()
	{
		if (mBody.IsSleeping)
		{
			return "Sleeping";
		}
		if (mJob != null)
		{
			return "";
		}
		if (mCurrentTarget != null && (mSquad == null || !mSquad.Members.Contains(mCurrentTarget)))
		{
			return "In Combat";
		}
		if (mBody.IsThirsty && NeedsOrCarryingItemWithEffect(ItemEffectType.Drink))
		{
			return "Drinking";
		}
		if (mBody.IsHungry && NeedsOrCarryingItemWithEffect(ItemEffectType.Food))
		{
			return "Eating";
		}
		if (mBody.IsTired && mCurrentNeedGoal != null && mCurrentNeedGoal.EffectAmount(ItemEffectType.Sleep) > 0f)
		{
			return "Going to Sleep";
		}
		if (mSquad != null && mSquad.Station != null)
		{
			switch (mSquad.Station.Type)
			{
			case MilitaryStationType.GuardArea:
				return "Guarding Area";
			case MilitaryStationType.PatrolRoute:
				return "Patrolling Route";
			case MilitaryStationType.TrainingStation:
				return "Training";
			}
		}
		else if (this is Automaton)
		{
			Automaton automaton = this as Automaton;
			if (!automaton.IsPowered())
			{
				return "Out of Fuel";
			}
		}
		return "Idle";
	}

	public override void Update(float dt)
	{
		if (!Perf.Enabled)
		{
			UpdateCore(dt);
			return;
		}
		long t = Perf.Now();
		long a = Perf.Alloc();
		UpdateCore(dt);
		Perf.sCharUpdate += Perf.Now() - t;
		Perf.sCharAlloc += Perf.Alloc() - a;
		Perf.cCharUpdates++;
	}

	private void UpdateCore(float dt)
	{
		if (mBody.IsDead)
		{
			return;
		}
		if (base.IsOffMap)
		{
			UpdateOffMap(dt);
			return;
		}
		Map map = GnomanEmpire.Instance.Map;
		if (UpdateBody(dt))
		{
			return;
		}
		mMind.Update(dt);
		CheckSurroundings(dt);
		TakeLavaDamage(dt);
		SquadPosition squadPosition = SquadPosition();
		if (squadPosition != null && squadPosition.Update(dt) && squadPosition.Perk == SquadPositionPerk.Taunt)
		{
			TauntNearbyEnemies();
		}
		if (mRootBehavior != null)
		{
			mRootBehavior.Execute(this, dt);
		}
		if (base.IsOffMap)
		{
			return;
		}
		mRecentlyRanTimer -= dt;
		if (mNoJobsFoundTimer > 0f)
		{
			mNoJobsFoundTimer -= dt;
		}
		if (mStartingFallPosition != -Vector3.One)
		{
			mMoveTime += 20f * dt;
			int fallGuard = 0;
			while (mMoveTime > 1f)
			{
				if (++fallGuard > 256)
				{
					FreezeWatchdog.BoundHit("Character.UpdateCore.fall", fallGuard, "z=" + Position.Z);
					mMoveTime = 0f;
					break;
				}
				mMoveTime -= 1f;
				MoveTo(new Vector3(Position.X, Position.Y, Position.Z + 1f));
				if (map.IsWalkable(Position) || Cell().HasFloor())
				{
					LandedOnGround();
					break;
				}
			}
			return;
		}
		if (!map.IsWalkable(Position) && !Cell().HasFloor())
		{
			mStartingFallPosition = Position;
			mPathfinder.ClearPath();
			mMoveTime = 0f;
		}
		if (mPathfinder.Pathing)
		{
			float num = mBody.MoveSpeed() * FormationMoveSpeedBonus();
			if (mJob != null && mJob.RequiredCharacter != null && (Position - mJob.RequiredCharacter.Position).LengthSquared() <= 2f)
			{
				if (mJob.RequiredCharacter.Body == null || mJob.RequiredCharacter.Body.IsDead)
				{
					CancelJob();
				}
				else
				{
					num = Math.Min(num, mJob.RequiredCharacter.Body.MoveSpeed());
				}
			}
			mMoveTime += num * dt;
			int moveGuard = 0;
			while (mPathfinder.Pathing && (mMoveTime > 1f || TeleportCharacters))
			{
				if (++moveGuard > 250000)
				{
					FreezeWatchdog.BoundHit("Character.UpdateCore.move", moveGuard, "moveTime=" + mMoveTime + " teleport=" + TeleportCharacters);
					mMoveTime = 0f;
					break;
				}
				mCastLightTimer = 0f;
				mMoveTime -= 1f;
				Vector3 vector = mPathfinder.NextPos();
				MapCell cell = GnomanEmpire.Instance.Map.GetCell(vector);
				if (map.IsWalkable(vector) || (mJob != null && cell.ProposedJob == mJob))
				{
					Faction faction = GnomanEmpire.Instance.World.AIDirector.Faction(FactionID);
					if (faction != null && faction.IsHostile(Faction.PlayerFactionID) && cell.EmbeddedWall is Door)
					{
						mMoveTime = 0f;
						AttackConstruction(cell.EmbeddedWall as Door);
						break;
					}
					if (ShouldStopRunning())
					{
						mPathfinder.ClearPath();
						mMoveTime = 0f;
						break;
					}
					if (mPathfinder.Pathing)
					{
						if (mJob != null && mJob.RequiredCharacter != null && (Position - mJob.RequiredCharacter.Position).LengthSquared() <= 2f)
						{
							mJob.RequiredCharacter.MoveTo(Position, stopPathing: true);
						}
						MoveTo(vector);
						if (!mPathfinder.StepPath())
						{
							mMoveTime = 0f;
							mPathfinder.ClearPath();
						}
					}
				}
				else if (mJob != null && !mJob.PathTo(this))
				{
					CancelJob();
					mMoveTime = 0f;
				}
				else
				{
					mPathfinder.ClearPath();
				}
			}
		}
		base.Update(dt);
	}

	public override void OnSpawn()
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		entityManager.AddToUpdateList(this);
		Cell().AddCharacter(this);
		GnomanEmpire.Instance.World.AIDirector.Faction(FactionID)?.AddMember(this);
		HistoryManager historyManager = GnomanEmpire.Instance.Fortress.HistoryManager;
		historyManager.AddHistory(ID, mHistory);
	}

	public override void OnDelete()
	{
		ClearVisibleList();
		mCurrentTarget = null;
		mLastAttacker = null;
		AbandonNeedGoal();
		LeaveSquad();
		LeavePasture();
		int homeGuard = 0;
		while (mBedrooms.Count > 0)
		{
			if (++homeGuard > 4096)
			{
				FreezeWatchdog.BoundHit("Character.OnDelete.bedrooms", homeGuard, "remaining=" + mBedrooms.Count);
				mBedrooms.Clear();
				break;
			}
			PersonalQuarters bedroom = mBedrooms[0];
			bedroom.SetOwner(null);
			if (mBedrooms.Count > 0 && mBedrooms[0] == bedroom)
			{
				mBedrooms.RemoveAt(0);
			}
		}
		homeGuard = 0;
		while (mWorkshops.Count > 0)
		{
			if (++homeGuard > 4096)
			{
				FreezeWatchdog.BoundHit("Character.OnDelete.workshops", homeGuard, "remaining=" + mWorkshops.Count);
				mWorkshops.Clear();
				break;
			}
			Workshop workshop = mWorkshops[0];
			workshop.SetWorker(null);
			if (mWorkshops.Count > 0 && mWorkshops[0] == workshop)
			{
				mWorkshops.RemoveAt(0);
			}
		}
		if (mJob != null)
		{
			CancelJob();
		}
		List<Item> list = mBody.DropItems();
		foreach (Item item in list)
		{
			ActuallyDrop(item);
		}
		mBody.OnDelete();
		mBody = null;
		mMind.OnDelete();
		mMind = null;
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		entityManager.RemoveFromUpdateList(this);
		Cell().RemoveCharacter(this);
	}

	private bool UpdateBody(float dt)
	{
		if (!Perf.Enabled)
		{
			return UpdateBodyCore(dt);
		}
		long t = Perf.Now();
		long a = Perf.Alloc();
		bool result = UpdateBodyCore(dt);
		Perf.sUpdateBody += Perf.Now() - t;
		Perf.sUpdateBodyAlloc += Perf.Alloc() - a;
		Perf.cUpdateBody++;
		return result;
	}

	private string StatusDisplayName()
	{
		return HasUniqueName() ? Name() : "The " + Name();
	}

	private bool UpdateBodyCore(float dt)
	{
		List<HealthStatusAilment> list = mBodyStatusSnapshot;
		list.Clear();
		foreach (HealthStatusAilment key in mBody.StatusEffects.Keys)
		{
			list.Add(key);
		}
		string statusName = null;
		if (mBody.Update(dt))
		{
			statusName = StatusDisplayName();
			NotificationManager notificationManager = GnomanEmpire.Instance.World.NotificationManager;
			if (mBody.BloodLevel < 0f)
			{
				string text = $"{statusName} has bled to death.";
				notificationManager.AddNotification(text, Position);
				if (mCombatLog == null)
				{
					mCombatLog = GnomanEmpire.Instance.World.NotificationManager.GetLastlog(mHistory);
					if (mCombatLog == null)
					{
						mCombatLog = GnomanEmpire.Instance.World.NotificationManager.GetCombatLog(mHistory, (mCurrentTarget == null) ? null : mCurrentTarget.History);
					}
				}
				mCombatLog.Add(new CombatMessage(CombatMessageType.Death, text));
				if (mLastAttacker != null)
				{
					mLastAttacker.Killed(this);
				}
			}
			if (mBody.HungerLevel < 0f)
			{
				string text = $"{statusName} has starved to death.";
				notificationManager.AddNotification(text, Position);
				if (mCurrentTarget != null && mCombatLog != null)
				{
					mCombatLog.Add(new CombatMessage(CombatMessageType.Death, text));
				}
			}
			if (mBody.ThirstLevel < 0f)
			{
				string text = $"{statusName} has died of thirst.";
				notificationManager.AddNotification(text, Position);
				if (mCurrentTarget != null && mCombatLog != null)
				{
					mCombatLog.Add(new CombatMessage(CombatMessageType.Death, text));
				}
			}
			if (mBody.LungCapacity < 0f)
			{
				string text = $"{statusName} has drowned.";
				notificationManager.AddNotification(text, Position);
				if (mCurrentTarget != null && mCombatLog != null)
				{
					mCombatLog.Add(new CombatMessage(CombatMessageType.Death, text));
				}
			}
			Killed();
			return true;
		}
		if (mCombatLog == null && list.Count > 0)
		{
			mCombatLog = GnomanEmpire.Instance.World.NotificationManager.GetLastlog(mHistory);
			if (mCombatLog == null)
			{
				mCombatLog = GnomanEmpire.Instance.World.NotificationManager.GetCombatLog(mHistory, (mCurrentTarget == null) ? null : mCurrentTarget.History);
			}
		}
		Dictionary<HealthStatusAilment, HealthStatusEffect> statusEffects = mBody.StatusEffects;
		foreach (HealthStatusAilment item in list)
		{
			if (statusEffects.ContainsKey(item))
			{
				continue;
			}
			statusName ??= StatusDisplayName();
			switch (item)
			{
			case HealthStatusAilment.Unconcious:
				mCombatLog.Add(new CombatMessage(CombatMessageType.Status, $"{statusName} regains conciousness."));
				break;
			case HealthStatusAilment.Dazed:
				mCombatLog.Add(new CombatMessage(CombatMessageType.Status, $"{statusName} is no longer dazed."));
				break;
			case HealthStatusAilment.Faint:
				if (this is Automaton)
				{
					mCombatLog.Add(new CombatMessage(CombatMessageType.Status, $"{statusName} is regaining power."));
				}
				else
				{
					mCombatLog.Add(new CombatMessage(CombatMessageType.Status, $"{statusName} is no longer faint."));
				}
				break;
			case HealthStatusAilment.Winded:
				mCombatLog.Add(new CombatMessage(CombatMessageType.Status, $"{statusName} catches {History.PossessivePronoun()} breath."));
				break;
			case HealthStatusAilment.Dizzy:
				mCombatLog.Add(new CombatMessage(CombatMessageType.Status, $"{statusName} is no longer dizzy."));
				break;
			case HealthStatusAilment.FallenOver:
				mCombatLog.Add(new CombatMessage(CombatMessageType.Status, $"{statusName} gets up."));
				break;
			case HealthStatusAilment.Blind:
				mCombatLog.Add(new CombatMessage(CombatMessageType.Status, $"{statusName} can see again."));
				break;
			}
		}
		return false;
	}

	private void UpdateOffMap(float dt)
	{
		if (mJob != null && ProgressJob(dt))
		{
			CompleteJob();
		}
	}

	public void SetBehavior(BehaviorType type)
	{
		mBehaviorType = type;
		mRootBehavior = null;
		switch (mBehaviorType)
		{
		case BehaviorType.PlayerCharacter:
			mRootBehavior = new PlayerCharacterBehavior();
			break;
		case BehaviorType.GenericCharacter:
		{
			RaceDef raceDef = GnomanEmpire.Instance.GameDefs.RaceDef(RaceID);
			if (raceDef.Livestock)
			{
				mRootBehavior = new LivestockBehavior();
			}
			else if (this is Merchant)
			{
				mRootBehavior = new MerchantBehavior();
			}
			else
			{
				mRootBehavior = new CharacterBehavior();
			}
			break;
		}
		case BehaviorType.WildAnimal:
			mRootBehavior = new WildAnimalBehavior();
			break;
		case BehaviorType.Beetle:
			mRootBehavior = new BeetleBehavior();
			break;
		case BehaviorType.MantScout:
			mRootBehavior = new MantScoutBehavior();
			break;
		case BehaviorType.MantWorker:
			mRootBehavior = new MantWorkerBehavior();
			break;
		case BehaviorType.Ambassador:
			mRootBehavior = new AmbassadorBehavior();
			break;
		case BehaviorType.GoblinRaider:
			mRootBehavior = new GoblinRaiderBehavior();
			break;
		case BehaviorType.GoblinSoldier:
			mRootBehavior = new GoblinSoldierBehavior();
			break;
		case BehaviorType.GoblinTunneler:
			mRootBehavior = new GoblinTunnelerBehavior();
			break;
		case BehaviorType.Automaton:
			mRootBehavior = new AutomatonBehavior();
			break;
		}
	}

	public bool CanReach(Vector3 position, bool adjacent)
	{
		return mPathfinder.CanReach(Position, position, adjacent);
	}

	public bool PathTo(Vector3 position, bool adjacent)
	{
		if (mPathfinder.FindNavPath(Position, position, adjacent))
		{
			MapCell cell = GnomanEmpire.Instance.Map.GetCell(Position);
			MapCell cell2 = GnomanEmpire.Instance.Map.GetCell(mPathfinder.EndPosition);
			if (!cell.WillSuffocate() && !cell.HasLava() && (cell2.WillSuffocate() || cell2.HasLava()))
			{
				mPathfinder.ClearPath();
				return false;
			}
			return true;
		}
		return false;
	}

	public bool FindDryLand()
	{
		return mPathfinder.FindDryLand(Position);
	}

	public bool ShouldRunFromTarget()
	{
		return ShouldRunFromTarget(mCurrentTarget);
	}

	public bool ShouldRunFromTarget(Character target)
	{
		if (target == null || target.mBody == null)
		{
			return mRecentlyRanTimer > 0f;
		}
		Military military = GnomanEmpire.Instance.Fortress.Military;
		if (!mTrackEnemy && !IsAttackTarget(target) && target != SquadLeaderTarget() && (target.Position - Position).Length() > (float)CombatSightRadius())
		{
			return true;
		}
		return IsAfraid(target);
	}

	public bool ShouldStopRunning()
	{
		return WithinTargetRange() && !ShouldMoveToMaxRange() && !IsRetreatingToHeal() && !IsRetreatingToEquip() && !IsRetreatingToRefillAmmo();
	}

	private int CombatSightRadius()
	{
		if (mSquad != null && mSquad.Formation != null && mSquad.Formation.AvoidEnemies)
		{
			return 2;
		}
		if (FactionID == Faction.PlayerFactionID && mSquad == null)
		{
			return 2;
		}
		return mHistory.RaceDef.CombatSightRadius;
	}

	private bool IsAfraid(Character target)
	{
		SquadPosition squadPosition = SquadPosition();
		if (squadPosition != null && squadPosition.Perk == SquadPositionPerk.WayOfTheGnome)
		{
			return false;
		}
		return 2f * (CombatValue() + mMind.CombatValue()) < target.CombatValue();
	}

	private bool IsAttackTarget(Character target)
	{
		if (mSquad == null || mSquad.Formation == null)
		{
			return false;
		}
		return mSquad.IsAttackTarget(target);
	}

	private Character SquadLeaderTarget()
	{
		SquadPosition squadPosition = SquadPosition();
		if (squadPosition != null && squadPosition.AttackSquadLeaderTarget && Squad.SquadLeader != this)
		{
			return Squad.SquadLeaderTarget();
		}
		return null;
	}

	public float CombatValue()
	{
		return ((RaceClassDef == null) ? 1f : RaceClassDef.BaseCombatValue) + mBody.CombatValue();
	}

	public bool RunAwayFromTarget()
	{
		if (mCurrentTarget == null)
		{
			if (WithinTargetRange())
			{
				return false;
			}
			if (mRecentlyRanTimer <= 0f)
			{
				return false;
			}
		}
		else
		{
			if (mRecentlyRanTimer <= 0f && IsAfraid(mCurrentTarget))
			{
				mMind.AdjustHappiness(-10f);
			}
			mRecentlyRanTimer = 5f;
		}
		if (mJob != null)
		{
			CancelJob();
		}
		Stairs stairs = Cell().GetStairs();
		if (stairs != null)
		{
			if (stairs.Position == Position)
			{
				return PathTo(Position + new Vector3(0f, 0f, -1f), adjacent: false);
			}
			return PathTo(Position + new Vector3(0f, 0f, 1f), adjacent: false);
		}
		Vector3 vector = ((mCurrentTarget == null) ? mLastEnemyLocation : mCurrentTarget.Position);
		Vector2 position = new Vector2(Position.X - vector.X, Position.Y - vector.Y);
		List<float> list = new List<float>();
		list.Add(0f);
		if (mRand.NextDouble() < 0.5)
		{
			list.Add((float)Math.PI / 4f);
			list.Add(-(float)Math.PI / 4f);
		}
		else
		{
			list.Add(-(float)Math.PI / 4f);
			list.Add((float)Math.PI / 4f);
		}
		if (mRand.NextDouble() < 0.5)
		{
			list.Add((float)Math.PI / 2f);
			list.Add(-(float)Math.PI / 2f);
		}
		else
		{
			list.Add(-(float)Math.PI / 2f);
			list.Add((float)Math.PI / 2f);
		}
		Ramp ramp = Cell().Ramp;
		Map map = GnomanEmpire.Instance.Map;
		foreach (float item in list)
		{
			float radians = item;
			Matrix matrix = Matrix.CreateRotationZ(radians);
			Vector2 value = Vector2.Transform(position, matrix);
			value.Normalize();
			value.X = (float)Math.Round(value.X);
			value.Y = (float)Math.Round(value.Y);
			if (ramp != null)
			{
				Vector3 vector2 = Position + new Vector3(value, -1f);
				if (map.IsWalkable(vector2))
				{
					return PathTo(vector2, adjacent: false);
				}
			}
			Vector3 vector3 = Position + new Vector3(value, 1f);
			MapCell cell = map.GetCell(vector3);
			if (cell != null && cell.HasRamp())
			{
				return PathTo(vector3, adjacent: false);
			}
			if (PathTo(Position + new Vector3(value, 0f), adjacent: false))
			{
				return true;
			}
		}
		return false;
	}

	public bool ShouldMoveToMaxRange()
	{
		SquadPosition squadPosition = SquadPosition();
		if (mCurrentTarget == null || squadPosition == null || !squadPosition.StayAtMaxRange)
		{
			return false;
		}
		if (mSquad != null && mSquad.Members.Contains(mCurrentTarget))
		{
			return false;
		}
		float num = (Position - mCurrentTarget.Position).LengthSquared();
		float num2 = mBody.MaxRange();
		if (num >= num2 - 2f)
		{
			return false;
		}
		return true;
	}

	public bool MoveToMaxRange()
	{
		Stairs stairs = Cell().GetStairs();
		if (stairs != null)
		{
			if (stairs.Position == Position)
			{
				return PathTo(Position + new Vector3(0f, 0f, -1f), adjacent: false);
			}
			return PathTo(Position + new Vector3(0f, 0f, 1f), adjacent: false);
		}
		Vector2 position = new Vector2(Position.X - mCurrentTarget.Position.X, Position.Y - mCurrentTarget.Position.Y);
		List<float> list = new List<float>();
		list.Add(0f);
		if (mRand.NextDouble() < 0.5)
		{
			list.Add((float)Math.PI / 4f);
			list.Add(-(float)Math.PI / 4f);
		}
		else
		{
			list.Add(-(float)Math.PI / 4f);
			list.Add((float)Math.PI / 4f);
		}
		if (mRand.NextDouble() < 0.5)
		{
			list.Add((float)Math.PI / 2f);
			list.Add(-(float)Math.PI / 2f);
		}
		else
		{
			list.Add(-(float)Math.PI / 2f);
			list.Add((float)Math.PI / 2f);
		}
		Ramp ramp = Cell().Ramp;
		Map map = GnomanEmpire.Instance.Map;
		float num = (Position - mCurrentTarget.Position).LengthSquared();
		float num2 = mBody.MaxRange();
		float num3 = 0f;
		foreach (float item in list)
		{
			float radians = item;
			Matrix matrix = Matrix.CreateRotationZ(radians);
			Vector2 value = Vector2.Transform(position, matrix);
			value.Normalize();
			value.X = (float)Math.Round(value.X);
			value.Y = (float)Math.Round(value.Y);
			if (ramp != null)
			{
				Vector3 vector = Position + new Vector3(value, -1f);
				num3 = (vector - mCurrentTarget.Position).LengthSquared();
				if (num3 <= num || num3 > num2)
				{
					continue;
				}
				if (map.IsWalkable(vector) && HasLOS(vector, mCurrentTarget.Position))
				{
					return PathTo(vector, adjacent: false);
				}
			}
			Vector3 vector2 = Position + new Vector3(value, 1f);
			num3 = (vector2 - mCurrentTarget.Position).LengthSquared();
			if (!(num3 <= num) && !(num3 > num2))
			{
				MapCell cell = map.GetCell(vector2);
				if (cell != null && cell.HasRamp() && HasLOS(vector2, mCurrentTarget.Position))
				{
					return PathTo(vector2, adjacent: false);
				}
				Vector3 vector3 = Position + new Vector3(value, 0f);
				num3 = (vector3 - mCurrentTarget.Position).LengthSquared();
				if (!(num3 <= num) && !(num3 > num2) && map.InBounds(vector3) && HasLOS(vector3, mCurrentTarget.Position) && PathTo(vector3, adjacent: false))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool IsRetreatingToHeal()
	{
		if (!mBody.IsBleeding)
		{
			return false;
		}
		SquadPosition squadPosition = SquadPosition();
		if (squadPosition == null || !squadPosition.RetreatWhenBleeding)
		{
			return false;
		}
		if (mCurrentNeedGoal == null || CurrentNeedGoal.EffectAmount(ItemEffectType.Heal) == 0f)
		{
			return false;
		}
		return true;
	}

	public bool IsRetreatingToEquip()
	{
		SquadPosition squadPosition = SquadPosition();
		if (squadPosition == null || !squadPosition.RetreatToEquip)
		{
			return false;
		}
		if (mCurrentNeedGoal == null)
		{
			return false;
		}
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		UniformSettings uniformSettings = GnomanEmpire.Instance.GameDefs.UniformSettings;
		if (!(mCurrentNeedGoal is Item item) || (!uniformSettings.IsArmor(item.ItemID) && !uniformSettings.IsWeapon(item.ItemID)))
		{
			return false;
		}
		return true;
	}

	public bool IsRetreatingToRefillAmmo()
	{
		SquadPosition squadPosition = SquadPosition();
		if (squadPosition == null || !squadPosition.RetreatToFillAmmo)
		{
			return false;
		}
		if (mCurrentNeedGoal == null)
		{
			return false;
		}
		if (!(mCurrentNeedGoal is Item item) || GnomanEmpire.Instance.GameDefs.ItemSettings.ItemIDToAmmoID(item.ItemID) == "AMMOID_NONE")
		{
			return false;
		}
		return true;
	}

	public bool AtEndPosition()
	{
		return mPathfinder.AtEndPosition(Position);
	}

	public bool AtJobSite()
	{
		if (mJob == null)
		{
			return false;
		}
		return mJob.AtSite(Position);
	}

	public void AddPersonalQuarters(PersonalQuarters bedroom)
	{
		if (!mBedrooms.Contains(bedroom))
		{
			mBedrooms.Add(bedroom);
		}
	}

	public void RemovePersonalQuarters(PersonalQuarters bedroom)
	{
		mBedrooms.Remove(bedroom);
	}

	public void AddWorkshop(Workshop workshop)
	{
		if (!mWorkshops.Contains(workshop))
		{
			mWorkshops.Add(workshop);
		}
	}

	public void RemoveWorkshop(Workshop workshop)
	{
		if (mWorkshops.Remove(workshop) && workshop.IsActiveJob(mJob))
		{
			CancelJob();
		}
	}

	public void AddPossession(Item item)
	{
		if (!mPossessions.Contains(item))
		{
			mPossessions.Add(item);
		}
	}

	public void RemovePossession(Item item)
	{
		mPossessions.Remove(item);
	}

	public bool HasItem(Item item)
	{
		return mBody.HasItem(item);
	}

	public bool PickupItem(Item item)
	{
		if (!mBody.PickupItem(item))
		{
			if (item.ClaimedBy == this)
			{
				item.Abandon();
			}
			return false;
		}
		PickingUpItem(item);
		return true;
	}

	public bool PickupItem(Item item, EquipmentType equipType)
	{
		if (!mBody.PickupItem(item, equipType))
		{
			if (item.ClaimedBy == this)
			{
				item.Abandon();
			}
			return false;
		}
		PickingUpItem(item);
		return true;
	}

	private void PickingUpItem(Item item)
	{
		if (item.Parent != null && item.Parent is StorageContainer storageContainer)
		{
			storageContainer.RemoveItem(item);
		}
		if (mCurrentNeedGoal == item)
		{
			mCurrentNeedGoal = null;
		}
		item.Claim(this);
		item.Cell().RemoveObject(item);
		item.Parent = this;
		item.InStockpile = false;
		if (item.Cell().Designation is Stockpile stockpile)
		{
			stockpile.RemoveItem(item);
		}
	}

	public bool DropItem(Item item)
	{
		if (mBody.DropItem(item))
		{
			ActuallyDrop(item);
			return true;
		}
		return false;
	}

	public bool DropItem(EquipmentType equipSlot)
	{
		List<Item> list = mBody.DropItem(equipSlot);
		foreach (Item item in list)
		{
			ActuallyDrop(item);
		}
		return list.Count > 0;
	}

	private void ActuallyDrop(Item item)
	{
		item.Abandon();
		item.Parent = null;
		item.MoveTo(Position);
		if (FactionID != Faction.PlayerFactionID && !GnomanEmpire.Instance.Fortress.StockManager.IsItemInStocks(item))
		{
			GnomanEmpire.Instance.Fortress.AddItem(item);
		}
	}

	public void FillAmmo(Item ammo)
	{
		if (ammo.Parent != null && ammo.Parent is StorageContainer storageContainer)
		{
			storageContainer.RemoveItem(ammo);
		}
		ItemSettings itemSettings = GnomanEmpire.Instance.GameDefs.ItemSettings;
		List<Item> list = Body.EquippedItemsInSlot(EquipmentType.Back);
		foreach (Item item in list)
		{
			if (itemSettings.IsAmmoContainer(item.ItemID))
			{
				StorageContainer storageContainer2 = item as StorageContainer;
				if (!storageContainer2.CanContain(ammo))
				{
					ammo.MoveTo(Position);
					return;
				}
				storageContainer2.AddItem(ammo);
				break;
			}
		}
		if (mCurrentNeedGoal == ammo)
		{
			mCurrentNeedGoal = null;
		}
		ammo.Claim(this);
		ammo.Cell().RemoveObject(ammo);
		ammo.InStockpile = false;
		if (ammo.Cell().Designation is Stockpile stockpile)
		{
			stockpile.RemoveItem(ammo);
		}
	}

	public void EquipItem(Item item)
	{
		if (mBody.CanEquip(item))
		{
			if (item.Parent != null && item.Parent is StorageContainer storageContainer)
			{
				storageContainer.RemoveItem(item);
			}
			mBody.Equip(item);
			if (mCurrentNeedGoal == item)
			{
				mCurrentNeedGoal = null;
			}
			item.Claim(this);
			item.Cell().RemoveObject(item);
			item.Parent = this;
			item.InStockpile = false;
			if (item.Cell().Designation is Stockpile stockpile)
			{
				stockpile.RemoveItem(item);
			}
		}
	}

	public void UnequipItem(Item item)
	{
		if (mBody.EquippedItems.Contains(item))
		{
			mBody.Unequip(item);
			ActuallyDrop(item);
		}
	}

	public void UnequipItem(EquipmentType equipType)
	{
		List<Item> list = mBody.Unequip(equipType);
		foreach (Item item in list)
		{
			ActuallyDrop(item);
		}
	}

	public void DropUnusableTools()
	{
		ItemSettings itemSettings = GnomanEmpire.Instance.GameDefs.ItemSettings;
		List<Item> list = new List<Item>();
		foreach (Item heldItem in mBody.HeldItems)
		{
			if (!itemSettings.IsTool(heldItem.ItemID))
			{
				continue;
			}
			List<string> list2 = itemSettings.ToolRelatedSkills(heldItem.ItemID);
			if (list2 == null)
			{
				list.Add(heldItem);
				continue;
			}
			bool flag = false;
			foreach (string item in list2)
			{
				if (mMind.IsSkillAllowed(item))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(heldItem);
			}
		}
		foreach (Item item2 in list)
		{
			DropItem(item2);
		}
	}

	public void JoinSquad(Squad squad)
	{
		mSquad = squad;
	}

	public void LeaveSquad()
	{
		if (mSquad != null)
		{
			mSquad.LeavingSquad(this);
			if (mJob is TrainOrder)
			{
				CancelJob();
			}
			if (!base.IsOffMap)
			{
				DropEverythingEquipped();
			}
			AbandonNeedGoal();
		}
		mSquad = null;
	}

	public void DropEverythingEquipped()
	{
		List<Item> list = mBody.UnequipAllAttached();
		foreach (Item item in list)
		{
			ActuallyDrop(item);
		}
	}

	public SquadPosition SquadPosition()
	{
		if (mSquad == null)
		{
			return null;
		}
		return mSquad.Position(this);
	}

	public void JoinPasture(Pasture pasture)
	{
		LeavePasture();
		pasture?.PastureAnimal(this);
		mPasture = pasture;
	}

	public void LeavePasture()
	{
		if (mPasture != null)
		{
			mPasture.UnpastureAnimal(this);
		}
		mPasture = null;
	}

	public bool FindJob()
	{
		if (!Perf.Enabled)
		{
			return FindJobCore();
		}
		long t = Perf.Now();
		long a = Perf.Alloc();
		bool result = FindJobCore();
		Perf.sFindJob += Perf.Now() - t;
		Perf.sFindJobAlloc += Perf.Alloc() - a;
		Perf.cFindJob++;
		return result;
	}

	private bool FindJobCore()
	{
		DropUnusableTools();
		if (mCurrentNeedGoal != null)
		{
			return false;
		}
		if (mRecentlyRanTimer > 0f)
		{
			return false;
		}
		if (mMind.IsUpset)
		{
			return false;
		}
		if (FindAlarmJob())
		{
			return true;
		}
		if ((bool)GnomanEmpire.Instance.Fortress.LockDown)
		{
			return false;
		}
		foreach (JobGroup item in mMind.Profession.JobGroupOrder)
		{
			if (FindJob(item))
			{
				return true;
			}
		}
		return false;
	}

	private bool FindJob(JobGroup jobGroup)
	{
		if (!Perf.Enabled)
		{
			return FindJobGroupCore(jobGroup);
		}
		long t = Perf.Now();
		bool result = FindJobGroupCore(jobGroup);
		Perf.sJobGroupTicks[(int)jobGroup] += Perf.Now() - t;
		Perf.cJobGroupCounts[(int)jobGroup]++;
		return result;
	}

	private bool FindJobGroupCore(JobGroup jobGroup)
	{
		switch (jobGroup)
		{
		case JobGroup.Mining:
			if (FindMiningJob())
			{
				return true;
			}
			break;
		case JobGroup.Agriculture:
			if (FindAgricultureJob())
			{
				return true;
			}
			break;
		case JobGroup.Build:
			if (FindBuildJob())
			{
				return true;
			}
			break;
		case JobGroup.Mechanic:
			if (FindMechanicJob())
			{
				return true;
			}
			break;
		case JobGroup.Hospital:
			if (FindHospitalJob())
			{
				return true;
			}
			break;
		case JobGroup.Workshop:
			if (FindWorkshopJob())
			{
				return true;
			}
			break;
		case JobGroup.Farm:
			if (FindFarmJob())
			{
				return true;
			}
			break;
		case JobGroup.Grove:
			if (FindGroveJob())
			{
				return true;
			}
			break;
		case JobGroup.Pasture:
			if (FindPastureJob())
			{
				return true;
			}
			break;
		case JobGroup.Tinker:
			if (FindTinkerJob())
			{
				return true;
			}
			break;
		case JobGroup.Hauling:
			if (FindHaulingJob())
			{
				return true;
			}
			break;
		}
		return false;
	}

	private List<JobType> GetJobTypeList(JobType[] jobTypeArray)
	{
		List<JobType> list = mJobTypeBuffer;
		list.Clear();
		foreach (JobType jobType in jobTypeArray)
		{
			if (mMind.AllowedToPerformJobType(jobType))
			{
				list.Add(jobType);
			}
		}
		return list;
	}

	private bool IsJobTypeAllowed(JobType jobType)
	{
		for (int i = 0; i < mJobTypeBuffer.Count; i++)
		{
			if (mJobTypeBuffer[i] == jobType)
			{
				return true;
			}
		}
		return false;
	}

	private void EnsureJobCandidateCapacity(int required)
	{
		if (mJobCandidates.Length < required)
		{
			int newSize = mJobCandidates.Length * 2;
			int growGuard = 0;
			while (newSize < required)
			{
				if (newSize <= 0 || ++growGuard > 30)
				{
					FreezeWatchdog.BoundHit("Character.EnsureJobCandidateCapacity", growGuard, "required=" + required);
					newSize = required;
					break;
				}
				newSize *= 2;
			}
			Array.Resize(ref mJobCandidates, newSize);
		}
	}

	private void AddJobCandidate(Job job)
	{
		int index = mJobCandidateCount;
		EnsureJobCandidateCapacity(index + 1);
		mJobCandidates[index] = new JobCandidate
		{
			Job = job,
			Distance = Map.DistanceSquaredWithBias(Position, job.Position),
			Sequence = index
		};
		mJobCandidateCount = index + 1;
	}

	private int CollectOpenJobCandidates()
	{
		mJobCandidateCount = 0;
		List<Job> jobs = GnomanEmpire.Instance.Fortress.JobBoard.Jobs;
		for (int i = 0; i < jobs.Count; i++)
		{
			Job job = jobs[i];
			if (IsJobTypeAllowed(job.Type))
			{
				AddJobCandidate(job);
			}
		}
		return mJobCandidateCount;
	}

	private static bool JobCandidateLess(in JobCandidate a, in JobCandidate b)
	{
		if (a.Distance < b.Distance)
		{
			return true;
		}
		if (a.Distance > b.Distance)
		{
			return false;
		}
		return a.Sequence < b.Sequence;
	}

	private void SiftDownJobCandidate(int index, int heapSize)
	{
		JobCandidate item = mJobCandidates[index];
		while (true)
		{
			int left = index * 2 + 1;
			if (left >= heapSize)
			{
				break;
			}
			int right = left + 1;
			int smallest = left;
			if (right < heapSize && JobCandidateLess(in mJobCandidates[right], in mJobCandidates[left]))
			{
				smallest = right;
			}
			if (!JobCandidateLess(in mJobCandidates[smallest], in item))
			{
				break;
			}
			mJobCandidates[index] = mJobCandidates[smallest];
			index = smallest;
		}
		mJobCandidates[index] = item;
	}

	private bool TryClaimJobFromCandidates()
	{
		int heapSize = mJobCandidateCount;
		for (int i = heapSize / 2 - 1; i >= 0; i--)
		{
			SiftDownJobCandidate(i, heapSize);
		}
		while (heapSize > 0)
		{
			Job item = mJobCandidates[0].Job;
			heapSize--;
			if (heapSize > 0)
			{
				mJobCandidates[0] = mJobCandidates[heapSize];
				SiftDownJobCandidate(0, heapSize);
			}
			if (!mMind.AllowedToPerformJob(item) || item.IsSuspended() || SkillLevel(item.SkillUsed) < item.RequiredSkillLevel || (item.ToolRequired() && !mBody.HasItem(item.ToolID) && !GnomanEmpire.Instance.Fortress.StockManager.IsItemAvailable(Position, item.ToolID, "MATERIALID_NONE")) || !item.CanReach(this) || !item.AllComponentsExist(this) || !item.PathTo(this) || !GnomanEmpire.Instance.Fortress.JobBoard.ClaimJob(item, this))
			{
				continue;
			}
			SetJob(item);
			ClaimComponents(claim: true);
			return true;
		}
		return false;
	}

	private bool FindMiningJob()
	{
		List<JobType> jobTypes = GetJobTypeList(MiningJobTypes);
		if (jobTypes.Count == 0)
		{
			return false;
		}
		CollectOpenJobCandidates();
		JobBoard jobBoard = GnomanEmpire.Instance.Fortress.JobBoard;
		mJobGroupBuffer.Clear();
		jobBoard.AppendGroupedMiningJobs(this, mJobGroupBuffer);
		for (int i = 0; i < mJobGroupBuffer.Count; i++)
		{
			AddJobCandidate(mJobGroupBuffer[i]);
		}
		return TryClaimJobFromCandidates();
	}

	private bool FindAgricultureJob()
	{
		List<JobType> jobTypes = GetJobTypeList(AgricultureJobTypes);
		if (jobTypes.Count == 0)
		{
			return false;
		}
		CollectOpenJobCandidates();
		return TryClaimJobFromCandidates();
	}

	private bool FindBuildJob()
	{
		List<JobType> jobTypes = GetJobTypeList(BuildJobTypes);
		if (jobTypes.Count == 0)
		{
			return false;
		}
		CollectOpenJobCandidates();
		JobBoard jobBoard = GnomanEmpire.Instance.Fortress.JobBoard;
		mJobGroupBuffer.Clear();
		jobBoard.AppendGroupedBuildJobs(this, mJobGroupBuffer);
		for (int i = 0; i < mJobGroupBuffer.Count; i++)
		{
			AddJobCandidate(mJobGroupBuffer[i]);
		}
		return TryClaimJobFromCandidates();
	}

	private bool FindMechanicJob()
	{
		if (mMind.AllowedToPerformJobType(JobType.DisassembleAutomaton) || mMind.AllowedToPerformJobType(JobType.RepairAutomaton))
		{
			Job job2 = FindAutomatonJob(this);
			if (job2 != null)
			{
				SetJob(job2);
				mJob.Claim(this);
				return true;
			}
			job2?.Clear();
		}
		List<JobType> jobTypes = GetJobTypeList(MechanicJobTypes);
		if (jobTypes.Count == 0)
		{
			return false;
		}
		CollectOpenJobCandidates();
		return TryClaimJobFromCandidates();
	}

	private bool FindHospitalJob()
	{
		JobSettings jobSettings = GnomanEmpire.Instance.GameDefs.JobSettings;
		JobSetting jobSetting = jobSettings.GetJobSetting(JobType.HealPatientJob);
		if (mMind.AllowedToPerformJobType(JobType.HealPatientJob) && jobSetting != null && SkillLevel(jobSetting.SkillID) >= jobSetting.RequiredSkillLevel)
		{
			Job job = GnomanEmpire.Instance.Fortress.RoomManager.FindHealPatientJob(this);
			if (job != null)
			{
				SetJob(job);
				mJob.Claim(this);
				return true;
			}
		}
		jobSetting = jobSettings.GetJobSetting(JobType.FeedPatientJob);
		if (mMind.AllowedToPerformJobType(JobType.FeedPatientJob) && jobSetting != null && SkillLevel(jobSetting.SkillID) >= jobSetting.RequiredSkillLevel)
		{
			Job job2 = GnomanEmpire.Instance.Fortress.RoomManager.FindFeedPatientJob(this);
			if (job2 != null)
			{
				SetJob(job2);
				mJob.Claim(this);
				return true;
			}
		}
		jobSetting = jobSettings.GetJobSetting(JobType.InstallLimb);
		if (mMind.AllowedToPerformJobType(JobType.InstallLimb) && jobSetting != null && SkillLevel(jobSetting.SkillID) >= jobSetting.RequiredSkillLevel)
		{
			Job job3 = GnomanEmpire.Instance.Fortress.RoomManager.FindInstallLimbJob(this);
			if (job3 != null)
			{
				SetJob(job3);
				mJob.Claim(this);
				return true;
			}
		}
		jobSetting = jobSettings.GetJobSetting(JobType.RemoveLimb);
		if (mMind.AllowedToPerformJobType(JobType.RemoveLimb) && jobSetting != null && SkillLevel(jobSetting.SkillID) >= jobSetting.RequiredSkillLevel)
		{
			Job job3 = GnomanEmpire.Instance.Fortress.RoomManager.FindRemoveLimbJob(this);
			if (job3 != null)
			{
				SetJob(job3);
				mJob.Claim(this);
				return true;
			}
		}
		return false;
	}

	private bool FindWorkshopJob()
	{
		Job job = GnomanEmpire.Instance.Fortress.FindWorkshopJob(this);
		if (job != null)
		{
			SetJob(job);
			mJob.Claim(this);
			return true;
		}
		return false;
	}

	private bool FindFarmJob()
	{
		FarmManager farmManager = GnomanEmpire.Instance.Fortress.FarmManager;
		Job job = farmManager.FindJob(this);
		if (job != null)
		{
			SetJob(job);
			mJob.Claim(this);
			return true;
		}
		return false;
	}

	private bool FindGroveJob()
	{
		Job job = GnomanEmpire.Instance.Fortress.GroveManager.FindGroveJob(this);
		if (job != null)
		{
			SetJob(job);
			mJob.Claim(this);
			return true;
		}
		return false;
	}

	private bool FindPastureJob()
	{
		PastureManager pastureManager = GnomanEmpire.Instance.Fortress.PastureManager;
		JobSetting jobSetting = GnomanEmpire.Instance.GameDefs.JobSettings.GetJobSetting(JobType.PastureAnimal);
		if (mMind.AllowedToPerformJobType(JobType.PastureAnimal) && jobSetting.RequiredSkillLevel <= SkillLevel(jobSetting.SkillID))
		{
			Job job = pastureManager.FindPastureAnimalJob(this);
			if (job != null)
			{
				SetJob(job);
				mJob.Claim(this);
				return true;
			}
		}
		jobSetting = GnomanEmpire.Instance.GameDefs.JobSettings.GetJobSetting(JobType.FillTrough);
		if (mMind.AllowedToPerformJobType(JobType.FillTrough) && jobSetting.RequiredSkillLevel <= SkillLevel(jobSetting.SkillID))
		{
			Job job2 = pastureManager.FindFillTroughJob(this);
			if (job2 != null)
			{
				SetJob(job2);
				mJob.Claim(this);
				return true;
			}
		}
		jobSetting = GnomanEmpire.Instance.GameDefs.JobSettings.GetJobSetting(JobType.FarmAnimal);
		if (mMind.AllowedToPerformJobType(JobType.FarmAnimal) && jobSetting.RequiredSkillLevel <= SkillLevel(jobSetting.SkillID))
		{
			Job job3 = pastureManager.FindFarmableAnimalJob(this);
			if (job3 != null)
			{
				SetJob(job3);
				mJob.Claim(this);
				return true;
			}
		}
		return false;
	}

	private bool FindTinkerJob()
	{
		Job job = GnomanEmpire.Instance.Fortress.BlueprintManager.FindTinkerJob(this);
		if (job != null)
		{
			SetJob(job);
			mJob.Claim(this);
			return true;
		}
		return false;
	}

	private bool FindHaulingJob()
	{
		if (mNoJobsFoundTimer > 0f)
		{
			return false;
		}
		if (mMind.AllowedToPerformJobType(JobType.StockItem) || mMind.AllowedToPerformJobType(JobType.StockMultiple) || mMind.AllowedToPerformJobType(JobType.StockResource) || mMind.AllowedToPerformJobType(JobType.StockResourcePile) || mMind.AllowedToPerformJobType(JobType.CleanFloor))
		{
			Map map = GnomanEmpire.Instance.Map;
			StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
			Job job = stockManager.FindStockJob(this);
			if (job != null)
			{
				SetJob(job);
				if (mJob.ClaimedBy != this)
				{
					mJob.Claim(this);
				}
				return true;
			}
			job?.Clear();
		}
		mNoJobsFoundTimer = (float)mRand.NextDouble() * 5f + 5f;
		return false;
	}

	public bool FindAlarmJob()
	{
		List<JobType> jobTypes = GetJobTypeList(AlarmJobTypes);
		if (jobTypes.Count == 0)
		{
			return false;
		}
		CollectOpenJobCandidates();
		return TryClaimJobFromCandidates();
	}

	private bool FindJobInList(Func<Job, bool> predicate)
	{
		mJobCandidateCount = 0;
		List<Job> jobs = GnomanEmpire.Instance.Fortress.JobBoard.Jobs;
		for (int i = 0; i < jobs.Count; i++)
		{
			Job job = jobs[i];
			if (predicate(job))
			{
				AddJobCandidate(job);
			}
		}
		return TryClaimJobFromCandidates();
	}

	public void TakeJob(Job job)
	{
		if (job != null && job.PathTo(this))
		{
			if (mJob != null)
			{
				CancelJob();
			}
			SetJob(job);
			mJob.Claim(this);
		}
	}

	private void SetJob(Job job)
	{
		mJob = job;
	}

	protected Job FindAutomatonJob(Character character)
	{
		Map map = GnomanEmpire.Instance.Map;
		AutomatonSettings automatonSettings = GnomanEmpire.Instance.GameDefs.AutomatonSettings;
		IOrderedEnumerable<Workshop> orderedEnumerable = from shop in GnomanEmpire.Instance.Fortress.Workshops
			where shop.WorkshopID == automatonSettings.RepairWorkshopID
			orderby Map.DistanceSquaredWithBias(shop.ComponentsPos(), character.Position)
			select shop;
		foreach (Workshop item2 in orderedEnumerable)
		{
			if (item2.Suspended)
			{
				continue;
			}
			MapCell cell = map.GetCell(item2.ComponentsPos());
			foreach (Character character2 in cell.Characters)
			{
				if (!(character2 is Automaton))
				{
					continue;
				}
				Automaton automaton = character2 as Automaton;
				if (automaton.CurrentNeedGoal != item2 || automaton.Claimed)
				{
					continue;
				}
				if (automaton.WaitingToDisassemble())
				{
					DisassembleAutomatonJob disassembleAutomatonJob = new DisassembleAutomatonJob(item2.ComponentsPos(), automaton);
					if (disassembleAutomatonJob.PathTo(character) && SkillLevel(disassembleAutomatonJob.SkillUsed) >= disassembleAutomatonJob.RequiredSkillLevel)
					{
						return disassembleAutomatonJob;
					}
					disassembleAutomatonJob.Clear();
				}
				if (!automaton.Body.NeedsBandage())
				{
					continue;
				}
				StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
				Item item = stockManager.FindClosestItem(character.Position, automaton.RaceDef.HealingItemID, automaton.Body.BodySections[0].MaterialID);
				if (item != null)
				{
					RepairAutomatonJob repairAutomatonJob = new RepairAutomatonJob(item2.ComponentsPos(), automaton);
					if (repairAutomatonJob.PathTo(character) && SkillLevel(repairAutomatonJob.SkillUsed) >= repairAutomatonJob.RequiredSkillLevel)
					{
						repairAutomatonJob.RequiredComponents.Add(new JobComponent(item.ItemID, item.MaterialID));
						return repairAutomatonJob;
					}
					repairAutomatonJob.Clear();
				}
			}
		}
		return null;
	}

	public bool FindGuardPost()
	{
		if (mSquad == null || mSquad.Station == null)
		{
			return false;
		}
		if (!(mSquad.Station is GuardStation guardStation))
		{
			return false;
		}
		DefendOrder defendOrder = guardStation.FindGuardPost();
		if (defendOrder != null && defendOrder.PathTo(this))
		{
			if (mJob != null)
			{
				CancelJob();
			}
			SetJob(defendOrder);
			mJob.Claim(this);
			return true;
		}
		return false;
	}

	public bool FindPatrolWaypoint()
	{
		if (mSquad == null || mSquad.Station == null)
		{
			return false;
		}
		if (!(mSquad.Station is PatrolRoute patrolRoute))
		{
			return false;
		}
		DefendOrder defendOrder = patrolRoute.FindPatrolWaypoint(mSquad.PositionIndex(this));
		if (defendOrder != null && defendOrder.PathTo(this))
		{
			if (mJob != null)
			{
				CancelJob();
			}
			SetJob(defendOrder);
			mJob.Claim(this);
			return true;
		}
		return false;
	}

	public bool FindTrainingPost()
	{
		if (mSquad == null || mSquad.Station == null)
		{
			return false;
		}
		if (!(mSquad.Station is TrainingStation trainingStation))
		{
			return false;
		}
		TrainOrder trainOrder = trainingStation.FindTrainingPost();
		if (trainOrder != null && trainOrder.PathTo(this))
		{
			if (mJob != null)
			{
				CancelJob();
			}
			SetJob(trainOrder);
			mJob.Claim(this);
			return true;
		}
		return false;
	}

	public bool FindAttackTarget()
	{
		if (mSquad == null || mSquad.Formation == null)
		{
			return false;
		}
		Character character = mSquad.FindAttackTarget(this);
		if (character != null)
		{
			EnterCombat(character);
			return true;
		}
		return false;
	}

	public void RemovingAttackTarget(Character target)
	{
		if (mCurrentTarget == target || mCurrentTarget == null)
		{
			if (mSquad == null || !mSquad.Members.Contains(mCurrentTarget))
			{
				LeaveCombat();
			}
			mCurrentTarget = null;
			mTrackEnemy = false;
			if (DesiredPosition == mLastEnemyLocation)
			{
				mPathfinder.ClearPath();
				mMoveTime = 0f;
			}
		}
	}

	private void ClaimComponents(bool claim)
	{
		if (mJob == null || claim)
		{
			return;
		}
		foreach (Item claimedComponent in mJob.ClaimedComponents)
		{
			DropItem(claimedComponent);
		}
		mJob.ClearClaimedComponents();
	}

	public void Claim(Character owner)
	{
		mClaimedBy = owner;
	}

	public void Abandon()
	{
		mClaimedBy = null;
	}

	public void ComponentMissing()
	{
		CancelJob();
	}

	public bool ProgressJob(float dt)
	{
		return mJob.Progress(this, mMind.HappinessModifier() * mBody.ExhaustionModifier() * mBody.StarvationModifier() * mBody.JobPenalty() * dt);
	}

	public void CompleteJob()
	{
		GnomanEmpire.Instance.Fortress.JobBoard.CompleteJob(mJob, this);
		ClaimComponents(claim: false);
		SetJob(null);
	}

	public void CancelJob(string reason = null)
	{
		GnomanEmpire.Instance.Fortress.JobBoard.CancelJob(mJob);
		if (reason != null)
		{
			GnomanEmpire.Instance.World.NotificationManager.AddNotification($"{Name()} cancels job: {reason}", log: false);
		}
	}

	public void JobIsCanceling()
	{
		if (mJob != null)
		{
			if (DesiredPosition == mJob.Position || DesiredPosition == mJob.ComponentPosition || (mJob.NextComponent() != null && DesiredPosition == mJob.NextComponent().Position))
			{
				mPathfinder.ClearPath();
			}
			ClaimComponents(claim: false);
			SetJob(null);
		}
	}

	public void KillJob()
	{
		if (mJob != null)
		{
			GnomanEmpire.Instance.Fortress.JobBoard.RemoveJob(mJob);
		}
		if (mClaimedBy != null)
		{
			mClaimedBy.Abandon();
		}
	}

	public bool FindEntity(ItemEffectType type)
	{
		if (FindOwnedConstruction(type))
		{
			return true;
		}
		if (FindOwnedPossession(type))
		{
			return true;
		}
		if (TryToClaimQuarters(type))
		{
			return true;
		}
		if (FindCommunityRoom(type))
		{
			return true;
		}
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Item item = null;
		Construction construction = null;
		List<GameEntity> entities = GnomanEmpire.Instance.Fortress.GetEntities(type);
		if (entities == null)
		{
			return false;
		}
		MapCell mapCell = Cell();
		if (mapCell.NavGraphNode == null)
		{
			return false;
		}
		IOrderedEnumerable<GameEntity> orderedEnumerable = ((type != 0 && type != ItemEffectType.Drink) ? (from gameEnt in entities
			orderby gameEnt.EffectAmount(type) descending, Map.DistanceSquaredWithBias(gameEnt.Position, Position)
			select gameEnt) : entities.OrderBy((GameEntity gameEnt) => FoodDrinkPriority(gameEnt.Position, Position, gameEnt.EffectAmount(type))));
		foreach (GameEntity item3 in orderedEnumerable)
		{
			if (item3 is Item item2)
			{
				ItemDef itemDef = gameDefs.ItemDef(item2.ItemID);
				if (itemDef.HasEffect(type))
				{
					MapCell mapCell2 = item2.Cell();
					if (mapCell2.NavGraphNode != null && mapCell2.NavGraphNode.NavGraphID == mapCell.NavGraphNode.NavGraphID && TryToUseItem(item2))
					{
						return true;
					}
				}
			}
			else
			{
				if (!(item3 is Construction construction2))
				{
					continue;
				}
				ConstructionDef constructionDef = gameDefs.ConstructionDef(construction2.ConstructionID);
				if (constructionDef.HasEffect(type) && !(construction2.EffectAmount(type) <= 0f))
				{
					MapCell mapCell2 = construction2.Cell();
					if ((mapCell2.NavGraphNode == null || mapCell2.NavGraphNode.NavGraphID == mapCell.NavGraphNode.NavGraphID) && (type != ItemEffectType.Sit || HasNeighbourSurface(construction2)) && TryToUseConstruction(construction2, type))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private float FoodDrinkPriority(Vector3 a, Vector3 b, float effectAmount)
	{
		float num = GnomanEmpire.Instance.Settings.NutritionWeight / effectAmount;
		float num2 = Map.DistanceSquaredWithBias(a, b);
		return num2 + num2 * num * num + 1f / effectAmount;
	}

	public bool FindRandomChairInGreatHall()
	{
		CommunityRoom greatHall = GnomanEmpire.Instance.Fortress.RoomManager.GreatHall;
		if (greatHall == null)
		{
			return false;
		}
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		List<Construction> list = new List<Construction>();
		foreach (Construction item in greatHall.Furniture)
		{
			list.Add(item);
		}
		while (list.Count > 0)
		{
			int index = GnomanEmpire.Instance.Rand.Next(list.Count);
			Construction current = list[index];
			list.RemoveAt(index);
			ConstructionDef constructionDef = gameDefs.ConstructionDef(current.ConstructionID);
			if (!constructionDef.HasEffect(ItemEffectType.Sit) || !TryToUseConstruction(current, ItemEffectType.Sit))
			{
				continue;
			}
			return true;
		}
		return false;
	}

	private bool FindOwnedConstruction(ItemEffectType type)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		bool result = false;
		foreach (PersonalQuarters mBedroom in mBedrooms)
		{
			foreach (Construction item in mBedroom.Furniture)
			{
				ConstructionDef constructionDef = gameDefs.ConstructionDef(item.ConstructionID);
				if (constructionDef.HasEffect(type) && (type != ItemEffectType.Sit || HasNeighbourSurface(item)))
				{
					result = true;
					if (TryToUseConstruction(item, type))
					{
						return true;
					}
				}
			}
		}
		return result;
	}

	private bool TryToClaimQuarters(ItemEffectType type)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		List<PersonalQuarters> unclaimedBedrooms = GnomanEmpire.Instance.Fortress.RoomManager.UnclaimedBedrooms;
		foreach (PersonalQuarters item in unclaimedBedrooms)
		{
			if (item.Owned)
			{
				continue;
			}
			foreach (Construction item2 in item.Furniture)
			{
				ConstructionDef constructionDef = gameDefs.ConstructionDef(item2.ConstructionID);
				if (!constructionDef.HasEffect(type) || (type == ItemEffectType.Sit && !HasNeighbourSurface(item2)) || !TryToUseConstruction(item2, type))
				{
					continue;
				}
				item.SetOwner(this);
				return true;
			}
		}
		return false;
	}

	private bool FindCommunityRoom(ItemEffectType type)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Dictionary<RoomType, List<CommunityRoom>> communityRooms = GnomanEmpire.Instance.Fortress.RoomManager.CommunityRooms;
		List<CommunityRoom> value;
		switch (type)
		{
		case ItemEffectType.Sleep:
			if (!communityRooms.TryGetValue(RoomType.Dormitory, out value))
			{
				return false;
			}
			break;
		case ItemEffectType.Sit:
		case ItemEffectType.Surface:
			if (!communityRooms.TryGetValue(RoomType.DiningRoom, out value))
			{
				return false;
			}
			break;
		default:
			return false;
		}
		IOrderedEnumerable<CommunityRoom> orderedEnumerable = value.OrderBy((CommunityRoom room) => Map.DistanceSquaredWithBias(room.CenterPosition(), Position));
		foreach (CommunityRoom item in orderedEnumerable)
		{
			foreach (Construction item2 in item.Furniture)
			{
				ConstructionDef constructionDef = gameDefs.ConstructionDef(item2.ConstructionID);
				if (!constructionDef.HasEffect(type) || (type == ItemEffectType.Sit && !HasNeighbourSurface(item2)) || !TryToUseConstruction(item2, type))
				{
					continue;
				}
				return true;
			}
		}
		return false;
	}

	private bool FindOwnedPossession(ItemEffectType type)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		foreach (Item mPossession in mPossessions)
		{
			ItemDef itemDef = gameDefs.ItemDef(mPossession.ItemID);
			if (!itemDef.HasEffect(type) || !TryToUseItem(mPossession))
			{
				continue;
			}
			return true;
		}
		return false;
	}

	public bool FindHospitalBed()
	{
		Construction construction = GnomanEmpire.Instance.Fortress.RoomManager.FindHospitalBed(this);
		if (construction != null)
		{
			construction.Claim(this);
			CurrentNeedGoal = construction;
			return true;
		}
		return false;
	}

	private void AbandonNeedGoal()
	{
		if (mCurrentNeedGoal != null)
		{
			if (mCurrentNeedGoal is Item item && item.ClaimedBy == this)
			{
				item.Abandon();
				mCurrentNeedGoal = null;
				return;
			}
			if (mCurrentNeedGoal is Construction construction && construction.ClaimedBy == this)
			{
				construction.Abandon();
				mCurrentNeedGoal = null;
				return;
			}
			if (mCurrentNeedGoal is Character character && character.ClaimedBy == this)
			{
				character.Abandon();
				mCurrentNeedGoal = null;
				return;
			}
		}
		mCurrentNeedGoal = null;
	}

	protected bool TryToUseItem(Item item)
	{
		if (item != null && !item.Claimed && CanReach(item.Position, adjacent: false))
		{
			AbandonNeedGoal();
			mCurrentNeedGoal = item;
			item.Claim(this);
			return true;
		}
		return false;
	}

	private bool TryToUseConstruction(Construction construction, ItemEffectType type)
	{
		if (construction != null)
		{
			if (construction.OwnedBy != null && construction.OwnedBy != this)
			{
				return false;
			}
			bool flag = construction.Properties.HasFlag(ConstructionProperty.BlocksMovement);
			if (CanReach(construction.Position, flag))
			{
				MapCell mapCell = construction.Cell();
				if (!flag)
				{
					if (construction.Claimed)
					{
						return false;
					}
					if (type == ItemEffectType.Sleep)
					{
						foreach (Character character in mapCell.Characters)
						{
							if (character == this || !character.Body.IsSleeping)
							{
								continue;
							}
							return false;
						}
					}
					construction.Claim(this);
				}
				AbandonNeedGoal();
				mCurrentNeedGoal = construction;
				return true;
			}
		}
		return false;
	}

	private bool HasNeighbourSurface(Construction construction)
	{
		Vector3[] array = new Vector3[4]
		{
			new Vector3(0f, -1f, 0f),
			new Vector3(-1f, 0f, 0f),
			new Vector3(1f, 0f, 0f),
			new Vector3(0f, 1f, 0f)
		};
		Map map = GnomanEmpire.Instance.Map;
		Vector3[] array2 = array;
		foreach (Vector3 vector in array2)
		{
			MapCell cell = map.GetCell(vector + construction.Position);
			if (cell != null && cell.HasEmbeddedWall() && cell.EmbeddedWall.EffectAmount(ItemEffectType.Surface) > 0f)
			{
				return true;
			}
		}
		return false;
	}

	private bool NeedsOrCarryingItemWithEffect(ItemEffectType type)
	{
		if (mCurrentNeedGoal != null && mCurrentNeedGoal.EffectAmount(type) > 0f)
		{
			return true;
		}
		for (int i = 0; i < mBody.HeldItems.Count; i++)
		{
			Item item = mBody.HeldItems[i];
			if (item.HasEffect(type))
			{
				return true;
			}
		}
		return false;
	}

	public bool EntityHasEffect(GameEntity ent, ItemEffectType type)
	{
		if (ent is Item item)
		{
			ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(item.ItemID);
			if (itemDef.HasEffect(type))
			{
				return true;
			}
		}
		else if (ent is Construction construction)
		{
			ConstructionDef constructionDef = GnomanEmpire.Instance.GameDefs.ConstructionDef(construction.ConstructionID);
			if (constructionDef.HasEffect(type) && construction.EffectAmount(type) > 0f)
			{
				if (type == ItemEffectType.Sit && !HasNeighbourSurface(construction))
				{
					return false;
				}
				bool flag = construction.Properties.HasFlag(ConstructionProperty.BlocksMovement);
				MapCell mapCell = construction.Cell();
				if (!flag && construction.ClaimedBy != this)
				{
					return false;
				}
				return true;
			}
		}
		return false;
	}

	public int SkillLevel(string id)
	{
		return mHistory.SkillLevel(id);
	}

	public float SkillModifier(string id)
	{
		return mHistory.SkillModifier(id);
	}

	public void IncreaseSkill(string id, float xp)
	{
		if (mHistory.IncreaseSkill(id, xp))
		{
			mMind.AdjustHappiness(0.5f * (float)SkillLevel(id));
		}
	}

	private void IncreaseSquadmatesSkill(string skillID, float xp, bool increaseEquippedWeapon = false)
	{
		if (mSquad == null)
		{
			return;
		}
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Character[] members = mSquad.Members;
		foreach (Character character in members)
		{
			if (character == null || character == this || !(character.Job is TrainOrder))
			{
				continue;
			}
			character.IncreaseSkill(skillID, xp);
			if (!increaseEquippedWeapon)
			{
				continue;
			}
			foreach (Item heldItem in character.Body.HeldItems)
			{
				ItemDef itemDef = gameDefs.ItemDef(heldItem.ItemID);
				character.IncreaseSkill(itemDef.WeaponDef.Skill, xp);
			}
		}
	}

	public void SetSkillLevel(string id, int level)
	{
		mHistory.SetSkillLevel(id, level);
	}

	public float AttributeLevel(CharacterAttributeType attribute)
	{
		return mHistory.AttributeLevel(attribute);
	}

	public int RawAttributeLevel(CharacterAttributeType type)
	{
		return mHistory.RawAttributeLevel(type);
	}

	public int AttributeDeltaLevel(CharacterAttributeType type)
	{
		return mHistory.AttributeDeltaLevel(type);
	}

	public void IncreaseAttribute(CharacterAttributeType attribute, float xp)
	{
		if (mHistory.IncreaseAttribute(attribute, xp))
		{
			mMind.AdjustHappiness(5f * (float)AttributeDeltaLevel(attribute));
		}
	}

	private void IncreaseSquadmatesAttribute(CharacterAttributeType attribute, float xp)
	{
		if (mSquad == null)
		{
			return;
		}
		Character[] members = mSquad.Members;
		foreach (Character character in members)
		{
			if (character != null && character != this && character != mCurrentTarget && character.Job is TrainOrder)
			{
				character.IncreaseAttribute(attribute, xp);
			}
		}
	}

	public void SetAttributeLevel(CharacterAttributeType type, int level)
	{
		mHistory.SetAttributeLevel(type, level);
	}

	public bool IsHealthy()
	{
		return !mBody.IsDead && mBody.StatusEffects.Count == 0 && !mBody.IsBleeding;
	}

	public int CastLightRadius()
	{
		float num = RaceDef.CastLightRadius;
		foreach (Item heldItem in mBody.HeldItems)
		{
			float num2 = (int)heldItem.EffectAmount(ItemEffectType.LightSource);
			if (num2 > num)
			{
				SquadPosition squadPosition = SquadPosition();
				if (squadPosition != null && squadPosition.Perk == SquadPositionPerk.Scout)
				{
					num2 *= 1.25f;
				}
				num = num2;
			}
		}
		return (int)Math.Round(num * FormationVisionBonus());
	}

	public void CheckSurroundings(float dt)
	{
		Map map = GnomanEmpire.Instance.Map;
		int num = CastLightRadius();
		if (num > 0)
		{
			mCastLightTimer -= dt;
			if (mCastLightTimer < 0f)
			{
				mCastLightTimer = 1f / mBody.MoveSpeed();
				bool flag = mBody.StatusEffects.ContainsKey(HealthStatusAilment.Blind);
				ClearVisibleList();
				CastLight(flag ? 2 : num);
			}
		}
		SquadPosition squadPosition = SquadPosition();
		Character character = CheckEnemyLOS();
		Character character2 = SquadLeaderTarget();
		if (character2 != null && (mSquad == null || !mSquad.Members.Contains(character2)) && CanTarget(character2))
		{
			character = character2;
		}
		if (character != null)
		{
			mLastEnemyLocation = character.Position;
			if (mCurrentTarget == character)
			{
				return;
			}
			if (mCurrentTarget == null || mCurrentTarget.Body == null || mCurrentTarget.Body.IsDead)
			{
				EnterCombat(character);
				return;
			}
			SquadPosition squadPosition2 = ((mCurrentTarget == null) ? null : mCurrentTarget.SquadPosition());
			if (squadPosition2 == null || squadPosition2.Perk != SquadPositionPerk.Taunt)
			{
				EnterCombat(character);
			}
		}
		else if (mCurrentTarget != null)
		{
			if (mCurrentTarget.Body == null || mCurrentTarget.Body.IsDead)
			{
				mTrackEnemy = false;
			}
			else if (!ShouldRunFromTarget() && ShouldTrackEnemy(mCurrentTarget))
			{
				mTrackEnemy = true;
				mLastEnemyLocation = mCurrentTarget.Position;
			}
			if (mSquad == null || !mSquad.Members.Contains(mCurrentTarget) || mSquad.Station == null || !(mSquad.Station is TrainingStation))
			{
				LeaveCombat();
			}
		}
		else if (mSquad == null || !mSquad.Members.Contains(mCurrentTarget))
		{
			LeaveCombat();
		}
	}

	private bool ShouldTrackEnemy(Character target)
	{
		if (Squad == null)
		{
			return false;
		}
		if (IsRetreatingToHeal() || IsRetreatingToEquip() || IsRetreatingToRefillAmmo())
		{
			return false;
		}
		SquadPosition squadPosition = SquadPosition();
		if (squadPosition == null)
		{
			return false;
		}
		if (squadPosition.PursueEnemies && CanReach(target.Position, adjacent: false))
		{
			return true;
		}
		if (Squad.Formation == null)
		{
			return false;
		}
		if (Squad.IsAttackTarget(target))
		{
			return true;
		}
		return false;
	}

	public bool CanTarget(Character target)
	{
		return CanReach(target.Position, adjacent: false) || (HasLOS(Position, target.Position) && mBody.HasWeaponInRange((Position - target.Position).LengthSquared()));
	}

	private Character CheckEnemyLOS()
	{
		Map map = GnomanEmpire.Instance.Map;
		AIDirector aIDirector = GnomanEmpire.Instance.World.AIDirector;
		Faction faction = aIDirector.Faction(FactionID);
		if (faction == null)
		{
			return null;
		}
		Character character = null;
		SquadPosition squadPosition = SquadPosition();
		float num = (float)(RaceDef.SightRadius * RaceDef.SightRadius) * FormationVisionBonus();
		foreach (KeyValuePair<uint, Faction> faction2 in aIDirector.Factions)
		{
			if (!faction.IsHostile(faction2.Key))
			{
				continue;
			}
			foreach (KeyValuePair<uint, Character> member in faction2.Value.Members)
			{
				if (member.Key == ID || member.Value.IsOffMap)
				{
					continue;
				}
				float num2 = Vector3.DistanceSquared(member.Value.Position, Position);
				if (num2 > num || num2 >= member.Value.MinimumVisibleDistance())
				{
					continue;
				}
				if (character != null)
				{
					bool flag = true;
					if (squadPosition != null && squadPosition.Perk == SquadPositionPerk.FinishHim)
					{
						if (character.Body.StatusEffects.ContainsKey(HealthStatusAilment.FallenOver))
						{
							if (!member.Value.Body.StatusEffects.ContainsKey(HealthStatusAilment.FallenOver))
							{
								continue;
							}
						}
						else if (member.Value.Body.StatusEffects.ContainsKey(HealthStatusAilment.FallenOver))
						{
							flag = false;
						}
					}
					if (flag && num2 > Vector3.DistanceSquared(character.Position, Position))
					{
						continue;
					}
				}
				MapCell cell = map.GetCell(member.Value.Position);
				if ((faction.ID != Faction.PlayerFactionID || cell.AreEnemiesVisible()) && HasLOS(Position, member.Value.Position))
				{
					if (FactionID == Faction.PlayerFactionID)
					{
						member.Value.Spotted();
					}
					if (CanReach(member.Value.Position, adjacent: false) || mBody.HasWeaponInRange((Position - member.Value.Position).LengthSquared()))
					{
						character = member.Value;
					}
				}
			}
		}
		return character;
	}

	private void TauntNearbyEnemies()
	{
		Map map = GnomanEmpire.Instance.Map;
		AIDirector aIDirector = GnomanEmpire.Instance.World.AIDirector;
		Faction faction = aIDirector.Faction(FactionID);
		if (faction == null || mCurrentTarget == null)
		{
			return;
		}
		SquadPosition squadPosition = SquadPosition();
		float num = 25f;
		foreach (KeyValuePair<uint, Faction> faction2 in aIDirector.Factions)
		{
			if (!faction.IsHostile(faction2.Key))
			{
				continue;
			}
			foreach (KeyValuePair<uint, Character> member in faction2.Value.Members)
			{
				if (member.Key == ID || member.Value.CurrentTarget == this)
				{
					continue;
				}
				SquadPosition squadPosition2 = ((member.Value.CurrentTarget == null) ? null : member.Value.CurrentTarget.SquadPosition());
				if (squadPosition2 != null && squadPosition2.Perk == SquadPositionPerk.Taunt)
				{
					continue;
				}
				float num2 = Vector3.DistanceSquared(member.Value.Position, Position);
				if (num2 > num)
				{
					continue;
				}
				MapCell cell = map.GetCell(member.Value.Position);
				if ((faction.ID != Faction.PlayerFactionID || cell.AreEnemiesVisible()) && HasLOS(Position, member.Value.Position) && CanReach(member.Value.Position, adjacent: false) && mRand.NextDouble() > 0.5)
				{
					mCombatLog = GnomanEmpire.Instance.World.NotificationManager.GetCombatLog(mHistory);
					StringBuilder stringBuilder = new StringBuilder();
					if (!HasUniqueName())
					{
						stringBuilder.Append("The ");
					}
					stringBuilder.AppendFormat("{0} taunts", Name());
					if (!member.Value.HasUniqueName())
					{
						stringBuilder.Append(" the");
					}
					stringBuilder.AppendFormat(" {0}", member.Value.Name());
					mCombatLog.Add(new CombatMessage(CombatMessageType.Status, stringBuilder.ToString()));
					member.Value.EnterCombat(this);
				}
			}
		}
	}

	private float MinimumVisibleDistance()
	{
		if (IsSneaking())
		{
			return 2f;
		}
		return float.MaxValue;
	}

	private bool IsSneaking()
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		SquadPosition squadPosition = SquadPosition();
		if (squadPosition != null && squadPosition.Perk == SquadPositionPerk.Sneaky)
		{
			if (mBody.MaxRange() > 2f)
			{
				return false;
			}
			foreach (Item equippedItem in mBody.EquippedItems)
			{
				string materialID = equippedItem.MaterialID;
				MaterialProperty materialProperty = gameDefs.MaterialDef(materialID);
				if (materialProperty.Type == MaterialType.Metal)
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	private bool HasLOS(Vector3 start, Vector3 end)
	{
		if (start == end)
		{
			return true;
		}
		int num = (int)start.X;
		int num2 = (int)start.Y;
		int num3 = (int)start.Z;
		int num4 = (int)end.X;
		int num5 = (int)end.Y;
		int num6 = (int)end.Z;
		int num7 = num4 - num;
		int num8 = num5 - num2;
		int num9 = num6 - num3;
		int num10;
		float value;
		float value2;
		if (num7 == 0)
		{
			num10 = 0;
			value = float.MaxValue;
			value2 = 0f;
		}
		else
		{
			num10 = ((num7 > 0) ? 1 : (-1));
			value = 0.5f / (float)num7;
			value2 = 1f / (float)num7;
		}
		int num11;
		float value3;
		float value4;
		if (num8 == 0)
		{
			num11 = 0;
			value3 = float.MaxValue;
			value4 = 0f;
		}
		else
		{
			num11 = ((num8 > 0) ? 1 : (-1));
			value3 = 0.5f / (float)num8;
			value4 = 1f / (float)num8;
		}
		int num12;
		float value5;
		float value6;
		if (num9 == 0)
		{
			num12 = 0;
			value5 = float.MaxValue;
			value6 = 0f;
		}
		else
		{
			num12 = ((num9 > 0) ? 1 : (-1));
			value5 = 0.5f / (float)num9;
			value6 = 1f / (float)num9;
		}
		value = Math.Abs(value);
		value3 = Math.Abs(value3);
		value5 = Math.Abs(value5);
		value2 = Math.Abs(value2);
		value4 = Math.Abs(value4);
		value6 = Math.Abs(value6);
		Map map = GnomanEmpire.Instance.Map;
		bool flag = false;
		int sightGuard = 0;
		while (((num <= num4 && num10 > 0) || (num >= num4 && num10 < 0) || num10 == 0) && ((num2 <= num5 && num11 > 0) || (num2 >= num5 && num11 < 0) || num11 == 0) && ((num3 <= num6 && num12 > 0) || (num3 >= num6 && num12 < 0) || num12 == 0) && (num10 != 0 || num11 != 0 || num12 != 0))
		{
			if (++sightGuard > 100000)
			{
				FreezeWatchdog.BoundHit("Character.HasLOS", sightGuard, "from=" + start + " to=" + end);
				return false;
			}
			flag = false;
			if (value3 < value)
			{
				if (value3 < value5)
				{
					value3 += value4;
					num2 += num11;
				}
				else
				{
					flag = true;
					value5 += value6;
					num3 += num12;
				}
			}
			else if (value < value5)
			{
				value += value2;
				num += num10;
			}
			else
			{
				flag = true;
				value5 += value6;
				num3 += num12;
			}
			MapCell cell;
			if (flag && num12 == 1)
			{
				cell = map.GetCell(new Vector3(num, num2, num3 - 1));
				if (cell.BlocksVerticalLOS())
				{
					return false;
				}
			}
			cell = map.GetCell(new Vector3(num, num2, num3));
			if (cell.BlocksLOS() || (flag && num12 == -1 && cell.BlocksVerticalLOS()))
			{
				return false;
			}
			if (num == num4 && num2 == num5 && num3 == num6)
			{
				return true;
			}
		}
		return false;
	}

	protected override void VisibleCell(MapCell cell, Vector3 position)
	{
		if (cell == null)
		{
			return;
		}
		World world = GnomanEmpire.Instance.World;
		if (FactionID == Faction.PlayerFactionID)
		{
			if (!mVisibleCells.ContainsKey(cell))
			{
				float num = CalculateVisibility(position, CastLightRadius());
				mVisibleCells.Add(cell, num);
				cell.Visibility += num;
			}
			cell.IsVisible = true;
		}
	}

	private void ClearVisibleList()
	{
		foreach (KeyValuePair<MapCell, float> mVisibleCell in mVisibleCells)
		{
			mVisibleCell.Key.Visibility -= mVisibleCell.Value;
		}
		mVisibleCells.Clear();
	}

	public bool WithinTargetRange()
	{
		if (mCurrentTarget == null)
		{
			return false;
		}
		return mBody.HasWeaponInRange((Position - mCurrentTarget.Position).LengthSquared());
	}

	public void AttackTarget(float dt)
	{
		if (mCurrentTarget == null || mCurrentTarget.mBody == null || mCurrentTarget.mBody.IsDead)
		{
			return;
		}
		float distanceSquared = (Position - mCurrentTarget.Position).LengthSquared();
		List<Weapon> list = mBody.Weapons(distanceSquared);
		if (list.Count == 0)
		{
			return;
		}
		mCombatLog = GnomanEmpire.Instance.World.NotificationManager.GetCombatLog(mHistory, mCurrentTarget.History);
		Weapon weapon = list[mRand.Next(list.Count)];
		foreach (Weapon item3 in list)
		{
			if (item3 != weapon)
			{
				item3.DelayAttack(RaceDef.BaseAttackDelay);
			}
		}
		float num = AttributeLevel(CharacterAttributeType.Fitness);
		if (mMind.IsUpset)
		{
			num *= 1.5f;
		}
		bool flag = true;
		bool flag2 = false;
		if (mSquad != null && mSquad.Members.Contains(mCurrentTarget))
		{
			flag2 = true;
			num = 0f;
			if (mSquad.Station is TrainingStation { LogCombat: false })
			{
				flag = false;
			}
		}
		BodySection sectionHit = mCurrentTarget.mBody.RandomSection(this);
		float velocity = AttributeLevel(CharacterAttributeType.Nimbleness);
		AttackDef attackDef = weapon.BestAttackInRange(distanceSquared, mRand, this, sectionHit);
		num *= AdjustDamageByPerks(weapon, attackDef);
		Attack attack = new Attack(weapon, attackDef, num, velocity);
		float num2 = attackDef.AttackTime / 3f;
		if (weapon.Item != null)
		{
			ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(weapon.Item.ItemID);
			if (itemDef.TwoHanded)
			{
				num2 *= 2f;
			}
		}
		SquadPosition squadPosition = SquadPosition();
		Item item = null;
		weapon.Attack(attack.AttackDef);
		if (attack.AttackDef.RequiresAmmo)
		{
			bool flag3 = true;
			if (squadPosition != null && squadPosition.Perk == SquadPositionPerk.Conservationist)
			{
				flag3 = mRand.NextDouble() < 0.5;
			}
			item = Body.ConsumeAmmo(weapon.WeaponDef.AmmoItemID, !flag2 && flag3);
		}
		IncreaseAttribute(CharacterAttributeType.Fitness, (flag2 ? 0.1f : 1f) * num2);
		StringBuilder stringBuilder = new StringBuilder();
		if (!HasUniqueName())
		{
			stringBuilder.Append("The ");
		}
		stringBuilder.AppendFormat("{0} {1}", Name(), attack.AttackDef.Verb);
		GnomanEmpire.Instance.AudioManager.FireSFXEvent3D(attack.AttackDef.SFXEventName, Position);
		string arg = "with";
		if (item != null)
		{
			string text = item.Name();
			stringBuilder.AppendFormat(" {0} {1}", LanguageSettings.IsLowerCaseVowel(text[0]) ? "an" : "a", text);
			arg = "from";
		}
		if (weapon.Name != "")
		{
			if (weapon.Item != null && weapon.Item.HasUniqueName())
			{
				stringBuilder.AppendFormat(" {0} {1} at", arg, weapon.Name);
			}
			else
			{
				stringBuilder.AppendFormat(" {0} {1} {2} at", arg, History.PossessivePronoun(), weapon.Name);
			}
		}
		if (!mCurrentTarget.HasUniqueName())
		{
			stringBuilder.Append(" the");
		}
		stringBuilder.AppendFormat(" {0}", mCurrentTarget.Name());
		float num3 = 1f;
		if (squadPosition != null && squadPosition.Perk == SquadPositionPerk.Marksgnome && attack.AttackDef.AttackRange.Y > 2f)
		{
			num3 *= 0.8f;
		}
		if (mRand.NextDouble() > (double)(AttackMissRate(weapon.WeaponDef.Skill) * num3))
		{
			IncreaseAttribute(CharacterAttributeType.Focus, (flag2 ? 0.1f : 1f) * num2);
			if (flag2)
			{
				IncreaseSquadmatesAttribute(CharacterAttributeType.Focus, 0.05f * num2);
			}
			if (flag2)
			{
				if (SkillLevel(weapon.WeaponDef.Skill) < mCurrentTarget.SkillLevel(weapon.WeaponDef.Skill))
				{
					IncreaseSkill(weapon.WeaponDef.Skill, 1f * num2);
				}
				else
				{
					IncreaseSkill(weapon.WeaponDef.Skill, 0.3f * num2);
				}
				IncreaseSquadmatesSkill(weapon.WeaponDef.Skill, 0.15f * num2, increaseEquippedWeapon: true);
			}
			else
			{
				IncreaseSkill(weapon.WeaponDef.Skill, 5f * num2);
			}
			List<string> attackString = new List<string>();
			List<string> statusEffects = new List<string>();
			float num4 = (float)SkillLevel(attack.Weapon.WeaponDef.Skill) * AttributeLevel(CharacterAttributeType.Nimbleness) * weapon.WeaponDef.VelocityModifier;
			if (mSquad != null && attack.AttackDef.AttackRange.Y <= 2f)
			{
				num4 *= mSquad.FormationAttackSkillBonus();
			}
			if (mCurrentTarget.DefendAttack(num4, attack, sectionHit, ref attackString))
			{
				stringBuilder.Append(" but ");
				if (!mCurrentTarget.HasUniqueName())
				{
					stringBuilder.Append("the ");
				}
				stringBuilder.AppendFormat("{0} {1} the attack", mCurrentTarget.Name(), attackString[0]);
				if (attackString.Count > 1)
				{
					stringBuilder.AppendFormat(" {0}", attackString[1]);
				}
				stringBuilder.Append("!");
				if (flag)
				{
					mCombatLog.Add(new CombatMessage(CombatMessageType.Defended, stringBuilder.ToString()));
				}
				return;
			}
			mCurrentTarget.mLastAttacker = History;
			mCurrentTarget.mBody.Damage(attack, sectionHit, ref attackString, ref statusEffects);
			mCurrentTarget.IncreaseAttribute(CharacterAttributeType.Fitness, (flag2 ? 0.1f : 1f) * num2);
			bool isDead = mCurrentTarget.mBody.IsDead;
			if (!isDead && mRand.NextDouble() < (double)(weapon.WeaponDef.KnockbackModifier * 0.1f))
			{
				Map map = GnomanEmpire.Instance.Map;
				Vector3 vector = mCurrentTarget.Position - Position + mCurrentTarget.Position;
				MapCell cell = map.GetCell(vector);
				if (cell != null && !cell.BlocksMovement())
				{
					string item2 = $"is knocked back.";
					statusEffects.Add(item2);
					mCurrentTarget.MoveTo(vector, stopPathing: true);
					GnomanEmpire.Instance.AudioManager.FireSFXEvent3D("KNOCK_BACK", Position);
				}
			}
			if (flag)
			{
				List<CombatMessage> list2 = FormatDamageText(stringBuilder.ToString(), attackString, statusEffects);
				foreach (CombatMessage item4 in list2)
				{
					mCombatLog.Add(item4);
				}
			}
			stringBuilder.Clear();
			FinishDroppingItems(mCurrentTarget);
			if (isDead)
			{
				if (!mCurrentTarget.HasUniqueName())
				{
					stringBuilder.Append("The ");
				}
				stringBuilder.AppendFormat("{0} has died.", mCurrentTarget.Name());
				mCombatLog.Add(new CombatMessage(CombatMessageType.Death, stringBuilder.ToString()));
				GnomanEmpire.Instance.World.NotificationManager.AddNotification(stringBuilder.ToString(), mCurrentTarget.Position);
				mMind.AdjustHappiness(20f);
				History.Killed(mCurrentTarget);
				if (weapon.Item != null)
				{
					weapon.Item.History.Killed(mCurrentTarget);
				}
				mCurrentTarget.Killed();
				LeaveCombat();
				mTrackEnemy = false;
			}
		}
		else
		{
			if (!flag2)
			{
				IncreaseSkill(weapon.WeaponDef.Skill, 0.1f * num2);
			}
			stringBuilder.Append(" and misses!");
			GnomanEmpire.Instance.AudioManager.FireSFXEvent3D("MISS", Position);
			if (flag)
			{
				mCombatLog.Add(new CombatMessage(CombatMessageType.Miss, stringBuilder.ToString()));
			}
		}
	}

	private void AttackConstruction(Construction construction)
	{
		if (construction == null)
		{
			return;
		}
		float distanceSquared = (Position - construction.Position).LengthSquared();
		List<Weapon> list = mBody.Weapons(distanceSquared);
		if (list.Count == 0)
		{
			return;
		}
		mCombatLog = GnomanEmpire.Instance.World.NotificationManager.GetCombatLog(mHistory);
		Weapon weapon = list[mRand.Next(list.Count)];
		foreach (Weapon item2 in list)
		{
			if (item2 != weapon)
			{
				item2.DelayAttack(RaceDef.BaseAttackDelay);
			}
		}
		float num = AttributeLevel(CharacterAttributeType.Fitness);
		if (mMind.IsUpset)
		{
			num *= 1.5f;
		}
		float velocity = AttributeLevel(CharacterAttributeType.Nimbleness);
		AttackDef attackDef = weapon.RandomAttackInRange(distanceSquared, mRand, this);
		num *= AdjustDamageByPerks(weapon, attackDef);
		Attack attack = new Attack(weapon, attackDef, num, velocity);
		float num2 = attackDef.AttackTime / 3f;
		Item item = null;
		weapon.Attack(attack.AttackDef);
		if (attack.AttackDef.RequiresAmmo)
		{
			item = Body.ConsumeAmmo(weapon.WeaponDef.AmmoItemID);
		}
		IncreaseAttribute(CharacterAttributeType.Fitness, 1f * num2);
		StringBuilder stringBuilder = new StringBuilder();
		if (!HasUniqueName())
		{
			stringBuilder.Append("The ");
		}
		stringBuilder.AppendFormat("{0} {1}", Name(), attack.AttackDef.Verb);
		GnomanEmpire.Instance.AudioManager.FireSFXEvent3D(attack.AttackDef.SFXEventName, Position);
		string arg = "with";
		if (item != null)
		{
			string text = item.Name();
			stringBuilder.AppendFormat(" {0} {1}", LanguageSettings.IsLowerCaseVowel(text[0]) ? "an" : "a", text);
			arg = "from";
		}
		if (weapon.Name != "")
		{
			if (weapon.Item != null && weapon.Item.HasUniqueName())
			{
				stringBuilder.AppendFormat(" {0} {1} at", arg, weapon.Name);
			}
			else
			{
				stringBuilder.AppendFormat(" {0} {1} {2} at", arg, History.PossessivePronoun(), weapon.Name);
			}
		}
		stringBuilder.AppendFormat(" the {0}", construction.Name());
		IncreaseAttribute(CharacterAttributeType.Focus, 1f * num2);
		IncreaseSkill(weapon.WeaponDef.Skill, 0.3f * num2);
		List<string> hitEffects = new List<string>();
		List<string> list2 = new List<string>();
		float num3 = (float)SkillLevel(attack.Weapon.WeaponDef.Skill) * AttributeLevel(CharacterAttributeType.Nimbleness) * weapon.WeaponDef.VelocityModifier;
		construction.Damage(attack, ref hitEffects);
		if (hitEffects.Count > 0)
		{
			stringBuilder.Append(", ");
			stringBuilder.Append(hitEffects[0]);
			for (int i = 1; i < hitEffects.Count; i++)
			{
				if (i < hitEffects.Count - 2)
				{
					stringBuilder.Append(", ");
				}
				else
				{
					stringBuilder.Append(" and ");
				}
				stringBuilder.Append(hitEffects[i]);
			}
			mCombatLog.Add(new CombatMessage(CombatMessageType.Hit, stringBuilder.ToString()));
			stringBuilder.Clear();
		}
		else
		{
			stringBuilder.Append(", but it's ineffective.");
			mCombatLog.Add(new CombatMessage(CombatMessageType.Hit, stringBuilder.ToString()));
			stringBuilder.Clear();
		}
		if (!construction.IsValid())
		{
			mCombatLog.Add(new CombatMessage(CombatMessageType.Status, $"The {construction.Name()} has been destroyed"));
		}
	}

	private void FinishDroppingItems(Character character)
	{
		if (character.mBody.ItemsToDrop.Count <= 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (!character.HasUniqueName())
		{
			stringBuilder.Append("The ");
		}
		stringBuilder.AppendFormat("{0} drops ", character.Name());
		if (character.mBody.ItemsToDrop[0].HasUniqueName())
		{
			stringBuilder.Append(character.mBody.ItemsToDrop[0].Name());
		}
		else
		{
			stringBuilder.AppendFormat("the {0}", character.mBody.ItemsToDrop[0].Name());
		}
		character.DropItem(character.mBody.ItemsToDrop[0]);
		for (int i = 1; i < character.mBody.ItemsToDrop.Count; i++)
		{
			if (i < character.mBody.ItemsToDrop.Count - 1)
			{
				stringBuilder.Append(", ");
			}
			else
			{
				stringBuilder.Append(" and ");
			}
			if (!character.mBody.ItemsToDrop[i].HasUniqueName())
			{
				stringBuilder.Append("the ");
			}
			stringBuilder.Append(character.mBody.ItemsToDrop[i].Name());
			character.DropItem(character.mBody.ItemsToDrop[i]);
		}
		mCombatLog.Add(new CombatMessage(CombatMessageType.Status, stringBuilder.ToString()));
		stringBuilder.Clear();
		GnomanEmpire.Instance.AudioManager.FireSFXEvent3D("DROP_WEAPON", Position);
	}

	private void TakeLavaDamage(float dt)
	{
		MapCell mapCell = Cell();
		if (!mapCell.HasLava())
		{
			mLavaTimer = 0f;
			return;
		}
		mLavaTimer -= dt;
		if (mLavaTimer > 0f)
		{
			return;
		}
		mLavaTimer = 1f;
		Weapon weapon = new Weapon(NaturalWeaponDef.LavaWeapon);
		weapon.MaterialID = GnomanEmpire.Instance.GameDefs.TerrainSettings.LavaMaterialID;
		Attack attack = new Attack(weapon, weapon.AttackMoves[0], mapCell.Liquid.Amount * 2000f, 1f);
		List<string> hitEffects = new List<string>();
		List<string> statusEffects = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		if (!HasUniqueName())
		{
			stringBuilder.Append("The ");
		}
		stringBuilder.AppendFormat("{0} touches lava", Name());
		BodySection sectionHit = mBody.RandomSection();
		mBody.Damage(attack, sectionHit, ref hitEffects, ref statusEffects);
		List<CombatMessage> list = FormatDamageText(stringBuilder.ToString(), hitEffects, statusEffects);
		mCombatLog = GnomanEmpire.Instance.World.NotificationManager.GetCombatLog(mHistory);
		foreach (CombatMessage item in list)
		{
			mCombatLog.Add(item);
		}
		if (mCurrentTarget == null)
		{
			GnomanEmpire.Instance.World.NotificationManager.LeaveCombat(mHistory);
		}
		stringBuilder.Clear();
		FinishDroppingItems(this);
		if (mBody.IsDead)
		{
			if (!HasUniqueName())
			{
				stringBuilder.Append("The ");
			}
			stringBuilder.AppendFormat("{0} has died.", Name());
			mCombatLog.Add(new CombatMessage(CombatMessageType.Death, stringBuilder.ToString()));
			GnomanEmpire.Instance.World.NotificationManager.AddNotification(stringBuilder.ToString(), Position);
			Killed();
		}
	}

	private void LandedOnGround()
	{
		MapCell mapCell = Cell();
		int num = (int)(Position.Z - mStartingFallPosition.Z);
		if (num > 4)
		{
			if (mapCell.Characters.Count > 1)
			{
				List<Character> characters = mapCell.Characters;
				Character character;
				for (character = characters[mRand.Next(characters.Count)]; character == this; character = characters[mRand.Next(characters.Count)])
				{
				}
				character.EntityLandedOnCharacter(this, num);
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (!HasUniqueName())
			{
				stringBuilder.Append("The ");
			}
			stringBuilder.Append(Name());
			string text = $"{stringBuilder.ToString()} has fallen to {History.PossessivePronoun()} death.";
			mCombatLog = GnomanEmpire.Instance.World.NotificationManager.GetCombatLog(mHistory);
			mCombatLog.Add(new CombatMessage(CombatMessageType.Death, text));
			GnomanEmpire.Instance.World.NotificationManager.AddNotification(text, Position);
			Killed();
		}
		else if (num > 1)
		{
			if (mapCell.Characters.Count > 1)
			{
				List<Character> characters = mapCell.Characters;
				Character character;
				for (character = characters[mRand.Next(characters.Count)]; character == this; character = characters[mRand.Next(characters.Count)])
				{
				}
				character.EntityLandedOnCharacter(this, num);
			}
			Weapon weapon = new Weapon(NaturalWeaponDef.GroundWeapon);
			if (mapCell.HasNaturalFloor())
			{
				weapon.MaterialID = mapCell.GetFloorMaterialID();
			}
			else if (mapCell.HasEmbeddedFloor() && mapCell.EmbeddedFloor is Construction)
			{
				weapon.MaterialID = (mapCell.EmbeddedFloor as Construction).MaterialID;
			}
			else
			{
				weapon.MaterialID = GnomanEmpire.Instance.GameDefs.TerrainSettings.DirtMaterialID;
			}
			Attack attack = new Attack(weapon, weapon.AttackMoves[0], 1f, (float)num * 0.25f);
			List<string> hitEffects = new List<string>();
			List<string> statusEffects = new List<string>();
			List<BodySection> list = new List<BodySection>();
			foreach (BodySection bodySection in mBody.BodySections)
			{
				if (bodySection.Status.HasFlag(BodySectionStatus.Missing))
				{
					continue;
				}
				foreach (BodySection item in bodySection.ConnectsTo)
				{
					if (!item.Status.HasFlag(BodySectionStatus.Missing) && item.HasFunction(BodyFunction.Stand))
					{
						list.Add(item);
						if (!list.Contains(bodySection))
						{
							list.Add(bodySection);
						}
					}
				}
			}
			StringBuilder stringBuilder2 = new StringBuilder();
			if (!HasUniqueName())
			{
				stringBuilder2.Append("The ");
			}
			stringBuilder2.AppendFormat("{0} falls", Name());
			BodySection sectionHit = ((list.Count > 0) ? list[mRand.Next(list.Count)] : mBody.BodySections[0]);
			mBody.Damage(attack, sectionHit, ref hitEffects, ref statusEffects);
			List<CombatMessage> list2 = FormatDamageText(stringBuilder2.ToString(), hitEffects, statusEffects);
			mCombatLog = GnomanEmpire.Instance.World.NotificationManager.GetCombatLog(mHistory);
			foreach (CombatMessage item2 in list2)
			{
				mCombatLog.Add(item2);
			}
			if (mCurrentTarget == null)
			{
				GnomanEmpire.Instance.World.NotificationManager.LeaveCombat(mHistory);
			}
			stringBuilder2.Clear();
			if (mBody.IsDead)
			{
				if (!HasUniqueName())
				{
					stringBuilder2.Append("The ");
				}
				stringBuilder2.AppendFormat("{0} has died.", Name());
				mCombatLog.Add(new CombatMessage(CombatMessageType.Death, stringBuilder2.ToString()));
				GnomanEmpire.Instance.World.NotificationManager.AddNotification(stringBuilder2.ToString(), Position);
				Killed();
			}
		}
		if (Cell().HasNaturalWall())
		{
			GnomanEmpire.Instance.Map.RemoveWall(Position);
		}
		else if (Cell().EmbeddedWall is Construction construction && construction.Properties.HasFlag(ConstructionProperty.BlocksMovement))
		{
			construction.Deconstruct();
		}
		mStartingFallPosition = -Vector3.One;
	}

	public void EntityLandedOnCharacter(GameEntity entWeapon, int fallHeight)
	{
		Weapon weapon = null;
		if (entWeapon is Item)
		{
			weapon = new Weapon(entWeapon as Item);
		}
		else if (entWeapon is Character)
		{
			weapon = new Weapon(entWeapon as Character);
		}
		AttackDef attackDef = new AttackDef();
		attackDef.DamageTypes = new DamageType[1] { DamageType.Blunt };
		Attack attack = new Attack(weapon, attackDef, 1f, (float)fallHeight * 0.25f);
		List<string> hitEffects = new List<string>();
		List<string> statusEffects = new List<string>();
		BodySection sectionHit = mBody.RandomSection();
		mBody.Damage(attack, sectionHit, ref hitEffects, ref statusEffects);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("{0} lands on ", weapon.Name);
		if (!HasUniqueName())
		{
			stringBuilder.Append("the ");
		}
		stringBuilder.AppendFormat("{0}", Name());
		List<CombatMessage> list = FormatDamageText(stringBuilder.ToString(), hitEffects, statusEffects);
		mCombatLog = GnomanEmpire.Instance.World.NotificationManager.GetCombatLog(mHistory, (entWeapon as Character)?.mHistory);
		foreach (CombatMessage item in list)
		{
			mCombatLog.Add(item);
		}
		if (mCurrentTarget == null)
		{
			GnomanEmpire.Instance.World.NotificationManager.LeaveCombat(mHistory);
		}
		FinishDroppingItems(this);
		if (mBody.IsDead)
		{
			if (!HasUniqueName())
			{
				stringBuilder.Append("The ");
			}
			stringBuilder.AppendFormat("{0} has died.", Name());
			mCombatLog.Add(new CombatMessage(CombatMessageType.Death, stringBuilder.ToString()));
			GnomanEmpire.Instance.World.NotificationManager.AddNotification(stringBuilder.ToString(), Position);
			Killed();
		}
	}

	public bool ShouldTriggerTrap(Trap trap)
	{
		AIDirector aIDirector = GnomanEmpire.Instance.World.AIDirector;
		if (!aIDirector.Faction(Faction.PlayerFactionID).IsHostile(FactionID))
		{
			return false;
		}
		if (mBehaviorType == BehaviorType.GoblinRaider && GnomanEmpire.Instance.RandomInRange(0f, 1f) < 0.75f)
		{
			return false;
		}
		return true;
	}

	public void TrapHitCharacter(Trap trap)
	{
		Weapon weapon = new Weapon(trap);
		Attack attack = new Attack(weapon, weapon.AttackMoves[mRand.Next(weapon.AttackMoves.Length)], 1f, trap.AttackSpeed());
		List<string> attackString = new List<string>();
		List<string> statusEffects = new List<string>();
		BodySection sectionHit = mBody.RandomSection();
		StringBuilder stringBuilder = new StringBuilder();
		if (!HasUniqueName())
		{
			stringBuilder.Append("The ");
		}
		stringBuilder.AppendFormat("{0} {1} the {2}", Name(), attack.AttackDef.Verb, weapon.Name);
		mCombatLog = GnomanEmpire.Instance.World.NotificationManager.GetCombatLog(mHistory);
		if (DefendAttack(trap.AttackSkill(), attack, sectionHit, ref attackString))
		{
			stringBuilder.Append(" but ");
			if (!HasUniqueName())
			{
				stringBuilder.Append("the ");
			}
			stringBuilder.AppendFormat("{0} {1} the attack", Name(), attackString[0]);
			if (attackString.Count > 1)
			{
				stringBuilder.AppendFormat(" {0}", attackString[1]);
			}
			stringBuilder.Append("!");
			mCombatLog.Add(new CombatMessage(CombatMessageType.Defended, stringBuilder.ToString()));
			if (mCurrentTarget == null)
			{
				GnomanEmpire.Instance.World.NotificationManager.LeaveCombat(mHistory);
			}
			return;
		}
		mBody.Damage(attack, sectionHit, ref attackString, ref statusEffects);
		List<CombatMessage> list = FormatDamageText(stringBuilder.ToString(), attackString, statusEffects);
		foreach (CombatMessage item in list)
		{
			mCombatLog.Add(item);
		}
		stringBuilder.Clear();
		if (mCurrentTarget == null)
		{
			GnomanEmpire.Instance.World.NotificationManager.LeaveCombat(mHistory);
		}
		if (mBody.IsDead)
		{
			if (!HasUniqueName())
			{
				stringBuilder.Append("The ");
			}
			stringBuilder.AppendFormat("{0} has died.", Name());
			mCombatLog.Add(new CombatMessage(CombatMessageType.Death, stringBuilder.ToString()));
			GnomanEmpire.Instance.World.NotificationManager.AddNotification(stringBuilder.ToString(), Position);
			Killed();
		}
	}

	private List<CombatMessage> FormatDamageText(string intro, List<string> attackString, List<string> statusEffects)
	{
		List<CombatMessage> list = new List<CombatMessage>();
		StringBuilder stringBuilder = new StringBuilder(intro);
		for (int i = 0; i < attackString.Count; i++)
		{
			if (i < attackString.Count - 1)
			{
				stringBuilder.Append(", ");
			}
			else
			{
				stringBuilder.Append(" and ");
			}
			stringBuilder.Append(attackString[i]);
		}
		list.Add(new CombatMessage(CombatMessageType.Hit, stringBuilder.ToString()));
		stringBuilder.Clear();
		if (statusEffects.Count > 1)
		{
			stringBuilder.AppendFormat("{0} {1}", statusEffects[0], statusEffects[1]);
			for (int i = 2; i < statusEffects.Count; i++)
			{
				if (i < statusEffects.Count - 1)
				{
					stringBuilder.Append(", ");
				}
				else
				{
					stringBuilder.Append(" and ");
				}
				stringBuilder.Append(statusEffects[i]);
			}
			list.Add(new CombatMessage(CombatMessageType.Status, stringBuilder.ToString()));
			stringBuilder.Clear();
		}
		return list;
	}

	protected virtual bool DefendAttack(float attackerWeaponSkill, Attack attack, BodySection sectionHit, ref List<string> attackString)
	{
		if (mBody.StatusEffects.ContainsKey(HealthStatusAilment.Unconcious) || mBody.IsSleeping)
		{
			return false;
		}
		if (mBody.StatusEffects.ContainsKey(HealthStatusAilment.Blind) && mRand.NextDouble() < 0.949999988079071)
		{
			return false;
		}
		bool flag = false;
		if (mSquad != null && mSquad.Members.Contains(mCurrentTarget))
		{
			flag = true;
		}
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		List<string> list = new List<string>();
		list.Add(gameDefs.CharacterSettings.DodgeSkill);
		List<Weapon> list2 = mBody.DefenseWeapons();
		foreach (Weapon item in list2)
		{
			DefendDef[] defendMoves = item.WeaponDef.DefendMoves;
			foreach (DefendDef defendDef in defendMoves)
			{
				if (defendDef.DefendsAgainst(attack.AttackDef.AttackType) && !list.Contains(item.WeaponDef.Skill))
				{
					list.Add(item.WeaponDef.Skill);
				}
			}
		}
		IOrderedEnumerable<string> orderedEnumerable = list.OrderByDescending((string element) => SkillLevel(element));
		UniformSettings uniformSettings = gameDefs.UniformSettings;
		foreach (string item2 in orderedEnumerable)
		{
			float num = (float)SkillLevel(item2) * AttributeLevel(CharacterAttributeType.Nimbleness);
			float num2 = 1f;
			SquadPosition squadPosition = SquadPosition();
			if (squadPosition != null)
			{
				SquadPositionPerk perk = squadPosition.Perk;
				if (perk == SquadPositionPerk.Frenzy && mBody.HeldItems.Count == 2 && !uniformSettings.IsShield(mBody.HeldItems[0].ItemID) && !uniformSettings.IsShield(mBody.HeldItems[1].ItemID))
				{
					num *= 0.5f;
				}
			}
			if (item2 == gameDefs.CharacterSettings.DodgeSkill)
			{
				if (attack.AttackDef.RequiresAmmo)
				{
					AmmoDef ammoDef = gameDefs.AmmoDef(gameDefs.ItemSettings.ItemIDToAmmoID(attack.Weapon.WeaponDef.AmmoItemID));
					num /= ammoDef.VelocityModifier;
				}
				num *= mBody.MovementPenalty();
				if (squadPosition != null)
				{
					if (squadPosition.Perk == SquadPositionPerk.WayOfTheGnome && mBody.EquippedItems.Count == 0 && mBody.HeldItems.Count == 0)
					{
						float num3 = 1f + (float)SkillLevel(gameDefs.CharacterSettings.DodgeSkill) / 200f;
						num *= num3;
					}
					else if (squadPosition.Perk == SquadPositionPerk.SurvivalInstinct && mBody.IsBleeding)
					{
						num *= 1.4f;
					}
				}
			}
			else
			{
				if (squadPosition != null)
				{
					switch (squadPosition.Perk)
					{
					case SquadPositionPerk.Guard:
						if (!(item2 == CharacterSkillType.Shield.ToString()))
						{
							break;
						}
						foreach (Item heldItem in mBody.HeldItems)
						{
							if (uniformSettings.IsShield(heldItem.ItemID))
							{
								num *= 1f + (float)SkillLevel(CharacterSkillType.Shield.ToString()) / 200f;
								break;
							}
						}
						break;
					case SquadPositionPerk.Swashbuckler:
						if (item2 == CharacterSkillType.Sword.ToString() && mBody.HeldItems.Count == 2 && ((mBody.HeldItems[0].ItemID == ItemID.Pistol.ToString() && mBody.HeldItems[1].ItemID == ItemID.Sword.ToString()) || (mBody.HeldItems[1].ItemID == ItemID.Pistol.ToString() && mBody.HeldItems[0].ItemID == ItemID.Sword.ToString())))
						{
							num *= 1f + (float)SkillLevel(CharacterSkillType.Sword.ToString()) / 200f;
						}
						break;
					}
				}
				if (item2 == CharacterSkillType.Shield.ToString())
				{
					num *= FormationBlockChanceBonus();
					num2 *= FormationBlockRateBonus();
				}
			}
			float num4 = num / (2f * attackerWeaponSkill);
			if (mRand.NextDouble() >= (double)num4)
			{
				continue;
			}
			if (item2 == gameDefs.CharacterSettings.DodgeSkill)
			{
				if (!mBody.CanDodge || mBody.StatusEffects.ContainsKey(HealthStatusAilment.FallenOver))
				{
					continue;
				}
				List<Vector3> list3 = new List<Vector3>();
				Vector3[] array = new Vector3[8]
				{
					new Vector3(-1f, -1f, 0f),
					new Vector3(0f, -1f, 0f),
					new Vector3(1f, -1f, 0f),
					new Vector3(-1f, 0f, 0f),
					new Vector3(1f, 0f, 0f),
					new Vector3(-1f, 1f, 0f),
					new Vector3(0f, 1f, 0f),
					new Vector3(1f, 1f, 0f)
				};
				Map map = GnomanEmpire.Instance.Map;
				Vector3[] array2 = array;
				foreach (Vector3 vector in array2)
				{
					Vector3 vector2 = vector + Position;
					MapCell cell = map.GetCell(vector2);
					if (cell != null && cell.Characters.Count == 0 && map.IsWalkable(vector2))
					{
						list3.Add(vector2);
					}
				}
				if (list3.Count == 0)
				{
					if (mRand.NextDouble() < 0.5)
					{
						continue;
					}
				}
				else
				{
					mBody.Dodged();
					MoveTo(list3[mRand.Next(list3.Count)], stopPathing: true);
				}
				if (flag)
				{
					if (num < attackerWeaponSkill)
					{
						IncreaseSkill(item2, 1f);
					}
					else
					{
						IncreaseSkill(item2, 0.3f);
					}
					IncreaseSquadmatesSkill(item2, 0.15f);
				}
				else
				{
					IncreaseSkill(item2, 5f);
				}
				IncreaseAttribute(CharacterAttributeType.Nimbleness, flag ? 0.1f : 1f);
				attackString.Add("dodges");
				GnomanEmpire.Instance.AudioManager.FireSFXEvent3D("DODGE", Position);
				return true;
			}
			List<Weapon> list4 = new List<Weapon>();
			foreach (Weapon item3 in list2)
			{
				if (item3.WeaponDef.Skill == item2 && item3.DefendMoves.Length > 0)
				{
					list4.Add(item3);
				}
			}
			if (list4.Count == 0)
			{
				continue;
			}
			Weapon weapon = list4[mRand.Next(list4.Count)];
			IEnumerable<DefendDef> source = weapon.DefendMoves.Where((DefendDef element) => element.DefendsAgainst(attack.AttackDef.AttackType));
			DefendDef defendDef2 = source.ElementAt(mRand.Next(source.Count()));
			weapon.Defend(defendDef2, num2);
			if (attack.AttackDef.AttackType == AttackType.Thrust)
			{
				IncreaseAttribute(CharacterAttributeType.Nimbleness, flag ? 0.1f : 1f);
			}
			else if (attack.AttackDef.AttackType == AttackType.PhysicalStart || attack.AttackDef.AttackType == AttackType.HandToHand)
			{
				IncreaseAttribute(CharacterAttributeType.Fitness, flag ? 0.1f : 1f);
			}
			if (flag)
			{
				if (num < attackerWeaponSkill)
				{
					IncreaseSkill(item2, 1f);
				}
				else
				{
					IncreaseSkill(item2, 0.3f);
				}
				IncreaseSquadmatesSkill(item2, 0.15f);
			}
			else
			{
				IncreaseSkill(item2, 5f);
			}
			GnomanEmpire.Instance.AudioManager.FireSFXEvent3D(defendDef2.SFXEventName, Position);
			attackString.Add(defendDef2.Verb);
			if (weapon.Item != null && weapon.Item.HasUniqueName())
			{
				attackString.Add($"with {weapon.Name}");
			}
			else
			{
				attackString.Add($"with {History.PossessivePronoun()} {weapon.Name}");
			}
			return true;
		}
		return false;
	}

	public float AttackMissRate(string weaponSkillID)
	{
		if (mBody.StatusEffects.ContainsKey(HealthStatusAilment.Blind))
		{
			return 0.9f;
		}
		return MathHelper.Max(1f - (SkillModifier(weaponSkillID) * AttributeLevel(CharacterAttributeType.Focus) * 0.1f + 0.9f), 0.01f);
	}

	public virtual BodyPartItem Killed()
	{
		BodyPartItem bodyPartItem = null;
		Faction faction = GnomanEmpire.Instance.World.AIDirector.Faction(FactionID);
		if (faction != null && !faction.DeceasedMembers.ContainsKey(ID))
		{
			bodyPartItem = new BodyPartItem(Position, this, null, GnomanEmpire.Instance.GameDefs.ItemSettings.CorpseItemID);
			GnomanEmpire.Instance.Fortress.CreateItem(bodyPartItem);
			faction?.MemberDied(this);
			LeaveCombat();
			GnomanEmpire.Instance.EntityManager.DeleteEntity(this);
		}
		return bodyPartItem;
	}

	public virtual void LeftRegion()
	{
		Faction faction = GnomanEmpire.Instance.World.AIDirector.Faction(FactionID);
		if (faction == null)
		{
			return;
		}
		faction.MemberLeftRegion(this);
		LeaveCombat();
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		List<Item> list = mBody.DropItems();
		foreach (Item item in list)
		{
			item.Destroy();
		}
		list = mBody.UnequipAllAttached();
		foreach (Item item2 in list)
		{
			item2.Destroy();
		}
		entityManager.DeleteEntity(this);
	}

	public virtual void TravelOffMap()
	{
		LeaveCombat();
		Cell().RemoveCharacter(this);
		Position = -Vector3.One;
	}

	public virtual void ReturnToMap(Vector3 position)
	{
		if (GnomanEmpire.Instance.Map.InBounds(position))
		{
			Position = position;
			Cell().AddCharacter(this);
		}
	}

	public void EnterCombat(Character target)
	{
		mCurrentTarget = target;
	}

	public void LeaveCombat()
	{
		GnomanEmpire.Instance.World.NotificationManager.LeaveCombat(mHistory);
		Character character = mCurrentTarget;
		mCurrentTarget = null;
		mBody.RepairEquipment();
	}

	public void Spotted()
	{
		if (mCurrentTarget != null && !ShouldRunFromTarget())
		{
			GnomanEmpire.Instance.Fortress.Military.AddDefendTarget(this);
		}
		if (mHasBeenSpotted)
		{
			return;
		}
		mHasBeenSpotted = true;
		StringBuilder stringBuilder = new StringBuilder();
		string text = Name();
		if (!HasUniqueName())
		{
			if (LanguageSettings.IsLowerCaseVowel(text[0]))
			{
				stringBuilder.Append("An ");
			}
			else
			{
				stringBuilder.Append("A ");
			}
		}
		stringBuilder.AppendFormat("{0} has been spotted.", text);
		GnomanEmpire.Instance.World.NotificationManager.AddNotification(stringBuilder.ToString(), Position);
		if (GnomanEmpire.Instance.Settings.PauseOnEnemySpotted)
		{
			GnomanEmpire.Instance.World.Paused.Value = true;
			GnomanEmpire.Instance.Camera.MoveTo(Position);
		}
	}

	public virtual void LostLimb(BodySection section)
	{
		GnomanEmpire.Instance.Fortress.CreateItem(new BodyPartItem(Position, this, section, GnomanEmpire.Instance.GameDefs.ItemSettings.LimbItemID));
	}

	public void Sleep()
	{
		if (mCurrentNeedGoal.EffectAmount(ItemEffectType.Sleep) > 0f)
		{
			float num = mCurrentNeedGoal.EffectAmount(ItemEffectType.Sleep);
			CurrentNeedGoal = null;
			if (Cell().Designation is PersonalQuarters personalQuarters && personalQuarters.Owner == this)
			{
				num *= (float)personalQuarters.TotalWorth();
			}
			num = 1f + (float)Math.Pow(num, 0.5) / 310f;
			mBody.Sleep(num, num * 100f);
			mMind.AdjustHappiness(num * 5f);
		}
	}

	public void PassedOut()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (!HasUniqueName())
		{
			stringBuilder.Append("The ");
		}
		if (mBody.ShouldPassOut)
		{
			stringBuilder.AppendFormat("{0} passes out from exhaustion.", Name());
		}
		else
		{
			stringBuilder.AppendFormat("{0} falls asleep on the floor.", Name());
		}
		GnomanEmpire.Instance.World.NotificationManager.AddNotification(stringBuilder.ToString(), Position, log: false);
		float level = Math.Max(mBody.RestLevel + 66.6f, 66.6f);
		mBody.Sleep(1f, level);
		mMind.AdjustHappiness(-5f);
	}

	public void EatFood(Item item)
	{
		mBody.EatFood(item);
		if (Cell().HasEmbeddedWall() && Cell().EmbeddedWall.EffectAmount(ItemEffectType.Sit) > 0f)
		{
			mMind.AdjustHappiness(2f * ItemDef.ValueModifier(item.Quality));
		}
		else
		{
			mMind.AdjustHappiness(-5f);
		}
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		item.Destroy();
		List<GameEntity> entities = fortress.GetEntities(ItemEffectType.Food);
		if (entities.Count == 0)
		{
			GnomanEmpire.Instance.World.NotificationManager.AddNotification("Food stocks are empty");
		}
	}

	public void DrinkItem(Item item)
	{
		mBody.DrinkItem(item);
		mMind.AdjustHappiness(2f * ItemDef.ValueModifier(item.Quality));
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		item.Destroy();
		List<GameEntity> entities = fortress.GetEntities(ItemEffectType.Drink);
		if (entities.Count == 0)
		{
			GnomanEmpire.Instance.World.NotificationManager.AddNotification("Drink stocks are empty");
		}
	}

	public void ConsumeItem(Item item)
	{
		if (item.HasEffect(ItemEffectType.Food))
		{
			EatFood(item);
		}
		else if (item.HasEffect(ItemEffectType.Drink))
		{
			DrinkItem(item);
		}
	}

	public void BenchRefillNeeds()
	{
		mBody.BenchRefillNeeds();
	}

	public void DrinkFromWell(Well well)
	{
		mBody.DrinkFromWell(well);
	}

	public void HealWound(Item item)
	{
		mBody.UseBandage(item);
		mMind.AdjustHappiness(5f);
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		item.Destroy();
	}

	public void HealDestroyedBodySection()
	{
		mBody.RepairDestroyedBodySection();
		mMind.AdjustHappiness(5f);
	}

	private float AdjustDamageByPerks(Weapon weapon, AttackDef attackDef)
	{
		SquadPosition squadPosition = SquadPosition();
		if (squadPosition == null)
		{
			return 1f;
		}
		float num = 1f;
		switch (squadPosition.Perk)
		{
		case SquadPositionPerk.Highlander:
			if (weapon.Item != null)
			{
				ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(weapon.Item.ItemID);
				if (itemDef.TwoHanded && mBody.EquippedItems.Count == 0)
				{
					num = 1.4f;
				}
			}
			break;
		case SquadPositionPerk.WayOfTheGnome:
			if (mBody.EquippedItems.Count == 0 && mBody.HeldItems.Count == 0)
			{
				num = 1f + (float)SkillLevel(CharacterSkillType.NaturalAttack.ToString()) / 25f;
			}
			break;
		case SquadPositionPerk.Sharpshooter:
			if (attackDef.IsRangedAttack() && mCurrentTarget != null)
			{
				float num2 = (mCurrentTarget.Position - Position).LengthSquared();
				float num3 = attackDef.AttackRange.Y * 0.5f;
				if (num2 > num3)
				{
					num = (num2 - num3) / num3 * 0.2f + 1f;
				}
			}
			break;
		case SquadPositionPerk.FinishHim:
			if (mCurrentTarget != null && mCurrentTarget.Body.StatusEffects.ContainsKey(HealthStatusAilment.FallenOver))
			{
				num = 1.2f;
			}
			break;
		case SquadPositionPerk.Sneaky:
			if (IsSneaking() && mCurrentTarget.CurrentTarget != this)
			{
				num = 1.2f;
			}
			break;
		case SquadPositionPerk.Swashbuckler:
			if (weapon.Item != null && weapon.Item.ItemID == ItemID.Pistol.ToString() && mBody.HeldItems.Count == 2 && ((mBody.HeldItems[0].ItemID == ItemID.Pistol.ToString() && mBody.HeldItems[1].ItemID == ItemID.Sword.ToString()) || (mBody.HeldItems[1].ItemID == ItemID.Pistol.ToString() && mBody.HeldItems[0].ItemID == ItemID.Sword.ToString())))
			{
				float num2 = (mCurrentTarget.Position - Position).LengthSquared();
				if (num2 < 2f)
				{
					num = 1.2f;
				}
			}
			break;
		}
		num *= mSquad.CommanderDamageBonus(this);
		return (!(mBody.MaxRange() > 2f)) ? (num * mSquad.FormationMeleeDamageBonus()) : (num * mSquad.FormationRangedDamageBonus());
	}

	private float FormationMoveSpeedBonus()
	{
		if (mSquad == null)
		{
			return 1f;
		}
		return mSquad.FormationMoveSpeedBonus();
	}

	private float FormationVisionBonus()
	{
		if (mSquad == null)
		{
			return 1f;
		}
		return mSquad.FormationVisionBonus();
	}

	private float FormationBlockChanceBonus()
	{
		if (mSquad == null)
		{
			return 1f;
		}
		return mSquad.FormationBlockChanceBonus();
	}

	private float FormationBlockRateBonus()
	{
		if (mSquad == null)
		{
			return 1f;
		}
		return mSquad.FormationBlockRateBonus();
	}
}
