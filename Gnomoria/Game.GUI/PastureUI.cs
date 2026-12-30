using Game.GUI.Controls;

namespace Game.GUI;

public class PastureUI : TabbedWindow
{
	public PastureUI(Manager manager, Pasture pasture)
		: base(manager)
	{
		MinimumHeight = 225;
		MinimumWidth = 450;
		Height = 385;
		Width = 525;
		Resizable = false;
		Center();
		Text = pasture.Name;
		AddPage("Overview", new PastureOverviewUI(manager, pasture, this));
	}
}
