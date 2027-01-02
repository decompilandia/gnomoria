using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class Pasture : Designation
{
	private string mAnimal;

	private List<Character> mPasturedAnimals;

	private int mTotalSpace;

	private int mUsedSpace;

	private int mMaxMales;

	private int mMaxFemales;

	private int mPriority;

	private bool mSuspended;

	private string mFoodMaterial;

	private List<Trough> mTroughs;

	public string AnimalID
	{
		get
		{
			return mAnimal;
		}
		set
		{
			SetAnimalID(value);
		}
	}

	public List<Character> PasturedAnimals => mPasturedAnimals;

	public int TotalSpace => mTotalSpace;

	public int MaxMales
	{
		get
		{
			return mMaxMales;
		}
		set
		{
			SetMaxGender(value, GenderType.Male);
		}
	}

	public int MaxFemales
	{
		get
		{
			return mMaxFemales;
		}
		set
		{
			SetMaxGender(value, GenderType.Female);
		}
	}

	public int Priority
	{
		get
		{
			return mPriority;
		}
		set
		{
			mPriority = value;
		}
	}

	public bool Suspended
	{
		get
		{
			return mSuspended;
		}
		set
		{
			Suspend(value);
		}
	}

	public string FoodItemID => GetFoodItemID();

	public string FoodMaterial => mFoodMaterial;

	public Pasture(int level)
		: base(level)
	{
		mColor = new Color(0.5f, 0f, 0.75f, 0.25f);
		mAnimal = "RACEID_NONE";
		mPasturedAnimals = new List<Character>();
		mPriority = 5;
		mSuspended = false;
		mFoodMaterial = "MATERIALID_NONE";
		mTroughs = new List<Trough>();
		Region region = GnomanEmpire.Instance.Region;
		region.OnNightStart = (NightStartEventHandler)Delegate.Combine(region.OnNightStart, new NightStartEventHandler(OnNightStart));
	}

	public Pasture(BinaryReader reader)
		: base(reader)
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion < 82)
		{
			mAnimal = AIDirector.ConvertRaceID(reader.ReadInt32());
		}
		else
		{
			mAnimal = reader.ReadString();
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		mUsedSpace = 0;
		int num = reader.ReadInt32();
		mPasturedAnimals = new List<Character>(num);
		for (int i = 0; i < num; i++)
		{
			Character character = entityManager.Entity(reader.ReadUInt32()) as Character;
			character.JoinPasture(this);
		}
		mTotalSpace = reader.ReadInt32();
		mMaxMales = reader.ReadInt32();
		mMaxFemales = reader.ReadInt32();
		mPriority = reader.ReadInt32();
		mSuspended = reader.ReadBoolean();
		if (GnomanEmpire.Instance.LoadingSaveVersion < 35)
		{
			mFoodMaterial = "MATERIALID_NONE";
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 75)
		{
			mFoodMaterial = Map.ConvertMaterialID(reader.ReadInt32());
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 76)
		{
			mFoodMaterial = Map.ConvertMaterialID_Pre76(reader.ReadString());
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 78)
		{
			mFoodMaterial = Map.ConvertMaterialID_Pre78(reader.ReadString());
		}
		else
		{
			mFoodMaterial = reader.ReadString();
		}
		Region region = GnomanEmpire.Instance.Region;
		region.OnNightStart = (NightStartEventHandler)Delegate.Combine(region.OnNightStart, new NightStartEventHandler(OnNightStart));
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mAnimal);
		writer.Write(mPasturedAnimals.Count);
		foreach (Character mPasturedAnimal in mPasturedAnimals)
		{
			writer.Write(mPasturedAnimal.ID);
		}
		writer.Write(mTotalSpace);
		writer.Write(mMaxMales);
		writer.Write(mMaxFemales);
		writer.Write(mPriority);
		writer.Write(mSuspended);
		writer.Write(mFoodMaterial);
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		mTroughs = new List<Trough>();
		Map map = GnomanEmpire.Instance.Map;
		foreach (Rectangle mArea in mAreas)
		{
			for (int i = mArea.Top; i <= mArea.Bottom; i++)
			{
				for (int j = mArea.Left; j <= mArea.Right; j++)
				{
					Vector3 pos = new Vector3(j, i, mLevel);
					MapCell cell = map.GetCell(pos);
					if (cell.EmbeddedWall is Trough)
					{
						mTroughs.Add(cell.EmbeddedWall as Trough);
					}
				}
			}
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 35)
		{
			return;
		}
		int num = MaxCapacity();
		if (mMaxMales > num)
		{
			SetMaxGender(num, GenderType.Male);
		}
		if (mMaxFemales > num)
		{
			SetMaxGender(num, GenderType.Female);
		}
		int pastureGuard = 0;
		while (mPasturedAnimals.Count > num && mPasturedAnimals.Count > 0)
		{
			if (++pastureGuard > 4096)
			{
				FreezeWatchdog.BoundHit("Pasture.EnforceMax", pastureGuard, "remaining=" + mPasturedAnimals.Count);
				break;
			}
			int before = mPasturedAnimals.Count;
			Character character = mPasturedAnimals[0];
			character.LeavePasture();
			if (mPasturedAnimals.Count >= before && mPasturedAnimals.Count > 0 && mPasturedAnimals[0] == character)
			{
				mPasturedAnimals.RemoveAt(0);
			}
			MapCell cell = map.GetCell(character.Position);
			if (cell.ProposedJob != null && cell.ProposedJob is PastureAnimalJob pastureAnimalJob && pastureAnimalJob.RequiredCharacter != character)
			{
				pastureAnimalJob.RemoveJob();
			}
		}
	}

	protected override bool ShouldDraw()
	{
		return mMouseHovered || GnomanEmpire.Instance.Region.TileSelectionManager.NextJob == JobType.CreatePasture || GnomanEmpire.Instance.Settings.ShowPastures;
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 pos, float visibility)
	{
		if (mSuspended)
		{
			base.Draw(spriteBatch, pos, new Color(0.75f, 0f, 0f, 0.25f), visibility);
		}
		else
		{
			base.Draw(spriteBatch, pos, visibility);
		}
	}

	public override void Remove()
	{
		SetAnimalID("RACEID_NONE");
		Region region = GnomanEmpire.Instance.Region;
		region.OnNightStart = (NightStartEventHandler)Delegate.Remove(region.OnNightStart, new NightStartEventHandler(OnNightStart));
		base.Remove();
	}

	public override void RemoveFromManager()
	{
		GnomanEmpire.Instance.Fortress.PastureManager.RemovePasture(this);
	}

	protected override void FinishedDividingAreas()
	{
		bool flag = false;
		bool flag2 = false;
		if (mAnimal == "RACEID_NONE")
		{
			mTotalSpace = 0;
			mUsedSpace = 0;
			mMaxMales = 0;
			mMaxFemales = 0;
		}
		else
		{
			int num = MaxCapacity();
			mTotalSpace = 0;
			if (mMaxMales == num)
			{
				flag = true;
			}
			if (mMaxFemales == num)
			{
				flag2 = true;
			}
		}
		foreach (Rectangle mArea in mAreas)
		{
			mTotalSpace += (mArea.Width + 1) * (mArea.Height + 1);
		}
		int num2 = MaxCapacity();
		if (flag)
		{
			mMaxMales = num2;
		}
		if (flag2)
		{
			mMaxFemales = num2;
		}
	}

	protected override void AddingCell(MapCell cell)
	{
	}

	protected override void RemovingCell(MapCell cell)
	{
		if (cell.ProposedJob != null)
		{
			cell.ProposedJob.RemoveJob();
		}
		if (cell.EmbeddedWall is Trough)
		{
			Trough trough = cell.EmbeddedWall as Trough;
			trough.Deconstruct();
		}
	}

	protected override string GenerateName()
	{
		if (mAnimal == "RACEID_NONE")
		{
			return "pasture";
		}
		RaceDef raceDef = GnomanEmpire.Instance.GameDefs.RaceDef(mAnimal);
		return $"{raceDef.Name} pasture";
	}

	protected override bool CanDesignateCell(MapCell cell, Vector3 pos)
	{
		return GnomanEmpire.Instance.Map.IsWalkable(pos) && !cell.HasWall() && !cell.HasRamp() && !cell.HasDesignation() && cell.ProposedJob == null && cell.EmbeddedFloor is Grass;
	}

	public override void ShowUI()
	{
#if ANDROID
		if (Game.GUI.Mobile.MobileUI.Instance != null)
		{
			Game.GUI.Mobile.MobileUI.Instance.OpenDesignation(this);
			return;
		}
#endif
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new PastureUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	public bool CanFitAnimal(Character animal)
	{
		return !mSuspended && animal.RaceID == mAnimal && animal.Pasture == null && !animal.Claimed && animal.RaceDef.PastureSpace + mUsedSpace <= mTotalSpace && CanFitAnimalGender(animal);
	}

	private bool CanFitAnimalGender(Character animal)
	{
		int num = ((animal.History.Gender == GenderType.Male) ? mMaxMales : mMaxFemales);
		int num2 = 0;
		foreach (Character mPasturedAnimal in mPasturedAnimals)
		{
			if (mPasturedAnimal.History.Gender == animal.History.Gender && ++num2 >= num)
			{
				return false;
			}
		}
		return num2 < num;
	}

	public int AnimalSize()
	{
		if (mAnimal == "RACEID_NONE")
		{
			return 0;
		}
		RaceDef raceDef = GnomanEmpire.Instance.GameDefs.RaceDef(mAnimal);
		return raceDef.PastureSpace;
	}

	public int MaxCapacity()
	{
		if (mAnimal == "RACEID_NONE")
		{
			return 0;
		}
		RaceDef raceDef = GnomanEmpire.Instance.GameDefs.RaceDef(mAnimal);
		return mTotalSpace / raceDef.PastureSpace;
	}

	public int TotalFood()
	{
		int num = 0;
		foreach (Trough mTrough in mTroughs)
		{
			num += mTrough.ContainedResources.Count;
		}
		return num;
	}

	public void PastureAnimal(Character animal)
	{
		if (!mPasturedAnimals.Contains(animal))
		{
			mUsedSpace += animal.RaceDef.PastureSpace;
			mPasturedAnimals.Add(animal);
		}
	}

	public void UnpastureAnimal(Character animal)
	{
		if (mPasturedAnimals.Remove(animal))
		{
			mUsedSpace -= animal.RaceDef.PastureSpace;
		}
	}

	public Character FindUnpasturedAnimal(Character character)
	{
		Faction neutralFaction = GnomanEmpire.Instance.World.AIDirector.NeutralFaction;
		foreach (KeyValuePair<uint, Character> member in neutralFaction.Members)
		{
			if (CanFitAnimal(member.Value) && character.CanReach(member.Value.Position, adjacent: false))
			{
				return member.Value;
			}
		}
		return null;
	}

	public Character FindFarmableAnimal()
	{
		foreach (Character mPasturedAnimal in mPasturedAnimals)
		{
			if (mPasturedAnimal.Body.CanBeFarmed() && !mPasturedAnimal.Claimed && mPasturedAnimal.Cell().Designation == this)
			{
				return mPasturedAnimal;
			}
		}
		return null;
	}

	public Trough FindTroughToFill()
	{
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		foreach (Trough mTrough in mTroughs)
		{
			if (mTrough.FoodItemID == "ITEMID_NONE" || mTrough.IsFull() || mTrough.HasJob || !stockManager.IsItemAvailable(mTrough.Position, mTrough.FoodItemID, mTrough.FoodMaterial))
			{
				continue;
			}
			return mTrough;
		}
		return null;
	}

	public Trough FindAvailableTrough(Character character)
	{
		IOrderedEnumerable<Trough> orderedEnumerable = mTroughs.OrderBy((Trough trough) => Map.DistanceSquaredWithBias(trough.Position, character.Position));
		foreach (Trough item in orderedEnumerable)
		{
			if (item.ContainedResources.Count > 0 && character.CanReach(item.Position, adjacent: true))
			{
				return item;
			}
		}
		return null;
	}

	public Character FindMate()
	{
		foreach (Character mPasturedAnimal in mPasturedAnimals)
		{
			if (mPasturedAnimal.History.Gender == GenderType.Female && !mPasturedAnimal.Body.IsPregnant && !mPasturedAnimal.Claimed)
			{
				return mPasturedAnimal;
			}
		}
		return null;
	}

	private void OnNightStart(object e, EventArgs args)
	{
		foreach (Character mPasturedAnimal in mPasturedAnimals)
		{
			if (mPasturedAnimal.History.Gender == GenderType.Male)
			{
				mPasturedAnimal.Body.ReadyToMate = true;
			}
		}
	}

	private void SetAnimalID(string animalID)
	{
		bool flag = false;
		if (mAnimal != animalID)
		{
			flag = true;
			int pastureGuard = 0;
			while (mPasturedAnimals.Count > 0)
			{
				if (++pastureGuard > 4096)
				{
					FreezeWatchdog.BoundHit("Pasture.SetAnimalID", pastureGuard, "remaining=" + mPasturedAnimals.Count);
					mPasturedAnimals.Clear();
					break;
				}
				int before = mPasturedAnimals.Count;
				Character animal = mPasturedAnimals[0];
				animal.LeavePasture();
				if (mPasturedAnimals.Count >= before && mPasturedAnimals.Count > 0 && mPasturedAnimals[0] == animal)
				{
					mPasturedAnimals.RemoveAt(0);
				}
			}
		}
		mAnimal = animalID;
		if (!flag)
		{
			return;
		}
		mMaxMales = MaxCapacity();
		mMaxFemales = MaxCapacity();
		mFoodMaterial = "MATERIALID_NONE";
		foreach (Trough mTrough in mTroughs)
		{
			SetTroughFoodSource(mTrough);
		}
	}

	private void SetMaxGender(int max, GenderType gender)
	{
		if (gender == GenderType.Male && max != mMaxMales)
		{
			mMaxMales = max;
			UnpastureGender(gender);
		}
		else if (gender == GenderType.Female && max != mMaxFemales)
		{
			mMaxFemales = max;
			UnpastureGender(gender);
		}
	}

	private void UnpastureGender(GenderType gender)
	{
		int num = ((gender == GenderType.Male) ? mMaxMales : mMaxFemales);
		bool flag = false;
		int num2 = 0;
		int num3 = 0;
		int genderGuard = 0;
		while (num3 < mPasturedAnimals.Count)
		{
			if (++genderGuard > 4096)
			{
				FreezeWatchdog.BoundHit("Pasture.UnpastureGender", genderGuard, "remaining=" + mPasturedAnimals.Count);
				break;
			}
			Character character = mPasturedAnimals[num3++];
			if (character.History.Gender == gender && ++num2 >= num)
			{
				flag = true;
				num3--;
				int before = mPasturedAnimals.Count;
				character.LeavePasture();
				if (mPasturedAnimals.Count >= before && num3 < mPasturedAnimals.Count && mPasturedAnimals[num3] == character)
				{
					mPasturedAnimals.RemoveAt(num3);
				}
			}
		}
		if (!flag && num != 0)
		{
			return;
		}
		Map map = GnomanEmpire.Instance.Map;
		foreach (Rectangle mArea in mAreas)
		{
			for (int i = mArea.Top; i <= mArea.Bottom; i++)
			{
				for (int j = mArea.Left; j <= mArea.Right; j++)
				{
					Vector3 pos = new Vector3(j, i, mLevel);
					MapCell cell = map.GetCell(pos);
					if (cell.ProposedJob != null && cell.ProposedJob is PastureAnimalJob { RequiredCharacter: not null } pastureAnimalJob && pastureAnimalJob.RequiredCharacter.History.Gender == gender)
					{
						pastureAnimalJob.RemoveJob();
					}
				}
			}
		}
	}

	private void RemoveJobs()
	{
		Map map = GnomanEmpire.Instance.Map;
		foreach (Rectangle mArea in mAreas)
		{
			for (int i = mArea.Top; i <= mArea.Bottom; i++)
			{
				for (int j = mArea.Left; j <= mArea.Right; j++)
				{
					Vector3 pos = new Vector3(j, i, mLevel);
					MapCell cell = map.GetCell(pos);
					if (cell.ProposedJob != null)
					{
						cell.ProposedJob.RemoveJob();
					}
				}
			}
		}
		foreach (Trough mTrough in mTroughs)
		{
			mTrough.CancelJob();
		}
	}

	private void Suspend(bool suspend)
	{
		if (suspend && !mSuspended)
		{
			RemoveJobs();
		}
		mSuspended = suspend;
	}

	public void AddTrough(Trough trough)
	{
		if (trough != null && !mTroughs.Contains(trough))
		{
			mTroughs.Add(trough);
			SetTroughFoodSource(trough);
		}
	}

	public void RemoveTrough(Trough trough)
	{
		mTroughs.Remove(trough);
	}

	public void SetFoodMaterial(string materialID)
	{
		mFoodMaterial = materialID;
		foreach (Trough mTrough in mTroughs)
		{
			SetTroughFoodSource(mTrough);
		}
	}

	private void SetTroughFoodSource(Trough trough)
	{
		trough.SetFoodSource(FoodItemID, mFoodMaterial);
	}

	private string GetFoodItemID()
	{
		if (mAnimal == "RACEID_NONE")
		{
			return "ITEMID_NONE";
		}
		RaceDef raceDef = GnomanEmpire.Instance.GameDefs.RaceDef(mAnimal);
		using (Dictionary<string, float>.KeyCollection.Enumerator enumerator = raceDef.AdditionalDiet.Keys.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				return enumerator.Current;
			}
		}
		return "ITEMID_NONE";
	}
}
