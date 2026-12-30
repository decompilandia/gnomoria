using Game.GUI.Controls;

namespace Game.GUI;

public class ViewConstructionUI : TabbedWindow
{
	private Construction mConstruction;

	public ViewConstructionUI(Manager manager, Construction construction)
		: base(manager)
	{
		mConstruction = construction;
		Text = mConstruction.Name();
		AddPage("Overview", new ConstructionOverviewUI(manager, mConstruction));
	}
}
