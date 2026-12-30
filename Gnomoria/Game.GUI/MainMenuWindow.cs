using System;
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
		mScrollPanel = new Container(manager);
		mScrollPanel.Init();
		mScrollPanel.AutoScroll = true;
		mScrollPanel.VerticalScrollBarShow = true;
		mScrollPanel.Color = Color.Transparent;
		mScrollPanel.Add(mControlPanel);
		Add(mScrollPanel);
#else
		Add(mControlPanel);
#endif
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
		mVersionLabel.Left = ClientWidth - mVersionLabel.Width - mVersionLabel.Margins.Right;
		mVersionLabel.Top = ClientHeight - mVersionLabel.Height - mVersionLabel.Margins.Bottom;
		Add(mVersionLabel);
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
		mScrollPanel.Width = Math.Min(mControlPanel.Width, ClientWidth);
		mScrollPanel.Height = Math.Min(mControlPanel.Height, ClientHeight);
		mScrollPanel.Left = (ClientWidth - mScrollPanel.Width) / 2;
		mScrollPanel.Top = (ClientHeight - mScrollPanel.Height) / 2;
#else
		mControlPanel.Left = (Width - mControlPanel.Width) / 2;
		mControlPanel.Top = (Height - mControlPanel.Height) / 2;
#endif
	}

	private void Graphics_DeviceReset(object sender, System.EventArgs e)
	{
		Width = Manager.TargetWidth;
		Height = Manager.TargetHeight;
		mVersionLabel.Left = ClientWidth - mVersionLabel.Width - mVersionLabel.Margins.Right;
		mVersionLabel.Top = ClientHeight - mVersionLabel.Height - mVersionLabel.Margins.Bottom;
		CenterPanel();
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
