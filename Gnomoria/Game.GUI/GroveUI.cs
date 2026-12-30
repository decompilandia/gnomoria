using Game.GUI.Controls;

namespace Game.GUI;

public class GroveUI : TabbedWindow
{
	public GroveUI(Manager manager, Grove grove)
		: base(manager)
	{
		MinimumHeight = 225;
		MinimumWidth = 450;
		Height = 350;
		Width = 525;
		Resizable = false;
		Center();
		Text = grove.Name;
		AddPage("Overview", new GroveOverviewUI(manager, grove, this));
	}
}
