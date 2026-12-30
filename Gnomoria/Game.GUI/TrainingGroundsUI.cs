using Game.GUI.Controls;

namespace Game.GUI;

public class TrainingGroundsUI : TabbedWindow
{
	public TrainingGroundsUI(Manager manager, TrainingGrounds trainingGrounds)
		: base(manager)
	{
		Text = trainingGrounds.Name();
		MinimumHeight = 350;
		MinimumWidth = 450;
		Height = 350;
		Width = 450;
		Resizable = true;
		ResizeEdge = Anchors.Horizontal;
		AddPage("Overview", new TrainingGroundsOverviewUI(manager, trainingGrounds, this));
	}
}
