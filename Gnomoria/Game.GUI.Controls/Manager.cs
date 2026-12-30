using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SDL2;

namespace Game.GUI.Controls;

public class Manager : DrawableGameComponent
{
	private struct ControlStates
	{
		public Control[] Buttons;

		public int Click;

		public Control Over;
	}

	internal const string _DefaultSkin = "Default";

	internal const string _SkinExtension = ".skin";

	internal const int _MenuDelay = 500;

	internal const int _ToolTipDelay = 500;

	internal const int _DoubleClickTime = 500;

	internal const int _TextureResizeIncrement = 32;

	internal const RenderTargetUsage _RenderTargetUsage = RenderTargetUsage.DiscardContents;

	internal Version _SkinVersion = new Version(0, 7);

	internal Version _LayoutVersion = new Version(0, 7);

	internal static readonly string _SkinDirectory = "." + Path.DirectorySeparatorChar + "Content" + Path.DirectorySeparatorChar + "Skins" + Path.DirectorySeparatorChar;

	internal static readonly string _LayoutDirectory = "." + Path.DirectorySeparatorChar + "Content" + Path.DirectorySeparatorChar + "Layout" + Path.DirectorySeparatorChar;

	private Cursor cursor = null;

	private bool deviceReset = false;

	private RenderTarget2D renderTarget = null;

	private int targetFrames = 60;

	private long drawTime = 0L;

	private long updateTime = 0L;

	private GraphicsDeviceManager graphics = null;

	private ArchiveManager content = null;

	private Renderer renderer = null;

	private InputSystem input = null;

	private bool inputEnabled = true;

	private List<Component> components = null;

	private ControlsList controls = null;

	private ControlsList orderList = null;

	private Skin skin = null;

	private string skinName = "Default";

	private string layoutDirectory = _LayoutDirectory;

	private string skinDirectory = _SkinDirectory;

	private string skinExtension = ".skin";

	private Control focusedControl = null;

	private ModalContainer modalWindow = null;

	private float globalDepth = 0f;

	private int toolTipDelay = 500;

	private bool toolTipsEnabled = true;

	private int menuDelay = 500;

	private int doubleClickTime = 500;

	private int textureResizeIncrement = 32;

	private bool logUnhandledExceptions = true;

	private ControlStates states = default(ControlStates);

	private KeyboardLayout keyboardLayout = null;

	private List<KeyboardLayout> keyboardLayouts = new List<KeyboardLayout>();

	private bool disposing = false;

	private bool useGuide = false;

	private bool autoUnfocus = true;

	private bool autoCreateRenderTarget = true;

	public virtual bool Disposing => disposing;

	public virtual Cursor Cursor
	{
		get
		{
			return cursor;
		}
		set
		{
			cursor = value;
			SetCursor(cursor);
		}
	}

	public new virtual Microsoft.Xna.Framework.Game Game => base.Game;

	public new virtual GraphicsDevice GraphicsDevice => base.GraphicsDevice;

	public virtual GraphicsDeviceManager Graphics => graphics;

	public virtual Renderer Renderer => renderer;

	public virtual ArchiveManager Content => content;

	public virtual InputSystem Input => input;

	public virtual IEnumerable<Component> Components => components;

	public virtual IEnumerable<Control> Controls => controls;

	public virtual float GlobalDepth
	{
		get
		{
			return globalDepth;
		}
		set
		{
			globalDepth = value;
		}
	}

	public virtual int ToolTipDelay
	{
		get
		{
			return toolTipDelay;
		}
		set
		{
			toolTipDelay = value;
		}
	}

	public virtual int MenuDelay
	{
		get
		{
			return menuDelay;
		}
		set
		{
			menuDelay = value;
		}
	}

	public virtual int DoubleClickTime
	{
		get
		{
			return doubleClickTime;
		}
		set
		{
			doubleClickTime = value;
		}
	}

	public virtual int TextureResizeIncrement
	{
		get
		{
			return textureResizeIncrement;
		}
		set
		{
			textureResizeIncrement = value;
		}
	}

	public virtual bool ToolTipsEnabled
	{
		get
		{
			return toolTipsEnabled;
		}
		set
		{
			toolTipsEnabled = value;
		}
	}

	public virtual bool LogUnhandledExceptions
	{
		get
		{
			return logUnhandledExceptions;
		}
		set
		{
			logUnhandledExceptions = value;
		}
	}

	public virtual bool InputEnabled
	{
		get
		{
			return inputEnabled;
		}
		set
		{
			inputEnabled = value;
		}
	}

	public virtual RenderTarget2D RenderTarget
	{
		get
		{
			return renderTarget;
		}
		set
		{
			renderTarget = value;
		}
	}

	public virtual int TargetFrames
	{
		get
		{
			return targetFrames;
		}
		set
		{
			targetFrames = value;
		}
	}

	public virtual List<KeyboardLayout> KeyboardLayouts
	{
		get
		{
			return keyboardLayouts;
		}
		set
		{
			keyboardLayouts = value;
		}
	}

	public bool UseGuide
	{
		get
		{
			return useGuide;
		}
		set
		{
			useGuide = value;
		}
	}

	public virtual bool AutoUnfocus
	{
		get
		{
			return autoUnfocus;
		}
		set
		{
			autoUnfocus = value;
		}
	}

	public virtual bool AutoCreateRenderTarget
	{
		get
		{
			return autoCreateRenderTarget;
		}
		set
		{
			autoCreateRenderTarget = value;
		}
	}

	public virtual KeyboardLayout KeyboardLayout
	{
		get
		{
			if (keyboardLayout == null)
			{
				keyboardLayout = new KeyboardLayout();
			}
			return keyboardLayout;
		}
		set
		{
			keyboardLayout = value;
		}
	}

	public virtual string SkinDirectory
	{
		get
		{
			if (!skinDirectory.EndsWith(Path.DirectorySeparatorChar.ToString()))
			{
				skinDirectory += Path.DirectorySeparatorChar;
			}
			return skinDirectory;
		}
		set
		{
			skinDirectory = value;
			if (!skinDirectory.EndsWith(Path.DirectorySeparatorChar.ToString()))
			{
				skinDirectory += Path.DirectorySeparatorChar;
			}
		}
	}

	public virtual string LayoutDirectory
	{
		get
		{
			if (!layoutDirectory.EndsWith(Path.DirectorySeparatorChar.ToString()))
			{
				layoutDirectory += Path.DirectorySeparatorChar;
			}
			return layoutDirectory;
		}
		set
		{
			layoutDirectory = value;
			if (!layoutDirectory.EndsWith(Path.DirectorySeparatorChar.ToString()))
			{
				layoutDirectory += Path.DirectorySeparatorChar;
			}
		}
	}

	public string SkinExtension
	{
		get
		{
			if (!skinExtension.StartsWith("."))
			{
				skinExtension = "." + skinExtension;
			}
			return skinExtension;
		}
		set
		{
			skinExtension = value;
			if (!skinExtension.StartsWith("."))
			{
				skinExtension = "." + skinExtension;
			}
		}
	}

	public virtual int TargetWidth
	{
		get
		{
			if (renderTarget != null)
			{
				return renderTarget.Width;
			}
			return BackBufferWidth;
		}
	}

	public virtual int TargetHeight
	{
		get
		{
			if (renderTarget != null)
			{
				return renderTarget.Height;
			}
			return BackBufferHeight;
		}
	}

	public virtual int ScreenWidth => TargetWidth;

	public virtual int ScreenHeight => TargetHeight;

	public virtual int BackBufferWidth
	{
		get
		{
			if (GraphicsDevice != null)
			{
				return GraphicsDevice.PresentationParameters.BackBufferWidth;
			}
			return 0;
		}
	}

	public virtual int BackBufferHeight
	{
		get
		{
			if (GraphicsDevice != null)
			{
				return GraphicsDevice.PresentationParameters.BackBufferHeight;
			}
			return 0;
		}
	}

	public virtual Skin Skin
	{
		get
		{
			return skin;
		}
		set
		{
			SetSkin(value);
		}
	}

	public virtual ModalContainer ModalWindow
	{
		get
		{
			return modalWindow;
		}
		internal set
		{
			modalWindow = value;
			if (value != null)
			{
				value.ModalResult = ModalResult.None;
				value.Visible = true;
				value.Focused = true;
			}
		}
	}

	public virtual Control FocusedControl
	{
		get
		{
			return focusedControl;
		}
		internal set
		{
			if (value != null && value.Visible && value.Enabled)
			{
				if (value != null && value.CanFocus)
				{
					if (focusedControl == null || (focusedControl != null && value.Root != focusedControl.Root) || !value.IsRoot)
					{
						if (focusedControl != null && focusedControl != value)
						{
							focusedControl.Focused = false;
						}
						focusedControl = value;
					}
				}
				else if (value != null && !value.CanFocus)
				{
					if (focusedControl != null && value.Root != focusedControl.Root)
					{
						if (focusedControl != value.Root)
						{
							focusedControl.Focused = false;
						}
						focusedControl = value.Root;
					}
					else if (focusedControl == null)
					{
						focusedControl = value.Root;
					}
				}
				BringToFront(value.Root);
			}
			else if (value == null)
			{
				focusedControl = value;
			}
		}
	}

	internal virtual ControlsList OrderList => orderList;

	public event DeviceEventHandler DeviceSettingsChanged;

	public event SkinEventHandler SkinChanging;

	public event SkinEventHandler SkinChanged;

	public event WindowClosingEventHandler WindowClosing;

	public Manager(Microsoft.Xna.Framework.Game game, GraphicsDeviceManager graphics, string skin)
		: base(game)
	{
		disposing = false;
		AppDomain.CurrentDomain.UnhandledException += HandleUnhadledExceptions;
		content = new ArchiveManager(Game.Services);
		input = new InputSystem(this, new InputOffset(0, 0, 1f, 1f));
		components = new List<Component>();
		controls = new ControlsList();
		orderList = new ControlsList();
		this.graphics = graphics;
		graphics.PreparingDeviceSettings += PrepareGraphicsDevice;
		skinName = skin;
		states.Buttons = new Control[32];
		states.Click = -1;
		states.Over = null;
		input.MouseDown += MouseDownProcess;
		input.MouseUp += MouseUpProcess;
		input.MousePress += MousePressProcess;
		input.MouseMove += MouseMoveProcess;
		input.MouseWheel += MouseWheelProcess;
		input.KeyDown += KeyDownProcess;
		input.KeyUp += KeyUpProcess;
		input.KeyPress += KeyPressProcess;
		keyboardLayouts.Add(new KeyboardLayout());
		keyboardLayouts.Add(new CzechKeyboardLayout());
		keyboardLayouts.Add(new GermanKeyboardLayout());
	}

	public Manager(Microsoft.Xna.Framework.Game game, string skin)
		: this(game, game.Services.GetService(typeof(IGraphicsDeviceManager)) as GraphicsDeviceManager, skin)
	{
	}

	public Manager(Microsoft.Xna.Framework.Game game, GraphicsDeviceManager graphics)
		: this(game, graphics, "Default")
	{
	}

	public Manager(Microsoft.Xna.Framework.Game game)
		: this(game, game.Services.GetService(typeof(IGraphicsDeviceManager)) as GraphicsDeviceManager, "Default")
	{
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			this.disposing = true;
			if (controls != null)
			{
				int count = controls.Count;
				for (int i = 0; i < count; i++)
				{
					if (controls.Count > 0)
					{
						controls[0].Dispose();
					}
				}
			}
			if (components != null)
			{
				int count = components.Count;
				for (int i = 0; i < count; i++)
				{
					if (components.Count > 0)
					{
						components[0].Dispose();
					}
				}
			}
			if (content != null)
			{
				content.Unload();
				content.Dispose();
				content = null;
			}
			if (renderer != null)
			{
				renderer.Dispose();
				renderer = null;
			}
			if (input != null)
			{
				input.Dispose();
				input = null;
			}
		}
		base.Dispose(disposing);
	}

	private void SetCursor(Cursor cursor)
	{
		SDL.SDL_SetCursor(cursor?.Handle ?? IntPtr.Zero);
	}

	private void InitSkins()
	{
		foreach (Control item in Control.Stack)
		{
			item.InitSkin();
		}
	}

	private void InitControls()
	{
		foreach (Control item in Control.Stack)
		{
			item.Init();
		}
	}

	private void SortLevel(ControlsList cs)
	{
		if (cs == null)
		{
			return;
		}
		foreach (Control c in cs)
		{
			if (c.Visible)
			{
				OrderList.Add(c);
				SortLevel(c.Controls as ControlsList);
			}
		}
	}

	protected virtual void PrepareGraphicsDevice(object sender, PreparingDeviceSettingsEventArgs e)
	{
		e.GraphicsDeviceInformation.PresentationParameters.RenderTargetUsage = RenderTargetUsage.DiscardContents;
		int backBufferWidth = e.GraphicsDeviceInformation.PresentationParameters.BackBufferWidth;
		int backBufferHeight = e.GraphicsDeviceInformation.PresentationParameters.BackBufferHeight;
		foreach (Control control in Controls)
		{
			SetMaxSize(control, backBufferWidth, backBufferHeight);
		}
		if (this.DeviceSettingsChanged != null)
		{
			this.DeviceSettingsChanged(new DeviceEventArgs(e));
		}
	}

	private void SetMaxSize(Control c, int w, int h)
	{
		if (c.Width > w)
		{
			w -= ((c.Skin != null) ? c.Skin.OriginMargins.Horizontal : 0);
			c.Width = w;
		}
		if (c.Height > h)
		{
			h -= ((c.Skin != null) ? c.Skin.OriginMargins.Vertical : 0);
			c.Height = h;
		}
		foreach (Control control in c.Controls)
		{
			SetMaxSize(control, w, h);
		}
	}

	public override void Initialize()
	{
		base.Initialize();
		if (autoCreateRenderTarget)
		{
			if (renderTarget != null)
			{
				renderTarget.Dispose();
			}
			renderTarget = CreateRenderTarget();
		}
		GraphicsDevice.DeviceReset += GraphicsDevice_DeviceReset;
		input.Initialize();
		renderer = new Renderer(this);
		SetSkin(skinName);
	}

	public virtual RenderTarget2D CreateRenderTarget()
	{
		return CreateRenderTarget((int)Math.Ceiling(BackBufferWidth / GnomanEmpire.Instance.Settings.UIScale), (int)Math.Ceiling(BackBufferHeight / GnomanEmpire.Instance.Settings.UIScale));
	}

	public virtual RenderTarget2D CreateRenderTarget(int width, int height)
	{
		Input.InputOffset = new InputOffset(0, 0, (float)BackBufferWidth / (float)width, (float)BackBufferHeight / (float)height);
		return new RenderTarget2D(GraphicsDevice, width, height, mipMap: false, SurfaceFormat.Color, DepthFormat.None, GraphicsDevice.PresentationParameters.MultiSampleCount, RenderTargetUsage.DiscardContents);
	}

	public virtual void SetSkin(string name)
	{
		Skin skin = new Skin(this, name);
		SetSkin(skin);
	}

	public virtual void SetSkin(Skin skin)
	{
		if (this.SkinChanging != null)
		{
			this.SkinChanging(new EventArgs());
		}
		if (this.skin != null)
		{
			Remove(this.skin);
			this.skin.Dispose();
			this.skin = null;
			GC.Collect();
		}
		this.skin = skin;
		this.skin.Init();
		Add(this.skin);
		skinName = this.skin.Name;
		if (this.skin.Cursors["Default"] != null)
		{
			SetCursor(this.skin.Cursors["Default"].Resource);
		}
		InitSkins();
		if (this.SkinChanged != null)
		{
			this.SkinChanged(new EventArgs());
		}
		InitControls();
	}

	public virtual void BringToFront(Control control)
	{
		if (control == null || control.StayOnBack)
		{
			return;
		}
		ControlsList controlsList = ((control.Parent == null) ? controls : (control.Parent.Controls as ControlsList));
		if (!controlsList.Contains(control))
		{
			return;
		}
		controlsList.Remove(control);
		if (!control.StayOnTop)
		{
			int index = controlsList.Count;
			int num = controlsList.Count - 1;
			while (num >= 0 && controlsList[num].StayOnTop)
			{
				index = num;
				num--;
			}
			controlsList.Insert(index, control);
		}
		else
		{
			controlsList.Add(control);
		}
	}

	public virtual void SendToBack(Control control)
	{
		if (control == null || control.StayOnTop)
		{
			return;
		}
		ControlsList controlsList = ((control.Parent == null) ? controls : (control.Parent.Controls as ControlsList));
		if (!controlsList.Contains(control))
		{
			return;
		}
		controlsList.Remove(control);
		if (!control.StayOnBack)
		{
			int index = 0;
			for (int i = 0; i < controlsList.Count && controlsList[i].StayOnBack; i++)
			{
				index = i;
			}
			controlsList.Insert(index, control);
		}
		else
		{
			controlsList.Insert(0, control);
		}
	}

	public override void Update(GameTime gameTime)
	{
		updateTime += gameTime.ElapsedGameTime.Ticks;
		double totalMilliseconds = TimeSpan.FromTicks(updateTime).TotalMilliseconds;
		if (targetFrames != 0 && totalMilliseconds != 0.0 && !(totalMilliseconds >= (double)(1000f / (float)targetFrames)))
		{
			return;
		}
		TimeSpan elapsedGameTime = TimeSpan.FromTicks(updateTime);
		gameTime = new GameTime(gameTime.TotalGameTime, elapsedGameTime);
		updateTime = 0L;
		if (inputEnabled)
		{
			input.Update(gameTime);
		}
		if (components != null)
		{
			foreach (Component component in components)
			{
				component.Update(gameTime);
			}
		}
		ControlsList controlsList = new ControlsList(controls);
		if (controlsList != null)
		{
			foreach (Control item in controlsList)
			{
				item.Update(gameTime);
			}
		}
		controlsList.Clear();
		OrderList.Clear();
		SortLevel(controls);
	}

	public virtual void Add(Component component)
	{
		if (component == null)
		{
			return;
		}
		if (component is Control && !controls.Contains(component as Control))
		{
			Control control = (Control)component;
			if (control.Parent != null)
			{
				control.Parent.Remove(control);
			}
			controls.Add(control);
			control.Manager = this;
			control.Parent = null;
			if (focusedControl == null)
			{
				control.Focused = true;
			}
			DeviceSettingsChanged += (component as Control).OnDeviceSettingsChanged;
			SkinChanging += (component as Control).OnSkinChanging;
			SkinChanged += (component as Control).OnSkinChanged;
		}
		else if (!(component is Control) && !components.Contains(component))
		{
			components.Add(component);
			component.Manager = this;
		}
	}

	public virtual void Remove(Component component)
	{
		if (component == null)
		{
			return;
		}
		if (component is Control)
		{
			Control control = component as Control;
			SkinChanging -= control.OnSkinChanging;
			SkinChanged -= control.OnSkinChanged;
			DeviceSettingsChanged -= control.OnDeviceSettingsChanged;
			if (control.Focused)
			{
				control.Focused = false;
			}
			controls.Remove(control);
		}
		else
		{
			components.Remove(component);
		}
	}

	public virtual void Prepare(GameTime gameTime)
	{
	}

	public virtual void BeginDraw(GameTime gameTime)
	{
		Draw(gameTime);
	}

	public override void Draw(GameTime gameTime)
	{
		if (renderTarget != null)
		{
			drawTime += gameTime.ElapsedGameTime.Ticks;
			double totalMilliseconds = TimeSpan.FromTicks(drawTime).TotalMilliseconds;
			if (targetFrames != 0 && totalMilliseconds != 0.0 && !(totalMilliseconds >= (double)(1000f / (float)targetFrames)))
			{
				return;
			}
			TimeSpan elapsedGameTime = TimeSpan.FromTicks(drawTime);
			gameTime = new GameTime(gameTime.TotalGameTime, elapsedGameTime);
			drawTime = 0L;
			if (controls != null)
			{
				ControlsList controlsList = new ControlsList();
				controlsList.AddRange(controls);
				foreach (Control item in controlsList)
				{
					item.PrepareTexture(renderer, gameTime);
				}
				GraphicsDevice.SetRenderTarget(renderTarget);
				GraphicsDevice.Clear(Color.Transparent);
				if (renderer != null)
				{
					foreach (Control item2 in controlsList)
					{
						item2.Render(renderer, gameTime);
					}
				}
				controlsList.Clear();
			}
			GraphicsDevice.SetRenderTarget(null);
			return;
		}
		throw new Exception("Manager.RenderTarget has to be specified. Assign a render target or set Manager.AutoCreateRenderTarget property to true.");
	}

	public virtual void EndDraw()
	{
		EndDraw(new Rectangle(0, 0, BackBufferWidth, BackBufferHeight));
	}

	public virtual void EndDraw(Rectangle rect)
	{
		if (renderTarget != null && !deviceReset)
		{
			renderer.Begin(BlendingMode.Default);
			renderer.Draw(RenderTarget, rect, Color.White);
			renderer.End();
		}
		else if (deviceReset)
		{
			deviceReset = false;
		}
	}

	public virtual Control GetControl(string name)
	{
		foreach (Control control in Controls)
		{
			if (control.Name.ToLower() == name.ToLower())
			{
				return control;
			}
		}
		return null;
	}

	private void HandleUnhadledExceptions(object sender, UnhandledExceptionEventArgs e)
	{
		if (LogUnhandledExceptions)
		{
			LogException(e.ExceptionObject as Exception);
		}
	}

	private void GraphicsDevice_DeviceReset(object sender, System.EventArgs e)
	{
		deviceReset = true;
		if (AutoCreateRenderTarget)
		{
			if (renderTarget != null)
			{
				RenderTarget.Dispose();
			}
			RenderTarget = CreateRenderTarget();
		}
	}

	public virtual void LogException(Exception e)
	{
		string location = Assembly.GetEntryAssembly().Location;
		Assembly assembly = Assembly.GetAssembly(typeof(Manager));
		string path = GnomanEmpire.SaveFolderPath() + Path.GetFileNameWithoutExtension(assembly.Location) + ".log";
		File.AppendAllText(path, "////////////////////////////////////////////////////////////////\n    Date: " + DateTime.Now.ToString() + "\nAssembly: " + Path.GetFileName(assembly.Location) + "\n Version: " + assembly.GetName().Version.ToString() + "\n   World: " + GnomanEmpire.Instance.CurrentWorld.Replace(".sav", "") + "\n Message: " + e.Message + "\n////////////////////////////////////////////////////////////////\n" + e.StackTrace + "\n////////////////////////////////////////////////////////////////\n\n", Encoding.Default);
		if (e.InnerException != null)
		{
			LogException(e.InnerException);
		}
	}

	private bool CheckParent(Control control, Point pos)
	{
		if (control.Parent != null && !CheckDetached(control))
		{
			Control parent = control.Parent;
			Control root = control.Root;
			Rectangle rectangle = new Rectangle(parent.AbsoluteLeft, parent.AbsoluteTop, parent.Width, parent.Height);
			Margins clientMargins = root.Skin.ClientMargins;
			return new Rectangle(root.AbsoluteLeft + clientMargins.Left, root.AbsoluteTop + clientMargins.Top, root.OriginWidth - clientMargins.Horizontal, root.OriginHeight - clientMargins.Vertical).Contains(pos) && CheckPosition(parent, pos);
		}
		return true;
	}

	private bool CheckState(Control control)
	{
		bool flag = ModalWindow == null || ModalWindow == control.Root;
		return control != null && !control.Passive && control.Visible && control.Enabled && flag;
	}

	private bool CheckOrder(Control control, Point pos)
	{
		if (!CheckPosition(control, pos))
		{
			return false;
		}
		for (int num = OrderList.Count - 1; num > OrderList.IndexOf(control); num--)
		{
			Control control2 = OrderList[num];
			if (!control2.Passive && CheckPosition(control2, pos) && CheckParent(control2, pos))
			{
				return false;
			}
		}
		return true;
	}

	private bool CheckDetached(Control control)
	{
		bool result = control.Detached;
		if (control.Parent != null && CheckDetached(control.Parent))
		{
			result = true;
		}
		return result;
	}

	private bool CheckPosition(Control control, Point pos)
	{
		return control.AbsoluteLeft <= pos.X && control.AbsoluteTop <= pos.Y && control.AbsoluteLeft + control.Width >= pos.X && control.AbsoluteTop + control.Height >= pos.Y && CheckParent(control, pos);
	}

	private bool CheckButtons(int index)
	{
		for (int i = 0; i < states.Buttons.Length; i++)
		{
			if (i != index && states.Buttons[i] != null)
			{
				return false;
			}
		}
		return true;
	}

	private void TabNextControl(Control control)
	{
		int num = OrderList.IndexOf(control);
		int num2 = num;
		do
		{
			num2 = ((num2 < OrderList.Count - 1) ? (num2 + 1) : 0);
		}
		while ((OrderList[num2].Root != control.Root || !OrderList[num2].CanFocus || OrderList[num2].IsRoot || !OrderList[num2].Enabled) && num2 != num);
		OrderList[num2].Focused = true;
	}

	private void TabPrevControl(Control control)
	{
		int num = OrderList.IndexOf(control);
		int num2 = num;
		do
		{
			num2 = ((num2 <= 0) ? (OrderList.Count - 1) : (num2 - 1));
		}
		while ((OrderList[num2].Root != control.Root || !OrderList[num2].CanFocus || OrderList[num2].IsRoot || !OrderList[num2].Enabled) && num2 != num);
		OrderList[num2].Focused = true;
	}

	private void ProcessArrows(Control control, KeyEventArgs kbe, GamePadEventArgs gpe)
	{
		if (control.Parent == null || control.Parent.Controls == null)
		{
			return;
		}
		int num = -1;
		if ((kbe.Key == Keys.Left && !kbe.Handled) || (gpe.Button == control.GamePadActions.Left && !gpe.Handled))
		{
			int num2 = int.MaxValue;
			int num3 = int.MinValue;
			for (int i = 0; i < (control.Parent.Controls as ControlsList).Count; i++)
			{
				Control control2 = (control.Parent.Controls as ControlsList)[i];
				if (control2 != control && control2.Visible && control2.Enabled && !control2.Passive && control2.CanFocus)
				{
					int num4 = control.Top + control.Height / 2;
					int num5 = control2.Top + control2.Height / 2;
					if (Math.Abs(num4 - num5) <= num2 && control2.Left + control2.Width >= num3 && control2.Left + control2.Width <= control.Left)
					{
						num2 = Math.Abs(num4 - num5);
						num3 = control2.Left + control2.Width;
						num = i;
					}
				}
			}
		}
		else if ((kbe.Key == Keys.Right && !kbe.Handled) || (gpe.Button == control.GamePadActions.Right && !gpe.Handled))
		{
			int num2 = int.MaxValue;
			int num3 = int.MaxValue;
			for (int i = 0; i < (control.Parent.Controls as ControlsList).Count; i++)
			{
				Control control2 = (control.Parent.Controls as ControlsList)[i];
				if (control2 != control && control2.Visible && control2.Enabled && !control2.Passive && control2.CanFocus)
				{
					int num4 = control.Top + control.Height / 2;
					int num5 = control2.Top + control2.Height / 2;
					if (Math.Abs(num4 - num5) <= num2 && control2.Left <= num3 && control2.Left >= control.Left + control.Width)
					{
						num2 = Math.Abs(num4 - num5);
						num3 = control2.Left;
						num = i;
					}
				}
			}
		}
		else if ((kbe.Key == Keys.Up && !kbe.Handled) || (gpe.Button == control.GamePadActions.Up && !gpe.Handled))
		{
			int num2 = int.MinValue;
			int num3 = int.MaxValue;
			for (int i = 0; i < (control.Parent.Controls as ControlsList).Count; i++)
			{
				Control control2 = (control.Parent.Controls as ControlsList)[i];
				if (control2 != control && control2.Visible && control2.Enabled && !control2.Passive && control2.CanFocus)
				{
					int num6 = control.Left + control.Width / 2;
					int num7 = control2.Left + control2.Width / 2;
					if (Math.Abs(num6 - num7) <= num3 && control2.Top + control2.Height >= num2 && control2.Top + control2.Height <= control.Top)
					{
						num3 = Math.Abs(num6 - num7);
						num2 = control2.Top + control2.Height;
						num = i;
					}
				}
			}
		}
		else if ((kbe.Key == Keys.Down && !kbe.Handled) || (gpe.Button == control.GamePadActions.Down && !gpe.Handled))
		{
			int num2 = int.MaxValue;
			int num3 = int.MaxValue;
			for (int i = 0; i < (control.Parent.Controls as ControlsList).Count; i++)
			{
				Control control2 = (control.Parent.Controls as ControlsList)[i];
				if (control2 != control && control2.Visible && control2.Enabled && !control2.Passive && control2.CanFocus)
				{
					int num6 = control.Left + control.Width / 2;
					int num7 = control2.Left + control2.Width / 2;
					if (Math.Abs(num6 - num7) <= num3 && control2.Top <= num2 && control2.Top >= control.Top + control.Height)
					{
						num3 = Math.Abs(num6 - num7);
						num2 = control2.Top;
						num = i;
					}
				}
			}
		}
		if (num != -1)
		{
			(control.Parent.Controls as ControlsList)[num].Focused = true;
			kbe.Handled = true;
			gpe.Handled = true;
		}
	}

	private void MouseDownProcess(object sender, MouseEventArgs e)
	{
		ControlsList controlsList = new ControlsList();
		controlsList.AddRange(OrderList);
		if (autoUnfocus && focusedControl != null && focusedControl.Root != modalWindow)
		{
			bool flag = false;
			foreach (Control control in Controls)
			{
				if (control.AbsoluteRect.Contains(e.Position))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				for (int i = 0; i < Control.Stack.Count; i++)
				{
					if (Control.Stack[i].Visible && Control.Stack[i].Detached && Control.Stack[i].AbsoluteRect.Contains(e.Position))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				focusedControl.Focused = false;
			}
		}
		for (int i = controlsList.Count - 1; i >= 0; i--)
		{
			if (CheckState(controlsList[i]) && CheckPosition(controlsList[i], e.Position))
			{
				states.Buttons[(int)e.Button] = controlsList[i];
				controlsList[i].SendMessage(Message.MouseDown, e);
				if (states.Click == -1)
				{
					states.Click = (int)e.Button;
					if (FocusedControl != null)
					{
						FocusedControl.Invalidate();
					}
					controlsList[i].Focused = true;
				}
				return;
			}
		}
		controlsList.Clear();
	}

	private void MouseUpProcess(object sender, MouseEventArgs e)
	{
		Control control = states.Buttons[(int)e.Button];
		if (control != null)
		{
			if (CheckPosition(control, e.Position) && CheckOrder(control, e.Position) && states.Click == (int)e.Button && CheckButtons((int)e.Button))
			{
				control.SendMessage(Message.Click, e);
			}
			states.Click = -1;
			control.SendMessage(Message.MouseUp, e);
			states.Buttons[(int)e.Button] = null;
			MouseMoveProcess(sender, e);
		}
	}

	private void MousePressProcess(object sender, MouseEventArgs e)
	{
		Control control = states.Buttons[(int)e.Button];
		if (control != null && CheckPosition(control, e.Position))
		{
			control.SendMessage(Message.MousePress, e);
		}
	}

	private void MouseMoveProcess(object sender, MouseEventArgs e)
	{
		ControlsList controlsList = new ControlsList();
		controlsList.AddRange(OrderList);
		for (int num = controlsList.Count - 1; num >= 0; num--)
		{
			bool flag = CheckPosition(controlsList[num], e.Position);
			if (CheckState(controlsList[num]) && ((flag && states.Over == controlsList[num]) || states.Buttons[(int)e.Button] == controlsList[num]))
			{
				controlsList[num].SendMessage(Message.MouseMove, e);
				break;
			}
		}
		for (int num = controlsList.Count - 1; num >= 0; num--)
		{
			bool flag = CheckPosition(controlsList[num], e.Position);
			if ((CheckState(controlsList[num]) || (controlsList[num].ToolTip.Text != "" && controlsList[num].ToolTip.Text != null && controlsList[num].Visible)) && !flag && states.Over == controlsList[num] && states.Buttons[(int)e.Button] == null)
			{
				states.Over = null;
				controlsList[num].SendMessage(Message.MouseOut, e);
				break;
			}
		}
		for (int num = controlsList.Count - 1; num >= 0; num--)
		{
			bool flag = CheckPosition(controlsList[num], e.Position);
			if ((CheckState(controlsList[num]) || (controlsList[num].ToolTip.Text != "" && controlsList[num].ToolTip.Text != null && controlsList[num].Visible)) && flag && states.Over != controlsList[num] && states.Buttons[(int)e.Button] == null)
			{
				if (states.Over != null)
				{
					states.Over.SendMessage(Message.MouseOut, e);
				}
				states.Over = controlsList[num];
				controlsList[num].SendMessage(Message.MouseOver, e);
				break;
			}
			if (states.Over == controlsList[num])
			{
				break;
			}
		}
		controlsList.Clear();
	}

	private void MouseWheelProcess(object sender, MouseEventArgs e)
	{
		Control control = FocusedControl;
		if (states.Over != null && CheckState(states.Over))
		{
			states.Over.SendMessage(Message.MouseWheel, e);
		}
		else if (control != null && CheckState(control))
		{
			control.SendMessage(Message.MouseWheel, e);
		}
	}

	private void GamePadDownProcess(object sender, GamePadEventArgs e)
	{
		Control control = FocusedControl;
		if (control != null && CheckState(control))
		{
			if (states.Click == -1)
			{
				states.Click = (int)e.Button;
			}
			states.Buttons[(int)e.Button] = control;
			control.SendMessage(Message.GamePadDown, e);
			if (e.Button == control.GamePadActions.Click)
			{
				control.SendMessage(Message.Click, new MouseEventArgs(default(MouseState), MouseButton.None, 0, Point.Zero));
			}
		}
	}

	private void GamePadUpProcess(object sender, GamePadEventArgs e)
	{
		Control control = states.Buttons[(int)e.Button];
		if (control != null)
		{
			if (e.Button == control.GamePadActions.Press)
			{
				control.SendMessage(Message.Click, new MouseEventArgs(default(MouseState), MouseButton.None, 0, Point.Zero));
			}
			states.Click = -1;
			states.Buttons[(int)e.Button] = null;
			control.SendMessage(Message.GamePadUp, e);
		}
	}

	private void GamePadPressProcess(object sender, GamePadEventArgs e)
	{
		Control control = states.Buttons[(int)e.Button];
		if (control != null)
		{
			control.SendMessage(Message.GamePadPress, e);
			if ((e.Button == control.GamePadActions.Right || e.Button == control.GamePadActions.Left || e.Button == control.GamePadActions.Up || e.Button == control.GamePadActions.Down) && !e.Handled && CheckButtons((int)e.Button))
			{
				ProcessArrows(control, new KeyEventArgs(), e);
				GamePadDownProcess(sender, e);
			}
			else if (e.Button == control.GamePadActions.NextControl && !e.Handled && CheckButtons((int)e.Button))
			{
				TabNextControl(control);
				GamePadDownProcess(sender, e);
			}
			else if (e.Button == control.GamePadActions.PrevControl && !e.Handled && CheckButtons((int)e.Button))
			{
				TabPrevControl(control);
				GamePadDownProcess(sender, e);
			}
		}
	}

	private void KeyDownProcess(object sender, KeyEventArgs e)
	{
		Control control = FocusedControl;
		if (control != null && CheckState(control))
		{
			if (states.Click == -1)
			{
				states.Click = 0;
			}
			states.Buttons[0] = control;
			control.SendMessage(Message.KeyDown, e);
			if (e.Key == Keys.Enter)
			{
				control.SendMessage(Message.Click, new MouseEventArgs(default(MouseState), MouseButton.None, 0, Point.Zero));
			}
		}
	}

	private void KeyUpProcess(object sender, KeyEventArgs e)
	{
		Control control = states.Buttons[0];
		if (control != null)
		{
			if (e.Key == Keys.Space)
			{
				control.SendMessage(Message.Click, new MouseEventArgs(default(MouseState), MouseButton.None, 0, Point.Zero));
			}
			states.Click = -1;
			states.Buttons[0] = null;
			control.SendMessage(Message.KeyUp, e);
		}
	}

	private void KeyPressProcess(object sender, KeyEventArgs e)
	{
		Control control = states.Buttons[0];
		if (control != null)
		{
			control.SendMessage(Message.KeyPress, e);
			if ((e.Key == Keys.Right || e.Key == Keys.Left || e.Key == Keys.Up || e.Key == Keys.Down) && !e.Handled && CheckButtons(0))
			{
				ProcessArrows(control, e, new GamePadEventArgs(PlayerIndex.One));
				KeyDownProcess(sender, e);
			}
			else if (e.Key == Keys.Tab && !e.Shift && !e.Handled && CheckButtons(0))
			{
				TabNextControl(control);
				KeyDownProcess(sender, e);
			}
			else if (e.Key == Keys.Tab && e.Shift && !e.Handled && CheckButtons(0))
			{
				TabPrevControl(control);
				KeyDownProcess(sender, e);
			}
		}
	}
}
