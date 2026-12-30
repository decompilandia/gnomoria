using Game.GUI.Controls;
using GameLibrary;

namespace Game.GUI;

public class CraftItemPanel : ComponentMaterialSelector
{
	private CraftableItem mNewItem;

	public CraftableItem ItemToCraft => mNewItem;

	public CraftItemPanel(Manager manager)
		: base(manager)
	{
		Init();
		Margins = new Margins(4);
		GnomanEmpire.Instance.GuiManager.Add(this);
	}

	public void UpdateComponent(CraftableItem newItem)
	{
		mNewItem = newItem;
		CreateComponentSelectors(newItem.Components);
	}

	public bool CanCraft()
	{
		return HasAllIngredients();
	}
}
