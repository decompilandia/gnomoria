using Game.GUI.Controls;

namespace Game.GUI;

public class FarmUI : TabbedWindow
{
	public FarmUI(Manager manager, Farm farm)
		: base(manager)
	{
		MinimumHeight = 225;
		MinimumWidth = 450;
		Height = 275;
		Width = 525;
		Resizable = false;
		Center();
		Text = farm.Name;
		AddPage("Overview", new FarmOverviewUI(manager, farm, this));
	}
}
