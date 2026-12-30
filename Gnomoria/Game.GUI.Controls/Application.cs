using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game.GUI.Controls;

public class Application : Microsoft.Xna.Framework.Game
{
	private GraphicsDeviceManager graphics;

	private Manager manager;

	private SpriteBatch sprite;

	private bool clearBackground = false;

	private Color backgroundColor = Color.Black;

	private Texture2D backgroundImage;

	private Window mainWindow;

	private bool appWindow = false;

	private Point mousePos = Point.Zero;

	private bool systemBorder = true;

	private bool fullScreenBorder = true;

	private bool exitConfirmation = true;

	private bool exit = false;

	private ExitDialog exitDialog = null;

	private bool mouseDown = false;

	public virtual GraphicsDeviceManager Graphics
	{
		get
		{
			return graphics;
		}
		set
		{
			graphics = value;
		}
	}

	public virtual Manager Manager
	{
		get
		{
			return manager;
		}
		set
		{
			manager = value;
		}
	}

	public virtual bool ClearBackground
	{
		get
		{
			return clearBackground;
		}
		set
		{
			clearBackground = value;
		}
	}

	public virtual Color BackgroundColor
	{
		get
		{
			return backgroundColor;
		}
		set
		{
			backgroundColor = value;
		}
	}

	public virtual Texture2D BackgroundImage
	{
		get
		{
			return backgroundImage;
		}
		set
		{
			backgroundImage = value;
		}
	}

	public virtual Window MainWindow => mainWindow;

	public virtual bool SystemBorder
	{
		get
		{
			return systemBorder;
		}
		set
		{
			systemBorder = value;
		}
	}

	public virtual bool FullScreenBorder
	{
		get
		{
			return fullScreenBorder;
		}
		set
		{
			fullScreenBorder = value;
		}
	}

	public virtual bool ExitConfirmation
	{
		get
		{
			return exitConfirmation;
		}
		set
		{
			exitConfirmation = value;
		}
	}

	public Application()
		: this("Default", appWindow: false)
	{
	}

	public Application(string skin)
		: this(skin, appWindow: false)
	{
	}

	public Application(bool appWindow)
		: this("Default", appWindow)
	{
	}

	public Application(string skin, bool appWindow)
	{
		this.appWindow = appWindow;
		graphics = new GraphicsDeviceManager(this);
		graphics.PreferredBackBufferWidth = 1024;
		graphics.PreferredBackBufferHeight = 768;
		graphics.PreferredBackBufferFormat = SurfaceFormat.Color;
		graphics.IsFullScreen = false;
		graphics.PreferMultiSampling = false;
		graphics.SynchronizeWithVerticalRetrace = false;
		graphics.DeviceReset += Graphics_DeviceReset;
		base.IsFixedTimeStep = false;
		base.IsMouseVisible = true;
		manager = new Manager(this, graphics, skin);
		manager.AutoCreateRenderTarget = false;
		manager.TargetFrames = 60;
		manager.WindowClosing += Manager_WindowClosing;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			if (manager != null)
			{
				manager.Dispose();
			}
			if (sprite != null)
			{
				sprite.Dispose();
			}
		}
		base.Dispose(disposing);
	}

	protected override void Initialize()
	{
		base.Initialize();
		manager.Initialize();
		Manager.RenderTarget = CreateRenderTarget();
		Manager.Input.InputOffset = new InputOffset(0, 0, (float)Manager.BackBufferWidth / (float)Manager.TargetWidth, (float)Manager.BackBufferHeight / (float)Manager.TargetHeight);
		sprite = new SpriteBatch(base.GraphicsDevice);
		if (appWindow)
		{
			mainWindow = CreateMainWindow();
		}
		InitMainWindow();
	}

	protected override void Update(GameTime gameTime)
	{
		base.Update(gameTime);
		manager.Update(gameTime);
	}

	protected override void Draw(GameTime gameTime)
	{
		manager.BeginDraw(gameTime);
		if (clearBackground)
		{
			base.GraphicsDevice.Clear(backgroundColor);
		}
		if (backgroundImage != null && mainWindow == null)
		{
			int targetWidth = manager.TargetWidth;
			int targetHeight = manager.TargetHeight;
			sprite.Begin();
			sprite.Draw(backgroundImage, new Rectangle(0, 0, targetWidth, targetHeight), Color.White);
			sprite.End();
		}
		base.Draw(gameTime);
		DrawScene(gameTime);
		manager.EndDraw(new Rectangle(0, 0, Manager.BackBufferWidth, Manager.BackBufferHeight));
	}

	protected virtual Window CreateMainWindow()
	{
		return new Window(manager);
	}

	protected virtual void InitMainWindow()
	{
		if (mainWindow != null)
		{
			if (!mainWindow.Initialized)
			{
				mainWindow.Init();
			}
			mainWindow.Alpha = byte.MaxValue;
			mainWindow.Width = manager.TargetWidth;
			mainWindow.Height = manager.TargetHeight;
			mainWindow.Shadow = false;
			mainWindow.Left = 0;
			mainWindow.Top = 0;
			mainWindow.CloseButtonVisible = true;
			mainWindow.Resizable = false;
			mainWindow.Movable = false;
			mainWindow.Text = base.Window.Title;
			mainWindow.Closing += MainWindow_Closing;
			mainWindow.ClientArea.Draw += MainWindow_Draw;
			Window window = mainWindow;
			bool borderVisible = (mainWindow.CaptionVisible = (!systemBorder && !Graphics.IsFullScreen) || (Graphics.IsFullScreen && fullScreenBorder));
			window.BorderVisible = borderVisible;
			mainWindow.StayOnBack = true;
			manager.Add(mainWindow);
			mainWindow.SendToBack();
		}
	}

	private void MainWindow_Draw(object sender, DrawEventArgs e)
	{
		if (backgroundImage != null && mainWindow != null)
		{
			e.Renderer.Draw(backgroundImage, e.Rectangle, Color.White);
		}
	}

	public new virtual void Exit()
	{
		exit = true;
		base.Exit();
	}

	private void Manager_WindowClosing(object sender, WindowClosingEventArgs e)
	{
		e.Cancel = !exit && exitConfirmation;
		if (!exit && exitConfirmation && exitDialog == null)
		{
			exitDialog = new ExitDialog(Manager);
			exitDialog.Init();
			exitDialog.Closed += closeDialog_Closed;
			exitDialog.ShowModal();
			Manager.Add(exitDialog);
		}
		else if (!exitConfirmation)
		{
			Exit();
		}
	}

	private void closeDialog_Closed(object sender, WindowClosedEventArgs e)
	{
		if ((sender as Dialog).ModalResult == ModalResult.Yes)
		{
			Exit();
			return;
		}
		exit = false;
		exitDialog.Closed -= closeDialog_Closed;
		exitDialog.Dispose();
		exitDialog = null;
		if (mainWindow != null)
		{
			mainWindow.Focused = true;
		}
	}

	private void MainWindow_Closing(object sender, WindowClosingEventArgs e)
	{
		e.Cancel = true;
		Manager_WindowClosing(sender, e);
	}

	private void Graphics_DeviceReset(object sender, System.EventArgs e)
	{
		if (Manager.RenderTarget != null)
		{
			Manager.RenderTarget.Dispose();
			Manager.RenderTarget = CreateRenderTarget();
			Manager.Input.InputOffset = new InputOffset(0, 0, (float)Manager.BackBufferWidth / (float)Manager.TargetWidth, (float)Manager.BackBufferHeight / (float)Manager.TargetHeight);
		}
		if (mainWindow != null)
		{
			mainWindow.Height = Manager.TargetHeight;
			mainWindow.Width = Manager.TargetWidth;
			Window window = mainWindow;
			bool borderVisible = (mainWindow.CaptionVisible = (!systemBorder && !Graphics.IsFullScreen) || (Graphics.IsFullScreen && fullScreenBorder));
			window.BorderVisible = borderVisible;
		}
	}

	protected virtual RenderTarget2D CreateRenderTarget()
	{
		return manager.CreateRenderTarget();
	}

	protected virtual void DrawScene(GameTime gameTime)
	{
	}

	public new void Run()
	{
		base.Run();
	}
}
