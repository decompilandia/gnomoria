using System.Text;
using Game.GUI.Controls;
using GameLibrary;

namespace Game.GUI;

public class SmelterUI : TabbedWindow
{
	public SmelterUI(Manager manager, Smelter workshop)
		: base(manager)
	{
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(workshop.WorkshopID);
		StringBuilder stringBuilder = new StringBuilder(workshop.Name());
		float num = workshop.Efficiency();
		if (num == 0f)
		{
			stringBuilder.Append(" (Production Halted - No Room)");
		}
		else if (num < 1f)
		{
			stringBuilder.AppendFormat(" (Efficiency: {0:##0%})", num);
		}
		Text = stringBuilder.ToString();
		MinimumHeight = 150;
		MinimumWidth = 300;
		Width = 725;
		Height = 500;
		Resizable = false;
		AddPage("Overview", new SmelterOverviewUI(Manager, workshop));
		AddPage("Smelt", new SmelterCraftUI(Manager, workshop));
		mTabControl.SelectedIndex = 1;
		Center();
		if (workshopDef.AudioEventClick != "")
		{
			GnomanEmpire.Instance.AudioManager.FireSFXEvent2D(workshopDef.AudioEventClick);
		}
	}
}
