using System;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class GuiManager
{
	private Manager mUIManager;

	private Window mRootControl;

	private bool mMouseOver;

	private MenuStack mMenuStack;

	public Manager Manager => mUIManager;

	public Window Root => mRootControl;

	public bool MouseOver => mMouseOver;

	public MenuStack MenuStack
	{
		get
		{
			return mMenuStack;
		}
		set
		{
			mMenuStack = value;
		}
	}

	public InGameHUD HUD => mMenuStack as InGameHUD;

	public GuiManager()
	{
		GnomanEmpire instance = GnomanEmpire.Instance;
		mUIManager = new Manager(instance, instance.Graphics, "Default");
		mUIManager.SkinDirectory = GamePaths.Content("UI");
		mUIManager.AutoCreateRenderTarget = false;
		mMouseOver = false;
		Initialize();
	}

	public void Initialize()
	{
		mUIManager.Initialize();
		mUIManager.RenderTarget = mUIManager.CreateRenderTarget();
		mUIManager.Input.InputOffset = new InputOffset(0, 0, (float)mUIManager.BackBufferWidth / (float)mUIManager.TargetWidth, (float)mUIManager.BackBufferHeight / (float)mUIManager.TargetHeight);
		mUIManager.ToolTipDelay = 100;
		mUIManager.MenuDelay = 0;
		mRootControl = new Window(mUIManager);
		mRootControl.Init();
		mRootControl.Alpha = 0;
		mRootControl.Width = mUIManager.TargetWidth;
		mRootControl.Height = mUIManager.TargetHeight;
		mRootControl.Shadow = false;
		mRootControl.Left = 0;
		mRootControl.Top = 0;
		mRootControl.CloseButtonVisible = false;
		mRootControl.Resizable = false;
		mRootControl.Movable = false;
		mRootControl.Text = "";
		mRootControl.MouseOver += RootControl_MouseOver;
		mRootControl.MouseOut += RootControl_MouseOut;
		mRootControl.FocusGained += RootControl_FocusGained;
		mRootControl.FocusLost += RootControl_FocusLost;
		mRootControl.BorderVisible = false;
		mRootControl.StayOnBack = true;
		mRootControl.CanFocus = false;
		mRootControl.Passive = true;
		mRootControl.Anchor = Anchors.All;
		mUIManager.Add(mRootControl);
		mRootControl.SendToBack();
		GnomanEmpire.Instance.GraphicsReset += Graphics_DeviceReset;
	}

	public void Clear()
	{
		GnomanEmpire instance = GnomanEmpire.Instance;
		mUIManager = new Manager(instance, instance.Graphics, "Default");
		mUIManager.SkinDirectory = GamePaths.Content("UI");
		mUIManager.AutoCreateRenderTarget = false;
		mMouseOver = false;
	}

	private void Graphics_DeviceReset(object sender, System.EventArgs e)
	{
		if (mUIManager.RenderTarget != null)
		{
			mUIManager.RenderTarget.Dispose();
			mUIManager.RenderTarget = mUIManager.CreateRenderTarget();
			mUIManager.Input.InputOffset = new InputOffset(0, 0, (float)mUIManager.BackBufferWidth / (float)mUIManager.TargetWidth, (float)mUIManager.BackBufferHeight / (float)mUIManager.TargetHeight);
		}
		if (mRootControl != null)
		{
			mRootControl.Height = mUIManager.TargetHeight;
			mRootControl.Width = mUIManager.TargetWidth;
		}
#if ANDROID
		foreach (Control control in mUIManager.Controls)
		{
			control.ResetGraphics();
		}
#endif
	}

	private void RootControl_MouseOver(object sender, MouseEventArgs e)
	{
		mMouseOver = false;
	}

	private void RootControl_MouseOut(object sender, MouseEventArgs e)
	{
		mMouseOver = true;
	}

	private void RootControl_FocusGained(object sender, Game.GUI.Controls.EventArgs e)
	{
	}

	private void RootControl_FocusLost(object sender, Game.GUI.Controls.EventArgs e)
	{
	}

	public void Add(Control control)
	{
#if ANDROID
		if (control is Window window)
		{
			MobileLayout.PrepareWindow(window);
		}
#endif
		mUIManager.Add(control);
	}

	public void Remove(Control control)
	{
		control.Dispose();
		mUIManager.Remove(control);
	}

	public void AddMessage(string msg, ConsoleWindow.Channel channel)
	{
	}

	public void Update(GameTime gameTime)
	{
		if (Perf.Enabled)
		{
			long t = Perf.Now();
			mUIManager.Update(gameTime);
			Perf.sUIManagerUpdate += Perf.Now() - t;
			if (mMenuStack != null)
			{
				long t2 = Perf.Now();
				mMenuStack.Update((float)gameTime.ElapsedGameTime.TotalSeconds);
				Perf.sMenuUpdate += Perf.Now() - t2;
			}
			return;
		}
		mUIManager.Update(gameTime);
		if (mMenuStack != null)
		{
			mMenuStack.Update((float)gameTime.ElapsedGameTime.TotalSeconds);
		}
	}

	public void BeginDraw(GameTime gameTime)
	{
		mUIManager.Draw(gameTime);
	}

	public void EndDraw()
	{
		mUIManager.EndDraw();
	}

	public void CreateMainMenu()
	{
		ClearMenuStack();
		SetMenuStack(new FrontEndMenu());
	}

	public void CreateInGameHUD()
	{
		mRootControl.Passive = false;
		ClearMenuStack();
		SetMenuStack(new InGameHUD());
	}

	private void SetMenuStack(MenuStack menuStack)
	{
		mMenuStack = menuStack;
	}

	private void ClearMenuStack()
	{
		if (mMenuStack != null)
		{
			mMenuStack.Clear();
		}
	}
}
