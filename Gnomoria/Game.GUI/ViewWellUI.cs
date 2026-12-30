using Game.GUI.Controls;

namespace Game.GUI;

public class ViewWellUI : TabbedWindow
{
	public ViewWellUI(Manager manager, Well well)
		: base(manager)
	{
		Text = well.Name();
		AddPage("Overview", new WellOverviewUI(manager, well));
	}
}
