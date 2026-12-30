using Game.GUI.Controls;

namespace Game.GUI;

public class ViewBodyPartUI : TabbedWindow
{
	public ViewBodyPartUI(Manager manager, BodyPartItem bodyPart)
		: base(manager)
	{
		Text = bodyPart.Name();
		AddPage("Overview", new BodyPartOverviewUI(manager, bodyPart));
		if (bodyPart.ContainedResources.Count > 0)
		{
			AddPage("Contents", new ContainerContentsUI(manager, bodyPart));
		}
	}
}
