using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Game.GUI.Controls;

public class Container : ClipControl
{
	private ScrollBar sbVert;

	private ScrollBar sbHorz;

	private bool sbVertEnabled = true;

	private bool sbHorzEnabled = true;

	private bool sbVertAlwaysShow = false;

	private bool sbHorzAlwaysShow = false;

	private MainMenu mainMenu;

	private ToolBarPanel toolBarPanel;

	private StatusBar statusBar;

	private bool autoScroll = false;

	private Control defaultControl = null;

	public virtual bool VerticalScrollBarEnabled
	{
		get
		{
			return sbVertEnabled;
		}
		set
		{
			sbVertEnabled = value;
		}
	}

	public virtual bool HorizontalScrollBarEnabled
	{
		get
		{
			return sbHorzEnabled;
		}
		set
		{
			sbHorzEnabled = value;
		}
	}

	public virtual bool VerticalScrollBarShow
	{
		get
		{
			return sbVertAlwaysShow;
		}
		set
		{
			sbVertAlwaysShow = value;
			CalcScrolling();
		}
	}

	public virtual bool HorizontalScrollBarShow
	{
		get
		{
			return sbHorzAlwaysShow;
		}
		set
		{
			sbHorzAlwaysShow = value;
			CalcScrolling();
		}
	}

	public virtual ScrollBarValue ScrollBarValue
	{
		get
		{
			ScrollBarValue result = default(ScrollBarValue);
			result.Vertical = ((sbVert != null) ? sbVert.Value : 0);
			result.Horizontal = ((sbHorz != null) ? sbHorz.Value : 0);
			return result;
		}
	}

	public override bool Visible
	{
		get
		{
			return base.Visible;
		}
		set
		{
			if (value && DefaultControl != null)
			{
				DefaultControl.Focused = true;
			}
			base.Visible = value;
		}
	}

	public virtual Control DefaultControl
	{
		get
		{
			return defaultControl;
		}
		set
		{
			defaultControl = value;
		}
	}

	public virtual bool AutoScroll
	{
		get
		{
			return autoScroll;
		}
		set
		{
			autoScroll = value;
		}
	}

	public virtual MainMenu MainMenu
	{
		get
		{
			return mainMenu;
		}
		set
		{
			if (mainMenu != null)
			{
				mainMenu.Resize -= Bars_Resize;
				Remove(mainMenu);
			}
			mainMenu = value;
			if (mainMenu != null)
			{
				Add(mainMenu, client: false);
				mainMenu.Resize += Bars_Resize;
			}
			AdjustMargins();
		}
	}

	public virtual ToolBarPanel ToolBarPanel
	{
		get
		{
			return toolBarPanel;
		}
		set
		{
			if (toolBarPanel != null)
			{
				toolBarPanel.Resize -= Bars_Resize;
				Remove(toolBarPanel);
			}
			toolBarPanel = value;
			if (toolBarPanel != null)
			{
				Add(toolBarPanel, client: false);
				toolBarPanel.Resize += Bars_Resize;
			}
			AdjustMargins();
		}
	}

	public virtual StatusBar StatusBar
	{
		get
		{
			return statusBar;
		}
		set
		{
			if (statusBar != null)
			{
				statusBar.Resize -= Bars_Resize;
				Remove(statusBar);
			}
			statusBar = value;
			if (statusBar != null)
			{
				Add(statusBar, client: false);
				statusBar.Resize += Bars_Resize;
			}
			AdjustMargins();
		}
	}

	public Container(Manager manager)
		: base(manager)
	{
		sbVert = new ScrollBar(manager, Orientation.Vertical);
		sbVert.Init();
		sbVert.Detached = false;
		sbVert.Anchor = Anchors.Vertical | Anchors.Right;
		sbVert.ValueChanged += ScrollBarValueChanged;
		sbVert.Range = 0;
		sbVert.PageSize = 0;
		sbVert.Value = 0;
		sbVert.Visible = false;
		sbHorz = new ScrollBar(manager, Orientation.Horizontal);
		sbHorz.Init();
		sbHorz.Detached = false;
		sbHorz.Anchor = Anchors.Horizontal | Anchors.Bottom;
		sbHorz.ValueChanged += ScrollBarValueChanged;
		sbHorz.Range = 0;
		sbHorz.PageSize = 0;
		sbHorz.Value = 0;
		sbHorz.Visible = false;
		Add(sbVert, client: false);
		Add(sbHorz, client: false);
	}

	public override void Init()
	{
		base.Init();
	}

	protected internal override void InitSkin()
	{
		base.InitSkin();
	}

	private void Bars_Resize(object sender, ResizeEventArgs e)
	{
		AdjustMargins();
	}

	protected override void AdjustMargins()
	{
		Margins margins = Skin.ClientMargins;
		if (GetType() != typeof(Container))
		{
			margins = ClientMargins;
		}
		if (mainMenu != null && mainMenu.Visible)
		{
			if (!mainMenu.Initialized)
			{
				mainMenu.Init();
			}
			mainMenu.Left = margins.Left;
			mainMenu.Top = margins.Top;
			mainMenu.Width = Width - margins.Horizontal;
			mainMenu.Anchor = Anchors.Horizontal | Anchors.Top;
			margins.Top += mainMenu.Height;
		}
		if (toolBarPanel != null && toolBarPanel.Visible)
		{
			if (!toolBarPanel.Initialized)
			{
				toolBarPanel.Init();
			}
			toolBarPanel.Left = margins.Left;
			toolBarPanel.Top = margins.Top;
			toolBarPanel.Width = Width - margins.Horizontal;
			toolBarPanel.Anchor = Anchors.Horizontal | Anchors.Top;
			margins.Top += toolBarPanel.Height;
		}
		if (statusBar != null && statusBar.Visible)
		{
			if (!statusBar.Initialized)
			{
				statusBar.Init();
			}
			statusBar.Left = margins.Left;
			statusBar.Top = Height - margins.Bottom - statusBar.Height;
			statusBar.Width = Width - margins.Horizontal;
			statusBar.Anchor = Anchors.Horizontal | Anchors.Bottom;
			margins.Bottom += statusBar.Height;
		}
		if (sbVert != null && sbVertEnabled && sbVert.Visible)
		{
			margins.Right += sbVert.Width + 2;
		}
		if (sbHorz != null && sbHorzEnabled && sbHorz.Visible)
		{
			margins.Bottom += sbHorz.Height + 2;
		}
		ClientMargins = margins;
		PositionScrollBars();
		base.AdjustMargins();
	}

	public override void Add(Control control, bool client)
	{
		base.Add(control, client);
		CalcScrolling();
	}

	public override void AddRange(List<Control> controlList, bool client)
	{
		base.AddRange(controlList, client);
		CalcScrolling();
	}

	protected internal override void Update(GameTime gameTime)
	{
		base.Update(gameTime);
	}

	protected override void DrawControl(Renderer renderer, Rectangle rect, GameTime gameTime)
	{
		base.DrawControl(renderer, rect, gameTime);
	}

	protected internal override void OnSkinChanged(EventArgs e)
	{
		base.OnSkinChanged(e);
		if (sbVert != null && sbHorz != null)
		{
			sbVert.Visible = false;
			sbHorz.Visible = false;
			CalcScrolling();
		}
	}

	private void PositionScrollBars()
	{
		if (sbVert != null && sbVertEnabled)
		{
			sbVert.Left = ClientLeft + ClientWidth + 1;
			sbVert.Top = ClientTop + 1;
			int num = ((sbHorz == null || !sbHorz.Visible) ? 2 : 0);
			sbVert.Height = ClientArea.Height - num;
			sbVert.Range = ClientArea.VirtualHeight;
			sbVert.PageSize = ClientArea.ClientHeight;
		}
		if (sbHorz != null && sbHorzEnabled)
		{
			sbHorz.Left = ClientLeft + 1;
			sbHorz.Top = ClientTop + ClientHeight + 1;
			int num = ((sbVert == null || !sbVert.Visible) ? 2 : 0);
			sbHorz.Width = ClientArea.Width - num;
			sbHorz.Range = ClientArea.VirtualWidth;
			sbHorz.PageSize = ClientArea.ClientWidth;
		}
	}

	private void CalcScrolling()
	{
		bool flag;
		if (sbVert != null && sbVertEnabled && autoScroll)
		{
			flag = sbVert.Visible;
			sbVert.Visible = ClientArea.VirtualHeight > ClientArea.ClientHeight || sbVertAlwaysShow;
			if (ClientArea.VirtualHeight <= ClientArea.ClientHeight)
			{
				sbVert.Value = 0;
			}
			if (flag != sbVert.Visible)
			{
				if (!sbVert.Visible)
				{
					foreach (Control control in ClientArea.Controls)
					{
						control.TopModifier = 0;
						control.Invalidate();
					}
				}
				AdjustMargins();
			}
			PositionScrollBars();
			foreach (Control control2 in ClientArea.Controls)
			{
				control2.TopModifier = -sbVert.Value;
				control2.Invalidate();
			}
		}
		if (sbHorz == null || !sbHorzEnabled || !autoScroll)
		{
			return;
		}
		flag = sbHorz.Visible;
		sbHorz.Visible = ClientArea.VirtualWidth > ClientArea.ClientWidth || sbHorzAlwaysShow;
		if (ClientArea.VirtualWidth <= ClientArea.ClientWidth)
		{
			sbHorz.Value = 0;
		}
		if (flag != sbHorz.Visible)
		{
			if (!sbHorz.Visible)
			{
				foreach (Control control3 in ClientArea.Controls)
				{
					control3.LeftModifier = 0;
					sbVert.Refresh();
					control3.Invalidate();
				}
			}
			AdjustMargins();
		}
		PositionScrollBars();
		foreach (Control control4 in ClientArea.Controls)
		{
			control4.LeftModifier = -sbHorz.Value;
			sbHorz.Refresh();
			control4.Invalidate();
		}
	}

	public virtual void ScrollTo(int x, int y)
	{
		sbVert.Value = y;
		sbHorz.Value = x;
	}

	public void RefreshScrolling()
	{
		CalcScrolling();
		ClientArea?.Invalidate();
	}

	public virtual void ScrollTo(Control control)
	{
		if (control != null && ClientArea != null && ClientArea.Contains(control, recursively: true))
		{
			if (control.AbsoluteTop + control.Height > ClientArea.AbsoluteTop + ClientArea.Height)
			{
				sbVert.Value = sbVert.Value + control.AbsoluteTop - ClientArea.AbsoluteTop - sbVert.PageSize + control.Height;
			}
			else if (control.AbsoluteTop < ClientArea.AbsoluteTop)
			{
				sbVert.Value = sbVert.Value + control.AbsoluteTop - ClientArea.AbsoluteTop;
			}
			if (control.AbsoluteLeft + control.Width > ClientArea.AbsoluteLeft + ClientArea.Width)
			{
				sbHorz.Value = sbHorz.Value + control.AbsoluteLeft - ClientArea.AbsoluteLeft - sbHorz.PageSize + control.Width;
			}
			else if (control.AbsoluteLeft < ClientArea.AbsoluteLeft)
			{
				sbHorz.Value = sbHorz.Value + control.AbsoluteLeft - ClientArea.AbsoluteLeft;
			}
		}
	}

	private void ScrollBarValueChanged(object sender, EventArgs e)
	{
		CalcScrolling();
	}

	protected override void OnResize(ResizeEventArgs e)
	{
		base.OnResize(e);
		CalcScrolling();
	}

	public override void Invalidate()
	{
		base.Invalidate();
	}

	protected override void OnClick(EventArgs e)
	{
		MouseEventArgs mouseEventArgs = e as MouseEventArgs;
		mouseEventArgs.Position = new Point(mouseEventArgs.Position.X + sbHorz.Value, mouseEventArgs.Position.Y + sbVert.Value);
		base.OnClick(e);
	}

	protected override void OnMouseWheel(MouseEventArgs e)
	{
		base.OnMouseWheel(e);
		if (sbVert != null)
		{
			sbVert.SendMessage(Message.MouseWheel, e);
		}
	}
}
