using Game.GUI.Controls;

namespace Game.GUI;

public class ViewLiquidUI : TabbedWindow
{
	private Liquid mLiquid;

	public ViewLiquidUI(Manager manager, Liquid liquid)
		: base(manager)
	{
		mLiquid = liquid;
		Text = mLiquid.Name();
		AddPage("Overview", new LiquidOverviewUI(manager, mLiquid));
	}
}
