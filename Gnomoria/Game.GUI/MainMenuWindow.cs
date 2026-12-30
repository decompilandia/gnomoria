using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class MainMenuWindow : Panel
{
	private Panel mControlPanel;

	private Container mScrollPanel;

	private Label mVersionLabel;

#if ANDROID
	private Panel mMobileBackdrop;

	private ImageBox mMobileLogo;

	private readonly List<Button> mMobileButtons = new List<Button>();
#endif

	public MainMenuWindow(Manager manager)
		: base(manager)
	{
		Init();
		Width = Manager.TargetWidth;
		Height = Manager.TargetHeight;
		Color = Color.Transparent;
		mControlPanel = new Panel(manager);
		mControlPanel.Width = 800;
		mControlPanel.Height = 0;
		mControlPanel.Color = Color.Transparent;
#if ANDROID
		BuildMobile(manager);
#else
		Add(mControlPanel);
		ImageBox imageBox = new ImageBox(manager);
		imageBox.Init();
		imageBox.Image = Manager.Skin.Images["Logo"].Resource;
		imageBox.SizeMode = SizeMode.Auto;
		imageBox.Left = (mControlPanel.Width - imageBox.Width) / 2;
		imageBox.Top = 0;
		mControlPanel.Add(imageBox);
		mControlPanel.Height += imageBox.Height + 100;
		if (GnomanEmpire.Instance.ShowLoadButton())
		{
			Button button = CreateButton(manager, "Load Game");
			button.Click += OnLoad;
			mControlPanel.Add(button);
		}
		Button button2 = CreateButton(manager, "New Game");
		button2.Click += OnPlay;
		mControlPanel.Add(button2);
		if (GnomanEmpire.Instance.ShowFallenWorldButton())
		{
			Button button3 = CreateButton(manager, "Fallen Kingdoms");
			button3.Click += OnFallenWorld;
			mControlPanel.Add(button3);
		}
		Button button4 = CreateButton(manager, "Options");
		button4.Click += OnOptions;
		mControlPanel.Add(button4);
		Button button6 = CreateButton(manager, "Exit");
		button6.Click += OnExit;
		mControlPanel.Add(button6);
		GnomanEmpire.Instance.GuiManager.Add(this);
		mControlPanel.Height += 200;
		CenterPanel();
#endif
		mVersionLabel = new Label(Manager);
		mVersionLabel.Init();
		mVersionLabel.Alignment = Alignment.MiddleRight;
		Version version = Assembly.GetAssembly(typeof(GnomanEmpire)).GetName().Version;
		StringBuilder stringBuilder = new StringBuilder("v");
		stringBuilder.AppendFormat("{0}.{1}", version.Major, version.Minor);
		if (version.Build > 0 || version.Revision > 0)
		{
			stringBuilder.AppendFormat(".{0}", version.Build);
		}
		if (version.Revision > 0)
		{
			stringBuilder.AppendFormat(".{0}", version.Revision);
		}
		mVersionLabel.Text = stringBuilder.ToString();
		mVersionLabel.Width = 150;
#if ANDROID
		LayoutMobile();
#else
		mVersionLabel.Left = ClientWidth - mVersionLabel.Width - mVersionLabel.Margins.Right;
		mVersionLabel.Top = ClientHeight - mVersionLabel.Height - mVersionLabel.Margins.Bottom;
#endif
		Add(mVersionLabel);
		GnomanEmpire.Instance.Graphics.DeviceReset += Graphics_DeviceReset;
	}

#if ANDROID
	private void BuildMobile(Manager manager)
	{
		mMobileBackdrop = new Panel(manager);
		mMobileBackdrop.Init();
		mMobileBackdrop.Left = 0;
		mMobileBackdrop.Top = 0;
		mMobileBackdrop.Width = Manager.TargetWidth;
		mMobileBackdrop.Height = Manager.TargetHeight;
		mMobileBackdrop.Color = Color.Transparent;
		mMobileBackdrop.BackColor = new Color(0, 0, 0, 120);
		mMobileBackdrop.Passive = true;
		Add(mMobileBackdrop);
		mControlPanel.Init();
		mControlPanel.Left = 0;
		mControlPanel.Top = 0;
		mControlPanel.Width = Manager.TargetWidth;
		mControlPanel.Height = Manager.TargetHeight;
		mControlPanel.Color = Color.Transparent;
		mControlPanel.Passive = true;
		Add(mControlPanel);
		mMobileLogo = new ImageBox(manager);
		mMobileLogo.Init();
		mMobileLogo.Image = Manager.Skin.Images["Logo"].Resource;
		mMobileLogo.SizeMode = SizeMode.Stretched;
		mControlPanel.Add(mMobileLogo);
		if (GnomanEmpire.Instance.ShowLoadButton())
		{
			Button button = CreateMobileButton(manager, "Load Game");
			button.Click += OnLoad;
		}
		Button button2 = CreateMobileButton(manager, "New Game");
		button2.Click += OnPlay;
		if (GnomanEmpire.Instance.ShowFallenWorldButton())
		{
			Button button3 = CreateMobileButton(manager, "Fallen Kingdoms");
			button3.Click += OnFallenWorld;
		}
		Button button4 = CreateMobileButton(manager, "Options");
		button4.Click += OnOptions;
		Button button6 = CreateMobileButton(manager, "Exit");
		button6.Click += OnExit;
		GnomanEmpire.Instance.GuiManager.Add(this);
	}

	private Button CreateMobileButton(Manager manager, string text)
	{
		Button button = new Button(manager);
		button.Init();
		button.Text = text;
		button.Margins = new Margins(0, 0, 0, 0);
		mControlPanel.Add(button);
		mMobileButtons.Add(button);
		return button;
	}

	private void LayoutMobile()
	{
		int width = Manager.TargetWidth;
		int height = Manager.TargetHeight;
		bool portrait = MobileLayout.IsPortrait(Manager);
		if (mMobileBackdrop != null)
		{
			mMobileBackdrop.Width = width;
			mMobileBackdrop.Height = height;
		}
		if (mControlPanel != null)
		{
			mControlPanel.Width = width;
			mControlPanel.Height = height;
		}
		int maxLogoWidth = portrait ? width - 24 : width - 40;
		float maxLogoHeight = portrait ? height * 0.19f : height * 0.28f;
		int logoWidth = (int)Math.Min(maxLogoWidth, maxLogoHeight * 738f / 240f);
		logoWidth = Math.Max(120, logoWidth);
		int logoHeight = (int)Math.Round(logoWidth * 240f / 738f);
		int top = portrait ? 26 : 4;
		if (mMobileLogo != null)
		{
			mMobileLogo.Left = (width - logoWidth) / 2;
			mMobileLogo.Top = top;
			mMobileLogo.Width = logoWidth;
			mMobileLogo.Height = logoHeight;
		}
		int count = mMobileButtons.Count;
		int gap = portrait ? 10 : 4;
		int buttonsTop = top + logoHeight + (portrait ? 24 : 8);
		int versionReserve = (mVersionLabel != null ? mVersionLabel.Height : 26) + 14;
		int available = height - buttonsTop - versionReserve;
		int buttonHeight = count > 0 ? (available - gap * (count - 1)) / count : 36;
		buttonHeight = Math.Max(26, Math.Min(portrait ? 46 : 34, buttonHeight));
		if (count > 0 && buttonHeight * count + gap * (count - 1) > available && gap > 2)
		{
			gap = 2;
		}
		int totalHeight = count * buttonHeight + Math.Max(0, count - 1) * gap;
		int offset = 0;
		if (available > totalHeight && portrait)
		{
			offset = Math.Min((available - totalHeight) / 2, 40);
		}
		int buttonWidth = Math.Min(width - 32, 460);
		int left = (width - buttonWidth) / 2;
		int y = buttonsTop + offset;
		for (int i = 0; i < count; i++)
		{
			Button button = mMobileButtons[i];
			button.Left = left;
			button.Top = y;
			button.Width = buttonWidth;
			button.Height = buttonHeight;
			y += buttonHeight + gap;
		}
		if (mVersionLabel != null)
		{
			mVersionLabel.Left = width - mVersionLabel.Width - mVersionLabel.Margins.Right;
			mVersionLabel.Top = height - mVersionLabel.Height - mVersionLabel.Margins.Bottom;
		}
	}
#endif

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing)
		{
			GnomanEmpire.Instance.Graphics.DeviceReset -= Graphics_DeviceReset;
		}
	}

	private Button CreateButton(Manager manager, string text)
	{
		Button button = new Button(manager);
		button.Init();
		button.Width = 200;
		button.Top = mControlPanel.Height;
		button.Left = (mControlPanel.Width - button.Width) / 2;
		button.Margins = new Margins(0, 2, 0, 2);
		button.Text = text;
		mControlPanel.Height += button.Height + 4;
		return button;
	}

	private void CenterPanel()
	{
#if ANDROID
		LayoutMobile();
#else
		mControlPanel.Left = (Width - mControlPanel.Width) / 2;
		mControlPanel.Top = (Height - mControlPanel.Height) / 2;
#endif
	}

	private void Graphics_DeviceReset(object sender, System.EventArgs e)
	{
		Width = Manager.TargetWidth;
		Height = Manager.TargetHeight;
#if ANDROID
		LayoutMobile();
#else
		mVersionLabel.Left = ClientWidth - mVersionLabel.Width - mVersionLabel.Margins.Right;
		mVersionLabel.Top = ClientHeight - mVersionLabel.Height - mVersionLabel.Margins.Bottom;
		CenterPanel();
#endif
	}

	private void OnPlay(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		GnomanEmpire.Instance.GuiManager.MenuStack.PushWindow(new NewGameWindow(GnomanEmpire.Instance.GuiManager.Manager));
	}

	private void OnLoad(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		GnomanEmpire.Instance.GuiManager.MenuStack.PushWindow(new LoadGameMenu(GnomanEmpire.Instance.GuiManager.Manager));
	}

	private void OnFallenWorld(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		GnomanEmpire.Instance.GuiManager.MenuStack.PushWindow(new LoadGameMenu(GnomanEmpire.Instance.GuiManager.Manager, fallenKingdom: true));
	}

	private void OnHost(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		GnomanEmpire.Instance.GuiManager.MenuStack.PopWindow();
	}

	private void OnJoin(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		GnomanEmpire.Instance.GuiManager.MenuStack.PopWindow();
	}

	private void OnOptions(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		GnomanEmpire.Instance.GuiManager.MenuStack.PushWindow(new OptionsMenu(GnomanEmpire.Instance.GuiManager.Manager));
	}


	private void OnExit(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		GnomanEmpire.Instance.Exit();
	}
}
