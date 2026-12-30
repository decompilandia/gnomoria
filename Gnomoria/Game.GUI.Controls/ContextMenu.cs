using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Game.GUI.Controls;

public class ContextMenu : MenuBase
{
	private long timer = 0L;

	private Control sender = null;

	private long tooltipTimer = 0L;

	private ToolTip toolTip = null;

	protected internal Control Sender
	{
		get
		{
			return sender;
		}
		set
		{
			sender = value;
		}
	}

	public ContextMenu(Manager manager)
		: base(manager)
	{
		Visible = false;
		Detached = true;
		StayOnBack = true;
		Manager.Input.MouseDown += Input_MouseDown;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			Manager.Input.MouseDown -= Input_MouseDown;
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
		Skin = new SkinControl(Manager.Skin.Controls["ContextMenu"]);
	}

	protected override void DrawControl(Renderer renderer, Rectangle rect, GameTime gameTime)
	{
		base.DrawControl(renderer, rect, gameTime);
		SkinLayer skinLayer = Skin.Layers["Control"];
		SkinLayer skinLayer2 = Skin.Layers["Selection"];
		int num = LineHeight();
		Color white = Color.White;
		for (int i = 0; i < base.Items.Count; i++)
		{
			int num2 = ((i > 0) ? 2 : 0);
			int num3 = rect.Left + skinLayer.ContentMargins.Left;
			int num4 = num - num2 - ((i < base.Items.Count - 1) ? 1 : 0);
			int num5 = rect.Top + skinLayer.ContentMargins.Top + i * num + num2;
			if (base.Items[i].Separated && i > 0)
			{
				renderer.Draw(destination: new Rectangle(num3, rect.Top + skinLayer.ContentMargins.Top + i * num, LineWidth() - num + 4, 1), texture: Manager.Skin.Controls["Control"].Layers[0].Image.Resource, color: skinLayer.Text.Colors.Enabled);
			}
			if (base.ItemIndex != i)
			{
				if (base.Items[i].Enabled)
				{
					renderer.DrawString(rect: new Rectangle(num3, num5, LineWidth() - num, num4), control: this, layer: skinLayer, text: base.Items[i].Text, margins: false);
					white = skinLayer.Text.Colors.Enabled;
				}
				else
				{
					renderer.DrawString(rect: new Rectangle(num3 + skinLayer.Text.OffsetX, num5 + skinLayer.Text.OffsetY, LineWidth() - num, num4), font: skinLayer.Text.Font.Resource, text: base.Items[i].Text, color: skinLayer.Text.Colors.Disabled, alignment: skinLayer.Text.Alignment);
					white = skinLayer.Text.Colors.Disabled;
				}
			}
			else if (base.Items[i].Enabled)
			{
				Rectangle rect4 = new Rectangle(rect.Left + skinLayer.ContentMargins.Left, num5, Width - (skinLayer.ContentMargins.Horizontal - Skin.OriginMargins.Horizontal), num4);
				renderer.DrawLayer(this, skinLayer2, rect4);
				renderer.DrawString(rect: new Rectangle(num3, num5, LineWidth() - num, num4), control: this, layer: skinLayer2, text: base.Items[i].Text, margins: false);
				white = skinLayer2.Text.Colors.Enabled;
			}
			else
			{
				Rectangle rect4 = new Rectangle(rect.Left + skinLayer.ContentMargins.Left, num5, Width - (skinLayer.ContentMargins.Horizontal - Skin.OriginMargins.Horizontal), num);
				renderer.DrawLayer(skinLayer2, rect4, skinLayer2.States.Disabled.Color, skinLayer2.States.Disabled.Index);
				renderer.DrawString(rect: new Rectangle(num3 + skinLayer.Text.OffsetX, num5 + skinLayer.Text.OffsetY, LineWidth() - num, num4), font: skinLayer2.Text.Font.Resource, text: base.Items[i].Text, color: skinLayer2.Text.Colors.Disabled, alignment: skinLayer2.Text.Alignment);
				white = skinLayer2.Text.Colors.Disabled;
			}
			if (base.Items[i].Image != null)
			{
				renderer.Draw(destination: new Rectangle(rect.Left + skinLayer.ContentMargins.Left + 3, rect.Top + num5 + 3, LineHeight() - 6, LineHeight() - 6), texture: base.Items[i].Image, color: Color.White);
			}
			if (base.Items[i].Items != null && base.Items[i].Items.Count > 0)
			{
				renderer.Draw(Manager.Skin.Images["Shared.ArrowRight"].Resource, rect.Left + LineWidth() - 4, rect.Top + skinLayer.ContentMargins.Top + i * num + 8, white);
			}
		}
	}

	private int LineHeight()
	{
		int result = 0;
		if (base.Items.Count > 0)
		{
			SkinLayer skinLayer = Skin.Layers["Control"];
			result = skinLayer.Text.Font.Resource.LineSpacing + 9;
		}
		return result;
	}

	private int LineWidth()
	{
		int num = 0;
		SkinFont font = Skin.Layers["Control"].Text.Font;
		if (base.Items.Count > 0)
		{
			for (int i = 0; i < base.Items.Count; i++)
			{
				int num2 = (int)font.Resource.MeasureString(base.Items[i].Text).X + 16;
				if (num2 > num)
				{
					num = num2;
				}
			}
		}
		return num + (4 + LineHeight());
	}

	private void AutoSize()
	{
		SkinText skinText = Skin.Layers["Control"].Text;
		if (base.Items != null && base.Items.Count > 0)
		{
			Height = LineHeight() * base.Items.Count + (Skin.Layers["Control"].ContentMargins.Vertical - Skin.OriginMargins.Vertical);
			Width = LineWidth() + (Skin.Layers["Control"].ContentMargins.Horizontal - Skin.OriginMargins.Horizontal) + skinText.OffsetX;
		}
		else
		{
			Height = 16;
			Width = 16;
		}
	}

	private void TrackItem(int x, int y)
	{
		if (base.Items == null || base.Items.Count <= 0)
		{
			return;
		}
		SkinText skinText = Skin.Layers["Control"].Text;
		int num = LineHeight();
		y -= Skin.Layers["Control"].ContentMargins.Top;
		int num2 = (int)((float)y / (float)num);
		if (num2 < base.Items.Count && num2 >= 0)
		{
			if (num2 != base.ItemIndex && base.Items[num2].Enabled)
			{
				if (base.ChildMenu != null)
				{
					HideMenu(hideCurrent: false);
				}
				if (num2 >= 0 && num2 != base.ItemIndex)
				{
					base.Items[num2].SelectedInvoke(new EventArgs());
				}
				Focused = true;
				base.ItemIndex = num2;
				timer = (long)TimeSpan.FromTicks(DateTime.Now.Ticks).TotalMilliseconds;
				ToolTipOut();
				toolTip = base.Items[base.ItemIndex].ToolTip;
				ToolTipOver();
			}
			else if (!base.Items[num2].Enabled && base.ChildMenu == null)
			{
				base.ItemIndex = -1;
			}
		}
		Invalidate();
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
			toolTip.Dispose();
			toolTip = null;
		}
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		base.OnMouseMove(e);
		TrackItem(e.Position.X, e.Position.Y);
	}

	protected internal override void Update(GameTime gameTime)
	{
		base.Update(gameTime);
		AutoSize();
		ToolTipUpdate();
		long num = (long)TimeSpan.FromTicks(DateTime.Now.Ticks).TotalMilliseconds;
		if (timer != 0 && num - timer >= Manager.MenuDelay && base.ItemIndex >= 0 && base.Items[base.ItemIndex].Items.Count > 0 && base.ChildMenu == null)
		{
			OnClick(new MouseEventArgs(default(MouseState), MouseButton.Left, 0, Point.Zero));
		}
	}

	protected override void OnMouseOut(MouseEventArgs e)
	{
		base.OnMouseOut(e);
		if (!CheckArea(e.State.X, e.State.Y) && base.ChildMenu == null)
		{
			base.ItemIndex = -1;
			ToolTipOut();
		}
	}

	protected override void OnClick(EventArgs e)
	{
		if (sender != null && !(sender is MenuBase))
		{
			sender.Focused = true;
		}
		base.OnClick(e);
		timer = 0L;
		MouseEventArgs mouseEventArgs = ((e is MouseEventArgs) ? ((MouseEventArgs)e) : new MouseEventArgs());
		if ((mouseEventArgs.Button != MouseButton.Left && mouseEventArgs.Button != 0) || base.ItemIndex < 0 || !base.Items[base.ItemIndex].Enabled)
		{
			return;
		}
		if (base.ItemIndex >= 0 && base.Items[base.ItemIndex].Items != null && base.Items[base.ItemIndex].Items.Count > 0)
		{
			if (base.ChildMenu == null)
			{
				base.ChildMenu = new ContextMenu(Manager);
				(base.ChildMenu as ContextMenu).RootMenu = base.RootMenu;
				(base.ChildMenu as ContextMenu).ParentMenu = this;
				(base.ChildMenu as ContextMenu).sender = sender;
				base.ChildMenu.Items.AddRange(base.Items[base.ItemIndex].Items);
				(base.ChildMenu as ContextMenu).AutoSize();
			}
			int num = LineHeight();
			int y = AbsoluteTop + Skin.Layers["Control"].ContentMargins.Top + base.ItemIndex * num - (int)(0.5f * (float)num);
			(base.ChildMenu as ContextMenu).Show(sender, AbsoluteLeft + Width - 1, y);
			if (mouseEventArgs.Button == MouseButton.None)
			{
				(base.ChildMenu as ContextMenu).ItemIndex = 0;
			}
		}
		else
		{
			if (base.ItemIndex >= 0)
			{
				base.Items[base.ItemIndex].ClickInvoke(mouseEventArgs);
			}
			if (base.RootMenu is ContextMenu)
			{
				(base.RootMenu as ContextMenu).HideMenu(hideCurrent: true);
			}
			else if (base.RootMenu is MainMenu)
			{
				(base.RootMenu as MainMenu).HideMenu();
			}
		}
	}

	protected override void OnKeyPress(KeyEventArgs e)
	{
		base.OnKeyPress(e);
		timer = 0L;
		ToolTipOut();
		if (e.Key == Keys.Down || (e.Key == Keys.Tab && !e.Shift))
		{
			e.Handled = true;
			base.ItemIndex++;
		}
		if (e.Key == Keys.Up || (e.Key == Keys.Tab && e.Shift))
		{
			e.Handled = true;
			base.ItemIndex--;
		}
		if (base.ItemIndex > base.Items.Count - 1)
		{
			base.ItemIndex = 0;
		}
		if (base.ItemIndex < 0)
		{
			base.ItemIndex = base.Items.Count - 1;
		}
		if (e.Key == Keys.Right && base.Items[base.ItemIndex].Items.Count > 0)
		{
			e.Handled = true;
			OnClick(new MouseEventArgs(default(MouseState), MouseButton.None, 0, Point.Zero));
		}
		if (e.Key == Keys.Left)
		{
			e.Handled = true;
			if (base.ParentMenu != null && base.ParentMenu is ContextMenu)
			{
				(base.ParentMenu as ContextMenu).Focused = true;
				(base.ParentMenu as ContextMenu).HideMenu(hideCurrent: false);
			}
		}
		if (e.Key == Keys.Escape)
		{
			e.Handled = true;
			if (base.ParentMenu != null)
			{
				base.ParentMenu.Focused = true;
			}
			HideMenu(hideCurrent: true);
		}
	}

	protected override void OnGamePadPress(GamePadEventArgs e)
	{
		timer = 0L;
		ToolTipOut();
		if (e.Button == GamePadButton.None)
		{
			return;
		}
		if (e.Button == GamePadActions.Down || e.Button == GamePadActions.NextControl)
		{
			e.Handled = true;
			base.ItemIndex++;
		}
		else if (e.Button == GamePadActions.Up || e.Button == GamePadActions.PrevControl)
		{
			e.Handled = true;
			base.ItemIndex--;
		}
		if (base.ItemIndex > base.Items.Count - 1)
		{
			base.ItemIndex = 0;
		}
		if (base.ItemIndex < 0)
		{
			base.ItemIndex = base.Items.Count - 1;
		}
		if (e.Button == GamePadActions.Right && base.Items[base.ItemIndex].Items.Count > 0)
		{
			e.Handled = true;
			OnClick(new MouseEventArgs(default(MouseState), MouseButton.None, 0, Point.Zero));
		}
		if (e.Button == GamePadActions.Left)
		{
			e.Handled = true;
			if (base.ParentMenu != null && base.ParentMenu is ContextMenu)
			{
				(base.ParentMenu as ContextMenu).Focused = true;
				(base.ParentMenu as ContextMenu).HideMenu(hideCurrent: false);
			}
		}
		base.OnGamePadPress(e);
	}

	public virtual void HideMenu(bool hideCurrent)
	{
		if (hideCurrent)
		{
			Visible = false;
			base.ItemIndex = -1;
			ToolTipOut();
		}
		if (base.ChildMenu != null)
		{
			(base.ChildMenu as ContextMenu).HideMenu(hideCurrent: true);
			base.ChildMenu.Dispose();
			base.ChildMenu = null;
		}
	}

	public override void Show()
	{
		Show(null, Left, Top);
	}

	public virtual void Show(Control sender, int x, int y)
	{
		AutoSize();
		base.Show();
		if (!Initialized)
		{
			Init();
		}
		if (sender != null && sender.Root != null && sender.Root is Container)
		{
			(sender.Root as Container).Add(this, client: false);
		}
		else
		{
			Manager.Add(this);
		}
		this.sender = sender;
		if (sender != null && sender.Root != null && sender.Root is Container)
		{
			Left = x - Root.AbsoluteLeft;
			Top = y - Root.AbsoluteTop;
		}
		else
		{
			Left = x;
			Top = y;
		}
		if (AbsoluteLeft + Width > Manager.TargetWidth)
		{
			Left -= Width;
			if (base.ParentMenu != null && base.ParentMenu is ContextMenu)
			{
				Left = Left - base.ParentMenu.Width + 2;
			}
			else if (base.ParentMenu != null)
			{
				Left = Manager.TargetWidth - ((Parent != null) ? Parent.AbsoluteLeft : 0) - Width - 2;
			}
		}
		if (AbsoluteTop + Height > Manager.TargetHeight)
		{
			Top -= Height;
			if (base.ParentMenu != null && base.ParentMenu is ContextMenu)
			{
				Top += LineHeight();
			}
			else if (base.ParentMenu != null)
			{
				Top = base.ParentMenu.Top - Height - 1;
			}
		}
		Focused = true;
	}

	private void Input_MouseDown(object sender, MouseEventArgs e)
	{
		if (base.RootMenu is ContextMenu && !(base.RootMenu as ContextMenu).CheckArea(e.Position.X, e.Position.Y) && Visible)
		{
			HideMenu(hideCurrent: true);
		}
		else if (base.RootMenu is MainMenu && base.RootMenu.ChildMenu != null && !(base.RootMenu.ChildMenu as ContextMenu).CheckArea(e.Position.X, e.Position.Y) && !Visible)
		{
		}
	}

	private bool CheckArea(int x, int y)
	{
		if (Visible)
		{
			if (x <= AbsoluteLeft || x >= AbsoluteLeft + Width || y <= AbsoluteTop || y >= AbsoluteTop + Height)
			{
				bool result = false;
				if (base.ChildMenu != null)
				{
					result = (base.ChildMenu as ContextMenu).CheckArea(x, y);
				}
				return result;
			}
			return true;
		}
		return false;
	}
}
