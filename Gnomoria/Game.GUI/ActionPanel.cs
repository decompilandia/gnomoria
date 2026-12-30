using System;
using System.Collections.Generic;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Game.GUI;

public class ActionPanel : Panel
{
	private List<ActionButton> mFirstActions;

	private List<Button> mActiveButtons;

	private List<ActionButton> mActiveActions;

	private Button mBackButton;

	private List<Label> mHotKeyLabels;

	private ImageBox mBackground;

#if ANDROID
	private readonly List<Button> mDockButtons = new List<Button>();

	private readonly List<Button> mSheetButtons = new List<Button>();

	private readonly List<List<ActionButton>> mSheetHistory = new List<List<ActionButton>>();

	private Panel mSheetPanel;

	private bool mSheetOpen;
#endif

	public ActionPanel(Manager manager)
		: base(manager)
	{
		Init();
		Width = 441;
		Height = 54;
		Visible = GnomanEmpire.Instance.Settings.ShowActionBar;
		Color = Color.Transparent;
		StayOnBack = true;
		Passive = true;
		CanFocus = false;
		Left = (Manager.TargetWidth - Width) / 2;
		Top = Manager.TargetHeight - Height - Margins.Bottom;
		ImageBox imageBox = new ImageBox(Manager);
		imageBox.Init();
		imageBox.Image = Manager.Skin.Images["Icon.Panel"].Resource;
#if ANDROID
		mBackground = imageBox;
		imageBox.SizeMode = SizeMode.Stretched;
#else
		imageBox.SizeMode = SizeMode.Auto;
#endif
		Add(imageBox);
		CreateButtons();
	}

	public void UpdateInput(float dt)
	{
		if (!Visible)
		{
			return;
		}
		InputManager inputManager = GnomanEmpire.Instance.InputManager;
		for (int i = 0; i < 9; i++)
		{
			if (inputManager.IsActionFired((KeyboardActions)(33 + i)) && mActiveButtons.Count > i)
			{
				mActiveButtons[i].SendMessage(Message.Click, new MouseEventArgs(default(MouseState), MouseButton.None, 0, Point.Zero));
			}
		}
		if (mBackButton != null && inputManager.IsActionFired(KeyboardActions.ActionButton10))
		{
			mBackButton.SendMessage(Message.Click, new MouseEventArgs(default(MouseState), MouseButton.None, 0, Point.Zero));
		}
	}

	private void CreateButtons()
	{
		mFirstActions = new List<ActionButton>();
		mActiveButtons = new List<Button>();
		mHotKeyLabels = new List<Label>();
		mBackButton = null;
		ActionButton actionButton = new ActionButton("Terrain", new Rectangle(0, 0, 32, 32));
		ActionButton actionButton2 = new ActionButton("Mine", new Rectangle(32, 0, 32, 32), null, mFirstActions);
		actionButton2.AddChild(new ActionButton("Mine Wall", new Rectangle(64, 0, 32, 32), HUD.OnMine, actionButton.ChildButtons));
		actionButton2.AddChild(new ActionButton("Mine Stairs Up", new Rectangle(96, 0, 32, 32), HUD.OnMineStairsUp));
		actionButton2.AddChild(new ActionButton("Mine Ramp Up", new Rectangle(128, 0, 32, 32), HUD.OnMineRampUp));
		ActionButton actionButton3 = new ActionButton("Dig", new Rectangle(160, 0, 32, 32), null, mFirstActions);
		actionButton3.AddChild(new ActionButton("Dig Hole", new Rectangle(192, 0, 32, 32), HUD.OnDigFloor, actionButton.ChildButtons));
		actionButton3.AddChild(new ActionButton("Dig Stairs Down", new Rectangle(224, 0, 32, 32), HUD.OnDigStairsDown));
		actionButton3.AddChild(new ActionButton("Dig Ramp Down", new Rectangle(256, 0, 32, 32), HUD.OnDigRampDown));
		actionButton.AddChild(actionButton2);
		actionButton.AddChild(actionButton3);
		actionButton.AddChild(new ActionButton("Remove Floor", new Rectangle(288, 0, 32, 32), HUD.OnRemoveFloor));
		actionButton.AddChild(new ActionButton("Remove Ramp", new Rectangle(320, 0, 32, 32), HUD.OnFlatten));
		actionButton.AddChild(new ActionButton("Replace Wall", new Rectangle(352, 0, 32, 32), HUD.OnReplaceWall));
		actionButton.AddChild(new ActionButton("Replace Floor", new Rectangle(384, 0, 32, 32), HUD.OnReplaceFloor));
		actionButton.AddChild(new ActionButton("Fill Hole", new Rectangle(0, 64, 32, 32), HUD.OnFillHole));
		actionButton.AddChild(new ActionButton("Hide", new Rectangle(0, 64, 32, 32), HUD.OnHide));
		mFirstActions.Add(actionButton);
		ActionButton actionButton4 = new ActionButton("Agriculture", new Rectangle(0, 32, 32, 32));
		actionButton4.AddChild(new ActionButton("Farm", new Rectangle(32, 32, 32, 32), HUD.OnFarm, mFirstActions));
		actionButton4.AddChild(new ActionButton("Underground Farm", new Rectangle(32, 32, 32, 32), HUD.OnUndergroundFarm));
		actionButton4.AddChild(new ActionButton("Pasture", new Rectangle(64, 32, 32, 32), HUD.OnPasture));
		actionButton4.AddChild(new ActionButton("Grove", new Rectangle(96, 32, 32, 32), HUD.OnGrove));
		actionButton4.AddChild(new ActionButton("Plant trees", new Rectangle(96, 32, 32, 32), HUD.OnPlantTree));
		actionButton4.AddChild(new ActionButton("Fell Trees", new Rectangle(128, 32, 32, 32), HUD.OnFellTree));
		actionButton4.AddChild(new ActionButton("Take clipping", new Rectangle(160, 32, 32, 32), HUD.OnTakeClipping));
		actionButton4.AddChild(new ActionButton("Forage", new Rectangle(192, 32, 32, 32), HUD.OnForage));
		mFirstActions.Add(actionButton4);
		ActionButton actionButton5 = new ActionButton("Build", new Rectangle(224, 32, 32, 32));
		actionButton5.AddChild(new ActionButton("Workshop", new Rectangle(256, 32, 32, 32), HUD.OnBuild_Workshops, mFirstActions));
		actionButton5.AddChild(new ActionButton("Mechanism", new Rectangle(288, 32, 32, 32), HUD.OnBuild_Mechanisms));
		actionButton5.AddChild(new ActionButton("Furniture", new Rectangle(320, 32, 32, 32), HUD.OnBuild_Furniture));
		actionButton5.AddChild(new ActionButton("Storage", new Rectangle(352, 32, 32, 32), HUD.OnBuild_Containers));
		ActionButton actionButton6 = new ActionButton("Terrain", new Rectangle(384, 32, 32, 32));
		actionButton6.AddChild(new ActionButton("wall", new Rectangle(0, 64, 32, 32), HUD.OnBuild_Wall, actionButton5.ChildButtons));
		actionButton6.AddChild(new ActionButton("floor", new Rectangle(32, 64, 32, 32), HUD.OnBuild_Floor));
		actionButton6.AddChild(new ActionButton("stairs up", new Rectangle(64, 64, 32, 32), HUD.OnBuild_StairsUp));
		actionButton6.AddChild(new ActionButton("stairs down", new Rectangle(96, 64, 32, 32), HUD.OnBuild_StairsDown));
		actionButton6.AddChild(new ActionButton("ramp up", new Rectangle(128, 64, 32, 32), HUD.OnBuild_RampUp));
		actionButton6.AddChild(new ActionButton("ramp down", new Rectangle(160, 64, 32, 32), HUD.OnBuild_RampDown));
		actionButton6.AddChild(new ActionButton("scaffolding", new Rectangle(0, 64, 32, 32), HUD.OnBuild_Scaffolding));
		actionButton5.AddChild(actionButton6);
		mFirstActions.Add(actionButton5);
		ActionButton actionButton7 = new ActionButton("Designate Area", new Rectangle(192, 64, 32, 32));
		actionButton7.AddChild(new ActionButton("Stockpile", new Rectangle(224, 64, 32, 32), HUD.OnStockpile, mFirstActions));
		ActionButton actionButton8 = new ActionButton("Agriculture", new Rectangle(0, 32, 32, 32));
		actionButton8.AddChild(new ActionButton("Farm", new Rectangle(256, 64, 32, 32), HUD.OnFarm, actionButton7.ChildButtons));
		actionButton8.AddChild(new ActionButton("Underground Farm", new Rectangle(32, 32, 32, 32), HUD.OnUndergroundFarm));
		actionButton8.AddChild(new ActionButton("Pasture", new Rectangle(288, 64, 32, 32), HUD.OnPasture));
		actionButton8.AddChild(new ActionButton("Grove", new Rectangle(96, 32, 32, 32), HUD.OnGrove));
		actionButton7.AddChild(actionButton8);
		ActionButton actionButton9 = new ActionButton("Room", new Rectangle(320, 64, 32, 32));
		actionButton9.AddChild(new ActionButton("Personal Quarters", new Rectangle(320, 64, 32, 32), HUD.OnBedroom, actionButton7.ChildButtons));
		actionButton9.AddChild(new ActionButton("Dormitory", new Rectangle(352, 64, 32, 32), HUD.OnDormitory));
		actionButton9.AddChild(new ActionButton("Dining Room", new Rectangle(384, 64, 32, 32), HUD.OnDiningRoom));
		actionButton9.AddChild(new ActionButton("Hospital", new Rectangle(384, 64, 32, 32), HUD.OnHospital));
		actionButton7.AddChild(actionButton9);
		actionButton7.AddChild(new ActionButton("Guard Area", new Rectangle(0, 96, 32, 32), HUD.OnSquadStation));
		actionButton7.AddChild(new ActionButton("Patrol Route", new Rectangle(32, 96, 32, 32), HUD.OnPatrolRoute));
		mFirstActions.Add(actionButton7);
		ActionButton actionButton10 = new ActionButton("Job", new Rectangle(0, 64, 32, 32));
		actionButton10.AddChild(new ActionButton("Suspend", new Rectangle(0, 64, 32, 32), HUD.OnSuspendJob, mFirstActions));
		actionButton10.AddChild(new ActionButton("Resume", new Rectangle(0, 64, 32, 32), HUD.OnResumeJob));
		actionButton10.AddChild(new ActionButton("Cancel", new Rectangle(128, 96, 32, 32), HUD.OnCancelJob));
		mFirstActions.Add(actionButton10);
		mFirstActions.Add(new ActionButton("Clean Floor", new Rectangle(352, 32, 32, 32), HUD.OnClearTile));
		mFirstActions.Add(new ActionButton("Deconstruct", new Rectangle(64, 96, 32, 32), HUD.OnDeconstruct));
		mFirstActions.Add(new ActionButton("Remove Designation", new Rectangle(96, 96, 32, 32), HUD.OnRemoveDesignation));
#if ANDROID
		BuildMobileDock();
#else
		CreateActiveActions(mFirstActions);
#endif
	}

	private void OnBack(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		CreateActiveActions(mActiveActions[0].PreviousButtons);
	}

	private void CreateActiveActions(List<ActionButton> actionButtons)
	{
		foreach (Button mActiveButton in mActiveButtons)
		{
			mActiveButton.Dispose();
			Remove(mActiveButton);
		}
		mActiveButtons.Clear();
		if (mBackButton != null)
		{
			mBackButton.Dispose();
			Remove(mBackButton);
		}
		mBackButton = null;
		foreach (Label mHotKeyLabel in mHotKeyLabels)
		{
			mHotKeyLabel.Dispose();
			Remove(mHotKeyLabel);
		}
		mHotKeyLabels.Clear();
		mActiveActions = actionButtons;
		int xPos = 7;
		for (int i = 0; i < mActiveActions.Count; i++)
		{
			mActiveButtons.Add(CreateActionButton(mActiveActions[i], i, ref xPos));
		}
		if (actionButtons != mFirstActions)
		{
			xPos = 394;
			mBackButton = CreateActionButton(new ActionButton("Back", new Rectangle(160, 96, 32, 32), OnBack), 9, ref xPos);
		}
#if ANDROID
		Layout();
#endif
	}

	private Button CreateActionButton(ActionButton actionButton, int index, ref int xPos)
	{
		ImageButton imageButton = new ImageButton(Manager);
		imageButton.Width = 32;
		imageButton.Height = 32;
		imageButton.Margins = new Margins(4, 0, 7, 0);
		imageButton.Top = 11;
		xPos += imageButton.Margins.Left;
		imageButton.Left = xPos;
		xPos += imageButton.Width + imageButton.Margins.Right;
		imageButton.ToolTip.Text = actionButton.ToolTip;
		if (actionButton.OnClick != null)
		{
			imageButton.Click += actionButton.OnClick;
		}
		else if (actionButton.ChildButtons.Count > 0)
		{
			imageButton.Click += delegate
			{
				CreateActiveActions(actionButton.ChildButtons);
			};
		}
		imageButton.Glyph = new Glyph(Manager.Skin.Images["Icon.Actions"].Resource, actionButton.SourceRect);
		imageButton.Glyph.SizeMode = SizeMode.Centered;
		Rectangle sourceRect = actionButton.SourceRect;
		sourceRect.Y += 128;
		imageButton.PressedGlyph = new Glyph(Manager.Skin.Images["Icon.Actions"].Resource, sourceRect);
		imageButton.PressedGlyph.SizeMode = SizeMode.Centered;
		Add(imageButton);
		Label label = new Label(Manager);
		label.Init();
		label.Text = GnomanEmpire.Instance.Settings.GetFriendlyShortKeyString((KeyboardActions)(33 + index));
		label.Alignment = Alignment.TopLeft;
		label.Width = 43;
		label.Left = imageButton.Left - 6;
		label.Top = imageButton.Top - 6;
		Add(label);
		mHotKeyLabels.Add(label);
		return imageButton;
	}

#if ANDROID
	private void BuildMobileDock()
	{
		mActiveButtons = new List<Button>();
		mHotKeyLabels = new List<Label>();
		mSheetPanel = new Panel(Manager);
		mSheetPanel.Init();
		mSheetPanel.Left = 0;
		mSheetPanel.Top = 0;
		mSheetPanel.Width = Manager.TargetWidth;
		mSheetPanel.Color = Color.Transparent;
		mSheetPanel.BackColor = new Color(12, 12, 12, 220);
		mSheetPanel.Passive = true;
		mSheetPanel.CanFocus = false;
		mSheetPanel.Visible = false;
		Add(mSheetPanel);
		for (int i = 0; i < mFirstActions.Count; i++)
		{
			ActionButton action = mFirstActions[i];
			Button button = CreateMobileActionButton(action);
			mDockButtons.Add(button);
			mActiveButtons.Add(button);
		}
		Layout();
	}

	private Button CreateMobileActionButton(ActionButton actionButton)
	{
		Button button = new Button(Manager);
		button.Init();
		button.Text = "";
		button.Margins = new Margins(0, 0, 0, 0);
		button.CanFocus = false;
		button.ToolTip.Text = actionButton.ToolTip;
		button.Glyph = new Glyph(Manager.Skin.Images["Icon.Actions"].Resource, actionButton.SourceRect);
		button.Glyph.SizeMode = SizeMode.Centered;
		if (actionButton.OnClick != null)
		{
			button.Click += delegate
			{
				actionButton.OnClick(button, new Game.GUI.Controls.EventArgs());
				CloseMobileSheet();
			};
		}
		else if (actionButton.ChildButtons.Count > 0)
		{
			button.Click += delegate
			{
				OpenMobileSheet(actionButton.ChildButtons);
			};
		}
		Add(button);
		return button;
	}

	private void OpenMobileSheet(List<ActionButton> actions)
	{
		if (mSheetHistory.Count == 0 || mSheetHistory[mSheetHistory.Count - 1] != actions)
		{
			mSheetHistory.Add(actions);
		}
		RebuildMobileSheet(actions);
	}

	private void RebuildMobileSheet(List<ActionButton> actions)
	{
		foreach (Button button in mSheetButtons)
		{
			Remove(button);
			button.Dispose();
		}
		mSheetButtons.Clear();
		foreach (ActionButton action in actions)
		{
			Button button = CreateMobileActionButton(action);
			mSheetButtons.Add(button);
		}
		ActionButton back = new ActionButton("Back", new Rectangle(160, 96, 32, 32));
		Button backButton = new Button(Manager);
		backButton.Init();
		backButton.Text = "";
		backButton.Margins = new Margins(0, 0, 0, 0);
		backButton.ToolTip.Text = "Back";
		backButton.Glyph = new Glyph(Manager.Skin.Images["Icon.Actions"].Resource, back.SourceRect);
		backButton.Glyph.SizeMode = SizeMode.Centered;
		backButton.Click += delegate
		{
			if (mSheetHistory.Count > 1)
			{
				mSheetHistory.RemoveAt(mSheetHistory.Count - 1);
				RebuildMobileSheet(mSheetHistory[mSheetHistory.Count - 1]);
			}
			else
			{
				CloseMobileSheet();
			}
		};
		Add(backButton);
		mSheetButtons.Add(backButton);
		mSheetOpen = true;
		Layout();
	}

	private void CloseMobileSheet()
	{
		foreach (Button button in mSheetButtons)
		{
			Remove(button);
			button.Dispose();
		}
		mSheetButtons.Clear();
		mSheetHistory.Clear();
		mSheetOpen = false;
		Layout();
	}
#endif

#if ANDROID
	public void Layout()
	{
		if (mBackground == null)
		{
			return;
		}
		int width = Manager.TargetWidth;
		bool portrait = Manager.TargetHeight >= Manager.TargetWidth;
		int columns = portrait ? 5 : 9;
		int size = portrait ? 46 : 44;
		int gap = 3;
		int pad = 4;
		int dockRows = Math.Max(1, (mDockButtons.Count + columns - 1) / columns);
		int dockHeight = pad * 2 + dockRows * size + (dockRows - 1) * gap;
		int sheetRows = mSheetOpen ? Math.Max(1, (mSheetButtons.Count + columns - 1) / columns) : 0;
		int sheetHeight = mSheetOpen ? pad * 2 + sheetRows * size + (sheetRows - 1) * gap : 0;
		int totalHeight = dockHeight + (mSheetOpen ? sheetHeight + 2 : 0);
		Width = width;
		Height = totalHeight;
		mBackground.Left = 0;
		mBackground.Top = 0;
		mBackground.Width = width;
		mBackground.Height = totalHeight;
		mBackground.Color = new Color(255, 255, 255, 225);
		if (mSheetPanel != null)
		{
			mSheetPanel.Left = 0;
			mSheetPanel.Top = 0;
			mSheetPanel.Width = width;
			mSheetPanel.Height = Math.Max(1, sheetHeight);
			mSheetPanel.Visible = mSheetOpen;
		}
		int dockY = (mSheetOpen ? sheetHeight + 2 : 0) + pad;
		PlaceMobileButtons(mDockButtons, dockY, width, columns, size, gap);
		if (mSheetOpen)
		{
			PlaceMobileButtons(mSheetButtons, pad, width, columns, size, gap);
		}
		Left = (width - Width) / 2;
		Top = Manager.TargetHeight - Height;
	}

	private static void PlaceMobileButtons(List<Button> buttons, int top, int width, int columns, int size, int gap)
	{
		for (int rowStart = 0; rowStart < buttons.Count; rowStart += columns)
		{
			int rowCount = Math.Min(columns, buttons.Count - rowStart);
			int rowWidth = rowCount * size + (rowCount - 1) * gap;
			int startX = (width - rowWidth) / 2;
			int row = rowStart / columns;
			for (int c = 0; c < rowCount; c++)
			{
				Button button = buttons[rowStart + c];
				button.Left = startX + c * (size + gap);
				button.Top = top + row * (size + gap);
				button.Width = size;
				button.Height = size;
				button.Visible = true;
			}
		}
	}
#endif

	public void UpdateHotKeyText()
	{
		GameSettings settings = GnomanEmpire.Instance.Settings;
		for (int i = 0; i < 10 && i < mHotKeyLabels.Count; i++)
		{
			if (mBackButton != null && i == mHotKeyLabels.Count - 1)
			{
				mHotKeyLabels[i].Text = settings.GetFriendlyShortKeyString(KeyboardActions.ActionButton10);
			}
			else
			{
				mHotKeyLabels[i].Text = settings.GetFriendlyShortKeyString((KeyboardActions)(33 + i));
			}
		}
	}
}
