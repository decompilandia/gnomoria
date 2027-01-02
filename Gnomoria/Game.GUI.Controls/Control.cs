using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Game.GUI.Controls;

public class Control : Component
{
	public static readonly Color UndefinedColor = new Color(255, 255, 255, 0);

	internal static ControlsList Stack = new ControlsList();

	private Cursor cursor = null;

	private Color color = UndefinedColor;

	private Color textColor = UndefinedColor;

	private Color backColor = Color.Transparent;

	private byte alpha = byte.MaxValue;

	private Anchors anchor = Anchors.Left | Anchors.Top;

	private Anchors resizeEdge = Anchors.All;

	private string text = "Control";

	private bool visible = true;

	private bool enabled = true;

	private SkinControl skin = null;

	private Control parent = null;

	private Control root = null;

	private int left = 0;

	private int top = 0;

	private int width = 64;

	private int height = 64;

	private bool suspended = false;

	private ContextMenu contextMenu = null;

	private long tooltipTimer = 0L;

	private long doubleClickTimer = 0L;

	private MouseButton doubleClickButton = MouseButton.None;

	private Type toolTipType = typeof(ToolTip);

	private ToolTip toolTip = null;

	private bool doubleClicks = true;

	private bool outlineResizing = false;

	private bool outlineMoving = false;

	private string name = "Control";

	private object tag = null;

	private GamePadActions gamePadActions = new GamePadActions();

	private bool designMode = false;

	private bool partialOutline = true;

	private Rectangle drawingRect = Rectangle.Empty;

	private ControlsList controls = new ControlsList();

	private Rectangle movableArea = Rectangle.Empty;

	private bool passive = false;

	private bool detached = false;

	private bool movable = false;

	private bool resizable = false;

	private bool invalidated = true;

	private bool canFocus = true;

	private int resizerSize = 4;

	private int minimumWidth = 0;

	private int maximumWidth = 4096;

	private int minimumHeight = 0;

	private int maximumHeight = 4096;

	private int topModifier = 0;

	private int leftModifier = 0;

	private int virtualHeight = 64;

	private int virtualWidth = 64;

	private bool stayOnBack = false;

	private bool stayOnTop = false;

	private RenderTarget2D target;

	private Point pressSpot = Point.Zero;

	private int[] pressDiff = new int[4];

	private Alignment resizeArea = Alignment.None;

	private bool hovered = false;

	private bool inside = false;

	private bool[] pressed = new bool[32];

	private bool isMoving = false;

	private bool isResizing = false;

	private Margins margins = new Margins(4, 4, 4, 4);

	private Margins anchorMargins = default(Margins);

	private Margins clientMargins = default(Margins);

	private Rectangle outlineRect = Rectangle.Empty;

	public Cursor Cursor
	{
		get
		{
			return cursor;
		}
		set
		{
			cursor = value;
		}
	}

	public virtual IEnumerable<Control> Controls => controls;

	public virtual ControlsList ControlsList => controls;

	public virtual Rectangle MovableArea
	{
		get
		{
			return movableArea;
		}
		set
		{
			movableArea = value;
		}
	}

	public virtual bool IsChild => parent != null;

	public virtual bool IsParent => controls != null && controls.Count > 0;

	public virtual bool IsRoot => root == this;

	public virtual bool CanFocus
	{
		get
		{
			return canFocus;
		}
		set
		{
			canFocus = value;
		}
	}

	public virtual bool Detached
	{
		get
		{
			return detached;
		}
		set
		{
			detached = value;
		}
	}

	public virtual bool Passive
	{
		get
		{
			return passive;
		}
		set
		{
			passive = value;
		}
	}

	public virtual bool Movable
	{
		get
		{
			return movable;
		}
		set
		{
			movable = value;
		}
	}

	public virtual bool Resizable
	{
		get
		{
			return resizable;
		}
		set
		{
			resizable = value;
		}
	}

	public virtual int ResizerSize
	{
		get
		{
			return resizerSize;
		}
		set
		{
			resizerSize = value;
		}
	}

	public virtual ContextMenu ContextMenu
	{
		get
		{
			return contextMenu;
		}
		set
		{
			contextMenu = value;
		}
	}

	public virtual bool DoubleClicks
	{
		get
		{
			return doubleClicks;
		}
		set
		{
			doubleClicks = value;
		}
	}

	public virtual bool OutlineResizing
	{
		get
		{
			return outlineResizing;
		}
		set
		{
			outlineResizing = value;
		}
	}

	public virtual bool OutlineMoving
	{
		get
		{
			return outlineMoving;
		}
		set
		{
			outlineMoving = value;
		}
	}

	public virtual object Tag
	{
		get
		{
			return tag;
		}
		set
		{
			tag = value;
		}
	}

	public virtual Margins Margins
	{
		get
		{
			return margins;
		}
		set
		{
			margins = value;
		}
	}

	public virtual bool DesignMode
	{
		get
		{
			return designMode;
		}
		set
		{
			designMode = value;
		}
	}

	public virtual GamePadActions GamePadActions
	{
		get
		{
			return gamePadActions;
		}
		set
		{
			gamePadActions = value;
		}
	}

	public virtual bool PartialOutline
	{
		get
		{
			return partialOutline;
		}
		set
		{
			partialOutline = value;
		}
	}

	public virtual bool StayOnBack
	{
		get
		{
			return stayOnBack;
		}
		set
		{
			if (value && stayOnTop)
			{
				stayOnTop = false;
			}
			stayOnBack = value;
		}
	}

	public virtual bool StayOnTop
	{
		get
		{
			return stayOnTop;
		}
		set
		{
			if (value && stayOnBack)
			{
				stayOnBack = false;
			}
			stayOnTop = value;
		}
	}

	public virtual string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	public virtual bool Focused
	{
		get
		{
			return Manager.FocusedControl == this;
		}
		set
		{
			Invalidate();
			if (value)
			{
				bool focused = Focused;
				Manager.FocusedControl = this;
				if (!Suspended && value && !focused)
				{
					OnFocusGained(new EventArgs());
				}
				if (Focused && Root != null && Root is Container)
				{
					(Root as Container).ScrollTo(this);
				}
			}
			else
			{
				bool focused = Focused;
				if (Manager.FocusedControl == this)
				{
					Manager.FocusedControl = null;
				}
				if (!Suspended && !value && focused)
				{
					OnFocusLost(new EventArgs());
				}
			}
		}
	}

	public virtual ControlState ControlState
	{
		get
		{
			if (DesignMode)
			{
				return ControlState.Enabled;
			}
			if (Suspended)
			{
				return ControlState.Disabled;
			}
			if (!enabled)
			{
				return ControlState.Disabled;
			}
			if ((IsPressed && inside) || (Focused && IsPressed))
			{
				return ControlState.Pressed;
			}
			if (hovered && !IsPressed)
			{
				return ControlState.Hovered;
			}
			if ((Focused && !inside) || (hovered && IsPressed && !inside) || (Focused && !hovered && inside))
			{
				return ControlState.Focused;
			}
			return ControlState.Enabled;
		}
	}

	public virtual Type ToolTipType
	{
		get
		{
			return toolTipType;
		}
		set
		{
			toolTipType = value;
			if (toolTip != null)
			{
				toolTip.Dispose();
				toolTip = null;
			}
		}
	}

	public virtual ToolTip ToolTip
	{
		get
		{
			if (toolTip == null)
			{
				Type[] types = new Type[1] { typeof(Manager) };
				object[] parameters = new object[1] { Manager };
				toolTip = (ToolTip)toolTipType.GetConstructor(types).Invoke(parameters);
				toolTip.Init();
				toolTip.Visible = false;
			}
			return toolTip;
		}
		set
		{
			toolTip = value;
		}
	}

	protected internal virtual bool IsPressed
	{
		get
		{
			for (int i = 0; i < pressed.Length - 1; i++)
			{
				if (pressed[i])
				{
					return true;
				}
			}
			return false;
		}
	}

	internal virtual int TopModifier
	{
		get
		{
			return topModifier;
		}
		set
		{
			topModifier = value;
		}
	}

	internal virtual int LeftModifier
	{
		get
		{
			return leftModifier;
		}
		set
		{
			leftModifier = value;
		}
	}

	internal virtual int VirtualHeight => GetVirtualHeight();

	internal virtual int VirtualWidth => GetVirtualWidth();

	public Rectangle DrawingRect
	{
		get
		{
			return drawingRect;
		}
		private set
		{
			drawingRect = value;
		}
	}

	public virtual bool Suspended
	{
		get
		{
			return suspended;
		}
		set
		{
			suspended = value;
		}
	}

	protected internal virtual bool Hovered => hovered;

	protected internal virtual bool Inside => inside;

	protected internal virtual bool[] Pressed => pressed;

	protected virtual bool IsMoving
	{
		get
		{
			return isMoving;
		}
		set
		{
			isMoving = value;
		}
	}

	protected virtual bool IsResizing
	{
		get
		{
			return isResizing;
		}
		set
		{
			isResizing = value;
		}
	}

	public virtual Anchors Anchor
	{
		get
		{
			return anchor;
		}
		set
		{
			anchor = value;
			SetAnchorMargins();
			if (!Suspended)
			{
				OnAnchorChanged(new EventArgs());
			}
		}
	}

	public virtual Anchors ResizeEdge
	{
		get
		{
			return resizeEdge;
		}
		set
		{
			resizeEdge = value;
		}
	}

	public virtual SkinControl Skin
	{
		get
		{
			return skin;
		}
		set
		{
			skin = value;
			ClientMargins = skin.ClientMargins;
		}
	}

	public virtual string Text
	{
		get
		{
			return text;
		}
		set
		{
			text = value;
			Invalidate();
			if (!Suspended)
			{
				OnTextChanged(new EventArgs());
			}
		}
	}

	public virtual byte Alpha
	{
		get
		{
			return alpha;
		}
		set
		{
			alpha = value;
			if (!Suspended)
			{
				OnAlphaChanged(new EventArgs());
			}
		}
	}

	public virtual Color BackColor
	{
		get
		{
			return backColor;
		}
		set
		{
			backColor = value;
			Invalidate();
			if (!Suspended)
			{
				OnBackColorChanged(new EventArgs());
			}
		}
	}

	public virtual Color Color
	{
		get
		{
			return color;
		}
		set
		{
			if (value != color)
			{
				color = value;
				Invalidate();
				if (!Suspended)
				{
					OnColorChanged(new EventArgs());
				}
			}
		}
	}

	public virtual Color TextColor
	{
		get
		{
			return textColor;
		}
		set
		{
			if (value != textColor)
			{
				textColor = value;
				Invalidate();
				if (!Suspended)
				{
					OnTextColorChanged(new EventArgs());
				}
			}
		}
	}

	public virtual bool Enabled
	{
		get
		{
			return enabled;
		}
		set
		{
			if (Root != null && Root != this && !Root.Enabled && value)
			{
				return;
			}
			enabled = value;
			Invalidate();
			foreach (Control control in controls)
			{
				control.Enabled = value;
			}
			if (!Suspended)
			{
				OnEnabledChanged(new EventArgs());
			}
		}
	}

	public virtual bool Visible
	{
		get
		{
			return visible && (parent == null || parent.Visible);
		}
		set
		{
			visible = value;
			Invalidate();
			if (!Suspended)
			{
				OnVisibleChanged(new EventArgs());
			}
		}
	}

	public virtual Control Parent
	{
		get
		{
			return parent;
		}
		set
		{
			if (parent != value)
			{
				if (value != null)
				{
					value.Add(this);
				}
				else
				{
					Manager.Add(this);
				}
			}
		}
	}

	public virtual Control Root
	{
		get
		{
			return root;
		}
		private set
		{
			if (root == value)
			{
				return;
			}
			root = value;
			foreach (Control control in controls)
			{
				control.Root = root;
			}
			if (!Suspended)
			{
				OnRootChanged(new EventArgs());
			}
		}
	}

	public virtual int Left
	{
		get
		{
			return left;
		}
		set
		{
			if (left != value)
			{
				int oldLeft = left;
				left = value;
				SetAnchorMargins();
				if (!Suspended)
				{
					OnMove(new MoveEventArgs(left, top, oldLeft, top));
				}
			}
		}
	}

	public virtual int Top
	{
		get
		{
			return top;
		}
		set
		{
			if (top != value)
			{
				int oldTop = top;
				top = value;
				SetAnchorMargins();
				if (!Suspended)
				{
					OnMove(new MoveEventArgs(left, top, left, oldTop));
				}
			}
		}
	}

	public virtual int Width
	{
		get
		{
			return width;
		}
		set
		{
			if (width == value)
			{
				return;
			}
			int oldWidth = width;
			width = value;
			if (skin != null)
			{
				if (width + skin.OriginMargins.Horizontal > MaximumWidth)
				{
					width = MaximumWidth - skin.OriginMargins.Horizontal;
				}
			}
			else if (width > MaximumWidth)
			{
				width = MaximumWidth;
			}
			if (width < MinimumWidth)
			{
				width = MinimumWidth;
			}
			if (width > 0)
			{
				SetAnchorMargins();
			}
			if (!Suspended)
			{
				OnResize(new ResizeEventArgs(width, height, oldWidth, height));
			}
		}
	}

	public virtual int Height
	{
		get
		{
			return height;
		}
		set
		{
			if (height == value)
			{
				return;
			}
			int oldHeight = height;
			height = value;
			if (skin != null)
			{
				if (height + skin.OriginMargins.Vertical > MaximumHeight)
				{
					height = MaximumHeight - skin.OriginMargins.Vertical;
				}
			}
			else if (height > MaximumHeight)
			{
				height = MaximumHeight;
			}
			if (height < MinimumHeight)
			{
				height = MinimumHeight;
			}
			if (height > 0)
			{
				SetAnchorMargins();
			}
			if (!Suspended)
			{
				OnResize(new ResizeEventArgs(width, height, width, oldHeight));
			}
		}
	}

	public virtual int MinimumWidth
	{
		get
		{
			return minimumWidth;
		}
		set
		{
			minimumWidth = value;
			if (minimumWidth < 0)
			{
				minimumWidth = 0;
			}
			if (minimumWidth > maximumWidth)
			{
				minimumWidth = maximumWidth;
			}
			if (width < MinimumWidth)
			{
				Width = MinimumWidth;
			}
		}
	}

	public virtual int MinimumHeight
	{
		get
		{
			return minimumHeight;
		}
		set
		{
			minimumHeight = value;
			if (minimumHeight < 0)
			{
				minimumHeight = 0;
			}
			if (minimumHeight > maximumHeight)
			{
				minimumHeight = maximumHeight;
			}
			if (height < MinimumHeight)
			{
				Height = MinimumHeight;
			}
		}
	}

	public virtual int MaximumWidth
	{
		get
		{
			int targetWidth = maximumWidth;
			if (targetWidth > Manager.TargetWidth)
			{
				targetWidth = Manager.TargetWidth;
			}
			return targetWidth;
		}
		set
		{
			maximumWidth = value;
			if (maximumWidth < minimumWidth)
			{
				maximumWidth = minimumWidth;
			}
			if (width > MaximumWidth)
			{
				Width = MaximumWidth;
			}
		}
	}

	public virtual int MaximumHeight
	{
		get
		{
			int targetHeight = maximumHeight;
			if (targetHeight > Manager.TargetHeight)
			{
				targetHeight = Manager.TargetHeight;
			}
			return targetHeight;
		}
		set
		{
			maximumHeight = value;
			if (maximumHeight < minimumHeight)
			{
				maximumHeight = minimumHeight;
			}
			if (height > MaximumHeight)
			{
				Height = MaximumHeight;
			}
		}
	}

	public virtual int AbsoluteLeft
	{
		get
		{
			if (parent == null)
			{
				return left + LeftModifier;
			}
			if (parent.Skin == null)
			{
				return parent.AbsoluteLeft + left + LeftModifier;
			}
			return parent.AbsoluteLeft + left - parent.Skin.OriginMargins.Left + LeftModifier;
		}
	}

	public virtual int AbsoluteTop
	{
		get
		{
			if (parent == null)
			{
				return top + TopModifier;
			}
			if (parent.Skin == null)
			{
				return parent.AbsoluteTop + top + TopModifier;
			}
			return parent.AbsoluteTop + top - parent.Skin.OriginMargins.Top + TopModifier;
		}
	}

	public virtual int OriginLeft
	{
		get
		{
			if (skin == null)
			{
				return AbsoluteLeft;
			}
			return AbsoluteLeft - skin.OriginMargins.Left;
		}
	}

	public virtual int OriginTop
	{
		get
		{
			if (skin == null)
			{
				return AbsoluteTop;
			}
			return AbsoluteTop - skin.OriginMargins.Top;
		}
	}

	public virtual int OriginWidth
	{
		get
		{
			if (skin == null)
			{
				return width;
			}
			return width + skin.OriginMargins.Left + skin.OriginMargins.Right;
		}
	}

	public virtual int OriginHeight
	{
		get
		{
			if (skin == null)
			{
				return height;
			}
			return height + skin.OriginMargins.Top + skin.OriginMargins.Bottom;
		}
	}

	public virtual Margins ClientMargins
	{
		get
		{
			return clientMargins;
		}
		set
		{
			clientMargins = value;
		}
	}

	public virtual int ClientLeft => ClientMargins.Left;

	public virtual int ClientTop => ClientMargins.Top;

	public virtual int ClientWidth
	{
		get
		{
			return OriginWidth - ClientMargins.Left - ClientMargins.Right;
		}
		set
		{
			Width = value + ClientMargins.Horizontal - skin.OriginMargins.Horizontal;
		}
	}

	public virtual int ClientHeight
	{
		get
		{
			return OriginHeight - ClientMargins.Top - ClientMargins.Bottom;
		}
		set
		{
			Height = value + ClientMargins.Vertical - skin.OriginMargins.Vertical;
		}
	}

	public virtual Rectangle AbsoluteRect => new Rectangle(AbsoluteLeft, AbsoluteTop, OriginWidth, OriginHeight);

	public virtual Rectangle OriginRect => new Rectangle(OriginLeft, OriginTop, OriginWidth, OriginHeight);

	public virtual Rectangle ClientRect => new Rectangle(ClientLeft, ClientTop, ClientWidth, ClientHeight);

	public virtual Rectangle ControlRect
	{
		get
		{
			return new Rectangle(Left, Top, Width, Height);
		}
		set
		{
			Left = value.Left;
			Top = value.Top;
			Width = value.Width;
			Height = value.Height;
		}
	}

	private Rectangle OutlineRect
	{
		get
		{
			return outlineRect;
		}
		set
		{
			outlineRect = value;
			if (value != Rectangle.Empty)
			{
				if (outlineRect.Width > MaximumWidth)
				{
					outlineRect.Width = MaximumWidth;
				}
				if (outlineRect.Height > MaximumHeight)
				{
					outlineRect.Height = MaximumHeight;
				}
				if (outlineRect.Width < MinimumWidth)
				{
					outlineRect.Width = MinimumWidth;
				}
				if (outlineRect.Height < MinimumHeight)
				{
					outlineRect.Height = MinimumHeight;
				}
			}
		}
	}

	public event EventHandler Click;

	public event EventHandler DoubleClick;

	public event MouseEventHandler MouseDown;

	public event MouseEventHandler MousePress;

	public event MouseEventHandler MouseUp;

	public event MouseEventHandler MouseMove;

	public event MouseEventHandler MouseWheel;

	public event MouseEventHandler MouseOver;

	public event MouseEventHandler MouseOut;

	public event KeyEventHandler KeyDown;

	public event KeyEventHandler KeyPress;

	public event KeyEventHandler KeyUp;

	public event GamePadEventHandler GamePadDown;

	public event GamePadEventHandler GamePadUp;

	public event GamePadEventHandler GamePadPress;

	public event MoveEventHandler Move;

	public event MoveEventHandler ValidateMove;

	public event ResizeEventHandler Resize;

	public event ResizeEventHandler ValidateResize;

	public event DrawEventHandler Draw;

	public event EventHandler MoveBegin;

	public event EventHandler MoveEnd;

	public event EventHandler ResizeBegin;

	public event EventHandler ResizeEnd;

	public event EventHandler ColorChanged;

	public event EventHandler TextColorChanged;

	public event EventHandler BackColorChanged;

	public event EventHandler TextChanged;

	public event EventHandler AnchorChanged;

	public event EventHandler SkinChanging;

	public event EventHandler SkinChanged;

	public event EventHandler ParentChanged;

	public event EventHandler RootChanged;

	public event EventHandler VisibleChanged;

	public event EventHandler EnabledChanged;

	public event EventHandler AlphaChanged;

	public event EventHandler FocusLost;

	public event EventHandler FocusGained;

	public event DrawEventHandler DrawTexture;

	public Control(Manager manager)
		: base(manager)
	{
		if (Manager == null)
		{
			throw new Exception("Control cannot be created. Manager instance is needed.");
		}
		if (Manager.Skin == null)
		{
			throw new Exception("Control cannot be created. No skin loaded.");
		}
		text = Utilities.DeriveControlName(this);
		root = this;
		InitSkin();
		CheckLayer(skin, "Control");
		if (Skin != null)
		{
			SetDefaultSize(width, height);
			SetMinimumSize(MinimumWidth, MinimumHeight);
			ResizerSize = skin.ResizerSize;
		}
		Stack.Add(this);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			if (parent != null)
			{
				parent.Remove(this);
			}
			else if (Manager != null)
			{
				Manager.Remove(this);
			}
			if (Manager.OrderList != null)
			{
				Manager.OrderList.Remove(this);
			}
			if (contextMenu != null)
			{
				contextMenu.Dispose();
				contextMenu = null;
			}
			if (controls != null)
			{
				int num = controls.Count;
				for (int i = 0; i < num; i++)
				{
					if (controls.Count > 0)
					{
						controls[0].Dispose();
					}
				}
			}
			if (toolTip != null && !Manager.Disposing)
			{
				toolTip.Dispose();
				toolTip = null;
			}
			Stack.Remove(this);
			if (target != null)
			{
				target.Dispose();
				target = null;
			}
		}
		base.Dispose(disposing);
	}

	private int GetVirtualHeight()
	{
		if (Parent is Container && (Parent as Container).AutoScroll)
		{
			int num = 0;
			foreach (Control control in Controls)
			{
				if ((control.Anchor & Anchors.Bottom) != Anchors.Bottom && control.Visible && control.Top + control.Height > num)
				{
					num = control.Top + control.Height;
				}
			}
			if (num < Height)
			{
				num = Height;
			}
			return num;
		}
		return Height;
	}

	private int GetVirtualWidth()
	{
		if (Parent is Container && (Parent as Container).AutoScroll)
		{
			int num = 0;
			foreach (Control control in Controls)
			{
				if ((control.Anchor & Anchors.Right) != Anchors.Right && control.Visible && control.Left + control.Width > num)
				{
					num = control.Left + control.Width;
				}
			}
			if (num < Width)
			{
				num = Width;
			}
			return num;
		}
		return Width;
	}

	private Rectangle GetClippingRect(Control c)
	{
		Rectangle empty = Rectangle.Empty;
		empty = new Rectangle(c.OriginLeft - root.AbsoluteLeft, c.OriginTop - root.AbsoluteTop, c.OriginWidth, c.OriginHeight);
		int num = empty.Left;
		int num2 = empty.Right;
		int num3 = empty.Top;
		int num4 = empty.Bottom;
		for (Control control = c.Parent; control != null; control = control.Parent)
		{
			int num5 = control.OriginLeft - root.AbsoluteLeft;
			int num6 = control.OriginTop - root.AbsoluteTop;
			int num7 = num5 + control.OriginWidth;
			int num8 = num6 + control.OriginHeight;
			if (num < num5)
			{
				num = num5;
			}
			if (num3 < num6)
			{
				num3 = num6;
			}
			if (num2 > num7)
			{
				num2 = num7;
			}
			if (num4 > num8)
			{
				num4 = num8;
			}
		}
		int num9 = num2 - num;
		int num10 = num4 - num3;
		if (num < 0)
		{
			num = 0;
		}
		if (num3 < 0)
		{
			num3 = 0;
		}
		if (num9 < 0)
		{
			num9 = 0;
		}
		if (num10 < 0)
		{
			num10 = 0;
		}
		if (num > root.Width)
		{
			num = root.Width;
		}
		if (num3 > root.Height)
		{
			num3 = root.Height;
		}
		if (num9 > root.Width)
		{
			num9 = root.Width;
		}
		if (num10 > root.Height)
		{
			num10 = root.Height;
		}
		return new Rectangle(num, num3, num9, num10);
	}

	private RenderTarget2D CreateRenderTarget(int width, int height)
	{
		if (width > 0 && height > 0)
		{
			return new RenderTarget2D(Manager.GraphicsDevice, width, height, mipMap: false, SurfaceFormat.Color, DepthFormat.None, Manager.GraphicsDevice.PresentationParameters.MultiSampleCount, RenderTargetUsage.DiscardContents);
		}
		return null;
	}

	internal virtual void PrepareTexture(Renderer renderer, GameTime gameTime)
	{
		if (!visible || !invalidated)
		{
			return;
		}
		OnDrawTexture(new DrawEventArgs(renderer, new Rectangle(0, 0, OriginWidth, OriginHeight), gameTime));
		if (target == null || target.Width < OriginWidth || target.Height < OriginHeight)
		{
			if (target != null)
			{
				target.Dispose();
				target = null;
			}
			int num = OriginWidth + (Manager.TextureResizeIncrement - OriginWidth % Manager.TextureResizeIncrement);
			int num2 = OriginHeight + (Manager.TextureResizeIncrement - OriginHeight % Manager.TextureResizeIncrement);
			if (num2 > Manager.TargetHeight)
			{
				num2 = Manager.TargetHeight;
			}
			if (num > Manager.TargetWidth)
			{
				num = Manager.TargetWidth;
			}
			target = CreateRenderTarget(num, num2);
		}
		if (target != null)
		{
			Manager.GraphicsDevice.SetRenderTarget(target);
			target.GraphicsDevice.Clear(backColor);
			Rectangle rect = new Rectangle(0, 0, OriginWidth, OriginHeight);
			DrawControls(renderer, rect, gameTime, firstDetach: false);
			Manager.GraphicsDevice.SetRenderTarget(null);
		}
		invalidated = false;
	}

	private bool CheckDetached(Control c)
	{
		for (Control control = c.Parent; control != null; control = control.Parent)
		{
			if (control.Detached)
			{
				return true;
			}
		}
		return c.Detached;
	}

	private void DrawChildControls(Renderer renderer, GameTime gameTime, bool firstDetachedLevel)
	{
		if (controls == null)
		{
			return;
		}
		foreach (Control control in controls)
		{
			if (((control.Root == control.Parent && !control.Detached) || control.Root != control.Parent) && AbsoluteRect.Intersects(control.AbsoluteRect) && control.visible)
			{
				Rectangle scissorRectangle = Manager.GraphicsDevice.ScissorRectangle;
				Manager.GraphicsDevice.ScissorRectangle = GetClippingRect(control);
				Rectangle rectangle = new Rectangle(control.OriginLeft - root.AbsoluteLeft, control.OriginTop - root.AbsoluteTop, control.OriginWidth, control.OriginHeight);
				if (control.Root != control.Parent && ((!control.Detached && CheckDetached(control)) || firstDetachedLevel))
				{
					rectangle = new Rectangle(control.OriginLeft, control.OriginTop, control.OriginWidth, control.OriginHeight);
					Manager.GraphicsDevice.ScissorRectangle = rectangle;
				}
				renderer.Begin(BlendingMode.Default);
				control.DrawingRect = rectangle;
				control.DrawControl(renderer, rectangle, gameTime);
				DrawEventArgs drawEventArgs = new DrawEventArgs();
				drawEventArgs.Rectangle = rectangle;
				drawEventArgs.Renderer = renderer;
				drawEventArgs.GameTime = gameTime;
				control.OnDraw(drawEventArgs);
				renderer.End();
				control.DrawChildControls(renderer, gameTime, firstDetachedLevel);
				control.DrawOutline(renderer, child: true);
				Manager.GraphicsDevice.ScissorRectangle = scissorRectangle;
			}
		}
	}

	private void DrawControls(Renderer renderer, Rectangle rect, GameTime gameTime, bool firstDetach)
	{
		renderer.Begin(BlendingMode.Default);
		DrawingRect = rect;
		DrawControl(renderer, rect, gameTime);
		DrawEventArgs drawEventArgs = new DrawEventArgs();
		drawEventArgs.Rectangle = rect;
		drawEventArgs.Renderer = renderer;
		drawEventArgs.GameTime = gameTime;
		OnDraw(drawEventArgs);
		renderer.End();
		DrawChildControls(renderer, gameTime, firstDetach);
	}

	private void DrawDetached(Control control, Renderer renderer, GameTime gameTime)
	{
		if (control.Controls == null)
		{
			return;
		}
		foreach (Control control2 in control.Controls)
		{
			if (control2.Detached && control2.Visible)
			{
				control2.DrawControls(renderer, new Rectangle(control2.OriginLeft, control2.OriginTop, control2.OriginWidth, control2.OriginHeight), gameTime, firstDetach: true);
			}
		}
	}

	internal virtual void Render(Renderer renderer, GameTime gameTime)
	{
		if (visible && target != null)
		{
			renderer.Begin(BlendingMode.Default);
			renderer.Draw(target, OriginLeft, OriginTop, new Rectangle(0, 0, OriginWidth, OriginHeight), Color.FromNonPremultiplied(255, 255, 255, Alpha));
			renderer.End();
			DrawDetached(this, renderer, gameTime);
			DrawOutline(renderer, child: false);
		}
	}

	private void DrawOutline(Renderer renderer, bool child)
	{
		if (!OutlineRect.IsEmpty)
		{
			Rectangle rectangle = OutlineRect;
			if (child)
			{
				rectangle = new Rectangle(OutlineRect.Left + (parent.AbsoluteLeft - root.AbsoluteLeft), OutlineRect.Top + (parent.AbsoluteTop - root.AbsoluteTop), OutlineRect.Width, OutlineRect.Height);
			}
			Texture2D resource = Manager.Skin.Controls["Control.Outline"].Layers[0].Image.Resource;
			int num = resizerSize;
			Rectangle destination = new Rectangle(rectangle.Left + leftModifier, rectangle.Top + topModifier, rectangle.Width, num);
			Rectangle destination2 = new Rectangle(rectangle.Left + leftModifier, rectangle.Top + num + topModifier, resizerSize, rectangle.Height - 2 * num);
			Rectangle destination3 = new Rectangle(rectangle.Right - num + leftModifier, rectangle.Top + num + topModifier, num, rectangle.Height - 2 * num);
			Rectangle destination4 = new Rectangle(rectangle.Left + leftModifier, rectangle.Bottom - num + topModifier, rectangle.Width, num);
			Color color = Manager.Skin.Controls["Control.Outline"].Layers[0].States.Enabled.Color;
			renderer.Begin(BlendingMode.Default);
			if ((ResizeEdge & Anchors.Top) == Anchors.Top || !partialOutline)
			{
				renderer.Draw(resource, destination, color);
			}
			if ((ResizeEdge & Anchors.Left) == Anchors.Left || !partialOutline)
			{
				renderer.Draw(resource, destination2, color);
			}
			if ((ResizeEdge & Anchors.Right) == Anchors.Right || !partialOutline)
			{
				renderer.Draw(resource, destination3, color);
			}
			if ((ResizeEdge & Anchors.Bottom) == Anchors.Bottom || !partialOutline)
			{
				renderer.Draw(resource, destination4, color);
			}
			renderer.End();
		}
		else if (DesignMode && Focused)
		{
			Rectangle rectangle = ControlRect;
			if (child)
			{
				rectangle = new Rectangle(rectangle.Left + (parent.AbsoluteLeft - root.AbsoluteLeft), rectangle.Top + (parent.AbsoluteTop - root.AbsoluteTop), rectangle.Width, rectangle.Height);
			}
			Texture2D resource = Manager.Skin.Controls["Control.Outline"].Layers[0].Image.Resource;
			int num = resizerSize;
			Rectangle destination = new Rectangle(rectangle.Left + leftModifier, rectangle.Top + topModifier, rectangle.Width, num);
			Rectangle destination2 = new Rectangle(rectangle.Left + leftModifier, rectangle.Top + num + topModifier, resizerSize, rectangle.Height - 2 * num);
			Rectangle destination3 = new Rectangle(rectangle.Right - num + leftModifier, rectangle.Top + num + topModifier, num, rectangle.Height - 2 * num);
			Rectangle destination4 = new Rectangle(rectangle.Left + leftModifier, rectangle.Bottom - num + topModifier, rectangle.Width, num);
			Color color = Manager.Skin.Controls["Control.Outline"].Layers[0].States.Enabled.Color;
			renderer.Begin(BlendingMode.Default);
			renderer.Draw(resource, destination, color);
			renderer.Draw(resource, destination2, color);
			renderer.Draw(resource, destination3, color);
			renderer.Draw(resource, destination4, color);
			renderer.End();
		}
	}

	public virtual void SetPosition(int left, int top)
	{
		this.left = left;
		this.top = top;
	}

	public virtual void SetSize(int width, int height)
	{
		this.width = width;
		this.height = height;
	}

	internal void SetAnchorMargins()
	{
		if (Parent != null)
		{
			anchorMargins.Left = Left;
			anchorMargins.Top = Top;
			anchorMargins.Right = Parent.VirtualWidth - Width - Left;
			anchorMargins.Bottom = Parent.VirtualHeight - Height - Top;
		}
		else
		{
			anchorMargins = default(Margins);
		}
	}

	private void ProcessAnchor(ResizeEventArgs e)
	{
		if ((Anchor & Anchors.Right) == Anchors.Right && (Anchor & Anchors.Left) != Anchors.Left)
		{
			Left = Parent.VirtualWidth - Width - anchorMargins.Right;
		}
		else if ((Anchor & Anchors.Right) == Anchors.Right && (Anchor & Anchors.Left) == Anchors.Left)
		{
			Width = Parent.VirtualWidth - Left - anchorMargins.Right;
		}
		else if ((Anchor & Anchors.Right) != Anchors.Right && (Anchor & Anchors.Left) != Anchors.Left)
		{
			int num = e.Width - e.OldWidth;
			if (e.Width % 2 != 0 && num != 0)
			{
				num += num / Math.Abs(num);
			}
			Left += num / 2;
		}
		if ((Anchor & Anchors.Bottom) == Anchors.Bottom && (Anchor & Anchors.Top) != Anchors.Top)
		{
			Top = Parent.VirtualHeight - Height - anchorMargins.Bottom;
		}
		else if ((Anchor & Anchors.Bottom) == Anchors.Bottom && (Anchor & Anchors.Top) == Anchors.Top)
		{
			Height = Parent.VirtualHeight - Top - anchorMargins.Bottom;
		}
		else if ((Anchor & Anchors.Bottom) != Anchors.Bottom && (Anchor & Anchors.Top) != Anchors.Top)
		{
			int num = e.Height - e.OldHeight;
			if (e.Height % 2 != 0 && num != 0)
			{
				num += num / Math.Abs(num);
			}
			Top += num / 2;
		}
	}

	public override void Init()
	{
		base.Init();
		OnMove(new MoveEventArgs());
		OnResize(new ResizeEventArgs());
	}

	protected internal virtual void InitSkin()
	{
		if (Manager != null && Manager.Skin != null && Manager.Skin.Controls != null)
		{
			SkinControl skinControl = Manager.Skin.Controls[Utilities.DeriveControlName(this)];
			if (skinControl != null)
			{
				Skin = new SkinControl(skinControl);
			}
			else
			{
				Skin = new SkinControl(Manager.Skin.Controls["Control"]);
			}
			return;
		}
		throw new Exception("Control skin cannot be initialized. No skin loaded.");
	}

	protected virtual void SetDefaultSize(int width, int height)
	{
		if (skin.DefaultSize.Width > 0)
		{
			Width = skin.DefaultSize.Width;
		}
		else
		{
			Width = width;
		}
		if (skin.DefaultSize.Height > 0)
		{
			Height = skin.DefaultSize.Height;
		}
		else
		{
			Height = height;
		}
	}

	protected virtual void SetMinimumSize(int minimumWidth, int minimumHeight)
	{
		if (skin.MinimumSize.Width > 0)
		{
			MinimumWidth = skin.MinimumSize.Width;
		}
		else
		{
			MinimumWidth = minimumWidth;
		}
		if (skin.MinimumSize.Height > 0)
		{
			MinimumHeight = skin.MinimumSize.Height;
		}
		else
		{
			MinimumHeight = minimumHeight;
		}
	}

	protected internal void OnDeviceSettingsChanged(DeviceEventArgs e)
	{
		if (!e.Handled)
		{
			Invalidate();
		}
	}

	protected virtual void DrawControl(Renderer renderer, Rectangle rect, GameTime gameTime)
	{
		if (backColor != UndefinedColor && backColor != Color.Transparent)
		{
			renderer.Draw(Manager.Skin.Images["Control"].Resource, rect, backColor);
		}
		renderer.DrawLayer(this, skin.Layers[0], rect);
	}

	protected internal override void Update(GameTime gameTime)
	{
		base.Update(gameTime);
		ToolTipUpdate();
		if (controls == null)
		{
			return;
		}
		ControlsList controlsList = new ControlsList();
		controlsList.AddRange(controls);
		foreach (Control item in controlsList)
		{
			item.Update(gameTime);
		}
		controlsList.Clear();
	}

	protected internal virtual void CheckLayer(SkinControl skin, string layer)
	{
		if (skin == null || skin.Layers == null || skin.Layers.Count <= 0 || skin.Layers[layer] == null)
		{
			throw new Exception("Unable to read skin layer \"" + layer + "\" for control \"" + Utilities.DeriveControlName(this) + "\".");
		}
	}

	protected internal virtual void CheckLayer(SkinControl skin, int layer)
	{
		if (skin == null || skin.Layers == null || skin.Layers.Count <= 0 || skin.Layers[layer] == null)
		{
			throw new Exception("Unable to read skin layer with index \"" + layer + "\" for control \"" + Utilities.DeriveControlName(this) + "\".");
		}
	}

	public virtual Control GetControl(string name)
	{
		Control control = null;
		foreach (Control control2 in Controls)
		{
			if (control2.Name.ToLower() == name.ToLower())
			{
				control = control2;
				break;
			}
			control = control2.GetControl(name);
			if (control != null)
			{
				break;
			}
		}
		return control;
	}

	public virtual void Add(Control control)
	{
		if (control != null && !controls.Contains(control))
		{
			if (control.Parent != null)
			{
				control.Parent.Remove(control);
			}
			else
			{
				Manager.Remove(control);
			}
			control.Manager = Manager;
			control.parent = this;
			control.Root = root;
			control.Enabled = (Enabled ? control.Enabled : Enabled);
			controls.Add(control);
			virtualHeight = GetVirtualHeight();
			virtualWidth = GetVirtualWidth();
			Manager.DeviceSettingsChanged += control.OnDeviceSettingsChanged;
			Manager.SkinChanging += control.OnSkinChanging;
			Manager.SkinChanged += control.OnSkinChanged;
			Resize += control.OnParentResize;
			control.SetAnchorMargins();
			if (!Suspended)
			{
				OnParentChanged(new EventArgs());
			}
		}
	}

	public virtual void AddRange(List<Control> controlList)
	{
		int num = 0;
		int num2 = 0;
		foreach (Control control in controlList)
		{
			if (control != null && !controls.Contains(control))
			{
				if (control.Parent != null)
				{
					control.Parent.Remove(control);
				}
				else
				{
					Manager.Remove(control);
				}
				control.Manager = Manager;
				control.parent = this;
				control.Root = root;
				control.Enabled = (Enabled ? control.Enabled : Enabled);
				controls.Add(control);
				if ((control.Anchor & Anchors.Bottom) != Anchors.Bottom && control.Visible && control.Top + control.Height > num)
				{
					num = control.Top + control.Height;
				}
				if ((control.Anchor & Anchors.Right) != Anchors.Right && control.Visible && control.Left + control.Width > num2)
				{
					num2 = control.Left + control.Width;
				}
				Manager.DeviceSettingsChanged += control.OnDeviceSettingsChanged;
				Manager.SkinChanging += control.OnSkinChanging;
				Manager.SkinChanged += control.OnSkinChanged;
				Resize += control.OnParentResize;
			}
		}
		if (num < Height)
		{
			num = Height;
		}
		if (num2 < Width)
		{
			num2 = Width;
		}
		if (Parent is Container && (Parent as Container).AutoScroll)
		{
			virtualHeight = num;
			virtualWidth = num2;
		}
		else
		{
			virtualHeight = Height;
			virtualWidth = Width;
		}
		foreach (Control control2 in controlList)
		{
			control2.SetAnchorMargins();
		}
		if (!Suspended)
		{
			OnParentChanged(new EventArgs());
		}
	}

	public virtual void Remove(Control control)
	{
		if (control == null)
		{
			return;
		}
		if (control.Focused)
		{
			if (control.Root != null)
			{
				control.Root.Focused = true;
			}
			control.Focused = false;
		}
		controls.Remove(control);
		control.parent = null;
		control.Root = control;
		Resize -= control.OnParentResize;
		Manager.DeviceSettingsChanged -= control.OnDeviceSettingsChanged;
		Manager.SkinChanging -= control.OnSkinChanging;
		Manager.SkinChanged -= control.OnSkinChanged;
		if (!Suspended)
		{
			OnParentChanged(new EventArgs());
		}
	}

	public virtual bool Contains(Control control, bool recursively)
	{
		if (Controls != null)
		{
			foreach (Control control2 in Controls)
			{
				if (control2 == control)
				{
					return true;
				}
				if (recursively && control2.Contains(control, recursively: true))
				{
					return true;
				}
			}
		}
		return false;
	}

	public virtual void Invalidate()
	{
		invalidated = true;
		if (parent != null)
		{
			parent.Invalidate();
		}
	}

#if ANDROID
	internal void ResetGraphics()
	{
		// Cached control targets are generated resources too. A clean control
		// would otherwise keep sampling its lost target without repainting it.
		target?.Dispose();
		target = null;
		invalidated = true;
		foreach (Control child in controls)
		{
			child.ResetGraphics();
		}
	}
#endif

	public virtual void BringToFront()
	{
		if (Manager != null)
		{
			Manager.BringToFront(this);
		}
	}

	public virtual void SendToBack()
	{
		if (Manager != null)
		{
			Manager.SendToBack(this);
		}
	}

	public virtual void Show()
	{
		Visible = true;
	}

	public virtual void Hide()
	{
		Visible = false;
	}

	public virtual void Refresh()
	{
		OnMove(new MoveEventArgs(left, top, left, top));
		OnResize(new ResizeEventArgs(width, height, width, height));
	}

	public virtual void SendMessage(Message message, EventArgs e)
	{
		MessageProcess(message, e);
	}

	protected virtual void MessageProcess(Message message, EventArgs e)
	{
		switch (message)
		{
		case Message.Click:
			ClickProcess(e as MouseEventArgs);
			break;
		case Message.MouseDown:
			MouseDownProcess(e as MouseEventArgs);
			break;
		case Message.MouseUp:
			MouseUpProcess(e as MouseEventArgs);
			break;
		case Message.MousePress:
			MousePressProcess(e as MouseEventArgs);
			break;
		case Message.MouseMove:
			MouseMoveProcess(e as MouseEventArgs);
			break;
		case Message.MouseWheel:
			MouseWheelProcess(e as MouseEventArgs);
			break;
		case Message.MouseOver:
			MouseOverProcess(e as MouseEventArgs);
			break;
		case Message.MouseOut:
			MouseOutProcess(e as MouseEventArgs);
			break;
		case Message.GamePadDown:
			GamePadDownProcess(e as GamePadEventArgs);
			break;
		case Message.GamePadUp:
			GamePadUpProcess(e as GamePadEventArgs);
			break;
		case Message.GamePadPress:
			GamePadPressProcess(e as GamePadEventArgs);
			break;
		case Message.KeyDown:
			KeyDownProcess(e as KeyEventArgs);
			break;
		case Message.KeyUp:
			KeyUpProcess(e as KeyEventArgs);
			break;
		case Message.KeyPress:
			KeyPressProcess(e as KeyEventArgs);
			break;
		}
	}

	private void GamePadPressProcess(GamePadEventArgs e)
	{
		Invalidate();
		if (!Suspended)
		{
			OnGamePadPress(e);
		}
	}

	private void GamePadUpProcess(GamePadEventArgs e)
	{
		Invalidate();
		if (e.Button == GamePadActions.Press && pressed[(int)e.Button])
		{
			pressed[(int)e.Button] = false;
		}
		if (!Suspended)
		{
			OnGamePadUp(e);
		}
		if (e.Button == GamePadActions.ContextMenu && !e.Handled && contextMenu != null)
		{
			contextMenu.Show(this, AbsoluteLeft + 8, AbsoluteTop + 8);
		}
	}

	private void GamePadDownProcess(GamePadEventArgs e)
	{
		Invalidate();
		ToolTipOut();
		if (e.Button == GamePadActions.Press && !IsPressed)
		{
			pressed[(int)e.Button] = true;
		}
		if (!Suspended)
		{
			OnGamePadDown(e);
		}
	}

	private void KeyPressProcess(KeyEventArgs e)
	{
		Invalidate();
		if (!Suspended)
		{
			OnKeyPress(e);
		}
	}

	private void KeyDownProcess(KeyEventArgs e)
	{
		Invalidate();
		ToolTipOut();
		if (e.Key == Keys.Space && !IsPressed)
		{
			pressed[0] = true;
		}
		if (!Suspended)
		{
			OnKeyDown(e);
		}
	}

	private void KeyUpProcess(KeyEventArgs e)
	{
		Invalidate();
		if (e.Key == Keys.Space && pressed[0])
		{
			pressed[0] = false;
		}
		if (!Suspended)
		{
			OnKeyUp(e);
		}
		if (e.Key == Keys.Apps && !e.Handled && contextMenu != null)
		{
			contextMenu.Show(this, AbsoluteLeft + 8, AbsoluteTop + 8);
		}
	}

	private void MouseDownProcess(MouseEventArgs e)
	{
		Invalidate();
		pressed[(int)e.Button] = true;
		if (e.Button == MouseButton.Left)
		{
			pressSpot = new Point(TransformPosition(e).Position.X, TransformPosition(e).Position.Y);
			if (CheckResizableArea(e.Position))
			{
				pressDiff[0] = pressSpot.X;
				pressDiff[1] = pressSpot.Y;
				pressDiff[2] = Width - pressSpot.X;
				pressDiff[3] = Height - pressSpot.Y;
				IsResizing = true;
				if (outlineResizing)
				{
					OutlineRect = ControlRect;
				}
				if (!Suspended)
				{
					OnResizeBegin(e);
				}
			}
			else if (CheckMovableArea(e.Position))
			{
				IsMoving = true;
				if (outlineMoving)
				{
					OutlineRect = ControlRect;
				}
				if (!Suspended)
				{
					OnMoveBegin(e);
				}
			}
		}
		ToolTipOut();
		if (!Suspended)
		{
			OnMouseDown(TransformPosition(e));
		}
	}

	private void MouseUpProcess(MouseEventArgs e)
	{
		Invalidate();
		if (!pressed[(int)e.Button] && !isMoving && !isResizing)
		{
			return;
		}
		pressed[(int)e.Button] = false;
		if (e.Button == MouseButton.Left)
		{
			if (IsResizing)
			{
				IsResizing = false;
				if (outlineResizing)
				{
					Left = OutlineRect.Left;
					Top = OutlineRect.Top;
					Width = OutlineRect.Width;
					Height = OutlineRect.Height;
					OutlineRect = Rectangle.Empty;
				}
				if (!Suspended)
				{
					OnResizeEnd(e);
				}
			}
			else if (IsMoving)
			{
				IsMoving = false;
				if (outlineMoving)
				{
					Left = OutlineRect.Left;
					Top = OutlineRect.Top;
					OutlineRect = Rectangle.Empty;
				}
				if (!Suspended)
				{
					OnMoveEnd(e);
				}
			}
		}
		if (!Suspended)
		{
			OnMouseUp(TransformPosition(e));
		}
	}

	private void MousePressProcess(MouseEventArgs e)
	{
		if (pressed[(int)e.Button] && !IsMoving && !IsResizing && !Suspended)
		{
			OnMousePress(TransformPosition(e));
		}
	}

	private void MouseOverProcess(MouseEventArgs e)
	{
		Invalidate();
		hovered = true;
		ToolTipOver();
		if (cursor != null && Manager.Cursor != cursor)
		{
			Manager.Cursor = cursor;
		}
		if (!Suspended)
		{
			OnMouseOver(e);
		}
	}

	private void MouseOutProcess(MouseEventArgs e)
	{
		Invalidate();
		hovered = false;
		ToolTipOut();
		Manager.Cursor = Manager.Skin.Cursors["Default"].Resource;
		if (!Suspended)
		{
			OnMouseOut(e);
		}
	}

	private void MouseMoveProcess(MouseEventArgs e)
	{
		if (CheckPosition(e.Position) && !inside)
		{
			inside = true;
			Invalidate();
		}
		else if (!CheckPosition(e.Position) && inside)
		{
			inside = false;
			Invalidate();
		}
		PerformResize(e);
		if (!IsResizing && IsMoving)
		{
			int num = ((parent != null) ? parent.AbsoluteLeft : 0);
			int num2 = ((parent != null) ? parent.AbsoluteTop : 0);
			int x = e.Position.X - num - pressSpot.X - leftModifier;
			int y = e.Position.Y - num2 - pressSpot.Y - topModifier;
			if (!Suspended)
			{
				MoveEventArgs moveEventArgs = new MoveEventArgs(x, y, Left, Top);
				OnValidateMove(moveEventArgs);
				x = moveEventArgs.Left;
				y = moveEventArgs.Top;
			}
			if (outlineMoving)
			{
				OutlineRect = new Rectangle(x, y, OutlineRect.Width, OutlineRect.Height);
				if (parent != null)
				{
					parent.Invalidate();
				}
			}
			else
			{
				Left = x;
				Top = y;
			}
		}
		if (!Suspended)
		{
			OnMouseMove(TransformPosition(e));
		}
	}

	private void MouseWheelProcess(MouseEventArgs e)
	{
		if (!Suspended)
		{
			OnMouseWheel(e);
		}
	}

	private void ClickProcess(EventArgs e)
	{
		long num = (long)TimeSpan.FromTicks(DateTime.Now.Ticks).TotalMilliseconds;
		MouseEventArgs mouseEventArgs = ((e is MouseEventArgs) ? ((MouseEventArgs)e) : new MouseEventArgs());
		if (doubleClickTimer == 0 || num - doubleClickTimer > Manager.DoubleClickTime || !doubleClicks)
		{
			TimeSpan timeSpan = new TimeSpan(DateTime.Now.Ticks);
			doubleClickTimer = (long)timeSpan.TotalMilliseconds;
			doubleClickButton = mouseEventArgs.Button;
			if (!Suspended)
			{
				OnClick(e);
			}
		}
		else if (num - doubleClickTimer <= Manager.DoubleClickTime && mouseEventArgs.Button == doubleClickButton && mouseEventArgs.Button != 0)
		{
			doubleClickTimer = 0L;
			if (!Suspended)
			{
				OnDoubleClick(e);
			}
		}
		else
		{
			doubleClickButton = MouseButton.None;
		}
		if (mouseEventArgs.Button == MouseButton.Right && contextMenu != null && !e.Handled)
		{
			contextMenu.Show(this, mouseEventArgs.Position.X, mouseEventArgs.Position.Y);
		}
	}

	private void ToolTipUpdate()
	{
		if (Manager.ToolTipsEnabled && toolTip != null && tooltipTimer > 0 && TimeSpan.FromTicks(DateTime.Now.Ticks).TotalMilliseconds - (double)tooltipTimer >= (double)Manager.ToolTipDelay)
		{
			tooltipTimer = 0L;
			toolTip.Visible = true;
			Manager.Add(toolTip);
		}
	}

	private void ToolTipOver()
	{
		if (Manager.ToolTipsEnabled && toolTip != null && tooltipTimer == 0)
		{
			TimeSpan timeSpan = new TimeSpan(DateTime.Now.Ticks);
			tooltipTimer = (long)timeSpan.TotalMilliseconds;
		}
	}

	private void ToolTipOut()
	{
		if (Manager.ToolTipsEnabled && toolTip != null)
		{
			tooltipTimer = 0L;
			toolTip.Visible = false;
			Manager.Remove(toolTip);
		}
	}

	private bool CheckPosition(Point pos)
	{
		if (pos.X >= AbsoluteLeft && pos.X < AbsoluteLeft + Width && pos.Y >= AbsoluteTop && pos.Y < AbsoluteTop + Height)
		{
			return true;
		}
		return false;
	}

	private bool CheckMovableArea(Point pos)
	{
		if (movable)
		{
			Rectangle rectangle = movableArea;
			if (rectangle == Rectangle.Empty)
			{
				rectangle = new Rectangle(0, 0, width, height);
			}
			pos.X -= AbsoluteLeft;
			pos.Y -= AbsoluteTop;
			if (pos.X >= rectangle.X && pos.X < rectangle.X + rectangle.Width && pos.Y >= rectangle.Y && pos.Y < rectangle.Y + rectangle.Height)
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckResizableArea(Point pos)
	{
		if (resizable)
		{
			pos.X -= AbsoluteLeft;
			pos.Y -= AbsoluteTop;
			if ((pos.X >= 0 && pos.X < resizerSize && pos.Y >= 0 && pos.Y < Height) || (pos.X >= Width - resizerSize && pos.X < Width && pos.Y >= 0 && pos.Y < Height) || (pos.Y >= 0 && pos.Y < resizerSize && pos.X >= 0 && pos.X < Width) || (pos.Y >= Height - resizerSize && pos.Y < Height && pos.X >= 0 && pos.X < Width))
			{
				return true;
			}
		}
		return false;
	}

	private MouseEventArgs TransformPosition(MouseEventArgs e)
	{
		MouseEventArgs mouseEventArgs = new MouseEventArgs(e);
		mouseEventArgs.Difference = e.Difference;
		mouseEventArgs.Position.X = mouseEventArgs.State.X - AbsoluteLeft;
		mouseEventArgs.Position.Y = mouseEventArgs.State.Y - AbsoluteTop;
		return mouseEventArgs;
	}

	private int CheckWidth(ref int w)
	{
		int result = 0;
		if (w > MaximumWidth)
		{
			result = MaximumWidth - w;
			w = MaximumWidth;
		}
		if (w < MinimumWidth)
		{
			result = MinimumWidth - w;
			w = MinimumWidth;
		}
		return result;
	}

	private int CheckHeight(ref int h)
	{
		int result = 0;
		if (h > MaximumHeight)
		{
			result = MaximumHeight - h;
			h = MaximumHeight;
		}
		if (h < MinimumHeight)
		{
			result = MinimumHeight - h;
			h = MinimumHeight;
		}
		return result;
	}

	private void PerformResize(MouseEventArgs e)
	{
		if (!resizable || IsMoving)
		{
			return;
		}
		if (!IsResizing)
		{
			GetResizePosition(e);
			Manager obj = Manager;
			Cursor cursor = (Cursor = GetResizeCursor());
			obj.Cursor = cursor;
		}
		if (!IsResizing)
		{
			return;
		}
		invalidated = true;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		if ((resizeArea == Alignment.TopCenter || resizeArea == Alignment.TopLeft || resizeArea == Alignment.TopRight) && (resizeEdge & Anchors.Top) == Anchors.Top)
		{
			flag = true;
		}
		else if ((resizeArea == Alignment.BottomCenter || resizeArea == Alignment.BottomLeft || resizeArea == Alignment.BottomRight) && (resizeEdge & Anchors.Bottom) == Anchors.Bottom)
		{
			flag2 = true;
		}
		if ((resizeArea == Alignment.MiddleLeft || resizeArea == Alignment.BottomLeft || resizeArea == Alignment.TopLeft) && (resizeEdge & Anchors.Left) == Anchors.Left)
		{
			flag3 = true;
		}
		else if ((resizeArea == Alignment.MiddleRight || resizeArea == Alignment.BottomRight || resizeArea == Alignment.TopRight) && (resizeEdge & Anchors.Right) == Anchors.Right)
		{
			flag4 = true;
		}
		int w = Width;
		int h = Height;
		int num = Left;
		int num2 = Top;
		if (outlineResizing && !OutlineRect.IsEmpty)
		{
			num = OutlineRect.Left;
			num2 = OutlineRect.Top;
			w = OutlineRect.Width;
			h = OutlineRect.Height;
		}
		int num3 = e.Position.X - ((parent != null) ? parent.AbsoluteLeft : 0);
		int num4 = e.Position.Y - ((parent != null) ? parent.AbsoluteTop : 0);
		if (flag3)
		{
			w = w + (num - num3) + leftModifier + pressDiff[0];
			num = num3 - leftModifier - pressDiff[0] - CheckWidth(ref w);
		}
		else if (flag4)
		{
			w = num3 - num - leftModifier + pressDiff[2];
			CheckWidth(ref w);
		}
		if (flag)
		{
			h = h + (num2 - num4) + topModifier + pressDiff[1];
			num2 = num4 - topModifier - pressDiff[1] - CheckHeight(ref h);
		}
		else if (flag2)
		{
			h = num4 - num2 - topModifier + pressDiff[3];
			CheckHeight(ref h);
		}
		if (!Suspended)
		{
			ResizeEventArgs resizeEventArgs = new ResizeEventArgs(w, h, Width, Height);
			OnValidateResize(resizeEventArgs);
			if (flag)
			{
				num2 += h - resizeEventArgs.Height;
			}
			if (flag3)
			{
				num += w - resizeEventArgs.Width;
			}
			w = resizeEventArgs.Width;
			h = resizeEventArgs.Height;
		}
		if (outlineResizing)
		{
			OutlineRect = new Rectangle(num, num2, w, h);
			if (parent != null)
			{
				parent.Invalidate();
			}
		}
		else
		{
			Width = w;
			Height = h;
			Top = num2;
			Left = num;
		}
	}

	private Cursor GetResizeCursor()
	{
		Cursor cursor = Cursor;
		return resizeArea switch
		{
			Alignment.TopCenter => ((resizeEdge & Anchors.Top) == Anchors.Top) ? Manager.Skin.Cursors["Vertical"].Resource : Cursor, 
			Alignment.BottomCenter => ((resizeEdge & Anchors.Bottom) == Anchors.Bottom) ? Manager.Skin.Cursors["Vertical"].Resource : Cursor, 
			Alignment.MiddleLeft => ((resizeEdge & Anchors.Left) == Anchors.Left) ? Manager.Skin.Cursors["Horizontal"].Resource : Cursor, 
			Alignment.MiddleRight => ((resizeEdge & Anchors.Right) == Anchors.Right) ? Manager.Skin.Cursors["Horizontal"].Resource : Cursor, 
			Alignment.TopLeft => ((resizeEdge & Anchors.Left) == Anchors.Left && (resizeEdge & Anchors.Top) == Anchors.Top) ? Manager.Skin.Cursors["DiagonalLeft"].Resource : Cursor, 
			Alignment.BottomRight => ((resizeEdge & Anchors.Bottom) == Anchors.Bottom && (resizeEdge & Anchors.Right) == Anchors.Right) ? Manager.Skin.Cursors["DiagonalLeft"].Resource : Cursor, 
			Alignment.TopRight => ((resizeEdge & Anchors.Top) == Anchors.Top && (resizeEdge & Anchors.Right) == Anchors.Right) ? Manager.Skin.Cursors["DiagonalRight"].Resource : Cursor, 
			Alignment.BottomLeft => ((resizeEdge & Anchors.Bottom) == Anchors.Bottom && (resizeEdge & Anchors.Left) == Anchors.Left) ? Manager.Skin.Cursors["DiagonalRight"].Resource : Cursor, 
			_ => Manager.Skin.Cursors["Default"].Resource, 
		};
	}

	private void GetResizePosition(MouseEventArgs e)
	{
		int num = e.Position.X - AbsoluteLeft;
		int num2 = e.Position.Y - AbsoluteTop;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		resizeArea = Alignment.None;
		if (CheckResizableArea(e.Position))
		{
			if (num < resizerSize)
			{
				flag = true;
			}
			if (num >= Width - resizerSize)
			{
				flag3 = true;
			}
			if (num2 < resizerSize)
			{
				flag2 = true;
			}
			if (num2 >= Height - resizerSize)
			{
				flag4 = true;
			}
			if (flag && flag2)
			{
				resizeArea = Alignment.TopLeft;
			}
			else if (flag && flag4)
			{
				resizeArea = Alignment.BottomLeft;
			}
			else if (flag3 && flag2)
			{
				resizeArea = Alignment.TopRight;
			}
			else if (flag3 && flag4)
			{
				resizeArea = Alignment.BottomRight;
			}
			else if (flag)
			{
				resizeArea = Alignment.MiddleLeft;
			}
			else if (flag2)
			{
				resizeArea = Alignment.TopCenter;
			}
			else if (flag3)
			{
				resizeArea = Alignment.MiddleRight;
			}
			else if (flag4)
			{
				resizeArea = Alignment.BottomCenter;
			}
		}
		else
		{
			resizeArea = Alignment.None;
		}
	}

	protected virtual void OnMouseUp(MouseEventArgs e)
	{
		if (this.MouseUp != null)
		{
			this.MouseUp(this, e);
		}
	}

	protected virtual void OnMouseDown(MouseEventArgs e)
	{
		if (this.MouseDown != null)
		{
			this.MouseDown(this, e);
		}
	}

	protected virtual void OnMouseMove(MouseEventArgs e)
	{
		if (this.MouseMove != null)
		{
			this.MouseMove(this, e);
		}
	}

	protected virtual void OnMouseWheel(MouseEventArgs e)
	{
		if (this.MouseWheel != null)
		{
			this.MouseWheel(this, e);
		}
	}

	protected virtual void OnMouseOver(MouseEventArgs e)
	{
		if (this.MouseOver != null)
		{
			this.MouseOver(this, e);
		}
	}

	protected virtual void OnMouseOut(MouseEventArgs e)
	{
		if (this.MouseOut != null)
		{
			this.MouseOut(this, e);
		}
	}

	protected virtual void OnClick(EventArgs e)
	{
		if (this.Click != null)
		{
			this.Click(this, e);
		}
	}

	protected virtual void OnDoubleClick(EventArgs e)
	{
		if (this.DoubleClick != null)
		{
			this.DoubleClick(this, e);
		}
	}

	protected virtual void OnMove(MoveEventArgs e)
	{
		if (parent != null)
		{
			parent.Invalidate();
		}
		if (this.Move != null)
		{
			this.Move(this, e);
		}
	}

	protected virtual void OnResize(ResizeEventArgs e)
	{
		Invalidate();
		if (this.Resize != null)
		{
			this.Resize(this, e);
		}
	}

	protected virtual void OnValidateResize(ResizeEventArgs e)
	{
		if (this.ValidateResize != null)
		{
			this.ValidateResize(this, e);
		}
	}

	protected virtual void OnValidateMove(MoveEventArgs e)
	{
		if (this.ValidateMove != null)
		{
			this.ValidateMove(this, e);
		}
	}

	protected virtual void OnMoveBegin(EventArgs e)
	{
		if (this.MoveBegin != null)
		{
			this.MoveBegin(this, e);
		}
	}

	protected virtual void OnMoveEnd(EventArgs e)
	{
		if (this.MoveEnd != null)
		{
			this.MoveEnd(this, e);
		}
	}

	protected virtual void OnResizeBegin(EventArgs e)
	{
		if (this.ResizeBegin != null)
		{
			this.ResizeBegin(this, e);
		}
	}

	protected virtual void OnResizeEnd(EventArgs e)
	{
		if (this.ResizeEnd != null)
		{
			this.ResizeEnd(this, e);
		}
	}

	protected virtual void OnParentResize(object sender, ResizeEventArgs e)
	{
		ProcessAnchor(e);
	}

	protected virtual void OnKeyUp(KeyEventArgs e)
	{
		if (this.KeyUp != null)
		{
			this.KeyUp(this, e);
		}
	}

	protected virtual void OnKeyDown(KeyEventArgs e)
	{
		if (this.KeyDown != null)
		{
			this.KeyDown(this, e);
		}
	}

	protected virtual void OnKeyPress(KeyEventArgs e)
	{
		if (this.KeyPress != null)
		{
			this.KeyPress(this, e);
		}
	}

	protected virtual void OnGamePadUp(GamePadEventArgs e)
	{
		if (this.GamePadUp != null)
		{
			this.GamePadUp(this, e);
		}
	}

	protected virtual void OnGamePadDown(GamePadEventArgs e)
	{
		if (this.GamePadDown != null)
		{
			this.GamePadDown(this, e);
		}
	}

	protected virtual void OnGamePadPress(GamePadEventArgs e)
	{
		if (this.GamePadPress != null)
		{
			this.GamePadPress(this, e);
		}
	}

	protected internal void OnDraw(DrawEventArgs e)
	{
		if (this.Draw != null)
		{
			this.Draw(this, e);
		}
	}

	protected void OnDrawTexture(DrawEventArgs e)
	{
		if (this.DrawTexture != null)
		{
			this.DrawTexture(this, e);
		}
	}

	protected virtual void OnColorChanged(EventArgs e)
	{
		if (this.ColorChanged != null)
		{
			this.ColorChanged(this, e);
		}
	}

	protected virtual void OnTextColorChanged(EventArgs e)
	{
		if (this.TextColorChanged != null)
		{
			this.TextColorChanged(this, e);
		}
	}

	protected virtual void OnBackColorChanged(EventArgs e)
	{
		if (this.BackColorChanged != null)
		{
			this.BackColorChanged(this, e);
		}
	}

	protected virtual void OnTextChanged(EventArgs e)
	{
		if (this.TextChanged != null)
		{
			this.TextChanged(this, e);
		}
	}

	protected virtual void OnAnchorChanged(EventArgs e)
	{
		if (this.AnchorChanged != null)
		{
			this.AnchorChanged(this, e);
		}
	}

	protected internal virtual void OnSkinChanged(EventArgs e)
	{
		if (this.SkinChanged != null)
		{
			this.SkinChanged(this, e);
		}
	}

	protected internal virtual void OnSkinChanging(EventArgs e)
	{
		if (this.SkinChanging != null)
		{
			this.SkinChanging(this, e);
		}
	}

	protected virtual void OnParentChanged(EventArgs e)
	{
		if (this.ParentChanged != null)
		{
			this.ParentChanged(this, e);
		}
	}

	protected virtual void OnRootChanged(EventArgs e)
	{
		if (this.RootChanged != null)
		{
			this.RootChanged(this, e);
		}
	}

	protected virtual void OnVisibleChanged(EventArgs e)
	{
		if (this.VisibleChanged != null)
		{
			this.VisibleChanged(this, e);
		}
	}

	protected virtual void OnEnabledChanged(EventArgs e)
	{
		if (this.EnabledChanged != null)
		{
			this.EnabledChanged(this, e);
		}
	}

	protected virtual void OnAlphaChanged(EventArgs e)
	{
		if (this.AlphaChanged != null)
		{
			this.AlphaChanged(this, e);
		}
	}

	protected virtual void OnFocusLost(EventArgs e)
	{
		if (this.FocusLost != null)
		{
			this.FocusLost(this, e);
		}
	}

	protected virtual void OnFocusGained(EventArgs e)
	{
		if (this.FocusGained != null)
		{
			this.FocusGained(this, e);
		}
	}

	protected virtual void OnMousePress(MouseEventArgs e)
	{
		if (this.MousePress != null)
		{
			this.MousePress(this, e);
		}
	}
}
