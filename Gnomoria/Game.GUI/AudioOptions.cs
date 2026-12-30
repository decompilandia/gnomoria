using Game.GUI.Controls;

namespace Game.GUI;

public class AudioOptions : TabbedWindowPanel
{
	public AudioOptions(Manager manager)
		: base(manager)
	{
	}

	public override void SetupPanel()
	{
		GameSettings settings = GnomanEmpire.Instance.Settings;
		Label label = new Label(Manager);
		label.Init();
		label.Margins = new Margins(4, 4, 4, 0);
		label.Top = label.Margins.Top;
		label.Left = label.Margins.Left;
		label.Text = "Music Volume:";
		label.Width = 150;
		Add(label);
		Label musicLevelLabel = new Label(Manager);
		musicLevelLabel.Init();
		musicLevelLabel.Top = label.Top;
		musicLevelLabel.Left = label.Left + label.Width + label.Margins.Right + musicLevelLabel.Margins.Left;
		musicLevelLabel.Text = $"{(int)(GnomanEmpire.Instance.AudioManager.MusicVolume * 100f)}%";
		Add(musicLevelLabel);
		TrackBar musicSlider = new TrackBar(Manager);
		musicSlider.Init();
		musicSlider.Margins = new Margins(4, 0, 4, 4);
		musicSlider.Top = label.Top + label.Height + label.Margins.Bottom + musicSlider.Margins.Top;
		musicSlider.Width = 200;
		musicSlider.Value = (int)(GnomanEmpire.Instance.AudioManager.MusicVolume * 100f);
		musicSlider.ValueChanged += delegate
		{
			musicLevelLabel.Text = $"{musicSlider.Value}%";
			settings.MusicVolume = (float)musicSlider.Value / 100f;
			settings.ApplyAudioChanges();
		};
		Add(musicSlider);
		Label label2 = new Label(Manager);
		label2.Init();
		label2.Margins = new Margins(4, 4, 4, 0);
		label2.Top = musicSlider.Top + musicSlider.Height + musicSlider.Margins.Top + label2.Margins.Top + 10;
		label2.Left = label2.Margins.Left;
		label2.Text = "Effects Volume:";
		label2.Width = 150;
		Add(label2);
		Label sfxLevelLabel = new Label(Manager);
		sfxLevelLabel.Init();
		sfxLevelLabel.Top = label2.Top;
		sfxLevelLabel.Left = label2.Left + label2.Width + label2.Margins.Right + sfxLevelLabel.Margins.Left;
		sfxLevelLabel.Text = $"{(int)(GnomanEmpire.Instance.AudioManager.SFXVolume * 100f)}%";
		Add(sfxLevelLabel);
		TrackBar sfxSlider = new TrackBar(Manager);
		sfxSlider.Init();
		sfxSlider.Margins = new Margins(4, 0, 4, 4);
		sfxSlider.Top = label2.Top + label2.Height + label2.Margins.Bottom + sfxSlider.Margins.Top;
		sfxSlider.Width = 200;
		sfxSlider.Value = (int)(GnomanEmpire.Instance.AudioManager.SFXVolume * 100f);
		sfxSlider.ValueChanged += delegate
		{
			sfxLevelLabel.Text = $"{sfxSlider.Value}%";
			settings.SFXVolume = (float)sfxSlider.Value / 100f;
			settings.ApplyAudioChanges();
		};
		Add(sfxSlider);
		Label label3 = new Label(Manager);
		label3.Init();
		label3.Margins = new Margins(4, 4, 4, 0);
		label3.Top = sfxSlider.Top + sfxSlider.Height + sfxSlider.Margins.Top + label3.Margins.Top + 10;
		label3.Left = label2.Margins.Left;
		label3.Text = "Music Style:";
		label3.Width = 150;
		Add(label3);
		ComboBox styleBox = new ComboBox(Manager);
		styleBox.Init();
		styleBox.Margins = new Margins(4, 4, 4, 0);
		styleBox.Top = label3.Top;
		styleBox.Left = label3.Left + label3.Width + label3.Margins.Right + styleBox.Margins.Left;
		styleBox.Width = 200;
		styleBox.Items.Add("Classic");
		styleBox.Items.Add("Orchestral");
		styleBox.ItemIndex = (int)GnomanEmpire.Instance.AudioManager.MusicStyle;
		styleBox.ItemIndexChanged += delegate
		{
			if (styleBox.ItemIndex != -1)
			{
				settings.MusicStyle = (uint)styleBox.ItemIndex;
				settings.ApplyAudioChanges();
			}
		};
		Add(styleBox);
		Button button = new Button(Manager);
		button.Init();
		button.Margins = new Margins(4, 4, 4, 4);
		button.Anchor = Anchors.Left | Anchors.Bottom;
		button.Text = "Back";
		button.Left = button.Margins.Left;
		button.Top = Height - ClientMargins.Vertical - button.Height - button.Margins.Bottom;
		button.Click += OnBack;
		Add(button);
#if ANDROID
		MobileLayout.StackSettings(this, hideBack: true);
#endif
	}

	private void OnBack(object sender, EventArgs eventArgs)
	{
		GnomanEmpire.Instance.GuiManager.MenuStack.PopWindow();
	}
}
