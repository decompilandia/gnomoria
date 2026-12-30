using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class Torch : Construction
{
	private Dictionary<MapCell, float> mVisibleCells;

	public Torch(Vector3 position, string constructionID, List<Item> components)
		: base(position, constructionID, components)
	{
		mVisibleCells = new Dictionary<MapCell, float>();
		CalculateLight();
	}

	public Torch(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		mVisibleCells = new Dictionary<MapCell, float>();
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		CalculateLight();
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
	}

	public override void PrepareForDeletion(bool cleanUp = false)
	{
		base.PrepareForDeletion(cleanUp);
		ClearLight();
	}

	public override int TypeID()
	{
		return 6;
	}

	public override void OnSpawn()
	{
		base.OnSpawn();
		Map map = GnomanEmpire.Instance.Map;
	}

	public void CellChanged(Vector3 pos)
	{
		ConstructionDef constructionDef = GnomanEmpire.Instance.GameDefs.ConstructionDef(base.ConstructionID);
		int num = (int)constructionDef.EffectAmount(ItemEffectType.LightSource);
		float num2 = (pos - Position).LengthSquared();
		if (num2 <= (float)(num * num))
		{
			ClearLight();
			CalculateLight();
		}
	}

	public void CalculateLight()
	{
		ConstructionDef constructionDef = GnomanEmpire.Instance.GameDefs.ConstructionDef(base.ConstructionID);
		CastLight((int)constructionDef.EffectAmount(ItemEffectType.LightSource));
	}

	protected override void VisibleCell(MapCell cell, Vector3 position)
	{
		if (cell != null)
		{
			if (!mVisibleCells.ContainsKey(cell))
			{
				ConstructionDef constructionDef = GnomanEmpire.Instance.GameDefs.ConstructionDef(base.ConstructionID);
				float num = CalculateVisibility(position, (int)constructionDef.EffectAmount(ItemEffectType.LightSource));
				mVisibleCells.Add(cell, num);
				cell.Visibility += num;
			}
			cell.IsVisible = true;
		}
	}

	private void ClearLight()
	{
		foreach (KeyValuePair<MapCell, float> mVisibleCell in mVisibleCells)
		{
			mVisibleCell.Key.Visibility -= mVisibleCell.Value;
		}
		mVisibleCells.Clear();
	}

	public override void OnWallRemoved(MapCell cell)
	{
		base.OnWallRemoved(cell);
		if (mConstructionDef.RequiresSupportWall)
		{
			Vector2 value = GnomanEmpire.Instance.Camera.InverseRotateMapVector(new Vector2(-1f, 0f), base.Orientation);
			MapCell cell2 = GnomanEmpire.Instance.Map.GetCell(Position + new Vector3(value, 0f));
			if (cell2 == null || !cell2.HasSupport())
			{
				Deconstruct();
			}
		}
	}
}
