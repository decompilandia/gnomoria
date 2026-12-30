using Game.GUI.Controls;

namespace Game.GUI;

public class ViewToggleSwitchUI : TabbedWindow
{
	public ViewToggleSwitchUI(Manager manager, ToggleSwitch mechanism)
		: base(manager)
	{
		Text = mechanism.Name();
		MinimumHeight = 100;
		Width = 350;
		AddPage("Overview", new ViewToggleSwitchOverviewUI(manager, mechanism));
	}
}
