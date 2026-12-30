using Game.GUI.Controls;

namespace Game.GUI;

public class GuardStationUI : TabbedWindow
{
	public GuardStationUI(Manager manager, GuardStation station)
		: base(manager)
	{
		Text = station.Name;
		MinimumHeight = 325;
		MinimumWidth = 450;
		Height = 325;
		Width = 450;
		Resizable = true;
		ResizeEdge = Anchors.Horizontal;
		AddPage("Overview", new GuardStationOverviewUI(manager, station, this));
	}
}
