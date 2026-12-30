using System.Collections.Generic;
using System.IO;
using System.Text;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class TerrainSettings
{
	private string mHiddenCellSpriteID;

	private Color mHiddenCellColor;

	private string mDarknessIndicatorSpriteID;

	private Color mDarknessIndicatorColor;

	private string mTopLeftBorderID;

	private string mTopRightBorderID;

	private string mTopLeftWallBorderID;

	private string mTopRightWallBorderID;

	private string mLeftBorderID;

	private string mRightBorderID;

	private string mLeftWallBorderID;

	private string mRightWallBorderID;

	private string mBottomLeftBorderID;

	private string mBottomRightBorderID;

	private Dictionary<string, TerrainSprites> mTerrainSprites;

	private Dictionary<string, string> mMaterialIDsToStairIDs;

	private Dictionary<string, string> mMaterialIDsToRampIDs;

	private Dictionary<string, SpriteDesc[]> mMaterialIDsToEmbeddedSprites;

	private string mAirMaterialID;

	private string mWaterMaterialID;

	private string mRainMaterialID;

	private string mLavaMaterialID;

	private string mObsidianMaterialID;

	private string mDirtMaterialID;

	private string mClayMaterialID;

	private string mMudMaterialID;

	private List<string> mStoneMaterialIDs;

	private List<GameLibrary.TerrainSettings.GrowthSettings> mTrees;

	private List<GameLibrary.TerrainSettings.GrowthSettings> mPlants;

	private List<GameLibrary.TerrainSettings.GrowthSettings> mMinerals;

	public string HiddenCellSpriteID => mHiddenCellSpriteID;

	public Color HiddenCellColor => mHiddenCellColor;

	public string DarknessIndicatorSpriteID => mDarknessIndicatorSpriteID;

	public Color DarknessIndicatorColor => mDarknessIndicatorColor;

	public string TopLeftBorderID => mTopLeftBorderID;

	public string TopRightBorderID => mTopRightBorderID;

	public string TopLeftWallBorderID => mTopLeftWallBorderID;

	public string TopRightWallBorderID => mTopRightWallBorderID;

	public string LeftBorderID => mLeftBorderID;

	public string RightBorderID => mRightBorderID;

	public string LeftWallBorderID => mLeftWallBorderID;

	public string RightWallBorderID => mRightWallBorderID;

	public string BottomLeftBorderID => mBottomLeftBorderID;

	public string BottomRightBorderID => mBottomRightBorderID;

	public string AirMaterialID => mAirMaterialID;

	public string WaterMaterialID => mWaterMaterialID;

	public string RainMaterialID => mRainMaterialID;

	public string LavaMaterialID => mLavaMaterialID;

	public string ObsidianMaterialID => mObsidianMaterialID;

	public string DirtMaterialID => mDirtMaterialID;

	public string ClayMaterialID => mClayMaterialID;

	public string MudMaterialID => mMudMaterialID;

	public List<string> StoneMaterialIDs => mStoneMaterialIDs;

	public List<GameLibrary.TerrainSettings.GrowthSettings> Trees => mTrees;

	public List<GameLibrary.TerrainSettings.GrowthSettings> Plants => mPlants;

	public List<GameLibrary.TerrainSettings.GrowthSettings> Minerals => mMinerals;

	public void ReadDefsVanilla(string path)
	{
		ReadDefs(GnomanEmpire.Instance.Content.Load<GameLibrary.TerrainSettings>(path));
	}

	public void ReadDefsMod(string path)
	{
		ReadDefs(GameLibrary.TerrainSettings.ParseXML(path));
	}

	public void AddDefsMod(string path, StringBuilder log)
	{
		if (File.Exists(path))
		{
			log.AppendLine($"Reading {path}");
			AddDefs(GameLibrary.TerrainSettings.ParseXML(path));
		}
	}

	private void ReadDefs(GameLibrary.TerrainSettings terrainSettings)
	{
		mHiddenCellSpriteID = terrainSettings.HiddenCellSpriteID;
		mHiddenCellColor = new Color((int)terrainSettings.HiddenCellColor.X, (int)terrainSettings.HiddenCellColor.Y, (int)terrainSettings.HiddenCellColor.Z, (int)terrainSettings.HiddenCellColor.W);
		mDarknessIndicatorSpriteID = terrainSettings.DarknessIndicatorSpriteID;
		mDarknessIndicatorColor = new Color((int)terrainSettings.DarknessIndicatorColor.X, (int)terrainSettings.DarknessIndicatorColor.Y, (int)terrainSettings.DarknessIndicatorColor.Z, (int)terrainSettings.DarknessIndicatorColor.W);
		mTopLeftBorderID = terrainSettings.TopLeftBorderID;
		mTopRightBorderID = terrainSettings.TopRightBorderID;
		mTopLeftWallBorderID = terrainSettings.TopLeftWallBorderID;
		mTopRightWallBorderID = terrainSettings.TopRightWallBorderID;
		mLeftBorderID = terrainSettings.LeftBorderID;
		mRightBorderID = terrainSettings.RightBorderID;
		mLeftWallBorderID = terrainSettings.LeftWallBorderID;
		mRightWallBorderID = terrainSettings.RightWallBorderID;
		mBottomLeftBorderID = terrainSettings.BottomLeftBorderID;
		mBottomRightBorderID = terrainSettings.BottomRightBorderID;
		mTerrainSprites = new Dictionary<string, TerrainSprites>(terrainSettings.TerrainSprites);
		mMaterialIDsToStairIDs = new Dictionary<string, string>(terrainSettings.MaterialIDsToStairIDs);
		mMaterialIDsToRampIDs = new Dictionary<string, string>(terrainSettings.MaterialIDsToRampIDs);
		mMaterialIDsToEmbeddedSprites = new Dictionary<string, SpriteDesc[]>(terrainSettings.MaterialIDsToEmbeddedSprites);
		mAirMaterialID = terrainSettings.AirMaterialID;
		mWaterMaterialID = terrainSettings.WaterMaterialID;
		mRainMaterialID = terrainSettings.RainMaterialID;
		mLavaMaterialID = terrainSettings.LavaMaterialID;
		mObsidianMaterialID = terrainSettings.ObsidianMaterialID;
		mDirtMaterialID = terrainSettings.DirtMaterialID;
		mClayMaterialID = terrainSettings.ClayMaterialID;
		mMudMaterialID = terrainSettings.MudMaterialID;
		mStoneMaterialIDs = new List<string>(terrainSettings.StoneMaterialIDs);
		mTrees = new List<GameLibrary.TerrainSettings.GrowthSettings>(terrainSettings.Trees);
		mPlants = new List<GameLibrary.TerrainSettings.GrowthSettings>(terrainSettings.Plants);
		mMinerals = new List<GameLibrary.TerrainSettings.GrowthSettings>(terrainSettings.Minerals);
	}

	private void AddDefs(GameLibrary.TerrainSettings settings)
	{
		foreach (KeyValuePair<string, TerrainSprites> terrainSprite in settings.TerrainSprites)
		{
			if (!mTerrainSprites.ContainsKey(terrainSprite.Key))
			{
				mTerrainSprites.Add(terrainSprite.Key, terrainSprite.Value);
			}
		}
		foreach (KeyValuePair<string, string> materialIDsToStairID in settings.MaterialIDsToStairIDs)
		{
			if (!mMaterialIDsToStairIDs.ContainsKey(materialIDsToStairID.Key))
			{
				mMaterialIDsToStairIDs.Add(materialIDsToStairID.Key, materialIDsToStairID.Value);
			}
		}
		foreach (KeyValuePair<string, string> materialIDsToRampID in settings.MaterialIDsToRampIDs)
		{
			if (!mMaterialIDsToRampIDs.ContainsKey(materialIDsToRampID.Key))
			{
				mMaterialIDsToRampIDs.Add(materialIDsToRampID.Key, materialIDsToRampID.Value);
			}
		}
		foreach (KeyValuePair<string, SpriteDesc[]> materialIDsToEmbeddedSprite in settings.MaterialIDsToEmbeddedSprites)
		{
			if (!mMaterialIDsToEmbeddedSprites.ContainsKey(materialIDsToEmbeddedSprite.Key))
			{
				mMaterialIDsToEmbeddedSprites.Add(materialIDsToEmbeddedSprite.Key, materialIDsToEmbeddedSprite.Value);
			}
		}
		foreach (string stoneMaterialID in settings.StoneMaterialIDs)
		{
			if (!mStoneMaterialIDs.Contains(stoneMaterialID))
			{
				mStoneMaterialIDs.Add(stoneMaterialID);
			}
		}
		mTrees.AddRange(settings.Trees);
		mPlants.AddRange(settings.Plants);
		mMinerals.AddRange(settings.Minerals);
	}

	public SpriteDesc[] MaterialToEmbeddedSprite(string materialID)
	{
		if (mMaterialIDsToEmbeddedSprites.TryGetValue(materialID, out var value))
		{
			return value;
		}
		return null;
	}

	public string MaterialToStairID(string materialID)
	{
		if (mMaterialIDsToStairIDs.TryGetValue(materialID, out var value))
		{
			return value;
		}
		return null;
	}

	public string MaterialToRampID(string materialID)
	{
		if (mMaterialIDsToRampIDs.TryGetValue(materialID, out var value))
		{
			return value;
		}
		return null;
	}

	public TerrainSprites TerrainSprite(string materialID)
	{
		if (mTerrainSprites.TryGetValue(materialID, out var value))
		{
			return value;
		}
		using (Dictionary<string, TerrainSprites>.Enumerator enumerator = mTerrainSprites.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				return enumerator.Current.Value;
			}
		}
		return null;
	}
}
