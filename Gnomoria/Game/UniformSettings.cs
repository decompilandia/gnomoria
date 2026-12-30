using System.Collections.Generic;
using System.IO;
using System.Text;
using GameLibrary;

namespace Game;

public class UniformSettings
{
	private List<GameLibrary.UniformSettings.Uniform> mDefaultUniforms;

	private Dictionary<string, List<string>> mAllowedMaterialIDsPerItemIDs;

	private HashSet<string> mWeapons;

	private HashSet<string> m2HWeapons;

	private HashSet<string> mShield;

	private HashSet<string> mArmor;

	private List<List<string>> mAny1HWeapon;

	private List<List<string>> mAny2HWeapon;

	public List<GameLibrary.UniformSettings.Uniform> DefaultUniforms => mDefaultUniforms;

	public Dictionary<string, List<string>> AllowedMaterialsPerItemIDs => mAllowedMaterialIDsPerItemIDs;

	public HashSet<string> AllWeapons => mWeapons;

	public HashSet<string> Armor => mArmor;

	public List<List<string>> Any1HWeapon => mAny1HWeapon;

	public List<List<string>> Any2HWeapon => mAny2HWeapon;

	public void ReadDefsVanilla(string path)
	{
		ReadDefs(GnomanEmpire.Instance.Content.Load<GameLibrary.UniformSettings>(path));
	}

	public void ReadDefsMod(string path)
	{
		ReadDefs(GameLibrary.UniformSettings.ParseXML(path));
	}

	public void AddDefsMod(string path, StringBuilder log)
	{
		if (File.Exists(path))
		{
			log.AppendLine($"Reading {path}");
			AddDefs(GameLibrary.UniformSettings.ParseXML(path));
		}
	}

	private void ReadDefs(GameLibrary.UniformSettings settings)
	{
		mDefaultUniforms = new List<GameLibrary.UniformSettings.Uniform>(settings.DefaultUniforms);
		mAllowedMaterialIDsPerItemIDs = new Dictionary<string, List<string>>();
		foreach (GameLibrary.UniformSettings.MaterialGroup materialGroup in settings.MaterialGroups)
		{
			foreach (string itemID in materialGroup.ItemIDs)
			{
				if (mAllowedMaterialIDsPerItemIDs.TryGetValue(itemID, out var value))
				{
					MergeOrderedIDs(ref value, materialGroup.OrderedMaterialIDs);
				}
				else
				{
					mAllowedMaterialIDsPerItemIDs.Add(itemID, new List<string>(materialGroup.OrderedMaterialIDs));
				}
			}
		}
		mWeapons = new HashSet<string>(settings.Weapons);
		m2HWeapons = new HashSet<string>();
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		foreach (string mWeapon in mWeapons)
		{
			if (gameDefs.ItemDef(mWeapon).TwoHanded)
			{
				m2HWeapons.Add(mWeapon);
			}
		}
		mShield = new HashSet<string>(settings.Shield);
		mArmor = new HashSet<string>(settings.Armor);
		mAny1HWeapon = new List<List<string>>(settings.Any1HWeapon);
		mAny2HWeapon = new List<List<string>>(settings.Any2HWeapon);
	}

	private void AddDefs(GameLibrary.UniformSettings settings)
	{
		foreach (GameLibrary.UniformSettings.Uniform defaultUniform in settings.DefaultUniforms)
		{
			foreach (GameLibrary.UniformSettings.Uniform mDefaultUniform in mDefaultUniforms)
			{
				if (defaultUniform.Name != mDefaultUniform.Name)
				{
					mDefaultUniforms.Add(defaultUniform);
					break;
				}
			}
		}
		foreach (GameLibrary.UniformSettings.MaterialGroup materialGroup in settings.MaterialGroups)
		{
			foreach (string itemID in materialGroup.ItemIDs)
			{
				if (mAllowedMaterialIDsPerItemIDs.TryGetValue(itemID, out var value))
				{
					MergeOrderedIDs(ref value, materialGroup.OrderedMaterialIDs);
				}
				else
				{
					mAllowedMaterialIDsPerItemIDs.Add(itemID, new List<string>(materialGroup.OrderedMaterialIDs));
				}
			}
		}
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		foreach (string weapon in settings.Weapons)
		{
			mWeapons.Add(weapon);
			if (gameDefs.ItemDef(weapon).TwoHanded)
			{
				m2HWeapons.Add(weapon);
			}
		}
		foreach (string item in settings.Shield)
		{
			mShield.Add(item);
		}
		foreach (string item2 in settings.Armor)
		{
			mArmor.Add(item2);
		}
		for (int i = 0; i < settings.Any1HWeapon.Count; i++)
		{
			if (i >= mAny1HWeapon.Count)
			{
				mAny1HWeapon.Add(settings.Any1HWeapon[i]);
				continue;
			}
			List<string> IDs = mAny1HWeapon[i];
			MergeOrderedIDs(ref IDs, settings.Any1HWeapon[i]);
		}
		for (int i = 0; i < settings.Any2HWeapon.Count; i++)
		{
			if (i >= Any2HWeapon.Count)
			{
				Any2HWeapon.Add(settings.Any2HWeapon[i]);
				continue;
			}
			List<string> IDs = Any2HWeapon[i];
			MergeOrderedIDs(ref IDs, settings.Any2HWeapon[i]);
		}
	}

	private void MergeOrderedIDs(ref List<string> IDs, List<string> orderedIDs)
	{
		List<string> list = new List<string>();
		foreach (string orderedID in orderedIDs)
		{
			int num = IDs.IndexOf(orderedID);
			if (num == -1)
			{
				list.Add(orderedID);
				continue;
			}
			IDs.InsertRange(num, list);
			list.Clear();
		}
		IDs.AddRange(list);
	}

	public bool IsWeapon(string itemID)
	{
		return mWeapons.Contains(itemID) || itemID == "ITEMID_ANY" || itemID == "ITEMID_ANY2H";
	}

	public bool Is2HWeapon(string itemID)
	{
		return m2HWeapons.Contains(itemID) || itemID == "ITEMID_ANY2H";
	}

	public bool IsShield(string itemID)
	{
		return mShield.Contains(itemID);
	}

	public bool IsArmor(string itemID)
	{
		return mArmor.Contains(itemID);
	}
}
