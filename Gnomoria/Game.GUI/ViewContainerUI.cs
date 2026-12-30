using Game.GUI.Controls;

namespace Game.GUI;

public class ViewContainerUI : ViewItemUI
{
	private StorageContainer mContainer;

	public ViewContainerUI(Manager manager, StorageContainer container)
		: base(manager, container)
	{
		mContainer = container;
		Text = mContainer.Name();
		AddPage("Contents", new ContainerContentsUI(manager, mContainer));
	}
}
