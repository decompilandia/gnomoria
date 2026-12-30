using System;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Game.GUI;

public class PreviewGameWindow : Panel
{
	private CreateWorldOptions mWorldOptions;

#if ANDROID
	private Label mMobileLabel;

	private Button mMobileBackButton;
#endif

	public PreviewGameWindow(Manager manager, CreateWorldOptions worldOptions)
		: base(manager)
	{
		Init();
		Width = Manager.ScreenWidth;
		Height = Manager.ScreenHeight;
		Color = Color.Transparent;
		Label label = new Label(Manager);
#if ANDROID
		label.Init();
#endif
		label.Left = label.Margins.Left;
		label.Top = ClientHeight - ClientMargins.Bottom - label.Height - label.Margins.Bottom;
		label.Text = "Press Escape to exit preview";
		label.Width = 400;
		Add(label);
#if ANDROID
		mMobileLabel = label;
		mMobileBackButton = new Button(Manager);
		mMobileBackButton.Init();
		mMobileBackButton.Text = "Back";
		mMobileBackButton.Click += delegate
		{
			GnomanEmpire.Instance.GuiManager.MenuStack.PopWindow();
		};
		Add(mMobileBackButton);
#endif
		mWorldOptions = worldOptions;
		GnomanEmpire.Instance.GuiManager.Add(this);
		GnomanEmpire.Instance.Graphics.DeviceReset += Graphics_DeviceReset;
#if ANDROID
		LayoutMobile();
#endif
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing)
		{
			GnomanEmpire.Instance.Graphics.DeviceReset -= Graphics_DeviceReset;
		}
	}

	protected internal override void Update(GameTime gameTime)
	{
		base.Update(gameTime);
		if (GnomanEmpire.Instance.InputManager.IsDown(Keys.Escape))
		{
			GnomanEmpire.Instance.GuiManager.MenuStack.PopWindow();
		}
	}

	private void Graphics_DeviceReset(object sender, System.EventArgs e)
	{
		Width = Manager.ScreenWidth;
		Height = Manager.ScreenHeight;
#if ANDROID
		LayoutMobile();
#endif
	}

#if ANDROID
	private void LayoutMobile()
	{
		Width = Manager.TargetWidth;
		Height = Manager.TargetHeight;
		int buttonWidth = Math.Min(200, Math.Max(80, Manager.TargetWidth - 24));
		int buttonHeight = 40;
		int bottom = Manager.TargetHeight - 10;
		if (mMobileBackButton != null)
		{
			mMobileBackButton.Anchor = Anchors.Top | Anchors.Left;
			mMobileBackButton.Width = buttonWidth;
			mMobileBackButton.Height = buttonHeight;
			mMobileBackButton.Left = (Manager.TargetWidth - buttonWidth) / 2;
			mMobileBackButton.Top = bottom - buttonHeight;
		}
		if (mMobileLabel != null)
		{
			mMobileLabel.Anchor = Anchors.Top | Anchors.Left;
			mMobileLabel.Width = Math.Max(80, Manager.TargetWidth - 16);
			mMobileLabel.Left = 8;
			mMobileLabel.Height = 26;
			mMobileLabel.Top = bottom - buttonHeight - 8 - mMobileLabel.Height;
			mMobileLabel.Alignment = Alignment.MiddleCenter;
			mMobileLabel.Text = "Preview - tap Back to exit";
		}
	}
#endif
}
