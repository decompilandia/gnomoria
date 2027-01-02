using System.Collections.Generic;
using System.IO;
using Game.GUI;
using Microsoft.Xna.Framework;

namespace Game;

public class ConstructedContainer : Construction
{
	public StorageContainer Container
	{
		get
		{
			if (mComponents.Count > 0)
			{
				return mComponents[0] as StorageContainer;
			}
			return null;
		}
	}

	public ConstructedContainer(Vector3 position, string constructionID, List<Item> components)
		: base(position, constructionID, components)
	{
	}

	public ConstructedContainer(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
	}

	public override int TypeID()
	{
		return 35;
	}

	public override void Deconstruct()
	{
		base.Deconstruct();
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(Position);
		if (cell.Designation is Stockpile stockpile)
		{
			stockpile.RemoveItem(Container);
		}
		Container.ClearJobs();
		foreach (Item containedResource in Container.ContainedResources)
		{
			containedResource.InStockpile = false;
		}
	}

	public override string Name()
	{
		if (Container != null)
		{
			return Container.Name();
		}
		return Construction.Name(mConstructionID, base.MaterialID, this);
	}

	public override void ShowDetailsUI()
	{
#if ANDROID
		if (Game.GUI.Mobile.MobileUI.Instance?.OpenObjectDetail(this) == true) return;
#endif
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ViewContainerUI(GnomanEmpire.Instance.GuiManager.Manager, Container));
	}
}
