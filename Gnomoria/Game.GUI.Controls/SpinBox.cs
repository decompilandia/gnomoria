using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Game.GUI.Controls;

public class SpinBox : TextBox
{
	private Button btnUp = null;

	private Button btnDown = null;

	private bool reverseDirection = false;

	private bool drawSelection = false;

	private SpinBoxMode mode = SpinBoxMode.List;

	private List<object> items = new List<object>();

	private float value = -1f;

	private float minimum = 0f;

	private float maximum = 100f;

	private float step = 0.25f;

	private int rounding = 2;

	private int itemIndex = -1;

	public new virtual SpinBoxMode Mode
	{
		get
		{
			return mode;
		}
		set
		{
			mode = value;
		}
	}

	public virtual bool ReverseDirection
	{
		get
		{
			return reverseDirection;
		}
		set
		{
			reverseDirection = value;
		}
	}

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

	public virtual List<object> Items => items;

	public float Value
	{
		get
		{
			return value;
		}
		set
		{
			if (this.value != value)
			{
				this.value = value;
				Text = value.ToString("n" + rounding);
				Invalidate();
				if (this.ValueChanged != null)
				{
					this.ValueChanged(this, new EventArgs());
				}
			}
		}
	}

	public float Minimum
	{
		get
		{
			return minimum;
		}
		set
		{
			if (minimum != value)
			{
				minimum = value;
			}
		}
	}

	public float Maximum
	{
		get
		{
			return maximum;
		}
		set
		{
			if (maximum != value)
			{
				maximum = value;
			}
		}
	}

	public float Step
	{
		get
		{
			return step;
		}
		set
		{
			if (step != value)
			{
				step = value;
			}
		}
	}

	public int ItemIndex
	{
		get
		{
			return itemIndex;
		}
		set
		{
			if (mode == SpinBoxMode.List)
			{
				itemIndex = value;
				Text = items[itemIndex].ToString();
			}
		}
	}

	public int Rounding
	{
		get
		{
			return rounding;
		}
		set
		{
			if (rounding != value)
			{
				rounding = value;
				Invalidate();
			}
		}
	}

	public event EventHandler ValueChanged;

	public SpinBox(Manager manager, SpinBoxMode mode)
		: base(manager)
	{
		this.mode = mode;
		ReadOnly = true;
		Height = 26;
		Width = 64;
		btnUp = new Button(Manager);
		btnUp.Init();
		btnUp.CanFocus = false;
		btnUp.MousePress += btn_MousePress;
		Add(btnUp, client: false);
		btnDown = new Button(Manager);
		btnDown.Init();
		btnDown.CanFocus = false;
		btnDown.MousePress += btn_MousePress;
		Add(btnDown, client: false);
	}

	public override void Init()
	{
		base.Init();
		SkinControl skinControl = new SkinControl(btnUp.Skin);
		skinControl.Layers["Control"] = new SkinLayer(Skin.Layers["Button"]);
		skinControl.Layers["Button"].Name = "Control";
		Button button = btnUp;
		SkinControl skinControl3 = (btnDown.Skin = skinControl);
		button.Skin = skinControl3;
		btnUp.Glyph = new Glyph(Manager.Skin.Images["Shared.ArrowUp"].Resource);
		btnUp.Glyph.SizeMode = SizeMode.Centered;
		btnUp.Glyph.Color = Manager.Skin.Controls["Button"].Layers["Control"].Text.Colors.Enabled;
		btnDown.Glyph = new Glyph(Manager.Skin.Images["Shared.ArrowDown"].Resource);
		btnDown.Glyph.SizeMode = SizeMode.Centered;
		btnDown.Glyph.Color = Manager.Skin.Controls["Button"].Layers["Control"].Text.Colors.Enabled;
	}

	protected internal override void InitSkin()
	{
		base.InitSkin();
		Skin = new SkinControl(Manager.Skin.Controls["SpinBox"]);
	}

	protected override void DrawControl(Renderer renderer, Rectangle rect, GameTime gameTime)
	{
		base.DrawControl(renderer, rect, gameTime);
		if (ReadOnly && Focused && drawSelection)
		{
			SkinLayer skinLayer = Skin.Layers[0];
			renderer.Draw(destination: new Rectangle(rect.Left + skinLayer.ContentMargins.Left, rect.Top + skinLayer.ContentMargins.Top, Width - skinLayer.ContentMargins.Horizontal - btnDown.Width - btnUp.Width, Height - skinLayer.ContentMargins.Vertical), texture: Manager.Skin.Images["ListBox.Selection"].Resource, color: Color.FromNonPremultiplied(255, 255, 255, 128));
		}
	}

	protected override void OnResize(ResizeEventArgs e)
	{
		base.OnResize(e);
		if (btnUp != null)
		{
			btnUp.Height = Height - Skin.Layers["Control"].ContentMargins.Vertical;
			btnUp.Width = btnUp.Height;
			btnUp.Top = Skin.Layers["Control"].ContentMargins.Top;
			btnUp.Left = Width - btnUp.Width - Skin.Layers["Control"].ContentMargins.Right - btnUp.Width - 1;
		}
		if (btnDown != null)
		{
			btnDown.Height = Height - Skin.Layers["Control"].ContentMargins.Vertical;
			btnDown.Width = btnDown.Height;
			btnDown.Top = Skin.Layers["Control"].ContentMargins.Top;
			btnDown.Left = Width - btnDown.Width - Skin.Layers["Control"].ContentMargins.Right;
		}
	}

	private void ShiftIndex(bool direction)
	{
		if (reverseDirection)
		{
			direction = !direction;
		}
		if (mode == SpinBoxMode.List)
		{
			if (items.Count > 0)
			{
				if (direction)
				{
					itemIndex++;
				}
				else
				{
					itemIndex--;
				}
				if (itemIndex < 0)
				{
					itemIndex = 0;
				}
				if (itemIndex > items.Count - 1)
				{
					itemIndex = (itemIndex = items.Count - 1);
				}
				Text = items[itemIndex].ToString();
			}
		}
		else
		{
			if (direction)
			{
				Value += step;
			}
			else
			{
				Value -= step;
			}
			if (Value < minimum)
			{
				Value = minimum;
			}
			if (Value > maximum)
			{
				Value = maximum;
			}
		}
	}

	private void btn_MousePress(object sender, MouseEventArgs e)
	{
		Focused = true;
		if (sender == btnUp)
		{
			ShiftIndex(direction: true);
		}
		else if (sender == btnDown)
		{
			ShiftIndex(direction: false);
		}
	}

	protected override void OnKeyPress(KeyEventArgs e)
	{
		if (e.Key == Keys.Up)
		{
			e.Handled = true;
			ShiftIndex(direction: true);
		}
		else if (e.Key == Keys.Down)
		{
			e.Handled = true;
			ShiftIndex(direction: false);
		}
		base.OnKeyPress(e);
	}

	protected override void OnGamePadPress(GamePadEventArgs e)
	{
		if (e.Button == GamePadActions.Up)
		{
			e.Handled = true;
			ShiftIndex(direction: true);
		}
		else if (e.Button == GamePadActions.Down)
		{
			e.Handled = true;
			ShiftIndex(direction: false);
		}
		base.OnGamePadPress(e);
	}

	protected override void OnGamePadDown(GamePadEventArgs e)
	{
		base.OnGamePadDown(e);
	}
}
