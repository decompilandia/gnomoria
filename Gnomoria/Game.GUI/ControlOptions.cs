using System;
using System.Collections.Generic;
using Game.GUI.Controls;

namespace Game.GUI;

public class ControlOptions : TabbedWindowPanel
{
	private List<Button> mKeyControls;

	public ControlOptions(Manager manager)
		: base(manager)
	{
	}

	public override void SetupPanel()
	{
		mKeyControls = new List<Button>();
		GameSettings settings = GnomanEmpire.Instance.Settings;
		LoweredPanel loweredPanel = new LoweredPanel(Manager);
		loweredPanel.Init();
		loweredPanel.AutoScroll = true;
		loweredPanel.Passive = true;
		loweredPanel.CanFocus = false;
		loweredPanel.Anchor = Anchors.All;
		loweredPanel.Margins = new Margins(2, 8, 2, 8);
		loweredPanel.Left = loweredPanel.Margins.Left;
		loweredPanel.Top = loweredPanel.Margins.Top;
		loweredPanel.Width = ClientWidth - loweredPanel.Margins.Horizontal;
		int num = 0;
		foreach (KeyboardActions value in Enum.GetValues(typeof(KeyboardActions)))
		{
			CreateKeyControl(value, loweredPanel, ref num);
		}
		Button button = new Button(Manager);
		button.Init();
		button.Margins = new Margins(4, 4, 4, 4);
		button.Anchor = Anchors.Left | Anchors.Bottom;
		button.Text = "Back";
		button.Left = button.Margins.Left;
		button.Top = Height - ClientMargins.Vertical - button.Height - button.Margins.Bottom;
		button.Click += OnBack;
		Add(button);
		Button button2 = new Button(Manager);
		button2.Init();
		button2.Margins = new Margins(4, 4, 4, 4);
		button2.Anchor = Anchors.Left | Anchors.Bottom;
		button2.Text = "Default";
		button2.Width = 100;
		button2.Left = button.Left + button.Width + button.Margins.Right + button2.Margins.Left;
		button2.Top = button.Top;
		button2.Click += delegate
		{
			settings.AssignDefaultKeys();
			settings.ApplyControlChanges();
			OnActivate();
		};
		Add(button2);
		loweredPanel.Height = ClientHeight - loweredPanel.Margins.Vertical - button.Height - button.Margins.Top;
		Add(loweredPanel);
#if ANDROID
		MobileLayout.StackSettings(loweredPanel, hideBack: false);
#endif
	}

	public override void OnActivate()
	{
		base.OnActivate();
		GameSettings settings = GnomanEmpire.Instance.Settings;
		for (KeyboardActions keyboardActions = KeyboardActions.PanCameraUp; keyboardActions <= KeyboardActions.CancelJob; keyboardActions++)
		{
			mKeyControls[(int)keyboardActions].Text = GnomanEmpire.Instance.Settings.GetFriendlyKeyString(keyboardActions);
		}
	}

	private void CreateKeyControl(KeyboardActions action, Panel panel, ref int top)
	{
		string text = KeyboardActionToolTip(action);
		Label label = new Label(Manager);
		label.Init();
		label.Left = label.Margins.Left;
		label.Top = top + label.Margins.Top;
		label.Width = 200;
		label.Text = KeyboardActionFriendlyName(action);
		if (text != null)
		{
			label.ToolTip.Text = text;
		}
		panel.Add(label);
		top += label.Height + label.Margins.Bottom;
		Button controlBox = new Button(Manager);
		controlBox.Init();
		controlBox.Top = label.Top;
		controlBox.Left = label.Left + label.Width + label.Margins.Right + controlBox.Margins.Left;
		controlBox.Height = label.Height;
		controlBox.Width = 150;
		controlBox.Text = GnomanEmpire.Instance.Settings.GetFriendlyKeyString(action);
		if (text != null)
		{
			controlBox.ToolTip.Text = text;
		}
		controlBox.Click += delegate
		{
			ChangeKeyDialog changeKeyDialog = new ChangeKeyDialog(Manager, controlBox, action);
			changeKeyDialog.ShowModal();
			changeKeyDialog.Closing += delegate
			{
				OnActivate();
			};
		};
		panel.Add(controlBox);
		mKeyControls.Add(controlBox);
	}

	public static string KeyboardActionToolTip(KeyboardActions action)
	{
		if (action == KeyboardActions.ShowDarkness)
		{
			return "Hightlights areas of the map in red that are\ndark enough for enemies to appear";
		}
		return null;
	}

	public static string KeyboardActionFriendlyName(KeyboardActions action)
	{
		return action switch
		{
			KeyboardActions.QuickSave => "Save", 
			KeyboardActions.Pause => "Toggle Pause", 
			KeyboardActions.RotateObject => "Rotate item", 
			KeyboardActions.ShortWalls => "Short walls", 
			KeyboardActions.HiddenCells => "Hidden cells", 
			KeyboardActions.ShowAxles => "Show axles", 
			KeyboardActions.ShowDarkness => "Show darkness", 
			KeyboardActions.PanCameraUp => "Pan up", 
			KeyboardActions.PanCameraLeft => "Pan left", 
			KeyboardActions.PanCameraDown => "Pan down", 
			KeyboardActions.PanCameraRight => "Pan right", 
			KeyboardActions.DecreaseDepth => "Decrease depth", 
			KeyboardActions.IncreaseDepth => "Increase depth", 
			KeyboardActions.RotateCameraLeft => "Rotate left", 
			KeyboardActions.RotateCameraRight => "Rotate right", 
			KeyboardActions.ZoomIn => "Zoom in", 
			KeyboardActions.ZoomOut => "Zoom out", 
			KeyboardActions.ActionButton1 => "Action Button 1", 
			KeyboardActions.ActionButton2 => "Action Button 2", 
			KeyboardActions.ActionButton3 => "Action Button 3", 
			KeyboardActions.ActionButton4 => "Action Button 4", 
			KeyboardActions.ActionButton5 => "Action Button 5", 
			KeyboardActions.ActionButton6 => "Action Button 6", 
			KeyboardActions.ActionButton7 => "Action Button 7", 
			KeyboardActions.ActionButton8 => "Action Button 8", 
			KeyboardActions.ActionButton9 => "Action Button 9", 
			KeyboardActions.ActionButton10 => "Action Button 10", 
			KeyboardActions.RecallBookmark1 => "Bookmark 1", 
			KeyboardActions.RecallBookmark2 => "Bookmark 2", 
			KeyboardActions.RecallBookmark3 => "Bookmark 3", 
			KeyboardActions.RecallBookmark4 => "Bookmark 4", 
			KeyboardActions.RecallBookmark5 => "Bookmark 5", 
			KeyboardActions.RecallBookmark6 => "Bookmark 6", 
			KeyboardActions.RecallBookmark7 => "Bookmark 7", 
			KeyboardActions.RecallBookmark8 => "Bookmark 8", 
			KeyboardActions.SetBookmark1 => "Set Bookmark 1", 
			KeyboardActions.SetBookmark2 => "Set Bookmark 2", 
			KeyboardActions.SetBookmark3 => "Set Bookmark 3", 
			KeyboardActions.SetBookmark4 => "Set Bookmark 4", 
			KeyboardActions.SetBookmark5 => "Set Bookmark 5", 
			KeyboardActions.SetBookmark6 => "Set Bookmark 6", 
			KeyboardActions.SetBookmark7 => "Set Bookmark 7", 
			KeyboardActions.SetBookmark8 => "Set Bookmark 8", 
			KeyboardActions.MineWall => "Mine Wall", 
			KeyboardActions.MineStairsUp => "Mine Stairs Up", 
			KeyboardActions.MineRampUp => "Mine Ramp Up", 
			KeyboardActions.DigHole => "Dig Hole", 
			KeyboardActions.DigStairsDown => "Dig Stairs Down", 
			KeyboardActions.DigRampDown => "Dig Ramp Down", 
			KeyboardActions.RemoveFloor => "Remove Floor", 
			KeyboardActions.RemoveRamp => "Remove Ramp", 
			KeyboardActions.ReplaceWall => "Replace Wall", 
			KeyboardActions.ReplaceFloor => "Replace Floor", 
			KeyboardActions.PlantTree => "Plant Tree", 
			KeyboardActions.FellTree => "Fell Tree", 
			KeyboardActions.CutClipping => "Cut Clipping", 
			KeyboardActions.Forage => "Forage", 
			KeyboardActions.BuildWorkshop => "Build Workshop", 
			KeyboardActions.BuildMechanism => "Build Mechanism", 
			KeyboardActions.BuildFurniture => "Build Furniture", 
			KeyboardActions.BuildContainers => "Build Storage", 
			KeyboardActions.BuildWall => "Build Wall", 
			KeyboardActions.BuildFloor => "Build Floor", 
			KeyboardActions.BuildStairsUp => "Build Stairs Up", 
			KeyboardActions.BuildStairsDown => "Build Stairs Down", 
			KeyboardActions.BuildRampUp => "Build Ramp Up", 
			KeyboardActions.BuildRampDown => "Build Ramp Down", 
			KeyboardActions.DesignateStockpile => "Stockpile", 
			KeyboardActions.DesignateFarm => "Farm", 
			KeyboardActions.DesignatePasture => "Pasture", 
			KeyboardActions.DesignatePersonalQuarters => "Personal Quarters", 
			KeyboardActions.DesignateDorm => "Dormitory", 
			KeyboardActions.DesignateDiningRoom => "Dining Room", 
			KeyboardActions.DesignateHospital => "Hospital", 
			KeyboardActions.DesignateGuardArea => "Guard Area", 
			KeyboardActions.DesignateRoute => "Patrol Route", 
			KeyboardActions.CleanFloor => "Clean Floor", 
			KeyboardActions.Deconstruct => "Deconstruct", 
			KeyboardActions.RemoveDesignation => "Remove Designation", 
			KeyboardActions.CancelJob => "Cancel Job", 
			_ => "", 
		};
	}

	private void OnBack(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		GnomanEmpire.Instance.GuiManager.MenuStack.PopWindow();
	}
}
