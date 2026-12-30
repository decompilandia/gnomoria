using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game.GUI.Controls;

public class TabControl : Container
{
	private List<TabPage> tabPages = new List<TabPage>();

	private int selectedIndex = 0;

	private int hoveredIndex = -1;

	public TabPage[] TabPages => tabPages.ToArray();

	public virtual int SelectedIndex
	{
		get
		{
			return selectedIndex;
		}
		set
		{
			if (selectedIndex >= 0 && selectedIndex < tabPages.Count && value >= 0 && value < tabPages.Count)
			{
				TabPages[selectedIndex].Visible = false;
			}
			if (value >= 0 && value < tabPages.Count)
			{
				TabPages[value].Visible = true;
				ControlsList controlsList = TabPages[value].Controls as ControlsList;
				if (controlsList.Count > 0)
				{
					controlsList[0].Focused = true;
				}
				selectedIndex = value;
				if (!Suspended)
				{
					OnPageChanged(new EventArgs());
				}
			}
		}
	}

	public virtual TabPage SelectedPage
	{
		get
		{
			return tabPages[SelectedIndex];
		}
		set
		{
			for (int i = 0; i < tabPages.Count; i++)
			{
				if (tabPages[i] == value)
				{
					SelectedIndex = i;
					break;
				}
			}
		}
	}

	public event EventHandler PageChanged;

	public TabControl(Manager manager)
		: base(manager)
	{
		CanFocus = false;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			Manager.Input.GamePadDown -= Input_GamePadDown;
		}
		base.Dispose(disposing);
	}

	public override void Init()
	{
		base.Init();
	}

	protected internal override void InitSkin()
	{
		base.InitSkin();
	}

	protected override void DrawControl(Renderer renderer, Rectangle rect, GameTime gameTime)
	{
		SkinLayer skinLayer = Skin.Layers["Control"];
		SkinLayer skinLayer2 = Skin.Layers["Header"];
		Color color = ((Color != Control.UndefinedColor) ? Color : Color.White);
		Rectangle rect2 = new Rectangle(rect.Left, rect.Top + skinLayer.OffsetY, rect.Width, rect.Height - skinLayer.OffsetY);
		if (tabPages.Count <= 0)
		{
			rect2 = rect;
		}
		base.DrawControl(renderer, rect2, gameTime);
		if (tabPages.Count <= 0)
		{
			return;
		}
#if ANDROID
		LayoutMobileHeaders(rect, skinLayer2);
#else
		Rectangle prev = new Rectangle(rect.Left, rect.Top + skinLayer2.OffsetY, 0, skinLayer2.Height);
		for (int i = 0; i < tabPages.Count; i++)
		{
			SpriteFont resource = skinLayer2.Text.Font.Resource;
			Margins contentMargins = skinLayer2.ContentMargins;
			Point offset = new Point(skinLayer2.OffsetX, skinLayer2.OffsetY);
			if (i > 0)
			{
				prev = tabPages[i - 1].HeaderRect;
			}
			tabPages[i].CalcRect(prev, resource, contentMargins, offset, i == 0);
		}
#endif
		for (int i = tabPages.Count - 1; i >= 0; i--)
		{
			int index = (tabPages[i].Enabled ? skinLayer2.States.Enabled.Index : skinLayer2.States.Disabled.Index);
			Color color2 = (tabPages[i].Enabled ? skinLayer2.Text.Colors.Enabled : skinLayer2.Text.Colors.Disabled);
			if (i == hoveredIndex)
			{
				index = skinLayer2.States.Hovered.Index;
				color2 = skinLayer2.Text.Colors.Hovered;
			}
			Margins contentMargins2 = skinLayer2.ContentMargins;
			Rectangle headerRect = tabPages[i].HeaderRect;
			Rectangle rect3 = new Rectangle(headerRect.Left + contentMargins2.Left, headerRect.Top + contentMargins2.Top, headerRect.Width - contentMargins2.Horizontal, headerRect.Height - contentMargins2.Vertical);
			if (i != selectedIndex)
			{
				renderer.DrawLayer(skinLayer2, headerRect, color, index);
				renderer.DrawString(skinLayer2.Text.Font.Resource, tabPages[i].Text, rect3, color2, skinLayer2.Text.Alignment);
			}
		}
		Margins contentMargins3 = skinLayer2.ContentMargins;
		Rectangle headerRect2 = tabPages[selectedIndex].HeaderRect;
		Rectangle rect4 = new Rectangle(headerRect2.Left + contentMargins3.Left, headerRect2.Top + contentMargins3.Top, headerRect2.Width - contentMargins3.Horizontal, headerRect2.Height - contentMargins3.Vertical);
		renderer.DrawLayer(skinLayer2, headerRect2, color, skinLayer2.States.Focused.Index);
		renderer.DrawString(skinLayer2.Text.Font.Resource, tabPages[selectedIndex].Text, rect4, skinLayer2.Text.Colors.Focused, skinLayer2.Text.Alignment, skinLayer2.Text.OffsetX, skinLayer2.Text.OffsetY, ellipsis: false);
	}

	public virtual TabPage AddPage(string text)
	{
		TabPage tabPage = AddPage();
		tabPage.Text = text;
		return tabPage;
	}

#if ANDROID
	private void LayoutMobileHeaders(Rectangle rect, SkinLayer headerLayer)
	{
		int headerHeight = Math.Max(headerLayer.Height, 36);
		int x = rect.Left;
		int y = rect.Top + headerLayer.OffsetY;
		int rows = 1;
		int rowStart = rect.Left;
		for (int i = 0; i < tabPages.Count; i++)
		{
			int width = (int)Math.Ceiling(headerLayer.Text.Font.Resource.MeasureString(tabPages[i].Text).X) + headerLayer.ContentMargins.Horizontal;
			width = Math.Max(width, 44);
			if (x > rowStart && x + width > rect.Right)
			{
				x = rect.Left;
				y += headerHeight;
				rows++;
			}
			tabPages[i].SetHeaderRect(new Rectangle(x, y, width, headerHeight));
			x += width;
		}
		int baseTop = Math.Max(0, Skin.ClientMargins.Top - headerLayer.Height);
		int top = baseTop + rows * headerHeight;
		if (ClientMargins.Top != top)
		{
			ClientMargins = new Margins(Skin.ClientMargins.Left, top, Skin.ClientMargins.Right, Skin.ClientMargins.Bottom);
			if (ClientArea != null)
			{
				ClientArea.Left = ClientLeft;
				ClientArea.Top = ClientTop;
				ClientArea.Width = ClientWidth;
				ClientArea.Height = ClientHeight;
			}
		}
	}

	public void RefreshMobileLayout()
	{
		if (Skin == null || ClientArea == null || tabPages.Count == 0 || Skin.Layers["Header"] == null)
		{
			return;
		}
		int left = (Root != null) ? OriginLeft - Root.AbsoluteLeft : OriginLeft;
		int top = (Root != null) ? OriginTop - Root.AbsoluteTop : OriginTop;
		Rectangle rect = new Rectangle(left, top, OriginWidth, OriginHeight);
		LayoutMobileHeaders(rect, Skin.Layers["Header"]);
	}

	protected override void OnResize(ResizeEventArgs e)
	{
		base.OnResize(e);
		RefreshMobileLayout();
	}
#endif

	public virtual TabPage AddPage()
	{
		TabPage tabPage = new TabPage(Manager);
		tabPage.Init();
		tabPage.Left = 0;
		tabPage.Top = 0;
		tabPage.Width = ClientWidth;
		tabPage.Height = ClientHeight;
		tabPage.Anchor = Anchors.All;
		tabPage.Text = "Tab " + (tabPages.Count + 1);
		tabPage.Visible = false;
		Add(tabPage, client: true);
		tabPages.Add(tabPage);
		tabPages[0].Visible = true;
#if ANDROID
		RefreshMobileLayout();
#endif
		return tabPage;
	}

	public virtual void RemovePage(TabPage page, bool dispose)
	{
		tabPages.Remove(page);
		if (dispose)
		{
			page.Dispose();
			page = null;
		}
		SelectedIndex = 0;
	}

	public virtual void RemovePage(TabPage page)
	{
		RemovePage(page, dispose: true);
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		base.OnMouseDown(e);
		if (tabPages.Count <= 1)
		{
			return;
		}
		Point point = new Point(e.State.X - Root.AbsoluteLeft, e.State.Y - Root.AbsoluteTop);
		for (int i = 0; i < tabPages.Count; i++)
		{
			Rectangle headerRect = tabPages[i].HeaderRect;
			if (point.X >= headerRect.Left && point.X <= headerRect.Right && point.Y >= headerRect.Top && point.Y <= headerRect.Bottom)
			{
				SelectedIndex = i;
				break;
			}
		}
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		base.OnMouseMove(e);
		if (tabPages.Count <= 1)
		{
			return;
		}
		int num = hoveredIndex;
		Point point = new Point(e.State.X - Root.AbsoluteLeft, e.State.Y - Root.AbsoluteTop);
		for (int i = 0; i < tabPages.Count; i++)
		{
			Rectangle headerRect = tabPages[i].HeaderRect;
			if (point.X >= headerRect.Left && point.X <= headerRect.Right && point.Y >= headerRect.Top && point.Y <= headerRect.Bottom && tabPages[i].Enabled)
			{
				num = i;
				break;
			}
			num = -1;
		}
		if (num != hoveredIndex)
		{
			hoveredIndex = num;
			Invalidate();
		}
	}

	private void Input_GamePadDown(object sender, GamePadEventArgs e)
	{
		if (Contains(Manager.FocusedControl, recursively: true))
		{
			if (e.Button == (GamePadActions as TabControlGamePadActions).NextTab)
			{
				e.Handled = true;
				SelectedIndex++;
			}
			else if (e.Button == (GamePadActions as TabControlGamePadActions).PrevTab)
			{
				e.Handled = true;
				SelectedIndex--;
			}
		}
	}

	protected virtual void OnPageChanged(EventArgs e)
	{
		if (this.PageChanged != null)
		{
			this.PageChanged(this, e);
		}
	}
}
