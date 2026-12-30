using Game.GUI.Controls;

namespace Game.GUI;

public class PatrolRouteUI : TabbedWindow
{
	public PatrolRouteUI(Manager manager, PatrolRoute station)
		: base(manager)
	{
		Text = station.Name;
		MinimumHeight = 350;
		MinimumWidth = 450;
		Height = 350;
		Width = 450;
		Resizable = true;
		ResizeEdge = Anchors.Horizontal;
		AddPage("Overview", new PatrolRouteOverviewUI(manager, station, this));
	}
}
