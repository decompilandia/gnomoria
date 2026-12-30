using Game.GUI.Controls;

namespace Game.GUI;

public class OptionsWindow : TabbedWindow
{
	public OptionsWindow(Manager manager)
		: base(manager)
	{
		AddPage("Display", new DisplayOptions(Manager));
	}
}
