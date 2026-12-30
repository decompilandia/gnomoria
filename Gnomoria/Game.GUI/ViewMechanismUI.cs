using Game.GUI.Controls;

namespace Game.GUI;

public class ViewMechanismUI : TabbedWindow
{
	public ViewMechanismUI(Manager manager, Mechanism mechanism)
		: base(manager)
	{
		Text = mechanism.Name();
		MinimumHeight = 100;
		Width = 350;
		AddPage("Overview", new ViewMechanismOverviewUI(manager, mechanism));
	}
}
