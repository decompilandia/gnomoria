using Game.GUI.Controls;

namespace Game.GUI;

public class ViewItemUI : TabbedWindow
{
	private Item mItem;

	public ViewItemUI(Manager manager, Item item)
		: base(manager)
	{
		mItem = item;
		Text = mItem.Name();
		Resizable = false;
		Center();
		AddPage("Overview", new ItemOverviewUI(manager, mItem));
	}
}
