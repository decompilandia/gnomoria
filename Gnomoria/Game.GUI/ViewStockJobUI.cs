using Game.GUI.Controls;

namespace Game.GUI;

public class ViewStockJobUI : TabbedWindow
{
	public ViewStockJobUI(Manager manager, Job job)
		: base(manager)
	{
		Text = job.JobName();
		Height = 300;
		Resizable = false;
		Center();
		AddPage("Overview", new ViewStockJobOverviewUI(manager, job));
	}
}
