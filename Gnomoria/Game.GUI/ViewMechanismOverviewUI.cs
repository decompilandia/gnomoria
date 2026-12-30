using Game.GUI.Controls;
using GameLibrary;

namespace Game.GUI;

public class ViewMechanismOverviewUI : TabbedWindowPanel
{
	private Mechanism mMechanism;

	public ViewMechanismOverviewUI(Manager manager, Mechanism mechanism)
		: base(manager)
	{
		mMechanism = mechanism;
	}

	public override void SetupPanel()
	{
		Manager manager = GnomanEmpire.Instance.GuiManager.Manager;
		Label label = new Label(manager);
		label.Init();
		label.Top = label.Margins.Top;
		label.Left = label.Margins.Left;
		label.Width = 300;
		label.Text = $"Total Power: {mMechanism.System.Power}";
		Add(label);
		Label label2 = new Label(manager);
		label2.Init();
		label2.Top = label.Top + label.Height + label.Margins.Bottom + label2.Margins.Top;
		label2.Left = label.Margins.Left;
		label2.Width = 300;
		label2.Text = $"Total Required Power: {mMechanism.System.PowerRequired}";
		Add(label2);
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		MechanismSettings mechanismSettings = gameDefs.MechanismSettings;
		MechanismDef mechanismDef = gameDefs.MechanismDef(mMechanism.MechanismID);
		if (mechanismDef.Power > 0f)
		{
			Label label3 = new Label(manager);
			label3.Init();
			label3.Top = label2.Top + label2.Height + label2.Margins.Bottom + label3.Margins.Top;
			label3.Left = label3.Margins.Left;
			label3.Width = 300;
			label3.Text = $"Output Power: {mMechanism.Power()}";
			Add(label3);
			if (mechanismSettings.IsHandcrank(mMechanism.MechanismID))
			{
				Button toggleButton2 = new Button(manager);
				toggleButton2.Init();
				toggleButton2.Top = label3.Top + label3.Height + label3.Margins.Bottom + toggleButton2.Margins.Top;
				toggleButton2.Left = toggleButton2.Margins.Left;
				toggleButton2.Width = 300;
				toggleButton2.Text = ((mMechanism.Job == null) ? "Turn crank" : "Stop turning crank");
				toggleButton2.Click += delegate
				{
					Handcrank handcrank = mMechanism as Handcrank;
					handcrank.ToggleCrank();
					toggleButton2.Text = ((mMechanism.Job == null) ? "Turn crank" : "Stop turning crank");
				};
				Add(toggleButton2);
			}
			else
			{
				if (!mechanismSettings.IsSteamEngine(mMechanism.MechanismID))
				{
					return;
				}
				SteamEngine steamEngine = mMechanism as SteamEngine;
				Label label4 = new Label(manager);
				label4.Init();
				label4.Top = label3.Top + label3.Height + label3.Margins.Bottom + label4.Margins.Top;
				label4.Left = label4.Margins.Left;
				label4.Width = 200;
				label4.Text = $"Fuel: {steamEngine.FuelAmount():0.##}";
				Add(label4);
				bool flag = mMechanism.Power() > 0f;
				Button toggleButton = new Button(manager);
				toggleButton.Init();
				toggleButton.Top = label4.Top + label4.Height + label4.Margins.Bottom + toggleButton.Margins.Top;
				toggleButton.Left = toggleButton.Margins.Left;
				toggleButton.Width = 300;
				if (flag)
				{
					toggleButton.Text = ((mMechanism.Job == null) ? "Turn off" : "Cancel turning off");
				}
				else
				{
					toggleButton.Text = ((mMechanism.Job == null) ? "Turn on" : "Cancel turning on");
				}
				toggleButton.Click += delegate
				{
					steamEngine.CreateToggleEngineJob();
					if (steamEngine.IsOn())
					{
						toggleButton.Text = ((mMechanism.Job == null) ? "Turn off" : "Cancel turning off");
					}
					else
					{
						toggleButton.Text = ((mMechanism.Job == null) ? "Turn on" : "Cancel turning on");
					}
				};
				Add(toggleButton);
			}
		}
		else
		{
			Label label3 = new Label(manager);
			label3.Init();
			label3.Top = label2.Top + label2.Height + label2.Margins.Bottom + label3.Margins.Top;
			label3.Left = label3.Margins.Left;
			label3.Width = 300;
			label3.Text = $"Required Power: {0f - mMechanism.Power()}";
			Add(label3);
		}
	}
}
