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
		CreateActiveActions(mFirstActions);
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
	public void Layout()
	{
		if (mActiveButtons == null || mBackground == null)
		{
			return;
		}
		int rows = (mActiveButtons.Count + 4) / 5;
		Width = Math.Min(Manager.TargetWidth, 7 + Math.Min(mActiveButtons.Count, 5) * 39 + 7);
		Height = 11 + Math.Max(1, rows) * 39 + 4;
		mBackground.Width = Width;
		mBackground.Height = Height;
		for (int i = 0; i < mActiveButtons.Count; i++)
		{
			Button button = mActiveButtons[i];
			int row = i / 5;
			int rowCount = Math.Min(5, mActiveButtons.Count - row * 5);
			int rowWidth = rowCount * 39;
			button.Left = (Width - rowWidth) / 2 + i % 5 * 39 + button.Margins.Left;
			button.Top = 11 + row * 39;
			mHotKeyLabels[i].Left = button.Left - 6;
			mHotKeyLabels[i].Top = button.Top - 6;
#if ANDROID
			mHotKeyLabels[i].Visible = false;
#endif
		}
		Left = (Manager.TargetWidth - Width) / 2;
		Top = Manager.TargetHeight - Height - Margins.Bottom;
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
