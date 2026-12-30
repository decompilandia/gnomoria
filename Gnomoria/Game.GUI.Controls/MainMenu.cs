using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Game.GUI.Controls;

public class MainMenu : MenuBase
{
	private Rectangle[] rs;

	private int lastIndex = -1;

	public MainMenu(Manager manager)
		: base(manager)
	{
		Left = 0;
		Top = 0;
		Height = 24;
		Detached = false;
		DoubleClicks = false;
		StayOnBack = true;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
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
		Skin = new SkinControl(Manager.Skin.Controls["MainMenu"]);
	}

	protected override void DrawControl(Renderer renderer, Rectangle rect, GameTime gameTime)
	{
		SkinLayer skinLayer = Skin.Layers["Control"];
		SkinLayer layer = Skin.Layers["Selection"];
		rs = new Rectangle[base.Items.Count];
		renderer.DrawLayer(this, skinLayer, rect, ControlState.Enabled);
		int num = skinLayer.ContentMargins.Left;
		for (int i = 0; i < base.Items.Count; i++)
		{
			MenuItem menuItem = base.Items[i];
			int num2 = (int)skinLayer.Text.Font.Resource.MeasureString(menuItem.Text).X + skinLayer.ContentMargins.Horizontal;
			ref Rectangle reference = ref rs[i];
			reference = new Rectangle(rect.Left + num, rect.Top + skinLayer.ContentMargins.Top, num2, Height - skinLayer.ContentMargins.Vertical);
			num += num2;
			if (base.ItemIndex != i)
			{
				if (menuItem.Enabled && Enabled)
				{
					renderer.DrawString(this, skinLayer, menuItem.Text, rs[i], ControlState.Enabled, margins: false);
				}
				else
				{
					renderer.DrawString(this, skinLayer, menuItem.Text, rs[i], ControlState.Disabled, margins: false);
				}
			}
			else if (base.Items[i].Enabled && Enabled)
			{
				renderer.DrawLayer(this, layer, rs[i], ControlState.Enabled);
				renderer.DrawString(this, layer, menuItem.Text, rs[i], ControlState.Enabled, margins: false);
			}
			else
			{
				renderer.DrawLayer(this, layer, rs[i], ControlState.Disabled);
				renderer.DrawString(this, layer, menuItem.Text, rs[i], ControlState.Disabled, margins: false);
			}
		}
	}

	private void TrackItem(int x, int y)
	{
		if (base.Items == null || base.Items.Count <= 0 || rs == null)
		{
			return;
		}
		Invalidate();
		for (int i = 0; i < rs.Length; i++)
		{
			if (rs[i].Contains(x, y))
			{
				if (i >= 0 && i != base.ItemIndex)
				{
					base.Items[i].SelectedInvoke(new EventArgs());
				}
				base.ItemIndex = i;
				return;
			}
		}
		if (base.ChildMenu == null)
		{
			base.ItemIndex = -1;
		}
	}

	private bool CheckArea(int x, int y)
	{
		return true;
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		base.OnMouseMove(e);
		int num = lastIndex;
		TrackItem(e.State.X - Root.AbsoluteLeft, e.State.Y - Root.AbsoluteTop);
		if (base.ItemIndex >= 0 && (num == -1 || num != base.ItemIndex) && base.Items[base.ItemIndex].Items != null && base.Items[base.ItemIndex].Items.Count > 0 && base.ChildMenu != null)
		{
			HideSubMenu();
			lastIndex = base.ItemIndex;
			OnClick(e);
		}
		else if (base.ChildMenu != null && num != base.ItemIndex)
		{
			HideSubMenu();
			Focused = true;
		}
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		base.OnMouseDown(e);
	}

	protected override void OnMouseOut(MouseEventArgs e)
	{
		base.OnMouseOut(e);
		OnMouseMove(e);
	}

	private void HideSubMenu()
	{
		if (base.ChildMenu != null)
		{
			(base.ChildMenu as ContextMenu).HideMenu(hideCurrent: true);
			base.ChildMenu.Dispose();
			base.ChildMenu = null;
		}
	}

	public virtual void HideMenu()
	{
		if (base.ChildMenu != null)
		{
			(base.ChildMenu as ContextMenu).HideMenu(hideCurrent: true);
			base.ChildMenu.Dispose();
			base.ChildMenu = null;
		}
		if (Manager.FocusedControl is MenuBase)
		{
			Focused = true;
		}
		Invalidate();
		base.ItemIndex = -1;
	}

	protected override void OnClick(EventArgs e)
	{
		base.OnClick(e);
		MouseEventArgs mouseEventArgs = ((e is MouseEventArgs) ? ((MouseEventArgs)e) : new MouseEventArgs());
		if ((mouseEventArgs.Button != MouseButton.Left && mouseEventArgs.Button != 0) || base.ItemIndex < 0 || !base.Items[base.ItemIndex].Enabled)
		{
			return;
		}
		if (base.ItemIndex >= 0 && base.Items[base.ItemIndex].Items != null && base.Items[base.ItemIndex].Items.Count > 0)
		{
			if (base.ChildMenu != null)
			{
				base.ChildMenu.Dispose();
				base.ChildMenu = null;
			}
			base.ChildMenu = new ContextMenu(Manager);
			(base.ChildMenu as ContextMenu).RootMenu = this;
			(base.ChildMenu as ContextMenu).ParentMenu = this;
			(base.ChildMenu as ContextMenu).Sender = Root;
			base.ChildMenu.Items.AddRange(base.Items[base.ItemIndex].Items);
			int y = Root.AbsoluteTop + rs[base.ItemIndex].Bottom + 1;
			(base.ChildMenu as ContextMenu).Show(Root, Root.AbsoluteLeft + rs[base.ItemIndex].Left, y);
			if (mouseEventArgs.Button == MouseButton.None)
			{
				(base.ChildMenu as ContextMenu).ItemIndex = 0;
			}
		}
		else if (base.ItemIndex >= 0)
		{
			base.Items[base.ItemIndex].ClickInvoke(mouseEventArgs);
		}
	}

	protected override void OnKeyPress(KeyEventArgs e)
	{
		base.OnKeyPress(e);
		if (e.Key == Keys.Right)
		{
			base.ItemIndex++;
			e.Handled = true;
		}
		if (e.Key == Keys.Left)
		{
			base.ItemIndex--;
			e.Handled = true;
		}
		if (base.ItemIndex > base.Items.Count - 1)
		{
			base.ItemIndex = 0;
		}
		if (base.ItemIndex < 0)
		{
			base.ItemIndex = base.Items.Count - 1;
		}
		if (e.Key == Keys.Down && base.Items.Count > 0 && base.Items[base.ItemIndex].Items.Count > 0)
		{
			e.Handled = true;
			OnClick(new MouseEventArgs(default(MouseState), MouseButton.None, 0, Point.Zero));
		}
		if (e.Key == Keys.Escape)
		{
			e.Handled = true;
			base.ItemIndex = -1;
		}
	}

	protected override void OnGamePadPress(GamePadEventArgs e)
	{
		base.OnGamePadPress(e);
		if (e.Button == GamePadActions.Right)
		{
			base.ItemIndex++;
			e.Handled = true;
		}
		if (e.Button == GamePadActions.Left)
		{
			base.ItemIndex--;
			e.Handled = true;
		}
		if (base.ItemIndex > base.Items.Count - 1)
		{
			base.ItemIndex = 0;
		}
		if (base.ItemIndex < 0)
		{
			base.ItemIndex = base.Items.Count - 1;
		}
		if (e.Button == GamePadActions.Down && base.Items[base.ItemIndex].Items.Count > 0)
		{
			e.Handled = true;
			OnClick(new MouseEventArgs(default(MouseState), MouseButton.None, 0, Point.Zero));
		}
	}

	protected override void OnFocusGained(EventArgs e)
	{
		base.OnFocusGained(e);
		if (base.ItemIndex < 0 && base.Items.Count > 0)
		{
			base.ItemIndex = 0;
		}
	}

	protected override void OnFocusLost(EventArgs e)
	{
		base.OnFocusLost(e);
		if (base.ChildMenu == null || !base.ChildMenu.Visible)
		{
			base.ItemIndex = -1;
		}
	}
}
