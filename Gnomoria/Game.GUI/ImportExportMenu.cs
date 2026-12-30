using System;
using System.Threading.Tasks;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class ImportExportMenu : Panel
{
	private Panel mButtonPanel;

	private SavingMenu mSavingMenu;

	private Task mTask;

	private bool mExitToMainMenu;

	public bool IsSaving => mSavingMenu != null;

	public ImportExportMenu(Manager manager)
		: base(manager)
	{
		Init();
		Width = Manager.ScreenWidth;
		Height = Manager.ScreenHeight;
		Anchor = Anchors.All;
		Color = Color.Transparent;
		mSavingMenu = null;
		mTask = null;
		mExitToMainMenu = true;
		GnomanEmpire.Instance.World.Paused.Value = true;
		mButtonPanel = new Panel(Manager);
		mButtonPanel.Init();
		mButtonPanel.Anchor = Anchors.None;
		mButtonPanel.Color = Color.Transparent;
		mButtonPanel.Passive = true;
		mButtonPanel.CanFocus = false;
		Add(mButtonPanel);
		Button button = new Button(Manager);
		button.Init();
		button.Width = 200;
		button.Text = "Professions";
		Game.GUI.Controls.EventHandler value = delegate
		{
			GnomanEmpire.Instance.GuiManager.MenuStack.PushWindow(new ImportExportProfessionDialog(Manager));
		};
		button.Click += value;
		mButtonPanel.Add(button);
		Button button2 = new Button(Manager);
		button2.Init();
		button2.Width = 200;
		button2.Top = button.Top + button.Height + button.Margins.Bottom + button2.Margins.Top;
		button2.Text = "Military";
		button2.Click += delegate
		{
			GnomanEmpire.Instance.GuiManager.MenuStack.PushWindow(new ImportExportMilitaryDialog(Manager));
		};
		mButtonPanel.Add(button2);
		Button button3 = new Button(Manager);
		button3.Init();
		button3.Width = 200;
		button3.Top = button2.Top + button2.Height + button2.Margins.Bottom + button3.Margins.Top;
		button3.Text = "Back";
		button3.Click += delegate
		{
			GnomanEmpire.Instance.GuiManager.MenuStack.PopWindow();
		};
		mButtonPanel.Add(button3);
		mButtonPanel.Width = 200;
		mButtonPanel.Height = button3.Top + button3.Height;
#if ANDROID
		MobileLayout.StackButtons(mButtonPanel, Math.Min(Manager.TargetWidth - 32, 260), 40, 8);
#endif
		Center();
		GnomanEmpire.Instance.GuiManager.Add(this);
		GnomanEmpire.Instance.Graphics.DeviceReset += Graphics_DeviceReset;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			GnomanEmpire.Instance.Graphics.DeviceReset -= Graphics_DeviceReset;
		}
		mSavingMenu = null;
		base.Dispose(disposing);
	}

	private void Center()
	{
		Width = Manager.ScreenWidth;
		Height = Manager.ScreenHeight;
		mButtonPanel.Left = (Width - mButtonPanel.Width) / 2;
		mButtonPanel.Top = (Height - mButtonPanel.Height) / 2;
	}

	private void Graphics_DeviceReset(object sender, System.EventArgs e)
	{
		Center();
	}

	protected internal override void Update(GameTime gameTime)
	{
		base.Update(gameTime);
		if (mTask != null && mTask.IsCompleted)
		{
			GnomanEmpire.Instance.GuiManager.HUD.PopWindow();
			mSavingMenu = null;
			mTask = null;
			if (mExitToMainMenu)
			{
				GnomanEmpire.Instance.MoveToMainMenu();
			}
			mExitToMainMenu = true;
		}
	}
}
