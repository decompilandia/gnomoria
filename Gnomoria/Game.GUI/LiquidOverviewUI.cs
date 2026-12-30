using Game.GUI.Controls;
using GameLibrary;

namespace Game.GUI;

public class LiquidOverviewUI : TabbedWindowPanel
{
	private Liquid mLiquid;

	public LiquidOverviewUI(Manager manager, Liquid liquid)
		: base(manager)
	{
		mLiquid = liquid;
	}

	public override void SetupPanel()
	{
		Label label = new Label(Manager);
		label.Init();
		label.Text = $"Amount: {(int)(mLiquid.Amount * 100f)}%";
		label.Height = 20;
		label.Width = 150;
		label.Top = label.Margins.Top;
		label.Left = label.Margins.Left;
		Add(label);
		LiquidDef liquidDef = GnomanEmpire.Instance.GameDefs.LiquidDefFromMaterial(mLiquid.MaterialID);
		MultilineLabel multilineLabel = new MultilineLabel(Manager);
		multilineLabel.Init();
		multilineLabel.Text = liquidDef.Description;
		multilineLabel.Alignment = Alignment.TopLeft;
		multilineLabel.Height = 40;
		multilineLabel.Width = ClientWidth - multilineLabel.Margins.Horizontal;
		multilineLabel.Anchor = Anchors.Horizontal | Anchors.Top;
		multilineLabel.Top = label.Top + label.Height + label.Margins.Bottom + multilineLabel.Margins.Top;
		multilineLabel.Left = multilineLabel.Margins.Left;
		Add(multilineLabel);
	}
}
