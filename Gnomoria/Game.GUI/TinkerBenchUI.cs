using Game.GUI.Controls;
using GameLibrary;

namespace Game.GUI;

public class TinkerBenchUI : TabbedWindow
{
	public TinkerBenchUI(Manager manager, TinkerBench workshop)
		: base(manager)
	{
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(workshop.WorkshopID);
		Text = workshopDef.Name;
		MinimumHeight = 150;
		MinimumWidth = 300;
		Width = 560;
		Height = 250;
		Resizable = false;
		AddPage("Overview", new TinkerBenchOverviewUI(Manager, workshop));
		Center();
	}
}
