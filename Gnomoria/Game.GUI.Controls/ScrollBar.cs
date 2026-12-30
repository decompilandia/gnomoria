using System;
using Microsoft.Xna.Framework;

namespace Game.GUI.Controls;

public class ScrollBar : Control
{
	private int range = 100;

	private int value = 0;

	private int pageSize = 50;

	private int stepSize = 10;

	private Orientation orientation = Orientation.Vertical;

	private Button btnMinus = null;

	private Button btnPlus = null;

	private Button btnSlider = null;

	private string strButton = "ScrollBar.ButtonVert";

	private string strRail = "ScrollBar.RailVert";

	private string strSlider = "ScrollBar.SliderVert";

	private string strGlyph = "ScrollBar.GlyphVert";

	private string strMinus = "ScrollBar.ArrowUp";

	private string strPlus = "ScrollBar.ArrowDown";

	public virtual int Value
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
				if (this.value < 0)
				{
					this.value = 0;
				}
				if (this.value > range - pageSize)
				{
					this.value = range - pageSize;
				}
				Invalidate();
				if (!Suspended)
				{
					OnValueChanged(new EventArgs());
				}
			}
		}
	}

	public virtual int Range
	{
		get
		{
			return range;
		}
		set
		{
			if (range != value)
			{
				range = value;
				if (pageSize > range)
				{
					pageSize = range;
				}
				RecalcParams();
				if (!Suspended)
				{
					OnRangeChanged(new EventArgs());
				}
			}
		}
	}

	public virtual int PageSize
	{
		get
		{
			return pageSize;
		}
		set
		{
			if (pageSize != value)
			{
				pageSize = value;
				if (pageSize > range)
				{
					pageSize = range;
				}
				RecalcParams();
				if (!Suspended)
				{
					OnPageSizeChanged(new EventArgs());
				}
			}
		}
	}

	public virtual int StepSize
	{
		get
		{
			return stepSize;
		}
		set
		{
			if (stepSize != value)
			{
				stepSize = value;
				if (!Suspended)
				{
					OnStepSizeChanged(new EventArgs());
				}
			}
		}
	}

	public event EventHandler ValueChanged;

	public event EventHandler RangeChanged;

	public event EventHandler StepSizeChanged;

	public event EventHandler PageSizeChanged;

	public ScrollBar(Manager manager, Orientation orientation)
		: base(manager)
	{
		this.orientation = orientation;
		CanFocus = false;
		if (orientation == Orientation.Horizontal)
		{
			strButton = "ScrollBar.ButtonHorz";
			strRail = "ScrollBar.RailHorz";
			strSlider = "ScrollBar.SliderHorz";
			strGlyph = "ScrollBar.GlyphHorz";
			strMinus = "ScrollBar.ArrowLeft";
			strPlus = "ScrollBar.ArrowRight";
			MinimumHeight = 16;
			MinimumWidth = 46;
			Width = 64;
			Height = 16;
		}
		else
		{
			strButton = "ScrollBar.ButtonVert";
			strRail = "ScrollBar.RailVert";
			strSlider = "ScrollBar.SliderVert";
			strGlyph = "ScrollBar.GlyphVert";
			strMinus = "ScrollBar.ArrowUp";
			strPlus = "ScrollBar.ArrowDown";
			MinimumHeight = 46;
			MinimumWidth = 16;
			Width = 16;
			Height = 64;
		}
		btnMinus = new Button(Manager);
		btnMinus.Init();
		btnMinus.Text = "";
		btnMinus.MousePress += ArrowPress;
		btnMinus.CanFocus = false;
		btnSlider = new Button(Manager);
		btnSlider.Init();
		btnSlider.Text = "";
		btnSlider.CanFocus = false;
		btnSlider.MinimumHeight = 16;
		btnSlider.MinimumWidth = 16;
		btnPlus = new Button(Manager);
		btnPlus.Init();
		btnPlus.Text = "";
		btnPlus.MousePress += ArrowPress;
		btnPlus.CanFocus = false;
		btnSlider.Move += btnSlider_Move;
		Add(btnMinus);
		Add(btnSlider);
		Add(btnPlus);
	}

	public override void Init()
	{
		base.Init();
		SkinControl skinControl = new SkinControl(btnPlus.Skin);
		skinControl.Layers["Control"] = new SkinLayer(Skin.Layers[strButton]);
		skinControl.Layers[strButton].Name = "Control";
		Button button = btnPlus;
		SkinControl skinControl3 = (btnMinus.Skin = skinControl);
		button.Skin = skinControl3;
		SkinControl skinControl4 = new SkinControl(btnSlider.Skin);
		skinControl4.Layers["Control"] = new SkinLayer(Skin.Layers[strSlider]);
		skinControl4.Layers[strSlider].Name = "Control";
		btnSlider.Skin = skinControl4;
		btnMinus.Glyph = new Glyph(Skin.Layers[strMinus].Image.Resource);
		btnMinus.Glyph.SizeMode = SizeMode.Centered;
		btnMinus.Glyph.Color = Manager.Skin.Controls["Button"].Layers["Control"].Text.Colors.Enabled;
		btnPlus.Glyph = new Glyph(Skin.Layers[strPlus].Image.Resource);
		btnPlus.Glyph.SizeMode = SizeMode.Centered;
		btnPlus.Glyph.Color = Manager.Skin.Controls["Button"].Layers["Control"].Text.Colors.Enabled;
		btnSlider.Glyph = new Glyph(Skin.Layers[strGlyph].Image.Resource);
		btnSlider.Glyph.SizeMode = SizeMode.Centered;
	}

	protected internal override void InitSkin()
	{
		base.InitSkin();
		Skin = new SkinControl(Manager.Skin.Controls["ScrollBar"]);
	}

	protected override void DrawControl(Renderer renderer, Rectangle rect, GameTime gameTime)
	{
		RecalcParams();
		SkinLayer skinLayer = Skin.Layers[strRail];
		renderer.DrawLayer(skinLayer, rect, Color.White, skinLayer.States.Enabled.Index);
	}

	private void ArrowPress(object sender, MouseEventArgs e)
	{
		if (e.Button != MouseButton.Left)
		{
			return;
		}
		if (sender == btnMinus)
		{
			Value -= StepSize;
			if (Value < 0)
			{
				Value = 0;
			}
		}
		else if (sender == btnPlus)
		{
			Value += StepSize;
			if (Value > range - pageSize)
			{
				Value = range - pageSize - 1;
			}
		}
	}

	protected override void OnResize(ResizeEventArgs e)
	{
		base.OnResize(e);
		RecalcParams();
		if (Value + PageSize > Range)
		{
			Value = Range - PageSize;
		}
	}

	private void RecalcParams()
	{
		if (btnMinus == null || btnPlus == null || btnSlider == null)
		{
			return;
		}
		if (orientation == Orientation.Horizontal)
		{
			btnMinus.Width = Height;
			btnMinus.Height = Height;
			btnPlus.Width = Height;
			btnPlus.Height = Height;
			btnPlus.Left = Width - Height;
			btnPlus.Top = 0;
			btnSlider.Movable = true;
			int num = btnMinus.Width + Skin.Layers[strSlider].OffsetX;
			btnSlider.MinimumWidth = Height;
			int num2 = Width - 2 * num;
			btnSlider.Width = (int)Math.Ceiling((float)(pageSize * num2) / (float)range);
			btnSlider.Height = Height;
			float num3 = (float)(Range - PageSize) / (float)(num2 - btnSlider.Width);
			int num4 = (int)Math.Ceiling((float)Value / num3);
			btnSlider.SetPosition(num + num4, 0);
			if (btnSlider.Left < num)
			{
				btnSlider.SetPosition(num, 0);
			}
			if (btnSlider.Left + btnSlider.Width + num > Width)
			{
				btnSlider.SetPosition(Width - num - btnSlider.Width, 0);
			}
		}
		else
		{
			btnMinus.Width = Width;
			btnMinus.Height = Width;
			btnPlus.Width = Width;
			btnPlus.Height = Width;
			btnPlus.Top = Height - Width;
			btnSlider.Movable = true;
			int num = btnMinus.Height + Skin.Layers[strSlider].OffsetY;
			btnSlider.MinimumHeight = Width;
			int num5 = Height - 2 * num;
			btnSlider.Height = (int)Math.Ceiling((float)(pageSize * num5) / (float)range);
			btnSlider.Width = Width;
			float num3 = (float)(Range - PageSize) / (float)(num5 - btnSlider.Height);
			int num4 = (int)Math.Ceiling((float)Value / num3);
			btnSlider.SetPosition(0, num + num4);
			if (btnSlider.Top < num)
			{
				btnSlider.SetPosition(0, num);
			}
			if (btnSlider.Top + btnSlider.Height + num > Height)
			{
				btnSlider.SetPosition(0, Height - num - btnSlider.Height);
			}
		}
	}

	private void btnSlider_Move(object sender, MoveEventArgs e)
	{
		if (orientation == Orientation.Horizontal)
		{
			int num = btnMinus.Width + Skin.Layers[strSlider].OffsetX;
			btnSlider.SetPosition(e.Left, 0);
			if (btnSlider.Left < num)
			{
				btnSlider.SetPosition(num, 0);
			}
			if (btnSlider.Left + btnSlider.Width + num > Width)
			{
				btnSlider.SetPosition(Width - num - btnSlider.Width, 0);
			}
		}
		else
		{
			int num = btnMinus.Height + Skin.Layers[strSlider].OffsetY;
			btnSlider.SetPosition(0, e.Top);
			if (btnSlider.Top < num)
			{
				btnSlider.SetPosition(0, num);
			}
			if (btnSlider.Top + btnSlider.Height + num > Height)
			{
				btnSlider.SetPosition(0, Height - num - btnSlider.Height);
			}
		}
		if (orientation == Orientation.Horizontal)
		{
			int num = btnMinus.Width + Skin.Layers[strSlider].OffsetX;
			int num2 = Width - 2 * num - btnSlider.Width;
			float num3 = (float)(Range - PageSize) / (float)num2;
			Value = (int)Math.Ceiling((float)(btnSlider.Left - num) * num3);
		}
		else
		{
			int num = btnMinus.Height + Skin.Layers[strSlider].OffsetY;
			int num4 = Height - 2 * num - btnSlider.Height;
			float num3 = (float)(Range - PageSize) / (float)num4;
			Value = (int)Math.Ceiling((float)(btnSlider.Top - num) * num3);
		}
	}

	protected override void OnMouseUp(MouseEventArgs e)
	{
		btnSlider.Passive = false;
		base.OnMouseUp(e);
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		base.OnMouseDown(e);
		btnSlider.Passive = true;
		if (e.Button != MouseButton.Left)
		{
			return;
		}
		int x;
		if (orientation == Orientation.Horizontal)
		{
			x = e.Position.X;
			if (x < btnSlider.Left)
			{
				Value -= pageSize;
				if (Value < 0)
				{
					Value = 0;
				}
			}
			else if (x >= btnSlider.Left + btnSlider.Width)
			{
				Value += pageSize;
				if (Value > range - pageSize)
				{
					Value = range - pageSize;
				}
			}
			return;
		}
		x = e.Position.Y;
		if (x < btnSlider.Top)
		{
			Value -= pageSize;
			if (Value < 0)
			{
				Value = 0;
			}
		}
		else if (x >= btnSlider.Top + btnSlider.Height)
		{
			Value += pageSize;
			if (Value > range - pageSize)
			{
				Value = range - pageSize;
			}
		}
	}

	protected override void OnMouseWheel(MouseEventArgs e)
	{
		base.OnMouseWheel(e);
		btnSlider.Passive = true;
		if (orientation != Orientation.Vertical)
		{
			return;
		}
		if (e.DeltaScrollWheelValue > 0)
		{
			Value -= StepSize;
			if (Value < 0)
			{
				Value = 0;
			}
		}
		else if (e.DeltaScrollWheelValue < 0)
		{
			Value += StepSize;
			if (Value > range - pageSize)
			{
				Value = range - pageSize;
			}
		}
	}

	protected virtual void OnValueChanged(EventArgs e)
	{
		if (this.ValueChanged != null)
		{
			this.ValueChanged(this, e);
		}
	}

	protected virtual void OnRangeChanged(EventArgs e)
	{
		if (this.RangeChanged != null)
		{
			this.RangeChanged(this, e);
		}
	}

	protected virtual void OnPageSizeChanged(EventArgs e)
	{
		if (this.PageSizeChanged != null)
		{
			this.PageSizeChanged(this, e);
		}
	}

	protected virtual void OnStepSizeChanged(EventArgs e)
	{
		if (this.StepSizeChanged != null)
		{
			this.StepSizeChanged(this, e);
		}
	}
}
