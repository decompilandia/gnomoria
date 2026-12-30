using System;
using System.Collections.Generic;
using Game.GUI.Controls;
using Microsoft.Xna.Framework.Graphics;

namespace Game.GUI;

public class DisplayOptions : TabbedWindowPanel
{
	public const int MinimumScreenWidth = 800;

	public const int MinimumScreenHeight = 600;

	public DisplayOptions(Manager manager)
		: base(manager)
	{
	}

	public override void SetupPanel()
	{
		GameSettings settings = GnomanEmpire.Instance.Settings;
		List<Tuple<int, int>> supportedResolutions = new List<Tuple<int, int>>();
		foreach (DisplayMode supportedDisplayMode in GraphicsAdapter.DefaultAdapter.SupportedDisplayModes)
		{
			if (supportedDisplayMode.Width >= 800 && supportedDisplayMode.Height >= 600)
			{
				Tuple<int, int> item = new Tuple<int, int>(supportedDisplayMode.Width, supportedDisplayMode.Height);
				if (!supportedResolutions.Contains(item))
				{
					supportedResolutions.Add(item);
				}
			}
		}
		int num = 20;
		Label label = new Label(Manager);
		label.Init();
		label.Top = label.Margins.Top;
		label.Left = label.Margins.Left;
		label.Width = 300;
		label.Text = "Display:";
		Add(label);
		ComboBox fullScreen = new ComboBox(Manager);
		fullScreen.Init();
		fullScreen.ReadOnly = true;
		fullScreen.Width = 300;
		fullScreen.Left = fullScreen.Margins.Left;
		fullScreen.Top = label.Top + label.Height;
		fullScreen.Items.Add("Windowed");
		fullScreen.Items.Add("Full Screen");
		Add(fullScreen);
		Label label2 = new Label(Manager);
		label2.Init();
		label2.Width = 300;
		label2.Left = label2.Margins.Left;
		label2.Text = "Resolution:";
		label2.Top = fullScreen.Top + fullScreen.Height + num;
		Add(label2);
		ComboBox resolutionBox = new ComboBox(Manager);
		resolutionBox.Init();
		resolutionBox.ReadOnly = true;
		resolutionBox.Width = 300;
		resolutionBox.Left = resolutionBox.Margins.Left;
		resolutionBox.Top = label2.Top + label2.Height;
		foreach (Tuple<int, int> item2 in supportedResolutions)
		{
			resolutionBox.Items.Add($"{item2.Item1} x {item2.Item2}");
			if (item2.Item1 == settings.ScreenWidth && item2.Item2 == settings.ScreenHeight)
			{
				resolutionBox.ItemIndex = resolutionBox.Items.Count - 1;
			}
		}
		bool flag = resolutionBox.ItemIndex == -1;
		resolutionBox.Enabled = !flag;
		Add(resolutionBox);
		CheckBox customResolution = new CheckBox(Manager);
		customResolution.Init();
		customResolution.Width = 100;
		customResolution.Left = customResolution.Margins.Left;
		customResolution.Checked = flag;
		customResolution.Text = "Custom:";
		customResolution.Top = resolutionBox.Top + resolutionBox.Height + num;
		Add(customResolution);
		TextBox widthBox = new TextBox(Manager);
		widthBox.Init();
		widthBox.Width = 50;
		widthBox.Left = customResolution.Left + customResolution.Width;
		widthBox.Top = customResolution.Top - 3;
		if (customResolution.Checked)
		{
			widthBox.Text = settings.ScreenWidth.ToString();
		}
		else
		{
			widthBox.Enabled = false;
		}
		Add(widthBox);
		Label label3 = new Label(Manager);
		label3.Init();
		label3.Width = 10;
		label3.Text = "X";
		label3.Left = widthBox.Left + widthBox.Width;
		label3.Top = customResolution.Top;
		Add(label3);
		TextBox heightBox = new TextBox(Manager);
		heightBox.Init();
		heightBox.Width = 50;
		heightBox.Left = label3.Left + label3.Width;
		heightBox.Top = widthBox.Top;
		if (customResolution.Checked)
		{
			heightBox.Text = settings.ScreenHeight.ToString();
		}
		else
		{
			heightBox.Enabled = false;
		}
		Add(heightBox);
		customResolution.CheckedChanged += delegate
		{
			resolutionBox.Enabled = !customResolution.Checked;
			widthBox.Enabled = customResolution.Checked;
			heightBox.Enabled = customResolution.Checked;
		};
		fullScreen.ItemIndexChanged += delegate
		{
			switch (fullScreen.ItemIndex)
			{
			case 0:
			case 1:
				customResolution.Enabled = true;
				resolutionBox.Enabled = !customResolution.Checked;
				widthBox.Enabled = customResolution.Checked;
				heightBox.Enabled = customResolution.Checked;
				break;
			case 2:
				customResolution.Enabled = false;
				resolutionBox.Enabled = false;
				widthBox.Enabled = false;
				heightBox.Enabled = false;
				break;
			}
		};
		fullScreen.ItemIndex = (int)settings.FullScreen;
		CheckBox vsync = new CheckBox(Manager);
		vsync.Init();
		vsync.Width = 200;
		vsync.Checked = settings.VSync;
		vsync.Text = "Vertical Sync";
		vsync.Top = customResolution.Top + customResolution.Height + num;
		vsync.Left = vsync.Margins.Left;
		Add(vsync);
		Button button = new Button(Manager);
		button.Init();
		button.Margins = new Margins(4, 4, 4, 4);
		button.Text = "Back";
		button.Left = button.Margins.Left;
		button.Top = vsync.Top + vsync.Height + num;
		button.Click += OnBack;
		Add(button);
		Button button2 = new Button(Manager);
		button2.Init();
		button2.Margins = new Margins(4, 4, 4, 4);
		button2.Text = "Apply";
		button2.Top = button.Top;
		button2.Left = button.Left + button.Width + button.Margins.Right + button2.Margins.Left;
		button2.Click += delegate
		{
			if (customResolution.Checked)
			{
				if (int.TryParse(widthBox.Text, out var result) && result >= 800)
				{
					settings.ScreenWidth = result;
				}
				if (int.TryParse(heightBox.Text, out var result2) && result2 >= 600)
				{
					settings.ScreenHeight = result2;
				}
			}
			else if (resolutionBox.ItemIndex >= 0 && resolutionBox.ItemIndex < supportedResolutions.Count)
			{
				Tuple<int, int> tuple = supportedResolutions[resolutionBox.ItemIndex];
				settings.ScreenWidth = tuple.Item1;
				settings.ScreenHeight = tuple.Item2;
			}
			settings.FullScreen = (GameSettings.FullScreenMode)fullScreen.ItemIndex;
			settings.VSync = vsync.Checked;
			settings.ApplyDisplayChanges();
			GnomanEmpire.Instance.Camera.Update(1000f);
		};
		Add(button2);
#if ANDROID
		MobileLayout.StackSettings(this, hideBack: true);
#endif
	}

	private void OnBack(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		GnomanEmpire.Instance.GuiManager.MenuStack.PopWindow();
	}
}
