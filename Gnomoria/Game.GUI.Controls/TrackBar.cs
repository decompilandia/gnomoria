using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Game.GUI.Controls;

public class TrackBar : Control
{
	private int range = 100;

	private int value = 0;

	private int stepSize = 1;

	private int pageSize = 5;

	private bool scale = true;

	private Button btnSlider;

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
				if (this.value > range)
				{
					this.value = range;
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
				if (stepSize > range)
				{
					stepSize = range;
				}
				if (!Suspended)
				{
					OnStepSizeChanged(new EventArgs());
				}
			}
		}
	}

	public virtual bool Scale
	{
		get
		{
			return scale;
		}
		set
		{
			scale = value;
		}
	}

	public event EventHandler ValueChanged;

	public event EventHandler RangeChanged;

	public event EventHandler StepSizeChanged;

	public event EventHandler PageSizeChanged;

	public TrackBar(Manager manager)
		: base(manager)
	{
		Width = 64;
		Height = 20;
		CanFocus = false;
		btnSlider = new Button(Manager);
		btnSlider.Init();
		btnSlider.Text = "";
		btnSlider.CanFocus = true;
		btnSlider.Parent = this;
		btnSlider.Anchor = Anchors.Vertical | Anchors.Left;
		btnSlider.Detached = true;
		btnSlider.Movable = true;
		btnSlider.Move += btnSlider_Move;
		btnSlider.KeyPress += btnSlider_KeyPress;
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing)
		{
			btnSlider.Move -= btnSlider_Move;
			btnSlider.KeyPress -= btnSlider_KeyPress;
			btnSlider.GamePadPress -= btnSlider_GamePadPress;
			btnSlider.Dispose();
		}
	}

	public override void Init()
	{
		base.Init();
		btnSlider.Skin = new SkinControl(Manager.Skin.Controls["TrackBar.Button"]);
	}

	protected internal override void InitSkin()
	{
		base.InitSkin();
		Skin = new SkinControl(Manager.Skin.Controls["TrackBar"]);
	}

	protected override void DrawControl(Renderer renderer, Rectangle rect, GameTime gameTime)
	{
		RecalcParams();
		SkinLayer skinLayer = Skin.Layers["Control"];
		SkinLayer skinLayer2 = Skin.Layers["Scale"];
		float num = 0.66f;
		int num2 = (int)(num * (float)rect.Height);
		int num3 = rect.Top + (Height - num2) / 2;
		float num4 = (float)value / (float)range;
		int num5 = (int)Math.Ceiling(num4 * (float)(rect.Width - skinLayer.ContentMargins.Horizontal - btnSlider.Width)) + 2;
		if (num5 < skinLayer2.SizingMargins.Vertical)
		{
			num5 = skinLayer2.SizingMargins.Vertical;
		}
		if (num5 > rect.Width - skinLayer.ContentMargins.Horizontal)
		{
			num5 = rect.Width - skinLayer.ContentMargins.Horizontal;
		}
		Rectangle rect2 = new Rectangle(rect.Left + skinLayer.ContentMargins.Left, num3 + skinLayer.ContentMargins.Top, num5, num2 - skinLayer.ContentMargins.Vertical);
		base.DrawControl(renderer, new Rectangle(rect.Left, num3, rect.Width, num2), gameTime);
		if (scale)
		{
			renderer.DrawLayer(this, skinLayer2, rect2);
		}
	}

	private void btnSlider_Move(object sender, MoveEventArgs e)
	{
		SkinLayer skinLayer = Skin.Layers["Control"];
		int num = btnSlider.Width;
		int num2 = Width - skinLayer.ContentMargins.Horizontal - num;
		int num3 = e.Left;
		if (num3 < skinLayer.ContentMargins.Left)
		{
			num3 = skinLayer.ContentMargins.Left;
		}
		if (num3 > num2 + skinLayer.ContentMargins.Left)
		{
			num3 = num2 + skinLayer.ContentMargins.Left;
		}
		btnSlider.SetPosition(num3, 0);
		float num4 = (float)range / (float)num2;
		Value = (int)Math.Ceiling((float)(num3 - skinLayer.ContentMargins.Left) * num4);
		Value -= Value % StepSize;
	}

	private void RecalcParams()
	{
		if (btnSlider != null)
		{
			if (btnSlider.Width > 12)
			{
				btnSlider.Glyph = new Glyph(Manager.Skin.Images["Shared.Glyph"].Resource);
				btnSlider.Glyph.SizeMode = SizeMode.Centered;
			}
			else
			{
				btnSlider.Glyph = null;
			}
			SkinLayer skinLayer = Skin.Layers["Control"];
			btnSlider.Width = (int)((double)Height * 0.8);
			btnSlider.Height = Height;
			int num = btnSlider.Width;
			int num2 = Width - skinLayer.ContentMargins.Horizontal - num;
			float num3 = (float)range / (float)num2;
			int num4 = skinLayer.ContentMargins.Left + (int)Math.Ceiling((float)Value / num3);
			if (num4 < skinLayer.ContentMargins.Left)
			{
				num4 = skinLayer.ContentMargins.Left;
			}
			if (num4 > num2 + skinLayer.ContentMargins.Left)
			{
				num4 = num2 + skinLayer.ContentMargins.Left;
			}
			btnSlider.SetPosition(num4, 0);
		}
	}

	protected override void OnMousePress(MouseEventArgs e)
	{
		base.OnMouseDown(e);
		if (e.Button == MouseButton.Left)
		{
			int x = e.Position.X;
			if (x < btnSlider.Left)
			{
				Value -= pageSize;
			}
			else if (x >= btnSlider.Left + btnSlider.Width)
			{
				Value += pageSize;
			}
		}
	}

	private void btnSlider_GamePadPress(object sender, GamePadEventArgs e)
	{
		if (e.Button == GamePadActions.Left || e.Button == GamePadActions.Down)
		{
			Value -= stepSize;
		}
		if (e.Button == GamePadActions.Right || e.Button == GamePadActions.Up)
		{
			Value += stepSize;
		}
	}

	private void btnSlider_KeyPress(object sender, KeyEventArgs e)
	{
		if (e.Key == Keys.Left || e.Key == Keys.Down)
		{
			Value -= stepSize;
		}
		else if (e.Key == Keys.Right || e.Key == Keys.Up)
		{
			Value += stepSize;
		}
		else if (e.Key == Keys.PageDown)
		{
			Value -= pageSize;
		}
		else if (e.Key == Keys.PageUp)
		{
			Value += pageSize;
		}
		else if (e.Key == Keys.Home)
		{
			Value = 0;
		}
		else if (e.Key == Keys.End)
		{
			Value = Range;
		}
	}

	protected override void OnResize(ResizeEventArgs e)
	{
		base.OnResize(e);
		RecalcParams();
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
