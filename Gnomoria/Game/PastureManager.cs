using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;

namespace Game;

public class PastureManager
{
	private List<Pasture> mPastures;

	public List<Pasture> Pastures => mPastures;

	public PastureManager()
	{
		mPastures = new List<Pasture>();
	}

	public PastureManager(BinaryReader reader)
	{
		int num = reader.ReadInt32();
		mPastures = new List<Pasture>(num);
		for (int i = 0; i < num; i++)
		{
			mPastures.Add(new Pasture(reader));
		}
	}

	public void OnSerializationComplete()
	{
		foreach (Pasture mPasture in mPastures)
		{
			mPasture.OnSerializationComplete();
		}
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mPastures.Count);
		foreach (Pasture mPasture in mPastures)
		{
			mPasture.Serialize(writer);
		}
	}

	public void CreatePasture(Rectangle area, int level)
	{
		if (!TryToMerge(area, level))
		{
			Pasture pasture = new Pasture(level);
			pasture.DivideIntoAllowedAreas(area);
			if (pasture.Areas.Count > 0)
			{
				mPastures.Add(pasture);
				pasture.ShowUI();
			}
		}
	}

	public List<Pasture> ConnectedPastures(Rectangle area, int level)
	{
		List<Pasture> list = new List<Pasture>();
		Map map = GnomanEmpire.Instance.Map;
		for (int i = area.Top; i <= area.Bottom; i++)
		{
			for (int j = area.Left; j <= area.Right; j++)
			{
				Vector3 pos = new Vector3(j, i, level);
				MapCell cell = map.GetCell(pos);
				if (cell != null && cell.Designation is Pasture)
				{
					Pasture item = cell.Designation as Pasture;
					if (!list.Contains(item))
					{
						list.Add(item);
					}
				}
			}
		}
		return list;
	}

	private bool TryToMerge(Rectangle area, int level)
	{
		List<Pasture> list = ConnectedPastures(area, level);
		if (list.Count == 1)
		{
			list[0].DivideIntoAllowedAreas(area);
			return true;
		}
		return false;
	}

	public void RemovePasture(Pasture pasture)
	{
		if (mPastures.Remove(pasture))
		{
			pasture.Remove();
		}
	}

	public PastureAnimalJob FindPastureAnimalJob(Character character)
	{
		IOrderedEnumerable<Pasture> orderedEnumerable = from pasture in mPastures
			orderby pasture.Priority, Map.DistanceSquaredWithBias(pasture.CenterPosition(), character.Position)
			select pasture;
		foreach (Pasture item in orderedEnumerable)
		{
			if (item.Suspended)
			{
				continue;
			}
			Vector3 position = item.RandomPosition();
			if (!character.CanReach(position, adjacent: false))
			{
				continue;
			}
			Character character2 = item.FindUnpasturedAnimal(character);
			if (character2 != null)
			{
				PastureAnimalJob pastureAnimalJob = new PastureAnimalJob(position, character2, 1f);
				if (character2.CanReach(pastureAnimalJob.Position, adjacent: false) && pastureAnimalJob.PathTo(character))
				{
					return pastureAnimalJob;
				}
				pastureAnimalJob.Clear();
			}
		}
		return null;
	}

	public FarmAnimalJob FindFarmableAnimalJob(Character character)
	{
		IOrderedEnumerable<Pasture> orderedEnumerable = from pasture in mPastures
			orderby pasture.Priority, Map.DistanceSquaredWithBias(pasture.CenterPosition(), character.Position)
			select pasture;
		foreach (Pasture item in orderedEnumerable)
		{
			if (item.Suspended)
			{
				continue;
			}
			Character character2 = item.FindFarmableAnimal();
			if (character2 != null)
			{
				FarmAnimalJob farmAnimalJob = new FarmAnimalJob(character2.Position, character2, 3f);
				if (farmAnimalJob.PathTo(character))
				{
					return farmAnimalJob;
				}
				farmAnimalJob.Clear();
			}
		}
		return null;
	}

	public bool CanBePastured(Character character)
	{
		foreach (Pasture mPasture in mPastures)
		{
			if (mPasture.CanFitAnimal(character))
			{
				return true;
			}
		}
		return false;
	}

	public FillTroughJob FindFillTroughJob(Character character)
	{
		IOrderedEnumerable<Pasture> orderedEnumerable = from pasture in mPastures
			orderby pasture.Priority, Map.DistanceSquaredWithBias(pasture.CenterPosition(), character.Position)
			select pasture;
		foreach (Pasture item in orderedEnumerable)
		{
			if (item.Suspended)
			{
				continue;
			}
			Trough trough = item.FindTroughToFill();
			if (trough != null)
			{
				FillTroughJob fillTroughJob = new FillTroughJob(trough.Position);
				fillTroughJob.RequiredComponents.Add(new JobComponent(trough.FoodItemID, trough.FoodMaterial));
				if (fillTroughJob.PathTo(character))
				{
					trough.SetCurrentJob(fillTroughJob);
					return fillTroughJob;
				}
				fillTroughJob.Clear();
			}
		}
		return null;
	}
}
