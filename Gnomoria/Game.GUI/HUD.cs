using System;
using System.Collections.Generic;
using Game.Common;
using Game.GUI.Controls;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Game.GUI;

public class HUD : Panel
{
	private RightClickMenu mRightClickMenu;

	private Panel mTopPanel;

	private List<Button> mTopButtons;

	private ActionPanel mActionPanel;

	private Label mDepthText;

	private List<Label> mStockTrackLabels;

	private Label mYearText;

	private Label mDateText;

	private Label mTimeText;

	private Label mAlarmText;

	private Label mTwilightText;

	private FpsDisplay mFPSDisplay;

	private Button mPauseButton;

	private Button mPlayButton;

	private Button mFastForwardButton;

	private Vector2 mClickPos;

	private NotificationsUI mNotificationUI;

#if ANDROID
	private Label mMobileClock;

	private Label mFoodLabel;

	private Label mDrinkLabel;

	private TrackedItemGroup mFoodGroup;

	private TrackedItemGroup mDrinkGroup;
#endif

	public ActionPanel ActionPanel => mActionPanel;

	public NotificationsUI Notification => mNotificationUI;

#if ANDROID
	/// <summary>Desktop chrome is permanently dormant on Android: MobileUI is the only chrome.</summary>
	public override bool Visible
	{
		get
		{
			return false;
		}
		set
		{
		}
	}
#endif

	public HUD(Manager manager)
		: base(manager)
	{
		Init();
#if ANDROID
		base.Visible = false;
#endif
		Width = Manager.TargetWidth;
		Height = Manager.TargetHeight;
		Color = Color.Transparent;
		Passive = true;
		CanFocus = false;
		mRightClickMenu = new RightClickMenu();
		mActionPanel = new ActionPanel(Manager);
		Add(mActionPanel);
		BuildActionMenu();
		BuildDisplayHUD();
#if ANDROID
		SetupMobileHud();
#endif
		mClickPos = new Vector2(0f, 0f);
		mNotificationUI = new NotificationsUI(Manager);
		Add(mNotificationUI);
#if !ANDROID
		GnomanEmpire.Instance.GuiManager.Add(this);
#endif
		GnomanEmpire.Instance.Graphics.DeviceReset += Graphics_DeviceReset;
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing)
		{
			GnomanEmpire.Instance.Graphics.DeviceReset -= Graphics_DeviceReset;
		}
	}

	private void BuildActionMenu()
	{
		mTopButtons = new List<Button>();
		mTopPanel = new Panel(Manager);
		mTopPanel.Init();
		mTopPanel.Anchor = Anchors.Top;
		mTopPanel.Color = Color.Transparent;
		mTopPanel.Margins = new Margins(4, 10, 4, 4);
		int num = 0;
		Button button = CreateButton("Kingdom", "General overview", OnKingdom);
		button.Left = num;
		num += button.Width + button.Margins.Right;
		mTopPanel.Add(button);
		Button button2 = CreateButton("Stocks", "Stock and stockpile details", OnStock);
		num = (button2.Left = num + button2.Margins.Left);
		num += button2.Width + button2.Margins.Right;
		mTopPanel.Add(button2);
		Button button3 = CreateButton("Population", "View status and assign professions", OnPopulation);
		num = (button3.Left = num + button3.Margins.Left);
		num += button3.Width + button3.Margins.Right;
		mTopPanel.Add(button3);
		Button button4 = CreateButton("Military", "Organize and view squads", OnMilitary);
		num = (button4.Left = num + button4.Margins.Left);
		num += button4.Width + button4.Margins.Right;
		mTopPanel.Add(button4);
		Button button5 = CreateButton("Events", "View events and combat reports", OnEvents);
		num = (button5.Left = num + button5.Margins.Left);
		num += button5.Width + button5.Margins.Right;
		mTopPanel.Add(button5);
		Button button6 = CreateButton("Help", "Read about game topics", OnHelp);
		num = (button6.Left = num + button6.Margins.Left);
		num += button6.Width + button6.Margins.Right;
		mTopPanel.Add(button6);
		mTopPanel.Height = button.Height;
		mTopPanel.Top = mTopPanel.Margins.Top;
		mTopPanel.Width = button6.Left + button6.Width;
		mTopPanel.Left = (Width - mTopPanel.Width) / 2;
		Add(mTopPanel);
	}

	private Button CreateButton(string text, string toolTip, Game.GUI.Controls.EventHandler onClick)
	{
		Button button = new Button(Manager);
		button.Init();
		SkinLayer skinLayer = button.Skin.Layers["Control"];
		button.Text = text;
		button.Width = (int)skinLayer.Text.Font.Resource.MeasureString(button.Text).X + skinLayer.ContentMargins.Horizontal + 1;
		button.ToolTip.Text = toolTip;
		button.Margins = new Margins(4, 4, 4, 4);
		button.Click += onClick;
		mTopButtons.Add(button);
		return button;
	}

	private void BuildDisplayHUD()
	{
		mDepthText = new Label(Manager);
		mDepthText.Init();
		mDepthText.Text = "Depth: " + GnomanEmpire.Instance.Camera.LevelFromSurface();
		mDepthText.Margins = new Margins(4, 4, 4, 0);
		mDepthText.Top = mDepthText.Margins.Top;
		mDepthText.Left = mDepthText.Margins.Left;
		mDepthText.Width = 100;
		mDepthText.Height = 20;
		Add(mDepthText);
		mFPSDisplay = new FpsDisplay(Manager);
		mFPSDisplay.Init();
		mFPSDisplay.Margins = new Margins(4, 0, 4, 0);
		mFPSDisplay.Left = mFPSDisplay.Margins.Left;
		mFPSDisplay.Visible = false;
		mFPSDisplay.Width = 100;
		mFPSDisplay.Height = 20;
		Add(mFPSDisplay);
		BuildStockTrack();
		mDateText = new Label(Manager);
		mDateText.Init();
		mDateText.Margins = new Margins(4, 4, 4, 0);
		mDateText.Anchor = Anchors.Top | Anchors.Right;
		mDateText.Alignment = Alignment.MiddleRight;
		mDateText.Text = GnomanEmpire.Instance.Region.DayOfSeasonString();
		mDateText.Width = 250;
		mDateText.Height = 20;
		mDateText.Top = mDateText.Margins.Top;
		mDateText.Left = Width - mDateText.Width - mDateText.Margins.Right;
		Add(mDateText);
		mYearText = new Label(Manager);
		mYearText.Init();
		mYearText.Margins = new Margins(4, 0, 4, 0);
		mYearText.Anchor = Anchors.Top | Anchors.Right;
		mYearText.Alignment = Alignment.MiddleRight;
		mYearText.Text = GnomanEmpire.Instance.Region.YearString();
		mYearText.Width = 250;
		mYearText.Height = 20;
		mYearText.Top = mDateText.Margins.Top + mDateText.Height + mDateText.Margins.Bottom + mYearText.Margins.Top;
		mYearText.Left = Width - mYearText.Width - mYearText.Margins.Right;
		Add(mYearText);
		mTwilightText = new Label(Manager);
		mTwilightText.Init();
		mTwilightText.Margins = new Margins(4, 0, 4, 0);
		mTwilightText.Anchor = Anchors.Top | Anchors.Right;
		mTwilightText.Alignment = Alignment.MiddleRight;
		if (GnomanEmpire.Instance.Region.IsDayTime())
		{
			mTwilightText.Text = $"Sunset: {GnomanEmpire.Instance.Region.SunsetTime()}";
		}
		else
		{
			mTwilightText.Text = $"Sunrise: {GnomanEmpire.Instance.Region.SunriseTime()}";
		}
		mTwilightText.Width = 250;
		mTwilightText.Height = 20;
		mTwilightText.Top = mYearText.Top + mYearText.Height + mYearText.Margins.Bottom + mTwilightText.Margins.Top;
		mTwilightText.Left = Width - mTwilightText.Width - mTwilightText.Margins.Right;
		Add(mTwilightText);
		mPauseButton = new Button(Manager);
		mPauseButton.Init();
		mPauseButton.Margins = new Margins(4, 8, 4, 4);
		mPauseButton.Top = mTopPanel.Height + mPauseButton.Margins.Top;
		mPauseButton.CanFocus = false;
		mPauseButton.Glyph = new Glyph(Manager.Skin.Images["Icon.TimeControls"].Resource);
		mPauseButton.Glyph.SourceRect = new Rectangle(0, 16, 16, 16);
		mPauseButton.Glyph.SizeMode = SizeMode.Centered;
		mPauseButton.Glyph.Color = new Color(191, 119, 47);
		mPauseButton.Width = 18;
		mPauseButton.Height = 18;
		mPauseButton.Click += delegate
		{
			World world3 = GnomanEmpire.Instance.World;
			world3.Paused.Value = !world3.Paused.Value;
			SetTimeControlColors(mPauseButton);
		};
		mTopPanel.Height += mPauseButton.Height + mPauseButton.Margins.Top;
		mPlayButton = new Button(Manager);
		mPlayButton.Init();
		mPlayButton.Top = mPauseButton.Top;
		mPlayButton.CanFocus = false;
		mPlayButton.Glyph = new Glyph(Manager.Skin.Images["Icon.TimeControls"].Resource);
		mPlayButton.Glyph.SourceRect = new Rectangle(0, 0, 16, 16);
		mPlayButton.Glyph.SizeMode = SizeMode.Centered;
		mPlayButton.Width = 18;
		mPlayButton.Height = 18;
		mPlayButton.Click += delegate
		{
			World world2 = GnomanEmpire.Instance.World;
			world2.Paused.Value = false;
			world2.GameSpeed.Value = 1f;
			SetTimeControlColors(mPlayButton);
		};
		mFastForwardButton = new Button(Manager);
		mFastForwardButton.Init();
		mFastForwardButton.Top = mPlayButton.Top;
		mFastForwardButton.CanFocus = false;
		mFastForwardButton.Glyph = new Glyph(Manager.Skin.Images["Icon.TimeControls"].Resource, new Rectangle(16, 0, 16, 16));
		mFastForwardButton.Glyph.SizeMode = SizeMode.Centered;
		mFastForwardButton.Width = 18;
		mFastForwardButton.Height = 18;
		mFastForwardButton.Click += delegate
		{
			World world = GnomanEmpire.Instance.World;
			if (world.Paused.Value)
			{
				world.Paused.Value = false;
			}
			else
			{
				world.GameSpeed.Value = MathHelper.Clamp(world.GameSpeed.Value * 2f, 2f, GnomanEmpire.Instance.Settings.MaxTimeScale);
			}
			SetTimeControlColors(mFastForwardButton);
		};
		mTopPanel.Add(mPauseButton);
		mTopPanel.Add(mPlayButton);
		mTopPanel.Add(mFastForwardButton);
		mTimeText = new Label(Manager);
		mTimeText.Init();
		mTimeText.Margins = new Margins(4, 8, 4, 4);
		mTimeText.Text = GnomanEmpire.Instance.Region.TimeString();
		mTimeText.Alignment = Alignment.MiddleCenter;
		mTimeText.Width = 125;
		mTimeText.Height = 20;
		mTimeText.Top = mTopPanel.Height + mTimeText.Margins.Top;
		mTopPanel.Add(mTimeText);
		mTopPanel.Height += mTimeText.Height + mTimeText.Margins.Top;
		mTimeText.Left = (mTopPanel.Width - mTimeText.Width) / 2;
		mAlarmText = new Label(Manager);
		mAlarmText.Init();
		mAlarmText.Margins = new Margins(4, 8, 4, 4);
		mAlarmText.Text = "ALARM";
		mAlarmText.TextColor = new Color(255, 64, 0, 255);
		mAlarmText.Alignment = Alignment.MiddleCenter;
		mAlarmText.Width = 125;
		mAlarmText.Height = 20;
		mAlarmText.Top = mTopPanel.Height + mTimeText.Margins.Top;
		mAlarmText.Visible = GnomanEmpire.Instance.Fortress.LockDown;
		mAlarmText.Left = (ClientWidth - mAlarmText.Width) / 2;
		Add(mAlarmText);
		mPlayButton.Left = (mTopPanel.Width - mPlayButton.Width) / 2;
		mPauseButton.Left = mPlayButton.Left - mPlayButton.Margins.Left - mPauseButton.Width - mPauseButton.Margins.Right;
		mFastForwardButton.Left = mPlayButton.Left + mPlayButton.Width + mPlayButton.Margins.Right + mFastForwardButton.Margins.Left;
#if ANDROID
		Layout();
#endif
		GnomanEmpire.Instance.Camera.Level.Changed += OnLevelChanged;
		GnomanEmpire.Instance.World.Paused.Changed += OnPauseChanged;
		GnomanEmpire.Instance.Region.Time.Changed += OnTimeChanged;
		Region region = GnomanEmpire.Instance.Region;
		region.OnDayChange = (DayChangeEventHandler)Delegate.Combine(region.OnDayChange, new DayChangeEventHandler(OnDayChanged));
		Region region2 = GnomanEmpire.Instance.Region;
		region2.OnDayStart = (DayStartEventHandler)Delegate.Combine(region2.OnDayStart, new DayStartEventHandler(OnDayStart));
		Region region3 = GnomanEmpire.Instance.Region;
		region3.OnNightStart = (NightStartEventHandler)Delegate.Combine(region3.OnNightStart, new NightStartEventHandler(OnNightStart));
		GnomanEmpire.Instance.Fortress.LockDown.Changed += OnAlarmChanged;
	}

	private void BuildStockTrack()
	{
		mStockTrackLabels = new List<Label>();
		foreach (TrackedItemGroup trackedItemGroup in GnomanEmpire.Instance.Region.Fortress.StockManager.TrackedItemGroups)
		{
			AddStockTrackLabel(trackedItemGroup, reorder: false);
		}
		ReorderStockTrackLabels();
	}

	public void Update(float dt)
	{
#if ANDROID
		// MobileUI owns all in-game chrome and notifications on Android.
		return;
#endif
		mNotificationUI.Update(dt);
		if (GnomanEmpire.Instance.GuiManager.MouseOver || !GnomanEmpire.Instance.IsActive)
		{
			return;
		}
		InputManager inputManager = GnomanEmpire.Instance.InputManager;
		if (!GnomanEmpire.Instance.Region.TileSelectionManager.HasFocus)
		{
			if (inputManager.IsPressed(MouseButtons.Right))
			{
				mClickPos = inputManager.MousePosition;
			}
			if (inputManager.IsReleased(MouseButtons.Right) && !GnomanEmpire.Instance.IsGameOver() && Math.Abs(mClickPos.X - inputManager.MousePosition.X) < 3f && Math.Abs(mClickPos.Y - inputManager.MousePosition.Y) < 3f)
			{
				mRightClickMenu.Show(inputManager.MousePosition);
			}
#if !ANDROID
			if (inputManager.IsPressed(Keys.Tab))
			{
				if (mTopPanel.Visible)
				{
					mTopPanel.Visible = false;
					mDepthText.Visible = false;
					foreach (Label mStockTrackLabel in mStockTrackLabels)
					{
						mStockTrackLabel.Visible = false;
					}
					mFPSDisplay.Visible = false;
					mDateText.Visible = false;
					mYearText.Visible = false;
					mAlarmText.Visible = false;
					mTwilightText.Visible = false;
					mNotificationUI.Visible = false;
				}
				else
				{
					mTopPanel.Visible = true;
					mDepthText.Visible = true;
					foreach (Label mStockTrackLabel2 in mStockTrackLabels)
					{
						mStockTrackLabel2.Visible = true;
					}
					mFPSDisplay.Visible = false;
					mDateText.Visible = true;
					mYearText.Visible = true;
					mAlarmText.Visible = GnomanEmpire.Instance.Fortress.LockDown;
					mTwilightText.Visible = true;
					mNotificationUI.Visible = true;
				}
			}
#endif
			if (inputManager.IsPressed(Keys.F3))
			{
				mFPSDisplay.Visible = !mFPSDisplay.Visible;
			}
		}
		mActionPanel.UpdateInput(dt);
	}

	public void MoveStockTrackLabelUp(int index)
	{
		if (index > 0 && index < mStockTrackLabels.Count)
		{
			Label item = mStockTrackLabels[index];
			mStockTrackLabels.RemoveAt(index);
			mStockTrackLabels.Insert(index - 1, item);
			ReorderStockTrackLabels();
		}
	}

	public void MoveStockTrackLabelDown(int index)
	{
		if (index >= 0 && index < mStockTrackLabels.Count)
		{
			Label item = mStockTrackLabels[index];
			mStockTrackLabels.RemoveAt(index);
			mStockTrackLabels.Insert(index + 1, item);
			ReorderStockTrackLabels();
		}
	}

	public void AddStockTrackLabel(TrackedItemGroup itemGroup, bool reorder = true)
	{
		Label stockLabel = new Label(Manager);
		stockLabel.Init();
		int itemAmount = itemGroup.ItemCount.Value;
		stockLabel.Text = $"{itemGroup.Name.Value}: {itemAmount}";
		if (itemAmount == 0)
		{
			stockLabel.TextColor = new Color(255, 64, 0, 255);
		}
		else
		{
			stockLabel.TextColor = Color.White;
		}
		stockLabel.Margins = new Margins(4, 0, 4, 0);
		stockLabel.Left = stockLabel.Margins.Left;
		stockLabel.Width = 300;
		stockLabel.Height = 20;
		Add(stockLabel);
		stockLabel.Tag = itemGroup;
		itemGroup.ItemCount.Changed += delegate
		{
			TrackedItemGroup trackedItemGroup2 = stockLabel.Tag as TrackedItemGroup;
			itemAmount = trackedItemGroup2.ItemCount.Value;
			stockLabel.Text = $"{trackedItemGroup2.Name.Value}: {itemAmount}";
			if (itemAmount == 0)
			{
				stockLabel.TextColor = new Color(255, 64, 0, 255);
			}
			else
			{
				stockLabel.TextColor = Color.White;
			}
		};
		itemGroup.Name.Changed += delegate
		{
			TrackedItemGroup trackedItemGroup = stockLabel.Tag as TrackedItemGroup;
			stockLabel.Text = $"{trackedItemGroup.Name.Value}: {trackedItemGroup.ItemCount.Value}";
		};
		mStockTrackLabels.Add(stockLabel);
		ReorderStockTrackLabels();
	}

	public void RemoveStockTrackLabel(int index)
	{
		if (index >= 0 && index < mStockTrackLabels.Count)
		{
			Remove(mStockTrackLabels[index]);
			mStockTrackLabels.RemoveAt(index);
			ReorderStockTrackLabels();
		}
	}

	private void ReorderStockTrackLabels()
	{
		int num = mDepthText.Top + mDepthText.Height + mDepthText.Margins.Bottom;
		foreach (Label mStockTrackLabel in mStockTrackLabels)
		{
			num = (mStockTrackLabel.Top = num + mStockTrackLabel.Margins.Top);
			num += mStockTrackLabel.Height + mStockTrackLabel.Margins.Bottom;
		}
		mFPSDisplay.Top = num;
	}

	private void Graphics_DeviceReset(object sender, System.EventArgs e)
	{
		Width = Manager.TargetWidth;
		Height = Manager.TargetHeight;
#if ANDROID
		Layout();
#else
		mTopPanel.Left = (Width - mTopPanel.Width) / 2;
		mAlarmText.Left = (ClientWidth - mAlarmText.Width) / 2;
		mActionPanel.Left = (Width - mActionPanel.Width) / 2;
		mActionPanel.Top = Height - mActionPanel.Height - mActionPanel.Margins.Bottom;
#endif
	}

#if ANDROID
	private void SetupMobileHud()
	{
		mTopPanel.BackColor = new Color(0, 0, 0, 150);
		mTopPanel.Color = Color.Transparent;
		string[] shortNames = new string[6] { "Kng", "Stk", "Pop", "Mil", "Evt", "Help" };
		for (int i = 0; i < mTopButtons.Count; i++)
		{
			mTopButtons[i].Text = i < shortNames.Length ? shortNames[i] : "?";
			mTopButtons[i].Margins = new Margins(0, 0, 0, 0);
		}
		mDepthText.Visible = false;
		mFPSDisplay.Visible = false;
		mDateText.Visible = false;
		mYearText.Visible = false;
		mTwilightText.Visible = false;
		mTimeText.Visible = false;
		foreach (Label stockTrackLabel in mStockTrackLabels)
		{
			stockTrackLabel.Visible = false;
		}
		mMobileClock = new Label(Manager);
		mMobileClock.Init();
		mMobileClock.Margins = new Margins(0, 0, 0, 0);
		mMobileClock.Alignment = Alignment.MiddleLeft;
		mMobileClock.TextColor = Color.White;
		mMobileClock.Height = 26;
		mTopPanel.Add(mMobileClock);
		mFoodLabel = new Label(Manager);
		mFoodLabel.Init();
		mFoodLabel.Margins = new Margins(0, 0, 0, 0);
		mFoodLabel.Alignment = Alignment.MiddleRight;
		mFoodLabel.TextColor = new Color(190, 255, 170, 255);
		mFoodLabel.ToolTip.Text = "Food";
		mTopPanel.Add(mFoodLabel);
		mDrinkLabel = new Label(Manager);
		mDrinkLabel.Init();
		mDrinkLabel.Margins = new Margins(0, 0, 0, 0);
		mDrinkLabel.Alignment = Alignment.MiddleRight;
		mDrinkLabel.TextColor = new Color(170, 220, 255, 255);
		mDrinkLabel.ToolTip.Text = "Drink";
		mTopPanel.Add(mDrinkLabel);
		foreach (TrackedItemGroup group in GnomanEmpire.Instance.Region.Fortress.StockManager.TrackedItemGroups)
		{
			if (group.Name.Value == "Food" && mFoodGroup == null)
			{
				mFoodGroup = group;
			}
			else if (group.Name.Value == "Drink" && mDrinkGroup == null)
			{
				mDrinkGroup = group;
			}
		}
		if (mFoodGroup != null)
		{
			mFoodGroup.ItemCount.Changed += delegate
			{
				UpdateMobileStock();
			};
			mFoodGroup.Name.Changed += delegate
			{
				UpdateMobileStock();
			};
		}
		if (mDrinkGroup != null)
		{
			mDrinkGroup.ItemCount.Changed += delegate
			{
				UpdateMobileStock();
			};
			mDrinkGroup.Name.Changed += delegate
			{
				UpdateMobileStock();
			};
		}
		UpdateMobileClock();
		UpdateMobileStock();
		Layout();
	}

	private static string ShortDate(string dayOfSeason)
	{
		string[] parts = dayOfSeason.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		if (parts.Length == 0)
		{
			return dayOfSeason;
		}
		string dayText = parts[0];
		string digits = "";
		foreach (char c in dayText)
		{
			if (c >= '0' && c <= '9')
			{
				digits += c;
			}
		}
		if (digits == "")
		{
			digits = dayText;
		}
		string season = parts[parts.Length - 1];
		if (season.Length > 3)
		{
			season = season.Substring(0, 3);
		}
		return digits + " " + season;
	}

	private void UpdateMobileClock()
	{
		if (mMobileClock == null)
		{
			return;
		}
		Region region = GnomanEmpire.Instance.Region;
		string text = ShortDate(region.DayOfSeasonString()) + " " + region.TimeString();
		if (Manager.TargetWidth >= 360)
		{
			string year = region.YearString();
			int split = year.LastIndexOf(' ');
			text = text + " Y" + (split >= 0 ? year.Substring(split + 1) : year);
		}
		mMobileClock.Text = text;
	}

	private void UpdateMobileStock()
	{
		if (mFoodLabel != null)
		{
			int count = mFoodGroup != null ? mFoodGroup.ItemCount.Value : 0;
			mFoodLabel.Text = "F " + count;
			mFoodLabel.TextColor = count == 0 ? new Color(255, 80, 60, 255) : new Color(190, 255, 170, 255);
		}
		if (mDrinkLabel != null)
		{
			int count2 = mDrinkGroup != null ? mDrinkGroup.ItemCount.Value : 0;
			mDrinkLabel.Text = "D " + count2;
			mDrinkLabel.TextColor = count2 == 0 ? new Color(255, 80, 60, 255) : new Color(170, 220, 255, 255);
		}
	}

	public void Layout()
	{
		int width = ClientWidth;
		int height = ClientHeight;
		mTopPanel.Left = 0;
		mTopPanel.Top = 0;
		mTopPanel.Width = width;
		mTopPanel.Height = 70;
		var font = Manager.Skin.Controls["Label"].Layers[0].Text.Font.Resource;
		if (mMobileClock != null)
		{
			int clockWidth = (int)Math.Ceiling(font.MeasureString(mMobileClock.Text).X) + 4;
			int foodWidth = (int)Math.Ceiling(font.MeasureString(mFoodLabel.Text).X) + 4;
			int drinkWidth = (int)Math.Ceiling(font.MeasureString(mDrinkLabel.Text).X) + 4;
			int drinkLeft = width - 4 - drinkWidth;
			int foodLeft = drinkLeft - 4 - foodWidth;
			int buttonSize = 28;
			int buttonGap = 2;
			int controlsWidth = buttonSize * 3 + buttonGap * 2;
			int minLeft = 4 + clockWidth + 4;
			int maxLeft = foodLeft - 4 - controlsWidth;
			int controlsLeft = minLeft + Math.Max(0, (maxLeft - minLeft) / 2);
			if (controlsLeft + controlsWidth > foodLeft - 2)
			{
				controlsLeft = Math.Max(4, foodLeft - 2 - controlsWidth);
				clockWidth = Math.Max(36, controlsLeft - 8);
			}
			mMobileClock.Left = 4;
			mMobileClock.Top = 3;
			mMobileClock.Width = clockWidth;
			mMobileClock.Height = 26;
			mFoodLabel.Left = foodLeft;
			mFoodLabel.Top = 3;
			mFoodLabel.Width = foodWidth;
			mFoodLabel.Height = 26;
			mDrinkLabel.Left = drinkLeft;
			mDrinkLabel.Top = 3;
			mDrinkLabel.Width = drinkWidth;
			mDrinkLabel.Height = 26;
			mPauseButton.Margins = new Margins(0, 0, 0, 0);
			mPlayButton.Margins = new Margins(0, 0, 0, 0);
			mFastForwardButton.Margins = new Margins(0, 0, 0, 0);
			mPauseButton.Width = buttonSize;
			mPauseButton.Height = buttonSize;
			mPlayButton.Width = buttonSize;
			mPlayButton.Height = buttonSize;
			mFastForwardButton.Width = buttonSize;
			mFastForwardButton.Height = buttonSize;
			mPauseButton.Top = 2;
			mPlayButton.Top = 2;
			mFastForwardButton.Top = 2;
			mPauseButton.Left = controlsLeft;
			mPlayButton.Left = controlsLeft + buttonSize + buttonGap;
			mFastForwardButton.Left = controlsLeft + (buttonSize + buttonGap) * 2;
		}
		int count = mTopButtons.Count;
		if (count > 0)
		{
			int gap = 2;
			int buttonWidth = Math.Max(28, (width - 8 - (count - 1) * gap) / count);
			int total = count * buttonWidth + (count - 1) * gap;
			int x = (width - total) / 2;
			for (int i = 0; i < count; i++)
			{
				Button button = mTopButtons[i];
				button.Left = x;
				button.Top = 36;
				button.Width = buttonWidth;
				button.Height = 32;
				button.Margins = new Margins(0, 0, 0, 0);
				x += buttonWidth + gap;
			}
		}
		mAlarmText.Left = (width - mAlarmText.Width) / 2;
		mAlarmText.Top = 72;
		mActionPanel.Layout();
		mActionPanel.Left = (width - mActionPanel.Width) / 2;
		mActionPanel.Top = height - mActionPanel.Height;
		if (mNotificationUI != null)
		{
			mNotificationUI.SetBottomLimit(mActionPanel.Top - 4);
		}
	}
#endif

	public void GameOver()
	{
		mPauseButton.Visible = false;
		mPlayButton.Visible = false;
		mFastForwardButton.Visible = false;
	}

	public void OnAlarmChanged(object e, GamePropertyEventArgs<bool> args)
	{
		mAlarmText.Visible = GnomanEmpire.Instance.Fortress.LockDown;
	}

	public void OnLevelChanged(object e, GamePropertyEventArgs<int> args)
	{
		mDepthText.Text = "Depth: " + GnomanEmpire.Instance.Camera.LevelFromSurface();
	}

	public void OnPauseChanged(object e, GamePropertyEventArgs<bool> args)
	{
#if ANDROID
		UpdateMobileClock();
#endif
		mPauseButton.Glyph.Color = Color.White;
		mPlayButton.Glyph.Color = Color.White;
		mFastForwardButton.Glyph.Color = Color.White;
		World world = GnomanEmpire.Instance.World;
		if ((bool)world.Paused)
		{
			SetTimeControlColors(mPauseButton);
			mTimeText.Text = GnomanEmpire.Instance.Region.TimeString();
		}
		else if ((float)world.GameSpeed == 2f)
		{
			SetTimeControlColors(mFastForwardButton);
		}
		else
		{
			SetTimeControlColors(mPlayButton);
		}
	}

	private void SetTimeControlColors(Button activeButton)
	{
		mPauseButton.Glyph.Color = Color.White;
		mPlayButton.Glyph.Color = Color.White;
		mFastForwardButton.Glyph.Color = Color.White;
		activeButton.Glyph.Color = new Color(191, 119, 47);
	}

	public void OnTimeChanged(object e, GamePropertyEventArgs<float> args)
	{
		mTimeText.Text = GnomanEmpire.Instance.Region.TimeString();
		float num = GnomanEmpire.Instance.World.GameSpeed;
		if (num > 1f)
		{
			mTimeText.Text = $"({num}x) {mTimeText.Text}";
		}
#if ANDROID
		UpdateMobileClock();
#endif
	}

	public void OnDayChanged(object e, System.EventArgs args)
	{
		mDateText.Text = GnomanEmpire.Instance.Region.DayOfSeasonString();
		mYearText.Text = GnomanEmpire.Instance.Region.YearString();
#if ANDROID
		UpdateMobileClock();
#endif
	}

	public void OnDayStart(object e, System.EventArgs args)
	{
		mTwilightText.Text = $"Sunset: {GnomanEmpire.Instance.Region.SunsetTime()}";
	}

	public void OnNightStart(object e, System.EventArgs args)
	{
		mTwilightText.Text = $"Sunrise: {GnomanEmpire.Instance.Region.SunriseTime()}";
	}

	private void OnKingdom(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		InGameHUD hUD = GnomanEmpire.Instance.GuiManager.HUD;
		bool flag = !(hUD.ActiveWindow is KingdomUI);
		hUD.CloseWindow();
		if (flag)
		{
			hUD.ShowWindow(new KingdomUI(Manager));
		}
	}

	private void OnStock(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		InGameHUD hUD = GnomanEmpire.Instance.GuiManager.HUD;
		bool flag = !(hUD.ActiveWindow is StockUI);
		hUD.CloseWindow();
		if (flag)
		{
			hUD.ShowWindow(new StockUI(Manager));
		}
	}

	private void OnPopulation(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		InGameHUD hUD = GnomanEmpire.Instance.GuiManager.HUD;
		bool flag = !(hUD.ActiveWindow is PopulationUI);
		hUD.CloseWindow();
		if (flag)
		{
			hUD.ShowWindow(new PopulationUI(Manager));
		}
	}

	private void OnMilitary(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		InGameHUD hUD = GnomanEmpire.Instance.GuiManager.HUD;
		bool flag = !(hUD.ActiveWindow is MilitaryUI);
		hUD.CloseWindow();
		if (flag)
		{
			hUD.ShowWindow(new MilitaryUI(Manager));
		}
	}

	private void OnEvents(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		InGameHUD hUD = GnomanEmpire.Instance.GuiManager.HUD;
		bool flag = !(hUD.ActiveWindow is NotificationOverviewWindow);
		hUD.CloseWindow();
		if (flag)
		{
			hUD.ShowWindow(new NotificationOverviewWindow(Manager));
		}
	}

	private void OnHelp(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		InGameHUD hUD = GnomanEmpire.Instance.GuiManager.HUD;
		bool flag = !(hUD.ActiveWindow is HelpUI);
		hUD.CloseWindow();
		if (flag)
		{
			hUD.ShowWindow(new HelpUI(Manager));
		}
	}

	public static void OnMine(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.Mine, null, multiselect: true, rotatable: false, groundSelect: false, snapToGround: true);
	}

	public static void OnMineStairsUp(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.MineStairsUp, null, multiselect: false, rotatable: true, groundSelect: false, snapToGround: true);
	}

	public static void OnMineRampUp(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.MineRampUp, null, multiselect: false, rotatable: false, groundSelect: false, snapToGround: true);
	}

	public static void OnDigFloor(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.DigHole, null, multiselect: true, rotatable: false, groundSelect: false, snapToGround: true);
	}

	public static void OnDigRampDown(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.DigRampDown, multiselect: true, rotatable: false, groundSelect: false, snapToGround: true);
	}

	public static void OnDigStairsDown(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.DigStairsDown, multiselect: false, rotatable: true, groundSelect: false, snapToGround: true);
	}

	public static void OnRemoveFloor(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.RemoveFloor, null, multiselect: true, rotatable: false, groundSelect: false, snapToGround: true);
	}

	public static void OnFlatten(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.RemoveRamp, multiselect: true, rotatable: false, groundSelect: true);
	}

	public static void OnFellTree(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.FellTree, multiselect: true, rotatable: false, groundSelect: true);
	}

	public static void OnTakeClipping(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.CutClipping, multiselect: true, rotatable: false, groundSelect: true);
	}

	public static void OnPlantTree(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.PlantTree, multiselect: true, rotatable: false, groundSelect: true);
	}

	public static void OnStockpile(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.CreateStockpile, multiselect: true, rotatable: false, groundSelect: false, snapToGround: true);
	}

	public static void OnFarm(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.CreateFarm, multiselect: true, rotatable: false, groundSelect: false, snapToGround: true);
	}

	public static void OnUndergroundFarm(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.CreateUndergroundFarm, multiselect: true, rotatable: false, groundSelect: false, snapToGround: true);
	}

	public static void OnGrove(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.CreateGrove, multiselect: true, rotatable: false, groundSelect: false, snapToGround: true);
	}

	public static void OnPasture(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.CreatePasture, multiselect: true, rotatable: false, groundSelect: false, snapToGround: true);
	}

	public static void OnBedroom(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.CreatePersonalQuarters, multiselect: true, rotatable: false, groundSelect: false, snapToGround: true);
	}

	public static void OnDormitory(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.CreateDormitory, multiselect: true, rotatable: false, groundSelect: false, snapToGround: true);
	}

	public static void OnDiningRoom(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.CreateDiningRoom, multiselect: true, rotatable: false, groundSelect: false, snapToGround: true);
	}

	public static void OnHospital(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.CreateHospital, multiselect: true, rotatable: false, groundSelect: false, snapToGround: true);
	}

	public static void OnForage(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.Forage, multiselect: true, rotatable: false, groundSelect: true);
	}

	public static void OnAttack(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.AttackOrder, multiselect: false);
	}

	public static void OnSquadStation(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.CreateGuardArea, multiselect: true, rotatable: false, groundSelect: false, snapToGround: true);
	}

	public static void OnPatrolRoute(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.CreatePatrolRoute, multiselect: false, rotatable: false, groundSelect: false, snapToGround: true);
	}

	public static void OnDeconstruct(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.Deconstruct, multiselect: true, rotatable: false, groundSelect: false, snapToGround: true);
	}

	public static void OnRemoveDesignation(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.RemoveDesignation, multiselect: true, rotatable: false, groundSelect: false, snapToGround: true);
	}

	public static void OnCancelJob(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.CancelJob, multiselect: true, rotatable: false, groundSelect: false, snapToGround: true);
	}

	public static void OnClearTile(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.CleanFloor, multiselect: true, rotatable: false, groundSelect: true);
	}

	public static void OnBuild_Wall(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.BuildWall, null, multiselect: true);
	}

	public static void OnReplaceWall(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.ReplaceWall, null, multiselect: true);
	}

	public static void OnFillHole(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.FillHole, null, multiselect: true);
	}

	public static void OnBuild_Floor(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.BuildFloor, null, multiselect: true);
	}

	public static void OnReplaceFloor(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.ReplaceFloor, null, multiselect: true, rotatable: false, groundSelect: false, snapToGround: true);
	}

	public static void OnBuild_StairsUp(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.BuildStairsUp, null, multiselect: false, rotatable: true);
	}

	public static void OnBuild_StairsDown(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.BuildStairsDown, null, multiselect: false, rotatable: true);
	}

	public static void OnBuild_Scaffolding(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.BuildScaffolding, null, multiselect: false);
	}

	public static void OnBuild_InclineUp(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.BuildInclineUp, null, multiselect: false, rotatable: true, groundSelect: true);
	}

	public static void OnBuild_InclineDown(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.BuildInclineDown, null, multiselect: false, rotatable: true);
	}

	public static void OnBuild_RampUp(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.BuildRampUp, null, multiselect: false, rotatable: false, groundSelect: true);
	}

	public static void OnBuild_RampDown(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.BuildRampDown, null, multiselect: false);
	}

	public static void OnBuild_Door(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.BuildDoor, multiselect: false, rotatable: false, groundSelect: true);
	}

	public static void OnBuild_Furniture(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.BuildFurniture, null, multiselect: false, rotatable: false, groundSelect: true);
	}

	public static void OnBuild_Well(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.BuildWell, multiselect: false);
	}

	public static void OnBuild_Containers(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.BuildContainers, null, multiselect: false, rotatable: false, groundSelect: true);
	}

	public static void OnBuild_Workshops(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.BuildWorkshops, null, multiselect: false, rotatable: true, groundSelect: true);
	}

	public static void OnBuild_Mechanisms(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.BuildMechanisms, null, multiselect: false, rotatable: true, groundSelect: true);
	}

	public static void OnHide(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.Hide, multiselect: true, rotatable: false, groundSelect: false, snapToGround: true);
	}

	public static void OnSuspendJob(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.SuspendJob, multiselect: true, rotatable: false, groundSelect: false, snapToGround: true);
	}

	public static void OnResumeJob(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.ResumeJob, multiselect: true, rotatable: false, groundSelect: false, snapToGround: true);
	}
}
