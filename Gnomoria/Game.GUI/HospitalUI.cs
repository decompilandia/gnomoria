using Game.GUI.Controls;

namespace Game.GUI;

public class HospitalUI : TabbedWindow
{
	public HospitalUI(Manager manager, Hospital hospital)
		: base(manager)
	{
		MinimumHeight = 225;
		MinimumWidth = 450;
		Height = 275;
		Width = 525;
		Resizable = false;
		Center();
		Text = hospital.Name;
		AddPage("Overview", new HospitalOverviewUI(manager, hospital, this));
	}
}
