using Game.GUI.Controls;
using GameLibrary;

namespace Game.GUI;

public class ConstructionPanel : ComponentMaterialSelector
{
	private string mConstruction;

	public string Construction => mConstruction;

	public ConstructionPanel(Manager manager)
		: base(manager)
	{
		Init();
		Margins = new Margins(4);
		GnomanEmpire.Instance.GuiManager.Add(this);
	}

	public void UpdateComponent(string newItem, uint buildQuantity)
	{
		mConstruction = newItem;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		ConstructionDef constructionDef = gameDefs.ConstructionDef(mConstruction);
		CreateComponentSelectors(constructionDef.Components, buildQuantity);
	}

	public bool CanConstruct()
	{
		return HasAllIngredients();
	}
}
