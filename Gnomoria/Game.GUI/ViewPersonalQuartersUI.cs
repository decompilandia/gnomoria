using Game.GUI.Controls;

namespace Game.GUI;

public class ViewPersonalQuartersUI : TabbedWindow
{
	public ViewPersonalQuartersUI(Manager manager, PersonalQuarters bedroom)
		: base(manager)
	{
		Text = bedroom.Name;
		MinimumHeight = 175;
		MinimumWidth = 450;
		Height = 250;
		Width = 350;
		Resizable = false;
		Center();
		AddPage("Overview", new PersonalQuartersOverviewUI(manager, bedroom, this));
	}
}
