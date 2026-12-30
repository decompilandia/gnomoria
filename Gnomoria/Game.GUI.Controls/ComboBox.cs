using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Game.GUI.Controls;

public class ComboBox : TextBox
{
	private Button btnDown = null;

	private List<object> items = new List<object>();

	private ListBox lstCombo = null;

	private int maxItems = 5;

	private bool drawSelection = false;

	public override bool ReadOnly
	{
		get
		{
			return base.ReadOnly;
		}
		set
		{
			base.ReadOnly = value;
			CaretVisible = !value;
			if (value)
			{
				base.Cursor = Manager.Skin.Cursors["Default"].Resource;
			}
			else
			{
				base.Cursor = Manager.Skin.Cursors["Text"].Resource;
			}
		}
	}

	public bool DrawSelection
	{
		get
		{
			return drawSelection;
		}
		set
		{
			drawSelection = value;
		}
	}

	public override string Text
	{
		get
		{
			return base.Text;
		}
		set
		{
			base.Text = value;
		}
	}

	public virtual ListBox ListBox => lstCombo;

	public override int Width
	{
		get
		{
			return base.Width;
		}
		set
		{
			base.Width = value;
			if (lstCombo != null)
			{
				lstCombo.Width = base.Width;
			}
		}
	}

	public virtual List<object> Items => items;

	public int MaxItems
	{
		get
		{
			return maxItems;
		}
		set
		{
			if (maxItems != value)
			{
				maxItems = value;
				if (!Suspended)
				{
					OnMaxItemsChanged(new EventArgs());
				}
			}
		}
	}

	public int ItemIndex
	{
		get
		{
			if (lstCombo == null)
			{
				return -1;
			}
			return lstCombo.ItemIndex;
		}
		set
		{
			if (lstCombo != null)
			{
				if (value >= 0 && value < items.Count)
				{
					lstCombo.ItemIndex = value;
					Text = lstCombo.Items[value].ToString();
					if (lstCombo.Items[value] is ListItem listItem && listItem.ToolTipText != "")
					{
						ToolTip.Text = listItem.ToolTipText;
					}
					else
					{
						ToolTip.Text = lstCombo.ToolTip.Text;
					}
				}
				else
				{
					lstCombo.ItemIndex = -1;
				}
			}
			if (!Suspended)
			{
				OnItemIndexChanged(new EventArgs());
			}
		}
	}

	public event EventHandler MaxItemsChanged;

	public event EventHandler ItemIndexChanged;

	public ComboBox(Manager manager)
		: base(manager)
	{
		Height = 26;
		Width = 64;
		ReadOnly = true;
		btnDown = new Button(Manager);
		btnDown.Init();
		btnDown.Skin = new SkinControl(Manager.Skin.Controls["ComboBox.Button"]);
		btnDown.CanFocus = false;
		btnDown.Click += btnDown_Click;
		Add(btnDown, client: false);
		lstCombo = new ListBox(Manager);
		lstCombo.Init();
		lstCombo.HotTrack = true;
		lstCombo.Detached = true;
		lstCombo.Visible = false;
		lstCombo.Click += lstCombo_Click;
		lstCombo.FocusLost += lstCombo_FocusLost;
		lstCombo.Items = items;
		manager.Input.MouseDown += Input_MouseDown;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			if (lstCombo != null)
			{
				lstCombo.Dispose();
				lstCombo = null;
			}
			Manager.Input.MouseDown -= Input_MouseDown;
		}
		base.Dispose(disposing);
	}

	public override void Init()
	{
		base.Init();
		lstCombo.Skin = new SkinControl(Manager.Skin.Controls["ComboBox.ListBox"]);
		btnDown.Glyph = new Glyph(Manager.Skin.Images["Shared.ArrowDown"].Resource);
		btnDown.Glyph.Color = Manager.Skin.Controls["ComboBox.Button"].Layers["Control"].Text.Colors.Enabled;
		btnDown.Glyph.SizeMode = SizeMode.Centered;
	}

	protected internal override void InitSkin()
	{
		base.InitSkin();
		Skin = new SkinControl(Manager.Skin.Controls["ComboBox"]);
		AdjustMargins();
		ReadOnly = ReadOnly;
	}

	protected override void DrawControl(Renderer renderer, Rectangle rect, GameTime gameTime)
	{
		base.DrawControl(renderer, rect, gameTime);
		if (ReadOnly && (Focused || lstCombo.Focused) && drawSelection)
		{
			SkinLayer skinLayer = Skin.Layers[0];
			renderer.Draw(destination: new Rectangle(rect.Left + skinLayer.ContentMargins.Left, rect.Top + skinLayer.ContentMargins.Top, Width - skinLayer.ContentMargins.Horizontal - btnDown.Width, Height - skinLayer.ContentMargins.Vertical), texture: Manager.Skin.Images["ListBox.Selection"].Resource, color: Color.FromNonPremultiplied(255, 255, 255, 128));
		}
	}

	protected override void OnResize(ResizeEventArgs e)
	{
		base.OnResize(e);
		if (btnDown != null)
		{
			btnDown.Height = Height - Skin.Layers[0].ContentMargins.Vertical;
			btnDown.Width = btnDown.Height;
			btnDown.Top = Skin.Layers[0].ContentMargins.Top;
			btnDown.Left = Width - btnDown.Width - Skin.Layers[0].ContentMargins.Right;
		}
	}

	private void btnDown_Click(object sender, EventArgs e)
	{
		if (items != null && items.Count > 0)
		{
			if (Root != null && Root is Container)
			{
				(Root as Container).Add(lstCombo, client: false);
				lstCombo.Alpha = Root.Alpha;
				lstCombo.Left = AbsoluteLeft - Root.Left;
				lstCombo.Top = AbsoluteTop - Root.Top + Height + 1;
			}
			else
			{
				Manager.Add(lstCombo);
				lstCombo.Alpha = Alpha;
				lstCombo.Left = AbsoluteLeft;
				lstCombo.Top = AbsoluteTop + Height + 1;
			}
			lstCombo.AutoHeight(maxItems);
			if (lstCombo.AbsoluteTop + lstCombo.Height > Manager.TargetHeight)
			{
				lstCombo.Top = lstCombo.Top - Height - lstCombo.Height - 2;
			}
			lstCombo.Visible = !lstCombo.Visible;
			lstCombo.Focused = true;
			lstCombo.AutoHeight(maxItems);
		}
	}

	private void Input_MouseDown(object sender, MouseEventArgs e)
	{
		if ((!ReadOnly || e.Position.X < AbsoluteLeft || e.Position.X > AbsoluteLeft + Width || e.Position.Y < AbsoluteTop || e.Position.Y > AbsoluteTop + Height) && lstCombo != null && lstCombo.Visible && (e.Position.X < lstCombo.AbsoluteLeft || e.Position.X > lstCombo.AbsoluteLeft + lstCombo.Width || e.Position.Y < lstCombo.AbsoluteTop || e.Position.Y > lstCombo.AbsoluteTop + lstCombo.Height) && (e.Position.X < btnDown.AbsoluteLeft || e.Position.X > btnDown.AbsoluteLeft + btnDown.Width || e.Position.Y < btnDown.AbsoluteTop || e.Position.Y > btnDown.AbsoluteTop + btnDown.Height))
		{
			btnDown_Click(sender, e);
		}
	}

	private void lstCombo_Click(object sender, EventArgs e)
	{
		MouseEventArgs mouseEventArgs = ((e is MouseEventArgs) ? ((MouseEventArgs)e) : new MouseEventArgs());
		if (mouseEventArgs.Button == MouseButton.Left || mouseEventArgs.Button == MouseButton.None)
		{
			lstCombo.Visible = false;
			if (lstCombo.ItemIndex >= 0)
			{
				Text = lstCombo.Items[lstCombo.ItemIndex].ToString();
				Focused = true;
				ItemIndex = lstCombo.ItemIndex;
			}
		}
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		if (e.Key == Keys.Down)
		{
			e.Handled = true;
			btnDown_Click(this, new MouseEventArgs());
		}
		base.OnKeyDown(e);
	}

	protected override void OnGamePadDown(GamePadEventArgs e)
	{
		if (!e.Handled && (e.Button == GamePadActions.Click || e.Button == GamePadActions.Press || e.Button == GamePadActions.Down))
		{
			e.Handled = true;
			btnDown_Click(this, new MouseEventArgs());
		}
		base.OnGamePadDown(e);
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		base.OnMouseDown(e);
		if (ReadOnly && e.Button == MouseButton.Left)
		{
			btnDown_Click(this, new MouseEventArgs());
		}
	}

	protected virtual void OnMaxItemsChanged(EventArgs e)
	{
		if (this.MaxItemsChanged != null)
		{
			this.MaxItemsChanged(this, e);
		}
	}

	protected virtual void OnItemIndexChanged(EventArgs e)
	{
		if (this.ItemIndexChanged != null)
		{
			this.ItemIndexChanged(this, e);
		}
	}

	private void lstCombo_FocusLost(object sender, EventArgs e)
	{
		Invalidate();
	}

	protected override void AdjustMargins()
	{
		base.AdjustMargins();
		ClientMargins = new Margins(ClientMargins.Left, ClientMargins.Top, ClientMargins.Right + 16, ClientMargins.Bottom);
	}

	protected override void OnMouseWheel(MouseEventArgs e)
	{
		base.OnMouseWheel(e);
		if (Parent != null)
		{
			Parent.SendMessage(Message.MouseWheel, e);
		}
	}
}
