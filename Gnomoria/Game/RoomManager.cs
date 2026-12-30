using System.Collections.Generic;
using System.IO;
using System.Linq;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class RoomManager
{
	private List<PersonalQuarters> mUnclaimedBedrooms;

	private List<PersonalQuarters> mClaimedBedrooms;

	private Dictionary<RoomType, List<CommunityRoom>> mCommunityRooms;

	private CommunityRoom mGreatHall;

	public List<PersonalQuarters> UnclaimedBedrooms => mUnclaimedBedrooms;

	public List<PersonalQuarters> ClaimedBedrooms => mClaimedBedrooms;

	public Dictionary<RoomType, List<CommunityRoom>> CommunityRooms => mCommunityRooms;

	public CommunityRoom GreatHall => mGreatHall;

	public RoomManager()
	{
		mUnclaimedBedrooms = new List<PersonalQuarters>();
		mClaimedBedrooms = new List<PersonalQuarters>();
		mCommunityRooms = new Dictionary<RoomType, List<CommunityRoom>>();
		mGreatHall = null;
	}

	public RoomManager(BinaryReader reader)
	{
		int num = reader.ReadInt32();
		mUnclaimedBedrooms = new List<PersonalQuarters>(num);
		mClaimedBedrooms = new List<PersonalQuarters>();
		for (int i = 0; i < num; i++)
		{
			mUnclaimedBedrooms.Add(new PersonalQuarters(reader, this));
		}
		num = reader.ReadInt32();
		mClaimedBedrooms.Capacity = num;
		for (int i = 0; i < num; i++)
		{
			mClaimedBedrooms.Add(new PersonalQuarters(reader, this));
		}
		num = reader.ReadInt32();
		mCommunityRooms = new Dictionary<RoomType, List<CommunityRoom>>(num);
		for (int i = 0; i < num; i++)
		{
			RoomType roomType = (RoomType)reader.ReadInt32();
			int num2 = reader.ReadInt32();
			List<CommunityRoom> list = new List<CommunityRoom>(num2);
			for (int j = 0; j < num2; j++)
			{
				if (roomType == RoomType.Hospital)
				{
					list.Add(new Hospital(reader));
				}
				else
				{
					list.Add(new CommunityRoom(reader));
				}
			}
			mCommunityRooms[roomType] = list;
		}
		int num3 = reader.ReadInt32();
		if (num3 > -1)
		{
			mGreatHall = mCommunityRooms[RoomType.DiningRoom][num3];
		}
	}

	public void OnSerializationComplete()
	{
		foreach (PersonalQuarters mUnclaimedBedroom in mUnclaimedBedrooms)
		{
			mUnclaimedBedroom.OnSerializationComplete();
		}
		foreach (PersonalQuarters mClaimedBedroom in mClaimedBedrooms)
		{
			mClaimedBedroom.OnSerializationComplete();
		}
		foreach (KeyValuePair<RoomType, List<CommunityRoom>> mCommunityRoom in mCommunityRooms)
		{
			foreach (CommunityRoom item in mCommunityRoom.Value)
			{
				item.OnSerializationComplete();
			}
		}
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mUnclaimedBedrooms.Count);
		foreach (PersonalQuarters mUnclaimedBedroom in mUnclaimedBedrooms)
		{
			mUnclaimedBedroom.Serialize(writer);
		}
		writer.Write(mClaimedBedrooms.Count);
		foreach (PersonalQuarters mClaimedBedroom in mClaimedBedrooms)
		{
			mClaimedBedroom.Serialize(writer);
		}
		writer.Write(mCommunityRooms.Count);
		foreach (KeyValuePair<RoomType, List<CommunityRoom>> mCommunityRoom in mCommunityRooms)
		{
			writer.Write((int)mCommunityRoom.Key);
			writer.Write(mCommunityRoom.Value.Count);
			foreach (CommunityRoom item in mCommunityRoom.Value)
			{
				item.Serialize(writer);
			}
		}
		if (mGreatHall != null && mCommunityRooms.TryGetValue(RoomType.DiningRoom, out var value))
		{
			writer.Write(value.IndexOf(mGreatHall));
		}
		else
		{
			writer.Write(-1);
		}
	}

	public void CreateRoom(RoomType type, Rectangle area, int level)
	{
		if (TryToMerge(type, area, level))
		{
			return;
		}
		object obj;
		switch (type)
		{
		case RoomType.PersonalQuarters:
		{
			PersonalQuarters personalQuarters = new PersonalQuarters(level);
			personalQuarters.DivideIntoAllowedAreas(area);
			if (personalQuarters.Areas.Count > 0)
			{
				mUnclaimedBedrooms.Add(personalQuarters);
				personalQuarters.ShowUI();
			}
			return;
		}
		default:
			obj = new CommunityRoom(type, level);
			break;
		case RoomType.Hospital:
			obj = new Hospital(type, level);
			break;
		}
		CommunityRoom communityRoom = (CommunityRoom)obj;
		communityRoom.DivideIntoAllowedAreas(area);
		if (communityRoom.Areas.Count > 0)
		{
			communityRoom.ShowUI();
			if (mCommunityRooms.TryGetValue(type, out var value))
			{
				mCommunityRooms[type].Add(communityRoom);
				return;
			}
			value = new List<CommunityRoom>();
			value.Add(communityRoom);
			mCommunityRooms[type] = value;
		}
	}

	public List<Room> ConnectedRooms(RoomType type, Rectangle area, int level)
	{
		if (type == RoomType.PersonalQuarters)
		{
			return ConnectedPersonalQuarters(area, level);
		}
		return ConnectedCommunityRoom(type, area, level);
	}

	private List<Room> ConnectedPersonalQuarters(Rectangle area, int level)
	{
		List<Room> list = new List<Room>();
		Map map = GnomanEmpire.Instance.Map;
		for (int i = area.Top; i <= area.Bottom; i++)
		{
			for (int j = area.Left; j <= area.Right; j++)
			{
				Vector3 pos = new Vector3(j, i, level);
				MapCell cell = map.GetCell(pos);
				if (cell != null && cell.Designation is PersonalQuarters)
				{
					PersonalQuarters item = cell.Designation as PersonalQuarters;
					if (!list.Contains(item))
					{
						list.Add(item);
					}
				}
			}
		}
		return list;
	}

	private List<Room> ConnectedCommunityRoom(RoomType type, Rectangle area, int level)
	{
		List<Room> list = new List<Room>();
		Map map = GnomanEmpire.Instance.Map;
		for (int i = area.Top; i <= area.Bottom; i++)
		{
			for (int j = area.Left; j <= area.Right; j++)
			{
				Vector3 pos = new Vector3(j, i, level);
				MapCell cell = map.GetCell(pos);
				if (cell != null && cell.Designation is CommunityRoom)
				{
					CommunityRoom communityRoom = cell.Designation as CommunityRoom;
					if (communityRoom.RoomType == type && !list.Contains(communityRoom))
					{
						list.Add(communityRoom);
					}
				}
			}
		}
		return list;
	}

	private bool TryToMerge(RoomType type, Rectangle area, int level)
	{
		List<Room> list = ConnectedRooms(type, area, level);
		if (list.Count == 1)
		{
			list[0].DivideIntoAllowedAreas(area);
			return true;
		}
		return false;
	}

	public void RemoveRoom(Room room)
	{
		if (room.RoomType == RoomType.PersonalQuarters)
		{
			PersonalQuarters personalQuarters = room as PersonalQuarters;
			if (mUnclaimedBedrooms.Remove(personalQuarters))
			{
				personalQuarters.Remove();
			}
			else if (mClaimedBedrooms.Remove(personalQuarters))
			{
				personalQuarters.Remove();
			}
		}
		else
		{
			CommunityRoom communityRoom = room as CommunityRoom;
			if (mCommunityRooms.TryGetValue(room.RoomType, out var value) && value.Remove(communityRoom))
			{
				communityRoom.Remove();
			}
		}
	}

	public void ClaimPersonalQuarters(PersonalQuarters room)
	{
		if (mUnclaimedBedrooms.Remove(room))
		{
			mClaimedBedrooms.Add(room);
		}
	}

	public void UnclaimPersonalQuarters(PersonalQuarters room)
	{
		if (mClaimedBedrooms.Remove(room))
		{
			mUnclaimedBedrooms.Add(room);
		}
	}

	public void SetGreatHall(CommunityRoom room)
	{
		mGreatHall = room;
	}

	public Construction FindHospitalBed(Character character)
	{
		if (!mCommunityRooms.TryGetValue(RoomType.Hospital, out var value))
		{
			return null;
		}
		IOrderedEnumerable<CommunityRoom> orderedEnumerable = value.OrderBy((CommunityRoom room) => Map.DistanceSquaredWithBias(room.CenterPosition(), character.Position));
		foreach (CommunityRoom item in orderedEnumerable)
		{
			if (!(item is Hospital { Suspended: false }))
			{
				continue;
			}
			foreach (Construction item2 in item.Furniture)
			{
				if (item2.EffectAmount(ItemEffectType.Sleep) > 0f && !item2.Claimed)
				{
					return item2;
				}
			}
		}
		return null;
	}

	public HealPatientJob FindHealPatientJob(Character character)
	{
		if (!mCommunityRooms.TryGetValue(RoomType.Hospital, out var value))
		{
			return null;
		}
		Map map = GnomanEmpire.Instance.Map;
		IOrderedEnumerable<CommunityRoom> orderedEnumerable = from room in value
			orderby (room as Hospital).Priority, Map.DistanceSquaredWithBias(room.CenterPosition(), character.Position)
			select room;
		foreach (CommunityRoom item2 in orderedEnumerable)
		{
			if (!(item2 is Hospital { Suspended: false }))
			{
				continue;
			}
			foreach (Construction item3 in item2.Furniture)
			{
				if (item3.Claimed)
				{
					MapCell cell = map.GetCell(item3.Position);
					if (cell.ProposedJob != null || (!item3.ClaimedBy.Body.NeedsCast() && !item3.ClaimedBy.Body.NeedsBandage()) || item3.ClaimedBy == character)
					{
						continue;
					}
					StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
					Item item = stockManager.FindClosestItem(character.Position, item3.ClaimedBy.RaceDef.HealingItemID, "MATERIALID_NONE");
					if (item != null)
					{
						HealPatientJob healPatientJob = new HealPatientJob(item3.Position);
						if (healPatientJob.PathTo(character))
						{
							healPatientJob.RequiredComponents.Add(new JobComponent(item.ItemID, item.MaterialID));
							return healPatientJob;
						}
						healPatientJob.Clear();
					}
				}
				else
				{
					MapCell cell = map.GetCell(item3.Position);
					if (cell.ProposedJob != null && cell.ProposedJob is HealPatientJob)
					{
						cell.ProposedJob.Clear();
					}
				}
			}
		}
		return null;
	}

	public FeedPatientJob FindFeedPatientJob(Character character)
	{
		if (!mCommunityRooms.TryGetValue(RoomType.Hospital, out var value))
		{
			return null;
		}
		Map map = GnomanEmpire.Instance.Map;
		IOrderedEnumerable<CommunityRoom> orderedEnumerable = from room in value
			orderby (room as Hospital).Priority, Map.DistanceSquaredWithBias(room.CenterPosition(), character.Position)
			select room;
		foreach (CommunityRoom item2 in orderedEnumerable)
		{
			if (!(item2 is Hospital { Suspended: false }))
			{
				continue;
			}
			foreach (Construction item3 in item2.Furniture)
			{
				if (item3.Claimed)
				{
					MapCell cell = map.GetCell(item3.Position);
					if (cell.ProposedJob != null || (!item3.ClaimedBy.Body.IsHungry && !item3.ClaimedBy.Body.IsThirsty) || item3.ClaimedBy == character)
					{
						continue;
					}
					StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
					Item item = null;
					if (item3.ClaimedBy.Body.IsDyingOfThirst)
					{
						item = FindEntityWithEffect(character, ItemEffectType.Drink);
					}
					else if (item3.ClaimedBy.Body.IsStarving)
					{
						item = FindEntityWithEffect(character, ItemEffectType.Food);
					}
					else if (item3.ClaimedBy.Body.IsThirsty)
					{
						item = FindEntityWithEffect(character, ItemEffectType.Drink);
					}
					else if (item3.ClaimedBy.Body.IsHungry)
					{
						item = FindEntityWithEffect(character, ItemEffectType.Food);
					}
					if (item != null)
					{
						FeedPatientJob feedPatientJob = new FeedPatientJob(item3.Position);
						if (feedPatientJob.PathTo(character))
						{
							feedPatientJob.RequiredComponents.Add(new JobComponent(item.ItemID, item.MaterialID));
							return feedPatientJob;
						}
						feedPatientJob.Clear();
					}
				}
				else
				{
					MapCell cell = map.GetCell(item3.Position);
					if (cell.ProposedJob != null && cell.ProposedJob is FeedPatientJob)
					{
						cell.ProposedJob.Clear();
					}
				}
			}
		}
		return null;
	}

	public InstallLimbJob FindInstallLimbJob(Character character)
	{
		if (!mCommunityRooms.TryGetValue(RoomType.Hospital, out var value))
		{
			return null;
		}
		Map map = GnomanEmpire.Instance.Map;
		IOrderedEnumerable<CommunityRoom> orderedEnumerable = from room in value
			orderby (room as Hospital).Priority, Map.DistanceSquaredWithBias(room.CenterPosition(), character.Position)
			select room;
		foreach (CommunityRoom item2 in orderedEnumerable)
		{
			if (!(item2 is Hospital { Suspended: false }))
			{
				continue;
			}
			ItemSettings itemSettings = GnomanEmpire.Instance.GameDefs.ItemSettings;
			foreach (Construction item3 in item2.Furniture)
			{
				if (item3.Claimed)
				{
					MapCell cell = map.GetCell(item3.Position);
					if (cell.ProposedJob != null)
					{
						continue;
					}
					BodySection bodySection = item3.ClaimedBy.Body.NeedsArtificialLimb();
					if (bodySection == null || item3.ClaimedBy == character)
					{
						continue;
					}
					string text = itemSettings.BodyPartToItemID(bodySection.BodyPartID);
					if (text == "ITEMID_NONE")
					{
						continue;
					}
					Item item = FindClosestItemOrderedByMetal(character.Position, text);
					if (item != null)
					{
						InstallLimbJob installLimbJob = new InstallLimbJob(item3.Position, item);
						if (installLimbJob.PathTo(character))
						{
							return installLimbJob;
						}
						installLimbJob.Clear();
					}
				}
				else
				{
					MapCell cell = map.GetCell(item3.Position);
					if (cell.ProposedJob != null && cell.ProposedJob is InstallLimbJob)
					{
						cell.ProposedJob.Clear();
					}
				}
			}
		}
		return null;
	}

	public RemoveLimbJob FindRemoveLimbJob(Character character)
	{
		if (!mCommunityRooms.TryGetValue(RoomType.Hospital, out var value))
		{
			return null;
		}
		Map map = GnomanEmpire.Instance.Map;
		IOrderedEnumerable<CommunityRoom> orderedEnumerable = from room in value
			orderby (room as Hospital).Priority, Map.DistanceSquaredWithBias(room.CenterPosition(), character.Position)
			select room;
		foreach (CommunityRoom item2 in orderedEnumerable)
		{
			if (!(item2 is Hospital { Suspended: false }))
			{
				continue;
			}
			foreach (Construction item3 in item2.Furniture)
			{
				if (item3.Claimed)
				{
					MapCell cell = map.GetCell(item3.Position);
					if (cell.ProposedJob != null)
					{
						continue;
					}
					Item item = item3.ClaimedBy.Body.NeedsArtificialLimbRemoved();
					if (item != null && item3.ClaimedBy != character)
					{
						RemoveLimbJob removeLimbJob = new RemoveLimbJob(item3.Position);
						if (removeLimbJob.PathTo(character))
						{
							return removeLimbJob;
						}
						removeLimbJob.Clear();
					}
				}
				else
				{
					MapCell cell = map.GetCell(item3.Position);
					if (cell.ProposedJob != null && cell.ProposedJob is RemoveLimbJob)
					{
						cell.ProposedJob.Clear();
					}
				}
			}
		}
		return null;
	}

	private Item FindClosestItemOrderedByMetal(Vector3 position, string itemID, ItemQuality itemQuality = ItemQuality.Poor, bool atLeastQuality = true, bool prioritizeQuality = true)
	{
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		List<string> artificialLimbMaterialIDs = GnomanEmpire.Instance.GameDefs.ItemSettings.ArtificialLimbMaterialIDs;
		foreach (string item2 in artificialLimbMaterialIDs)
		{
			Item item = stockManager.FindClosestItem(position, itemID, item2, itemQuality, atLeastQuality, prioritizeQuality);
			if (item != null)
			{
				return item;
			}
		}
		return null;
	}

	private Item FindEntityWithEffect(Character character, ItemEffectType itemEffect)
	{
		Item result = null;
		if (character.FindEntity(itemEffect))
		{
			result = character.CurrentNeedGoal as Item;
			character.CurrentNeedGoal = null;
		}
		return result;
	}
}
