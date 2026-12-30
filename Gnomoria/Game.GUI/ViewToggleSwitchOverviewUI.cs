using Game.GUI.Controls;
using GameLibrary;

namespace Game.GUI;

public class ViewToggleSwitchOverviewUI : TabbedWindowPanel
{
	private ToggleSwitch mMechanism;

	private Label mPowerLabel;

	private Label mEngageLabel;

	private Label mReverseLabel;

	public ViewToggleSwitchOverviewUI(Manager manager, ToggleSwitch mechanism)
		: base(manager)
	{
		mMechanism = mechanism;
	}

	public override void SetupPanel()
	{
		Manager manager = GnomanEmpire.Instance.GuiManager.Manager;
		mPowerLabel = new Label(manager);
		mPowerLabel.Init();
		mPowerLabel.Top = mPowerLabel.Margins.Top;
		mPowerLabel.Left = mPowerLabel.Margins.Left;
		mPowerLabel.Width = 300;
		mPowerLabel.Text = $"Total Power: {((mMechanism.System == null) ? 0f : mMechanism.System.Power)}";
		Add(mPowerLabel);
		Label label = new Label(manager);
		label.Init();
		label.Top = mPowerLabel.Top + mPowerLabel.Height + mPowerLabel.Margins.Bottom + label.Margins.Top;
		label.Left = mPowerLabel.Margins.Left;
		label.Width = 300;
		label.Text = $"Total Required Power: {((mMechanism.System == null) ? 0f : mMechanism.System.PowerRequired)}";
		Add(label);
		mEngageLabel = new Label(manager);
		mEngageLabel.Init();
		mEngageLabel.Top = label.Top + label.Height + label.Margins.Bottom + mEngageLabel.Margins.Top;
		mEngageLabel.Left = mEngageLabel.Margins.Left;
		mEngageLabel.Width = 300;
		mEngageLabel.Text = (mMechanism.Engaged ? "Engaged" : "Disengaged");
		Add(mEngageLabel);
		MechanismDef mechanismDef = GnomanEmpire.Instance.GameDefs.MechanismDef(mMechanism.MechanismID);
		if (mechanismDef.PressureSwitch)
		{
			mReverseLabel = new Label(manager);
			mReverseLabel.Init();
			mReverseLabel.Top = mEngageLabel.Top + mEngageLabel.Height + mEngageLabel.Margins.Bottom + mReverseLabel.Margins.Top;
			mReverseLabel.Left = mReverseLabel.Margins.Left;
			mReverseLabel.Width = 300;
			mReverseLabel.Text = (mMechanism.Reversed ? "Disengaged when pushed" : "Engaged when pushed");
			Add(mReverseLabel);
			Button toggleButton2 = new Button(manager);
			toggleButton2.Init();
			toggleButton2.Top = mReverseLabel.Top + mReverseLabel.Height + mReverseLabel.Margins.Bottom + toggleButton2.Margins.Top;
			toggleButton2.Left = toggleButton2.Margins.Left;
			toggleButton2.Width = 300;
			toggleButton2.Text = ((mMechanism.Job == null) ? "Change Setting" : "Cancel changing setting");
			toggleButton2.Click += delegate
			{
				mMechanism.ToggleReverseJob();
				toggleButton2.Text = ((mMechanism.Job == null) ? "Change Setting" : "Cancel changing setting");
			};
			Add(toggleButton2);
		}
		else
		{
			Button toggleButton = new Button(manager);
			toggleButton.Init();
			toggleButton.Top = mEngageLabel.Top + mEngageLabel.Height + mEngageLabel.Margins.Bottom + toggleButton.Margins.Top;
			toggleButton.Left = toggleButton.Margins.Left;
			toggleButton.Width = 300;
			toggleButton.Text = ((mMechanism.Job == null) ? "Pull Lever" : "Cancel pulling lever");
			toggleButton.Click += delegate
			{
				mMechanism.ToggleJob();
				toggleButton.Text = ((mMechanism.Job == null) ? "Pull Lever" : "Cancel pulling lever");
			};
			Add(toggleButton);
		}
	}
}
