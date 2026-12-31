using System.Collections.Generic;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class Well : Construction
{
	private const float WellDrinkAmount = 0.01f;

	public Well(Vector3 position, string constructionID, List<Item> components)
		: base(position, constructionID, components)
	{
	}

	public Well(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
	}

	public override int TypeID()
	{
		return 4;
	}

	public override void OnSpawn()
	{
		base.OnSpawn();
	}

	public override void Deconstruct()
	{
		base.Deconstruct();
	}

	public override void ShowDetailsUI()
	{
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ViewWellUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	public override float EffectAmount(ItemEffectType effectType)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		if (effectType == ItemEffectType.Drink)
		{
			MapCell mapCell = FindWaterCell();
			if (mapCell != null && mapCell.Liquid != null && mapCell.Liquid.MaterialID == gameDefs.TerrainSettings.WaterMaterialID && mapCell.Liquid.Amount > 0.01f)
			{
				return base.EffectAmount(effectType);
			}
			return 0f;
		}
		return base.EffectAmount(effectType);
	}

	public virtual void GetDrink()
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		MapCell mapCell = FindWaterCell();
		if (mapCell != null && mapCell.Liquid != null && mapCell.Liquid.MaterialID == gameDefs.TerrainSettings.WaterMaterialID && mapCell.Liquid.Amount > 0.01f)
		{
			mapCell.Liquid.RemoveAmount(0.01f);
		}
	}

	private MapCell FindWaterCell()
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Map map = GnomanEmpire.Instance.Map;
		Vector3 pos = Position + Vector3.UnitZ;
		MapCell cell = map.GetCell(pos);
		int maxSteps = map.mMapDepth + 8;
		int guard = 0;
		while (cell != null && (cell.Liquid == null || !(cell.Liquid.MaterialID == gameDefs.TerrainSettings.WaterMaterialID) || !(cell.Liquid.Amount > 0.01f)))
		{
			if (++guard > maxSteps)
			{
				FreezeWatchdog.BoundHit("Well.FindWaterCell", guard, "pos=" + Position);
				return null;
			}
			if (!cell.IsAir())
			{
				return null;
			}
			pos.Z += 1f;
			cell = map.GetCell(pos);
		}
		return cell;
	}
}
