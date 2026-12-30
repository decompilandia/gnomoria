using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using GameLibrary;
using LibNoise.Xna;
using LibNoise.Xna.Generator;
using LibNoise.Xna.Operator;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class Map
{
	private class RenderTask
	{
		private Rectangle mRange;

		public List<MapPos> mPositions;

		public RenderTask(Rectangle range)
		{
			mRange = range;
			mPositions = new List<MapPos>();
		}

		public static void Run(object task)
		{
			RenderTask renderTask = (RenderTask)task;
			renderTask.Render();
		}

		private void Render()
		{
			Camera camera = GnomanEmpire.Instance.Camera;
			GameSettings settings = GnomanEmpire.Instance.Settings;
			int level = camera.Level;
			Map map = GnomanEmpire.Instance.Map;
			int num = (int)(map.TileSet.mTileSize.X * camera.Zoom);
			int num2 = (int)(map.TileSet.mTileSize.Y * camera.Zoom);
			for (int i = mRange.Top; i < mRange.Bottom; i++)
			{
				for (int j = mRange.Left; j < mRange.Right; j++)
				{
					Vector2 vector = Vector2.Transform(GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(new Vector2(j, i)), camera.Transform);
					if (vector.X >= (float)(-num) && vector.Y >= (float)(-num2) && vector.X <= (float)(settings.ScreenWidth + num) && vector.Y <= (float)settings.ScreenHeight + (float)num2 * 1.5f)
					{
						FindCells(j, i, level, map);
					}
				}
			}
		}

		private void FindCells(int col, int row, int level, Map map)
		{
			bool flag = true;
			bool flag2 = true;
			Camera camera = GnomanEmpire.Instance.Camera;
			Vector2 vector = camera.RotateMapVector(new Vector2(1f, 1f));
			int num = camera.Level;
			bool flag3 = false;
			bool flag4 = ((vector.X < 0f) ? (col >= map.mMapWidth) : (col < 0));
			bool flag5 = ((vector.Y < 0f) ? (row >= map.mMapHeight) : (row < 0));
			MapCell cell = map.GetCell(level, row, col);
			while (cell == null && (!flag4 || !flag5))
			{
				col -= (int)vector.X;
				row -= (int)vector.Y;
				level++;
				if ((level - num) % 4 == 0)
				{
					col -= (int)vector.X;
					row -= (int)vector.Y;
				}
				flag4 = ((vector.X < 0f) ? (col >= map.mMapWidth) : (col < 0));
				flag5 = ((vector.Y < 0f) ? (row >= map.mMapHeight) : (row < 0));
				cell = map.GetCell(level, row, col);
			}
			if (cell == null)
			{
				return;
			}
			if ((cell.IsVisible && cell.BlocksVerticalLOS()) || (!cell.IsVisible && map.OpaqueHiddenBlocks && (!flag3 || !cell.IsAir())))
			{
				MapPos item = new MapPos(new Vector3(col, row, level), map.mMapWidth, map.mMapHeight);
				if (!cell.HasBeenDrawn)
				{
					mPositions.Add(item);
					cell.HasBeenDrawn = true;
				}
				return;
			}
			if ((!cell.BlocksVerticalLOS() || (!cell.IsVisible && !map.OpaqueHiddenBlocks)) && cell.HasStuffToDraw())
			{
				MapPos item = new MapPos(new Vector3(col, row, level), map.mMapWidth, map.mMapHeight);
				if (!cell.HasBeenDrawn)
				{
					mPositions.Add(item);
					cell.HasBeenDrawn = true;
				}
			}
			col -= (int)vector.X;
			row -= (int)vector.Y;
			level++;
			bool flag6 = (level - num) % 4 == 0;
			Vector2 dir = new Vector2(0f, 1f);
			Vector2 dir2 = new Vector2(1f, 0f);
			Vector2 dir3 = new Vector2(-1f, 0f);
			Vector2 dir4 = new Vector2(0f, -1f);
			Vector2 dir5 = new Vector2(1f, 1f);
			Vector2 dir6 = new Vector2(-1f, -1f);
			while (flag || flag2)
			{
				if (flag)
				{
					flag = CheckSideCell(col, row, level, cell, dir);
				}
				if (flag2)
				{
					flag2 = CheckSideCell(col, row, level, cell, dir2);
				}
				CheckSideCell(col, row, level, cell, dir3);
				CheckSideCell(col, row, level, cell, dir4);
				CheckSideCell(col, row, level, cell, dir5);
				CheckSideCell(col, row, level, cell, dir6);
				if (!flag && !flag2)
				{
					continue;
				}
				cell = map.GetCell(level, row, col);
				if (cell == null)
				{
					break;
				}
				if ((cell.IsVisible && cell.BlocksVerticalLOS()) || (!cell.IsVisible && map.OpaqueHiddenBlocks && (!flag3 || !cell.IsAir())))
				{
					MapPos item = new MapPos(new Vector3(col, row, level), map.mMapWidth, map.mMapHeight);
					if (!cell.HasBeenDrawn)
					{
						mPositions.Add(item);
						cell.HasBeenDrawn = true;
					}
					if (!flag6)
					{
						break;
					}
				}
				col -= (int)vector.X;
				row -= (int)vector.Y;
				if (flag6)
				{
					flag6 = false;
				}
				else
				{
					level++;
					flag6 = (level - num) % 4 == 0;
				}
				if (col == 7 && row == 19 && level == 13)
				{
					int num2 = 0;
					num2++;
				}
			}
		}

		private bool CheckSideCell(int col, int row, int level, MapCell cell, Vector2 dir)
		{
			Map map = GnomanEmpire.Instance.Map;
			Camera camera = GnomanEmpire.Instance.Camera;
			Vector2 vector = camera.RotateMapVector(dir);
			Vector3 vector2 = new Vector3((float)col + vector.X, (float)row + vector.Y, level);
			MapCell cell2 = map.GetCell(vector2);
			if (cell2 == null || cell2.HasBeenDrawn)
			{
				return true;
			}
			bool flag = false;
			if (cell2 != null && (cell2.IsVisible || (map.OpaqueHiddenBlocks && (!flag || !cell.IsAir()))))
			{
				if (cell2.BlocksLOS())
				{
					MapPos item = new MapPos(vector2, map.mMapWidth, map.mMapHeight);
					if (!cell2.HasBeenDrawn)
					{
						mPositions.Add(item);
						cell2.HasBeenDrawn = true;
					}
					return false;
				}
				if (cell2.HasStuffToDraw())
				{
					MapPos item = new MapPos(vector2, map.mMapWidth, map.mMapHeight);
					if (!cell2.HasBeenDrawn)
					{
						mPositions.Add(item);
						cell2.HasBeenDrawn = true;
					}
				}
			}
			else if (cell2 != null && cell2.HasStuffToDraw())
			{
				MapPos item = new MapPos(vector2, map.mMapWidth, map.mMapHeight);
				if (!cell2.HasBeenDrawn)
				{
					mPositions.Add(item);
					cell2.HasBeenDrawn = true;
				}
			}
			return true;
		}
	}

	private TileSet mTileSet;

	public int mMapWidth;

	public int mMapHeight;

	public int mMapDepth;

	private uint mWorldSeed;

	private MapCell[][][] mMap;

	private float mCreatePercent;

	private int mSurfaceLevel;

	private MaterialProperty[] mTerrainProperties;

	private NavGraph mNavGraph;

	private Random mRand;

	private bool mHalfWalls;

	private bool mOpaqueHiddenBlocks;

	private bool mShowAxles;

	private bool mShowDarkness;

	public bool ShowAllTiles;

	public bool DrawEntireNavGraph;

	public bool DrawNavGraphAtCursor;

	public bool DrawNavHoles;

	public TileSet TileSet => mTileSet;

	public int MapWidth => mMapWidth;

	public int MapHeight => mMapHeight;

	public int MapDepth => mMapDepth;

	public uint WorldSeed => mWorldSeed;

	public MapCell[][][] Levels => mMap;

	public float CreatePercent => mCreatePercent;

	public int SurfaceLevel => mSurfaceLevel;

	public MaterialProperty[] TerrainProperties => mTerrainProperties;

	public NavGraph NavGraph
	{
		get
		{
			return mNavGraph;
		}
		set
		{
			mNavGraph = value;
		}
	}

	public bool HalfWalls => mHalfWalls;

	public bool OpaqueHiddenBlocks => mOpaqueHiddenBlocks;

	public bool ShowAxles => mShowAxles;

	public bool ShowDarkness => mShowDarkness;

	public Map(TileSet tileSet)
	{
		mTileSet = tileSet;
		mTerrainProperties = GnomanEmpire.Instance.Content.Load<MaterialProperty[]>("Data/material");
		mMapWidth = 0;
		mMapHeight = 0;
		mMapDepth = 0;
		mWorldSeed = 0u;
		mRand = new Random();
		mHalfWalls = false;
		mShowAxles = false;
		mShowDarkness = false;
		mOpaqueHiddenBlocks = true;
	}

	public Map(TileSet tileSet, BinaryReader reader)
	{
		mTileSet = tileSet;
		mTerrainProperties = GnomanEmpire.Instance.Content.Load<MaterialProperty[]>("Data/material");
		mMapWidth = reader.ReadInt32();
		mMapHeight = reader.ReadInt32();
		mMapDepth = reader.ReadInt32();
		mWorldSeed = reader.ReadUInt32();
		mMap = new MapCell[mMapDepth][][];
		for (int i = 0; i < mMapDepth; i++)
		{
			mMap[i] = new MapCell[mMapHeight][];
			for (int j = 0; j < mMapHeight; j++)
			{
				mMap[i][j] = new MapCell[mMapWidth];
				for (int k = 0; k < mMapWidth; k++)
				{
					mMap[i][j][k] = new MapCell(reader);
				}
			}
		}
		mSurfaceLevel = reader.ReadInt32();
		mNavGraph = new NavGraph(reader, this);
		mRand = new Random(GnomanEmpire.Instance.Rand.Next());
		mHalfWalls = false;
		mShowAxles = false;
		mShowDarkness = false;
		mOpaqueHiddenBlocks = true;
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mMapWidth);
		writer.Write(mMapHeight);
		writer.Write(mMapDepth);
		writer.Write(mWorldSeed);
		mNavGraph.Nodes = new Dictionary<uint, NavGraphNode>();
		NavGraphNode.ResetGUIDs();
		for (int i = 0; i < mMapDepth; i++)
		{
			for (int j = 0; j < mMapHeight; j++)
			{
				for (int k = 0; k < mMapWidth; k++)
				{
					mMap[i][j][k].Serialize(writer);
				}
			}
		}
		writer.Write(mSurfaceLevel);
		mNavGraph.Serialize(writer);
	}

	public void CreateMap(int width, int height, int depth)
	{
		mMapWidth = width;
		mMapHeight = height;
		mMapDepth = depth;
		mMap = new MapCell[mMapDepth][][];
		for (int i = 0; i < mMapDepth; i++)
		{
			mMap[i] = new MapCell[mMapHeight][];
			for (int j = 0; j < mMapHeight; j++)
			{
				mMap[i][j] = new MapCell[mMapWidth];
			}
		}
		mSurfaceLevel = 25;
	}

	public void DeleteMap()
	{
		mMap = null;
	}

	public void PreviewMap(CreateWorldOptions worldOptions, int xyScale = 1)
	{
		mWorldSeed = worldOptions.Seed;
		mRand = new Random((int)mWorldSeed);
		InitializeCamera();
		GenerateStandardTerrain(worldOptions, xyScale);
		AddPlants();
		GnomanEmpire.Instance.Camera.Update(1000f);
		GnomanEmpire.Instance.EntityManager.Update(0f);
	}

	public void GenerateMap(CreateWorldOptions worldOptions)
	{
		mWorldSeed = worldOptions.Seed;
		mRand = new Random((int)mWorldSeed);
		GenerateStandardTerrain(worldOptions);
		AddPlants();
		AddMinerals(worldOptions);
		CreateRiver();
		mNavGraph = new NavGraph(this);
	}

	private void GenerateStandardTerrain(CreateWorldOptions worldOptions, int xyScale = 1)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		TerrainSettings terrainSettings = gameDefs.TerrainSettings;
		Const input = new Const(gameDefs.IndexOfMaterial(terrainSettings.AirMaterialID));
		Const input2 = new Const(gameDefs.IndexOfMaterial(terrainSettings.DirtMaterialID));
		Const input3 = new Const(gameDefs.IndexOfMaterial(terrainSettings.WaterMaterialID));
		Const input4 = new Const(gameDefs.IndexOfMaterial(terrainSettings.ClayMaterialID));
		Const[] array = new Const[terrainSettings.StoneMaterialIDs.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new Const(gameDefs.IndexOfMaterial(terrainSettings.StoneMaterialIDs[i]));
		}
		LibNoise.Xna.Generator.Gradient input5 = new LibNoise.Xna.Generator.Gradient(new Vector3(0f, 0f, 0f), new Vector3(0f, 0f, 0.5f));
		ScaleBias input6 = new ScaleBias(0.5, 0.5, input5);
		Cache cache = new Cache(input6);
		int num = 25;
		Select[] array2 = new Select[num];
		float num2 = 1f;
		float num3 = (num2 - 0.3f) / (float)num;
		array2[0] = new Select(num2, 1.100000023841858, 0.0, array[mRand.Next(array.Length)], array[mRand.Next(array.Length)], cache);
		for (int i = 1; i < array2.Length; i++)
		{
			num2 -= num3;
			array2[i] = new Select(num2, 1.100000023841858, 0.0, array[mRand.Next(array.Length)], array2[i - 1], cache);
		}
		RiggedMultifractal input7 = new RiggedMultifractal(6.0, 2.0, 4, mRand.Next(), QualityMode.High);
		ScaleBias controller = new ScaleBias(0.5, 0.5, input7);
		Select input8 = new Select(0.95, 1.100000023841858, 0.0, input2, input4, controller);
		RiggedMultifractal input9 = new RiggedMultifractal(1.0, 2.0, 4, mRand.Next(), QualityMode.High);
		ScaleBias controller2 = new ScaleBias(0.5, 0.5, input9);
		Select input10 = new Select(0.95, 1.100000023841858, 0.0, input8, input3, controller2);
		Select input11 = new Select(0.25, 1.100000023841858, 0.0, input10, array2.Last(), cache);
		Select input12 = new Select(0.2, 1.100000023841858, 0.0, input, input11, cache);
		Perlin input13 = new Perlin(worldOptions.GroundFrequency, 2.0, 0.5, worldOptions.GroundOctave, mRand.Next(), QualityMode.High);
		Scale input14 = new Scale(1.0, 1.0, 0.8999999761581421, input13);
		Cache cache2 = new Cache(input14);
		Multiply z = new Multiply(cache2, cache2);
		Turbulence input15 = new Turbulence(null, null, z, 1.0, 1.0, worldOptions.GroundHeight, input12);
		RiggedMultifractal controller3 = new RiggedMultifractal(2.0, 2.0, 1, 0, QualityMode.High);
		Select lhs = new Select(-0.2, 1.1, 0.0, new Const(0.0), new Const(1.0), controller3);
		RiggedMultifractal controller4 = new RiggedMultifractal(2.0, 2.0, 1, 1323, QualityMode.High);
		Select rhs = new Select(-0.2, 1.1, 0.0, new Const(0.0), new Const(1.0), controller4);
		Multiply lhs2 = new Multiply(lhs, rhs);
		Multiply input16 = new Multiply(lhs2, cache);
		Perlin x = new Perlin(3.0, 2.0, 0.5, 3, 1001, QualityMode.High);
		Perlin y = new Perlin(3.0, 2.0, 0.5, 3, 1201, QualityMode.High);
		Perlin z2 = new Perlin(3.0, 2.0, 0.5, 3, 1301, QualityMode.High);
		Turbulence input17 = new Turbulence(x, y, z2, 0.25, 0.25, 0.25, input16);
		ScaleBias controller5 = new ScaleBias(-1.0, 1.0, input17);
		Select terrain = new Select(0.5, 1.100000023841858, 0.0, input, input15, controller5);
		GenerateTerrain(terrain, worldOptions, xyScale);
	}

	private void GenerateTerrain(ModuleBase terrain, CreateWorldOptions worldOptions, int xyScale)
	{
		int num = mMapWidth / 2 - worldOptions.OffsetX;
		int num2 = mMapHeight / 2 - worldOptions.OffsetY;
		float num3 = mMapDepth * mMapHeight * mMapWidth;
		float num4 = 0f;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		string airMaterialID = gameDefs.TerrainSettings.AirMaterialID;
		string waterMaterialID = gameDefs.TerrainSettings.WaterMaterialID;
		string lavaMaterialID = gameDefs.TerrainSettings.LavaMaterialID;
		int num5 = gameDefs.IndexOfMaterial(airMaterialID);
		int num6 = gameDefs.IndexOfMaterial(waterMaterialID);
		int num7 = gameDefs.IndexOfMaterial(gameDefs.TerrainSettings.DirtMaterialID);
		int num8 = gameDefs.IndexOfMaterial(gameDefs.GrassSettings.GrownOnMaterialID);
		for (int i = 0; i < mMapDepth; i++)
		{
			for (int j = 0; j < mMapHeight; j++)
			{
				for (int k = 0; k < mMapWidth; k++)
				{
					mCreatePercent = (num4 += 1f) / num3;
					MapCell mapCell = new MapCell(airMaterialID);
					mMap[i][j][k] = mapCell;
					MapCell cell = GetCell(i - 1, j, k);
					float num9 = (float)terrain.GetValue((float)xyScale * (float)(k - num) / 128f, (float)xyScale * (float)(j - num2) / 128f, (float)i / 128f);
					mapCell.SetWallFloor((int)num9);
					if (i == 0)
					{
						mapCell.Wall = num5;
						if (num9 == (float)num8)
						{
							GnomanEmpire.Instance.EntityManager.SpawnEntityImmediate(new Grass(new Vector3(k, j, i)));
						}
					}
					if (num9 > 0f)
					{
						if (num9 == (float)num6)
						{
							if (i < 26)
							{
								mapCell.SetWallFloor(num5);
							}
							else
							{
								switch (i)
								{
								case 26:
								{
									mapCell.SetWallFloor(num5);
									mapCell.Floor = num7;
									Liquid gameEnt = new Liquid(new Vector3(k, j, i), waterMaterialID, 1f, Vector3.Zero, infinite: false, generated: true);
									GnomanEmpire.Instance.EntityManager.SpawnEntityImmediate(gameEnt);
									break;
								}
								case 27:
								{
									mapCell.SetWallFloor(num5);
									mapCell.Floor = num7;
									if (cell.Liquid != null)
									{
										cell.Floor = num5;
										if (cell.EmbeddedFloor is Mud)
										{
											GnomanEmpire.Instance.EntityManager.DeleteEntityImmediate(cell.EmbeddedFloor);
										}
									}
									Liquid gameEnt = new Liquid(new Vector3(k, j, i), waterMaterialID, 1.5f, Vector3.Zero, infinite: false, generated: true);
									GnomanEmpire.Instance.EntityManager.SpawnEntityImmediate(gameEnt);
									break;
								}
								case 28:
									mapCell.SetWallFloor(num7);
									CreateRamp(k, j, i - 1);
									break;
								default:
									mapCell.SetWallFloor(num7);
									break;
								}
							}
						}
						else if (i == mMapDepth - 1)
						{
							mapCell.SetWallFloor(num5);
							Liquid gameEnt2 = new Liquid(new Vector3(k, j, i), lavaMaterialID, 1f, Vector3.Zero, infinite: false, generated: true);
							GnomanEmpire.Instance.EntityManager.SpawnEntityImmediate(gameEnt2);
						}
						else if (cell != null && cell.IsAir())
						{
							cell.Floor = (int)num9;
							CreateRamp(k, j, i - 1);
						}
					}
					else if (i >= 125)
					{
						float amount = 1f;
						Liquid gameEnt2 = new Liquid(new Vector3(k, j, i), lavaMaterialID, amount, Vector3.Zero, infinite: false, generated: true);
						GnomanEmpire.Instance.EntityManager.SpawnEntityImmediate(gameEnt2);
					}
					if (cell == null || (cell.IsAir() && cell.Outside))
					{
						mapCell.Outside = true;
					}
				}
			}
		}
		for (int i = 0; i < mMapDepth; i++)
		{
			for (int j = 0; j < mMapHeight; j++)
			{
				for (int k = 0; k < mMapWidth; k++)
				{
					MapCell mapCell = GetCell(i, j, k);
					if (mapCell.Outside)
					{
						mapCell.IsVisible = true;
						PropagateVisibility(i, j, k, outside: true);
						return;
					}
				}
			}
		}
	}

	private void CreateRiver()
	{
	}

	private void CreateRamp(int j, int i, int k)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		MapCell cell = GetCell(k - 1, i, j);
		if (cell == null)
		{
			if (mMap[k][i][j].Floor == gameDefs.IndexOfMaterial(gameDefs.GrassSettings.GrownOnMaterialID))
			{
				GnomanEmpire.Instance.EntityManager.SpawnEntityImmediate(new Grass(new Vector3(j, i, k)));
			}
		}
		else
		{
			if (!cell.IsAir())
			{
				return;
			}
			string text = "MATERIALID_NONE";
			GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
			bool flag = j > 0 && mMap[k][i][j - 1].HasSupport();
			bool flag2 = i > 0 && mMap[k][i - 1][j].HasSupport();
			bool flag3 = j < mMapWidth - 1 && mMap[k][i][j + 1].HasSupport();
			bool flag4 = i < mMapHeight - 1 && mMap[k][i + 1][j].HasSupport();
			if (flag)
			{
				text = gameDefs.MaterialFromIndex(mMap[k][i][j - 1].Wall);
			}
			else if (flag2)
			{
				text = gameDefs.MaterialFromIndex(mMap[k][i - 1][j].Wall);
			}
			else if (flag4)
			{
				text = gameDefs.MaterialFromIndex(mMap[k][i + 1][j].Wall);
			}
			else if (flag3)
			{
				text = gameDefs.MaterialFromIndex(mMap[k][i][j + 1].Wall);
			}
			if (flag2 || flag4 || flag3 || flag)
			{
				Vector3 vector = new Vector3(j, i, k);
				List<Item> list = new List<Item>();
				Item item = new Item(vector, gameDefs.ItemSettings.MaterialTypeToItemID(gameDefs.MaterialDef(text).Type), text);
				entityManager.SpawnEntityImmediate(item);
				ResourcePile resourcePile = item.Parent as ResourcePile;
				resourcePile.RemoveItem(item);
				list.Add(item);
				entityManager.SpawnEntityImmediate(new Ramp(vector, gameDefs.TerrainSettings.MaterialToRampID(text), list));
				if (mMap[k][i][j].Liquid == null && text == gameDefs.GrassSettings.GrownOnMaterialID && mMap[k][i][j].Outside)
				{
					entityManager.SpawnEntityImmediate(new Grass(new Vector3(j, i, k)));
				}
			}
			else if (mMap[k][i][j].Liquid == null && mMap[k][i][j].Floor == gameDefs.IndexOfMaterial(gameDefs.GrassSettings.GrownOnMaterialID))
			{
				entityManager.SpawnEntityImmediate(new Grass(new Vector3(j, i, k)));
			}
		}
	}

	private float RandomInRange(float min, float max)
	{
		return (float)mRand.NextDouble() * (max - min) + min;
	}

	private void AddPlants()
	{
		TerrainSettings terrainSettings = GnomanEmpire.Instance.GameDefs.TerrainSettings;
		float num = (float)(mMapWidth * mMapHeight) / 16384f;
		foreach (GameLibrary.TerrainSettings.GrowthSettings tree in terrainSettings.Trees)
		{
			int num2 = (int)Math.Round(num * (float)mRand.Next(tree.MinQuantity, tree.MaxQuantity + 1));
			PlantCluster plantCluster = new PlantCluster(mRand.Next(), isTree: true);
			for (int i = 0; i < num2; i++)
			{
				plantCluster.Generate(new Vector3(mRand.Next(mMapWidth), mRand.Next(mMapHeight), tree.StartDepth), tree.MinSize, tree.MaxSize, tree.SelectMaterial(mRand));
			}
		}
		foreach (GameLibrary.TerrainSettings.GrowthSettings plant in terrainSettings.Plants)
		{
			int num2 = (int)Math.Round(num * (float)mRand.Next(plant.MinQuantity, plant.MaxQuantity + 1));
			PlantCluster plantCluster = new PlantCluster(mRand.Next(), isTree: false);
			for (int i = 0; i < num2; i++)
			{
				plantCluster.Generate(new Vector3(mRand.Next(mMapWidth), mRand.Next(mMapHeight), plant.StartDepth), plant.MinSize, plant.MaxSize, plant.SelectMaterial(mRand));
			}
		}
	}

	private void AddMinerals(CreateWorldOptions worldOptions)
	{
		TerrainSettings terrainSettings = GnomanEmpire.Instance.GameDefs.TerrainSettings;
		float num = (float)(mMapWidth * mMapHeight) / 16384f;
		Vein vein = new Vein(mRand.Next());
		Cluster cluster = new Cluster(mRand.Next());
		foreach (GameLibrary.TerrainSettings.GrowthSettings mineral in terrainSettings.Minerals)
		{
			int num2 = (int)((float)mRand.Next(mineral.MinQuantity, mineral.MaxQuantity + 1) * worldOptions.DifficultySettings.MetalAmountScale());
			for (int i = 0; i < num2; i++)
			{
				Vector3 startPos = new Vector3(mRand.Next(mMapWidth), mRand.Next(mMapHeight), (int)((float)mRand.Next(mineral.StartDepth, mineral.EndDepth + 1) / worldOptions.DifficultySettings.MetalDepthScale()));
				if (startPos.Z >= (float)mMapDepth)
				{
					startPos.Z = mMapDepth - 1;
				}
				if (mineral.Type == GameLibrary.TerrainSettings.GrowthType.Cluster)
				{
					cluster.Generate(startPos, mineral.MinSize, mineral.MaxSize, mineral.SelectMaterial(mRand));
				}
				else if (mineral.Type == GameLibrary.TerrainSettings.GrowthType.Vein)
				{
					vein.Generate(startPos, mineral.MinSize, mineral.MaxSize, mineral.SelectMaterial(mRand));
				}
			}
		}
	}

	private void InitializeCamera()
	{
		Camera camera = GnomanEmpire.Instance.Camera;
		camera.MoveTo(new Vector2(mMapWidth / 2, mMapHeight / 2));
		camera.Level.Value = 19;
		camera.DesiredZoomIndex = 0;
	}

	public void MoveCamera(Vector3 newPos)
	{
		Camera camera = GnomanEmpire.Instance.Camera;
		camera.MoveTo(newPos);
		camera.DesiredZoomIndex = 1;
		camera.Update(1000f);
		GnomanEmpire.Instance.World.Region.InitializeBookmarks();
	}

	public void Update(float dt)
	{
		InputManager inputManager = GnomanEmpire.Instance.InputManager;
		if (!GnomanEmpire.Instance.GuiManager.MouseOver)
		{
			if (inputManager.IsActionFired(KeyboardActions.ShortWalls))
			{
				mHalfWalls = !mHalfWalls;
			}
			if (inputManager.IsActionFired(KeyboardActions.HiddenCells))
			{
				mOpaqueHiddenBlocks = !mOpaqueHiddenBlocks;
			}
			if (inputManager.IsActionFired(KeyboardActions.ShowAxles))
			{
				mShowAxles = !mShowAxles;
			}
			if (inputManager.IsActionFired(KeyboardActions.ShowDarkness))
			{
				mShowDarkness = !mShowDarkness;
			}
		}
	}

	public void DrawIsometric(SpriteBatch spriteBatch)
	{
		Rectangle rectangle = GnomanEmpire.Instance.Camera.SafeIsometricTileRange();
		Camera camera = GnomanEmpire.Instance.Camera;
		int num = camera.Level;
		int num2 = (int)((float)rectangle.Width / 4f) + 1;
		int num3 = (int)((float)rectangle.Height / 4f) + 1;
		RenderTask[] array = new RenderTask[16];
		Task[] array2 = new Task[16];
		int num4 = 0;
		for (int i = rectangle.Top; i < rectangle.Bottom; i += num3)
		{
			for (int j = rectangle.Left; j < rectangle.Right; j += num2)
			{
				array[num4] = new RenderTask(new Rectangle(j, i, num2, num3));
				array2[num4] = Task.Factory.StartNew(RenderTask.Run, array[num4]);
				num4++;
			}
		}
		Task.WaitAll(array2);
		IOrderedEnumerable<MapPos> orderedEnumerable = from m in array.SelectMany((RenderTask m) => m.mPositions)
			orderby m.mRank
			select m;
		foreach (MapPos item in orderedEnumerable)
		{
			DrawBlocks(spriteBatch, (int)item.mPosition.X, (int)item.mPosition.Y, (int)item.mPosition.Z, camera.MapIndexToScreenCoords(item.mPosition));
		}
	}

	private void DrawFloor(SpriteBatch spriteBatch, int col, int row, int level, Vector2 pos)
	{
		MapCell cell = GetCell(level, row, col);
		string text = cell.TerrainPropertyIndex();
		bool flag = false;
		if (flag && !cell.HasFloor())
		{
			return;
		}
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		TerrainSettings terrainSettings = gameDefs.TerrainSettings;
		MaterialProperty materialProperty = gameDefs.MaterialDef(text);
		Color color = materialProperty.ConvertColor(cell.LightLevel);
		if (!cell.IsVisible && mOpaqueHiddenBlocks && !flag)
		{
			SpriteDef spriteDef = gameDefs.SpriteDef(terrainSettings.HiddenCellSpriteID);
			color = terrainSettings.HiddenCellColor;
			pos.Y += 4f;
			spriteBatch.Draw(mTileSet.mTexture, pos + spriteDef.Offset, spriteDef.SourceRectangle, color, 0f, new Vector2((int)((float)spriteDef.SourceRectangle.Width * 0.5f), (int)((float)spriteDef.SourceRectangle.Height * 0.5f)), 1f, spriteDef.SpriteEffect, 0f);
			return;
		}
		SpriteDesc[] array = terrainSettings.TerrainSprite(text).StateSprites["Floor"];
		SpriteDesc[] array2 = array;
		foreach (SpriteDesc spriteDesc in array2)
		{
			SpriteDef spriteDef2 = gameDefs.SpriteDef(spriteDesc.SpriteID);
			spriteBatch.Draw(mTileSet.mTexture, pos + spriteDef2.Offset, spriteDef2.SourceRectangle, color, 0f, new Vector2((int)((float)spriteDef2.SourceRectangle.Width * 0.5f), (int)((float)spriteDef2.SourceRectangle.Height * 0.5f)), 1f, spriteDef2.SpriteEffect, 0f);
		}
	}

	private void DrawWall(SpriteBatch spriteBatch, int col, int row, int level, Vector2 pos)
	{
		MapCell cell = GetCell(level, row, col);
		string text = cell.TerrainPropertyIndex();
		bool flag = false;
		if (flag && !cell.HasWall())
		{
			return;
		}
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		TerrainSettings terrainSettings = gameDefs.TerrainSettings;
		MaterialProperty materialProperty = gameDefs.MaterialDef(text);
		Color color = materialProperty.ConvertColor(cell.LightLevel);
		if (!cell.IsVisible && mOpaqueHiddenBlocks && !flag)
		{
			SpriteDef spriteDef = gameDefs.SpriteDef(terrainSettings.HiddenCellSpriteID);
			color = terrainSettings.HiddenCellColor;
			spriteBatch.Draw(mTileSet.mTexture, pos + spriteDef.Offset, spriteDef.SourceRectangle, color, 0f, new Vector2((int)((float)spriteDef.SourceRectangle.Width * 0.5f), (int)((float)spriteDef.SourceRectangle.Height * 0.5f)), 1f, spriteDef.SpriteEffect, 0f);
			return;
		}
		SpriteDesc[] array = terrainSettings.TerrainSprite(text).StateSprites["Wall"];
		SpriteDesc[] array2 = array;
		foreach (SpriteDesc spriteDesc in array2)
		{
			SpriteDef spriteDef2 = gameDefs.SpriteDef(spriteDesc.SpriteID);
			spriteBatch.Draw(mTileSet.mTexture, pos + spriteDef2.Offset, spriteDef2.SourceRectangle, color, 0f, new Vector2((int)((float)spriteDef2.SourceRectangle.Width * 0.5f), (int)((float)spriteDef2.SourceRectangle.Height * 0.5f)), 1f, spriteDef2.SpriteEffect, 0f);
		}
	}

	private void DrawHalfWall(SpriteBatch spriteBatch, int col, int row, int level, Vector2 pos)
	{
		MapCell cell = GetCell(level, row, col);
		string text = cell.TerrainPropertyIndex();
		bool flag = false;
		if (flag && !cell.HasWall())
		{
			return;
		}
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		TerrainSettings terrainSettings = gameDefs.TerrainSettings;
		MaterialProperty materialProperty = gameDefs.MaterialDef(text);
		Color color = materialProperty.ConvertColor(cell.LightLevel);
		if (!cell.IsVisible && mOpaqueHiddenBlocks && !flag)
		{
			SpriteDef spriteDef = gameDefs.SpriteDef(terrainSettings.HiddenCellSpriteID);
			color = terrainSettings.HiddenCellColor;
			spriteBatch.Draw(mTileSet.mTexture, pos + spriteDef.Offset, spriteDef.SourceRectangle, color, 0f, new Vector2((int)((float)spriteDef.SourceRectangle.Width * 0.5f), (int)((float)spriteDef.SourceRectangle.Height * 0.5f)), 1f, spriteDef.SpriteEffect, 0f);
			return;
		}
		SpriteDesc[] array = terrainSettings.TerrainSprite(text).StateSprites["ShortWall"];
		SpriteDesc[] array2 = array;
		foreach (SpriteDesc spriteDesc in array2)
		{
			SpriteDef spriteDef2 = gameDefs.SpriteDef(spriteDesc.SpriteID);
			spriteBatch.Draw(mTileSet.mTexture, pos + spriteDef2.Offset, spriteDef2.SourceRectangle, color, 0f, new Vector2((int)((float)spriteDef2.SourceRectangle.Width * 0.5f), (int)((float)spriteDef2.SourceRectangle.Height * 0.5f)), 1f, spriteDef2.SpriteEffect, 0f);
		}
	}

	private bool ShouldDrawHalfWall(int col, int row, int level)
	{
		if (!mHalfWalls)
		{
			return false;
		}
		return true;
	}

	private bool ShouldDrawFloor(int col, int row, int level)
	{
		if (!mHalfWalls)
		{
			return true;
		}
		MapCell cell = GetCell(level, row, col - 1);
		MapCell cell2 = GetCell(level, row, col + 1);
		if (cell != null && cell.IsVisible && !cell.HasFloor() && (cell2 == null || !cell2.IsVisible || !cell2.HasFloor()))
		{
			return false;
		}
		cell = GetCell(level, row - 1, col);
		cell2 = GetCell(level, row + 1, col);
		if (cell != null && cell.IsVisible && !cell.HasFloor() && (cell2 == null || !cell2.IsVisible || !cell2.HasFloor()))
		{
			return false;
		}
		cell = GetCell(level, row - 1, col - 1);
		cell2 = GetCell(level, row + 1, col + 1);
		if (cell != null && cell.IsVisible && !cell.HasFloor() && (cell2 == null || !cell2.IsVisible || !cell2.HasFloor()))
		{
			return false;
		}
		return true;
	}

	private void DrawBlocks(SpriteBatch spriteBatch, int col, int row, int level, Vector2 pos)
	{
		MapCell cell = GetCell(level, row, col);
		if (cell == null)
		{
			return;
		}
		cell.HasBeenDrawn = false;
		cell.SetLightLevel(level);
		if (cell.IsVisible)
		{
			bool flag = true;
			bool flag2 = ShouldDrawHalfWall(col, row, level);
			if (cell.HasAxle() && (!cell.HasFloor() || mShowAxles))
			{
				cell.Axle.Draw(spriteBatch, new Vector3(col, row, level));
			}
			if (flag && cell.HasNaturalFloor() && (!mShowAxles || !cell.HasAxle()))
			{
				DrawFloor(spriteBatch, col, row, level, pos);
			}
			if (cell.HasNaturalWall())
			{
				if (cell.HasEmbeddedFloor() && (!ShowAxles || !cell.HasAxle()))
				{
					cell.EmbeddedFloor.Draw(spriteBatch, new Vector3(col, row, level));
				}
				if (!flag2)
				{
					DrawWall(spriteBatch, col, row, level, pos);
				}
				else if (flag)
				{
					DrawHalfWall(spriteBatch, col, row, level, pos);
				}
			}
		}
		else if (mOpaqueHiddenBlocks)
		{
			DrawFloor(spriteBatch, col, row, level, pos);
			DrawWall(spriteBatch, col, row, level, pos);
		}
		cell.DrawObjects(spriteBatch, new Vector3(col, row, level), pos);
	}

	public void DrawBorders(SpriteBatch spriteBatch, int col, int row, int level, Vector2 pos, bool wall)
	{
		bool flag = ShouldDrawHalfWall(col, row, level);
		if (flag)
		{
			pos.Y -= 4f;
		}
		DrawLeftBorder(spriteBatch, col, row, level, pos, wall, flag);
		DrawRightBorder(spriteBatch, col, row, level, pos, wall, flag);
	}

	private void DrawBorders(SpriteBatch spriteBatch, int col, int row, int level, Vector2 pos, bool wall, bool halfWall)
	{
		DrawLeftBorder(spriteBatch, col, row, level, pos, wall, halfWall);
		DrawRightBorder(spriteBatch, col, row, level, pos, wall, halfWall);
	}

	private void DrawLeftBorder(SpriteBatch spriteBatch, int col, int row, int level, Vector2 pos, bool wall, bool halfWall)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		TerrainSettings terrainSettings = gameDefs.TerrainSettings;
		Camera camera = GnomanEmpire.Instance.Camera;
		Vector2 vector = camera.RotateMapVector(new Vector2(-1f, 0f));
		MapCell cell = GetCell(level, row + (int)vector.Y, col + (int)vector.X);
		if (cell != null && (!cell.IsVisible || (wall && !cell.HasSupport() && !cell.HasRamp()) || (!wall && cell.IsAir() && !cell.HasRampTop())))
		{
			SpriteDef spriteDef = gameDefs.SpriteDef(terrainSettings.TopLeftBorderID);
			Vector2 zero = Vector2.Zero;
			if (wall && !halfWall)
			{
				spriteDef = gameDefs.SpriteDef(terrainSettings.TopLeftWallBorderID);
			}
			else if (!wall && halfWall)
			{
				zero.Y = 4f;
			}
			spriteBatch.Draw(mTileSet.mTexture, pos + spriteDef.Offset + zero, spriteDef.SourceRectangle, SpriteDef.NoTintColor, 0f, new Vector2((int)((float)spriteDef.SourceRectangle.Width * 0.5f), (int)((float)spriteDef.SourceRectangle.Height * 0.5f)), 1f, spriteDef.SpriteEffect, 0f);
			if ((cell.IsAir() || !cell.IsVisible) && !cell.HasRamp())
			{
				Vector2 zero2 = Vector2.Zero;
				if (halfWall)
				{
					zero2.Y = 4f;
				}
				spriteDef = gameDefs.SpriteDef(terrainSettings.LeftBorderID);
				spriteBatch.Draw(mTileSet.mTexture, pos + spriteDef.Offset + zero2, spriteDef.SourceRectangle, SpriteDef.NoTintColor, 0f, new Vector2((int)((float)spriteDef.SourceRectangle.Width * 0.5f), (int)((float)spriteDef.SourceRectangle.Height * 0.5f)), 1f, spriteDef.SpriteEffect, 0f);
			}
			if (wall && !halfWall)
			{
				spriteDef = gameDefs.SpriteDef(terrainSettings.LeftWallBorderID);
				spriteBatch.Draw(mTileSet.mTexture, pos + spriteDef.Offset, spriteDef.SourceRectangle, SpriteDef.NoTintColor, 0f, new Vector2((int)((float)spriteDef.SourceRectangle.Width * 0.5f), (int)((float)spriteDef.SourceRectangle.Height * 0.5f)), 1f, spriteDef.SpriteEffect, 0f);
			}
		}
		MapCell cell2 = GetCell(level + 1, row, col);
		vector = camera.RotateMapVector(new Vector2(0f, 1f));
		cell = GetCell(level, row + (int)vector.Y, col + (int)vector.X);
		if (cell != null && cell2 != null && (!cell.IsVisible || cell.IsAir()) && (!cell2.HasWall() || !cell2.IsVisible))
		{
			if (halfWall)
			{
				pos.Y += 4f;
			}
			SpriteDef spriteDef = (GetCell(level, row, col).HasWall() ? gameDefs.SpriteDef(terrainSettings.BottomLeftBorderID) : gameDefs.SpriteDef(terrainSettings.BottomLeftBorderID));
			spriteBatch.Draw(mTileSet.mTexture, pos + spriteDef.Offset, spriteDef.SourceRectangle, SpriteDef.NoTintColor, 0f, new Vector2((int)((float)spriteDef.SourceRectangle.Width * 0.5f), (int)((float)spriteDef.SourceRectangle.Height * 0.5f)), 1f, spriteDef.SpriteEffect, 0f);
		}
	}

	private void DrawRightBorder(SpriteBatch spriteBatch, int col, int row, int level, Vector2 pos, bool wall, bool halfWall)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		TerrainSettings terrainSettings = gameDefs.TerrainSettings;
		Camera camera = GnomanEmpire.Instance.Camera;
		Vector2 vector = camera.RotateMapVector(new Vector2(0f, -1f));
		MapCell cell = GetCell(level, row + (int)vector.Y, col + (int)vector.X);
		if (cell != null && (!cell.IsVisible || (wall && !cell.HasSupport() && !cell.HasRamp()) || (!wall && cell.IsAir() && !cell.HasRampTop())))
		{
			SpriteDef spriteDef = gameDefs.SpriteDef(terrainSettings.TopRightBorderID);
			Vector2 zero = Vector2.Zero;
			if (wall && !halfWall)
			{
				spriteDef = gameDefs.SpriteDef(terrainSettings.TopRightWallBorderID);
			}
			else if (!wall && halfWall)
			{
				zero.Y = 4f;
			}
			spriteBatch.Draw(mTileSet.mTexture, pos + spriteDef.Offset + zero, spriteDef.SourceRectangle, SpriteDef.NoTintColor, 0f, new Vector2((int)((float)spriteDef.SourceRectangle.Width * 0.5f), (int)((float)spriteDef.SourceRectangle.Height * 0.5f)), 1f, spriteDef.SpriteEffect, 0f);
			if ((cell.IsAir() || !cell.IsVisible) && !cell.HasRamp())
			{
				Vector2 zero2 = Vector2.Zero;
				if (halfWall)
				{
					zero2.Y = 4f;
				}
				spriteDef = gameDefs.SpriteDef(terrainSettings.RightBorderID);
				spriteBatch.Draw(mTileSet.mTexture, pos + spriteDef.Offset + zero2, spriteDef.SourceRectangle, SpriteDef.NoTintColor, 0f, new Vector2((int)((float)spriteDef.SourceRectangle.Width * 0.5f), (int)((float)spriteDef.SourceRectangle.Height * 0.5f)), 1f, spriteDef.SpriteEffect, 0f);
			}
			if (wall && !halfWall)
			{
				spriteDef = gameDefs.SpriteDef(terrainSettings.RightWallBorderID);
				spriteBatch.Draw(mTileSet.mTexture, pos + spriteDef.Offset, spriteDef.SourceRectangle, SpriteDef.NoTintColor, 0f, new Vector2((int)((float)spriteDef.SourceRectangle.Width * 0.5f), (int)((float)spriteDef.SourceRectangle.Height * 0.5f)), 1f, spriteDef.SpriteEffect, 0f);
			}
		}
		MapCell cell2 = GetCell(level + 1, row, col);
		vector = camera.RotateMapVector(new Vector2(1f, 0f));
		cell = GetCell(level, row + (int)vector.Y, col + (int)vector.X);
		if (cell != null && cell2 != null && (!cell.IsVisible || cell.IsAir()) && (!cell2.HasWall() || !cell2.IsVisible))
		{
			if (halfWall)
			{
				pos.Y += 4f;
			}
			SpriteDef spriteDef = (GetCell(level, row, col).HasWall() ? gameDefs.SpriteDef(terrainSettings.BottomRightBorderID) : gameDefs.SpriteDef(terrainSettings.BottomRightBorderID));
			spriteBatch.Draw(mTileSet.mTexture, pos + spriteDef.Offset, spriteDef.SourceRectangle, SpriteDef.NoTintColor, 0f, new Vector2((int)((float)spriteDef.SourceRectangle.Width * 0.5f), (int)((float)spriteDef.SourceRectangle.Height * 0.5f)), 1f, spriteDef.SpriteEffect, 0f);
		}
	}

	public bool InBounds(Vector3 pos)
	{
		return pos.X >= 0f && pos.X < (float)mMapWidth && pos.Y >= 0f && pos.Y < (float)mMapHeight && pos.Z >= 0f && pos.Z < (float)mMapDepth;
	}

	public bool InBounds(int level, int row, int col)
	{
		return col >= 0 && col < mMapWidth && row >= 0 && row < mMapHeight && level >= 0 && level < mMapDepth;
	}

	public bool IsWalkable(Vector3 pos)
	{
		MapCell cell = GetCell(pos);
		if (cell == null)
		{
			return false;
		}
		if (cell.BlocksMovement())
		{
			return false;
		}
		if (cell.HasNaturalFloor())
		{
			return true;
		}
		MapCell cell2 = GetCell((int)pos.Z + 1, (int)pos.Y, (int)pos.X);
		if (cell2 != null && cell2.HasStairs())
		{
			return true;
		}
		if (!cell.HasEmbeddedFloor())
		{
			return false;
		}
		if (cell.EmbeddedFloor is Grass grass && pos.Z < grass.Position.Z)
		{
			return false;
		}
		if (cell.HasEmbeddedFloor())
		{
			return true;
		}
		return false;
	}

	public int PackPosition(Vector3 pos)
	{
		return PackPosition((int)pos.X, (int)pos.Y, (int)pos.Z);
	}

	public int PackPosition(int col, int row, int depth)
	{
		return depth * mMapWidth * mMapHeight + row * mMapWidth + col;
	}

	public Vector3 UnpackPosition(int packedPos)
	{
		int num = mMapWidth * mMapHeight;
		int num2 = packedPos % num;
		return new Vector3(num2 % mMapWidth, num2 / mMapWidth, packedPos / num);
	}

	public MapCell GetCell(Vector3 pos)
	{
		if (InBounds(pos))
		{
			return mMap[(int)pos.Z][(int)pos.Y][(int)pos.X];
		}
		return null;
	}

	public MapCell GetCell(int level, int row, int col)
	{
		if (InBounds(level, row, col))
		{
			return mMap[level][row][col];
		}
		return null;
	}

	public MapCell GetCellPackedPos(int packedPos)
	{
		int num = mMapWidth * mMapHeight;
		int num2 = packedPos % num;
		return GetCell(packedPos / num, num2 / mMapWidth, num2 % mMapWidth);
	}

	private MapCell GetCellNoWarning(int level, int row, int col)
	{
		if (InBounds(level, row, col))
		{
			return mMap[level][row][col];
		}
		return null;
	}

	public MapCell GetCell(int level, int row, int col, TileSet.TileSection tileSection)
	{
		switch (tileSection)
		{
		case TileSet.TileSection.AboveLeftCorner:
			return GetCellNoWarning(level, row - 1, col - 1);
		case TileSet.TileSection.AboveLeftEdge:
		case TileSet.TileSection.AboveRightEdge:
			return GetCellNoWarning(level, row - 1, col);
		case TileSet.TileSection.AboveRightCorner:
			return GetCellNoWarning(level, row - 1, col + 1);
		case TileSet.TileSection.LeftAboveEdge:
		case TileSet.TileSection.LeftBelowEdge:
			return GetCellNoWarning(level, row, col - 1);
		case TileSet.TileSection.Center:
			return GetCellNoWarning(level, row, col);
		case TileSet.TileSection.RightAboveEdge:
		case TileSet.TileSection.RightBelowEdge:
			return GetCellNoWarning(level, row, col + 1);
		case TileSet.TileSection.BelowLeftCorner:
			return GetCellNoWarning(level, row + 1, col - 1);
		case TileSet.TileSection.BelowLeftEdge:
		case TileSet.TileSection.BelowRightEdge:
			return GetCellNoWarning(level, row + 1, col);
		case TileSet.TileSection.BelowRightCorner:
			return GetCellNoWarning(level, row + 1, col + 1);
		default:
			return null;
		}
	}

	public bool NeighbourHasSupport(int level, int row, int col)
	{
		Vector3[] array = new Vector3[4]
		{
			new Vector3(0f, -1f, 0f),
			new Vector3(-1f, 0f, 0f),
			new Vector3(1f, 0f, 0f),
			new Vector3(0f, 1f, 0f)
		};
		Vector3 vector = new Vector3(col, row, level);
		Vector3[] array2 = array;
		foreach (Vector3 vector2 in array2)
		{
			MapCell cell = GetCell(vector2 + vector);
			if (cell != null && cell.HasSupport())
			{
				return true;
			}
		}
		return false;
	}

	public void SetNeighboursVisible(int level, int row, int col)
	{
		MapCell cell = GetCell(level, row, col);
		int num = 12;
		for (int i = 0; i <= num; i++)
		{
			TileSet.TileSection tileSection = (TileSet.TileSection)i;
			if (tileSection == TileSet.TileSection.Center)
			{
				continue;
			}
			MapCell cell2 = GetCell(level, row, col, tileSection);
			if (cell2 != null)
			{
				cell2.IsVisible = true;
				if (!cell2.IsAir() && cell.IsAir() && cell.Outside)
				{
					cell2.Outside = true;
				}
			}
		}
	}

	public void PropagateVisibility(int level, int row, int col, bool outside = false)
	{
		PropagateVisibility(new Vector3(col, row, level), outside);
	}

	public void PropagateVisibility(Vector3 pos, bool outside = false)
	{
		Vector3[] array = new Vector3[10]
		{
			new Vector3(-1f, -1f, 0f),
			new Vector3(0f, -1f, 0f),
			new Vector3(1f, -1f, 0f),
			new Vector3(-1f, 0f, 0f),
			new Vector3(1f, 0f, 0f),
			new Vector3(-1f, 1f, 0f),
			new Vector3(0f, 1f, 0f),
			new Vector3(1f, 1f, 0f),
			new Vector3(0f, 0f, 1f),
			new Vector3(0f, 0f, -1f)
		};
		LinkedList<Vector3> linkedList = new LinkedList<Vector3>();
		MapCell cell = GetCell(pos);
		Vector3[] array2 = array;
		foreach (Vector3 vector in array2)
		{
			Vector3 vector2 = vector + pos;
			MapCell cell2 = GetCell(vector2);
			if (cell2 != null && !cell2.IsVisible && (!(vector2.Z < pos.Z) || !cell2.HasNaturalFloor()) && (!(vector2.Z > pos.Z) || !cell.HasNaturalFloor()))
			{
				cell2.IsVisible = true;
				if (outside)
				{
					cell2.Outside = true;
				}
				if (!cell2.HasNaturalWall())
				{
					linkedList.AddLast(vector2);
				}
			}
		}
		while (linkedList.Count > 0)
		{
			Vector3 vector3 = linkedList.First();
			linkedList.RemoveFirst();
			cell = GetCell(vector3);
			array2 = array;
			foreach (Vector3 vector in array2)
			{
				Vector3 vector2 = vector + vector3;
				MapCell cell2 = GetCell(vector2);
				if (cell2 != null && !cell2.IsVisible && (!(vector2.Z < vector3.Z) || !cell2.HasNaturalFloor()) && (!(vector2.Z > vector3.Z) || !cell.HasNaturalFloor()))
				{
					cell2.IsVisible = true;
					if (outside)
					{
						cell2.Outside = true;
					}
					if (!cell2.HasNaturalWall())
					{
						linkedList.AddLast(vector2);
					}
				}
			}
		}
	}

	public void PropagateOutside(Vector3 pos, bool outside)
	{
		MapCell cell = GetCell(pos);
		if (cell == null)
		{
			return;
		}
		cell.Outside = outside;
		while (cell != null && !cell.BlocksVerticalLOS())
		{
			pos.Z += 1f;
			cell = GetCell(pos);
			if (cell != null)
			{
				cell.Outside = outside;
			}
		}
	}

	public bool HasOutsideAdjacentNonWallNeighbour(Vector3 pos)
	{
		MapCell cell = GetCell(pos);
		if (cell == null)
		{
			return false;
		}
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
		Vector3[] array2 = array;
		foreach (Vector3 vector in array2)
		{
			Vector3 pos2 = vector + pos;
			MapCell cell2 = GetCell(pos2);
			if (cell2 != null && cell2.Outside && !cell2.HasWall())
			{
				return true;
			}
		}
		return false;
	}

	public Item RemoveWall(Vector3 pos)
	{
		return RemoveWall((int)pos.Z, (int)pos.Y, (int)pos.X, spawnResource: true);
	}

	public Item RemoveWall(Vector3 pos, bool spawnResource)
	{
		return RemoveWall((int)pos.Z, (int)pos.Y, (int)pos.X, spawnResource);
	}

	public Item RemoveWall(int level, int row, int col)
	{
		return RemoveWall(level, row, col, spawnResource: true);
	}

	public Item RemoveWall(int level, int row, int col, bool spawnResource)
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		MapCell cell = GetCell(level, row, col);
		if (cell.HasNaturalWall())
		{
			GnomanEmpire.Instance.World.AIDirector.MinedCell(new Vector3(col, row, level));
		}
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		string text = gameDefs.MaterialFromIndex(cell.Wall);
		cell.Wall = gameDefs.IndexOfMaterial(gameDefs.TerrainSettings.AirMaterialID);
		if (cell.EmbeddedWall != null)
		{
			entityManager.DeleteEntity(cell.EmbeddedWall);
		}
		mNavGraph.AddTile(new Vector3(col, row, level));
		MapCell cell2 = GetCell(level - 1, row, col);
		if (cell2 != null)
		{
			if (cell2.IsAir())
			{
				PropagateOutside(new Vector3(col, row, level), cell2.Outside);
			}
			else if (cell2.HasFloor())
			{
				PropagateOutside(new Vector3(col, row, level), outside: false);
			}
		}
		else
		{
			PropagateOutside(new Vector3(col, row, level), outside: true);
		}
		PropagateVisibility(level, row, col);
		int num = 12;
		for (int i = 0; i <= num; i++)
		{
			TileSet.TileSection tileSection = (TileSet.TileSection)i;
			GetCell(level, row, col, tileSection)?.OnWallRemoved(cell);
		}
		Item item = null;
		string text2 = gameDefs.ItemSettings.MaterialTypeToItemID(gameDefs.MaterialDef(text).Type);
		if (text2 != null)
		{
			item = new Item(new Vector3(col, row, level), text2, text);
			if (spawnResource)
			{
				GnomanEmpire.Instance.Fortress.CreateItem(item);
			}
			else
			{
				GnomanEmpire.Instance.EntityManager.SpawnEntityImmediate(item);
			}
		}
		GnomanEmpire.Instance.Fortress.UpdateLightSources(new Vector3(col, row, level));
		return item;
	}

	public void NotifyAdjacentOfRemovedWall(Vector3 position)
	{
		MapCell cell = GetCell(position);
		if (cell != null)
		{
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
			Vector3[] array2 = array;
			foreach (Vector3 vector in array2)
			{
				GetCell(position + vector)?.OnWallRemoved(cell);
			}
		}
	}

	public Item RemoveFloor(Vector3 pos, bool spawnResource = true)
	{
		return RemoveFloor((int)pos.Z, (int)pos.Y, (int)pos.X, spawnResource);
	}

	public Item RemoveFloor(int level, int row, int col, bool spawnResource = true)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		MapCell cell = GetCell(level, row, col);
		string text = gameDefs.MaterialFromIndex(cell.Floor);
		Vector3 pos = new Vector3(col, row, level + 1);
		MapCell cell2 = GetCell(pos);
		cell.Floor = gameDefs.IndexOfMaterial(gameDefs.TerrainSettings.AirMaterialID);
		if (cell.EmbeddedFloor != null)
		{
			GnomanEmpire.Instance.EntityManager.DeleteEntity(cell.EmbeddedFloor);
		}
		cell.OnFloorRemoved(cell);
		mNavGraph.RemoveTile(new Vector3(col, row, level));
		cell2.IsVisible = true;
		if (cell.IsAir() && cell.Outside)
		{
			PropagateOutside(pos, outside: true);
		}
		cell2.OnFloorRemoved(cell);
		PropagateVisibility((int)pos.Z, (int)pos.Y, (int)pos.X);
		Item item = null;
		string text2 = gameDefs.ItemSettings.MaterialTypeToItemID(gameDefs.MaterialDef(text).Type);
		if (text2 != null)
		{
			item = new Item(new Vector3(col, row, level), text2, text);
			if (spawnResource)
			{
				GnomanEmpire.Instance.Fortress.CreateItem(item);
			}
			else
			{
				GnomanEmpire.Instance.EntityManager.SpawnEntityImmediate(item);
			}
		}
		GnomanEmpire.Instance.Fortress.UpdateLightSources(new Vector3(col, row, level));
		return item;
	}

	public void AddFloor(Vector3 pos)
	{
		MapCell cell = GetCell(pos);
		mNavGraph.AddTile(pos);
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
		Vector3[] array2 = array;
		foreach (Vector3 vector in array2)
		{
			GetCell(vector + pos)?.OnFloorAdded(cell);
		}
		PropagateOutside(pos + new Vector3(0f, 0f, 1f), outside: false);
	}

	public static string ConvertMaterialID_Pre78(string materialID)
	{
		if (materialID == "Oak")
		{
			return "Pine";
		}
		return materialID;
	}

	public static string ConvertMaterialID_Pre76(string materialID)
	{
		if (materialID == "Count")
		{
			return "MATERIALID_NONE";
		}
		return ConvertMaterialID_Pre78(materialID);
	}

	public static string ConvertMaterialID(int material)
	{
		if (material == -1)
		{
			return "MATERIALID_NONE";
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 13)
		{
			int num = 48;
			if (material == num)
			{
				return "MATERIALID_NONE";
			}
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 18)
		{
			int num = 52;
			if (material == num)
			{
				return "MATERIALID_NONE";
			}
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 35)
		{
			int num = 80;
			if (material == num)
			{
				return "MATERIALID_NONE";
			}
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 36)
		{
			int num = 83;
			if (material == num)
			{
				return "MATERIALID_NONE";
			}
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 61)
		{
			int num = 84;
			if (material == num)
			{
				return "MATERIALID_NONE";
			}
		}
		return material switch
		{
			30 => "Emerald", 
			31 => "Sapphire", 
			15 => "Pine", 
			87 => "MATERIALID_NONE", 
			_ => ((Material)material).ToString(), 
		};
	}

	public static float DistanceSquaredWithBias(Vector3 a, Vector3 b)
	{
		float num = a.X - b.X;
		float num2 = a.Y - b.Y;
		float num3 = (a.Z - b.Z) * (float)GnomanEmpire.Instance.Settings.DepthDistanceBias;
		return num * num + num2 * num2 + num3 * num3;
	}

	public bool IsConnected(Vector3 a, Vector3 b)
	{
		MapCell cell = GetCell(a);
		if (cell == null || cell.NavGraphNode == null)
		{
			return false;
		}
		MapCell cell2 = GetCell(b);
		if (cell2 == null || cell2.NavGraphNode == null)
		{
			return false;
		}
		if (cell.NavGraphNode.NavGraphID != cell2.NavGraphNode.NavGraphID)
		{
			return false;
		}
		return true;
	}
}
