using System;
using Microsoft.Xna.Framework;

namespace Game.GUI.Controls;

public class ProgressBar : Control
{
	private int range = 100;

	private int value = 0;

	private double time = 0.0;

	private int sign = 1;

	private ProgressBarMode mode = ProgressBarMode.Default;

	public int Value
	{
		get
		{
			return value;
		}
		set
		{
			if (mode == ProgressBarMode.Default && this.value != value)
			{
				this.value = value;
				if (this.value > range)
				{
					this.value = range;
				}
				if (this.value < 0)
				{
					this.value = 0;
				}
				Invalidate();
				if (!Suspended)
				{
					OnValueChanged(new EventArgs());
				}
			}
		}
	}

	public ProgressBarMode Mode
	{
		get
		{
			return mode;
		}
		set
		{
			if (mode != value)
			{
				mode = value;
				if (mode == ProgressBarMode.Infinite)
				{
					range = 100;
					this.value = 0;
					time = 0.0;
					sign = 1;
				}
				else
				{
					this.value = 0;
					range = 100;
				}
				Invalidate();
				if (!Suspended)
				{
					OnModeChanged(new EventArgs());
				}
			}
		}
	}

	public int Range
	{
		get
		{
			return range;
		}
		set
		{
			if (range != value && mode == ProgressBarMode.Default)
			{
				range = value;
				if (range < 0)
				{
					range = 0;
				}
				if (range < this.value)
				{
					this.value = range;
				}
				Invalidate();
				if (!Suspended)
				{
					OnRangeChanged(new EventArgs());
				}
			}
		}
	}

	public event EventHandler ValueChanged;

	public event EventHandler RangeChanged;

	public event EventHandler ModeChanged;

	public ProgressBar(Manager manager)
		: base(manager)
	{
		Width = 128;
		Height = 16;
		MinimumHeight = 8;
		MinimumWidth = 32;
		Passive = true;
		CanFocus = false;
	}

	public override void Init()
	{
		base.Init();
	}

	protected override void DrawControl(Renderer renderer, Rectangle rect, GameTime gameTime)
	{
		CheckLayer(Skin, "Control");
		CheckLayer(Skin, "Scale");
		base.DrawControl(renderer, rect, gameTime);
		if (Value <= 0 && mode != ProgressBarMode.Infinite)
		{
			return;
		}
		SkinLayer skinLayer = Skin.Layers["Control"];
		SkinLayer skinLayer2 = Skin.Layers["Scale"];
		Rectangle rectangle = new Rectangle(rect.Left + skinLayer.ContentMargins.Left, rect.Top + skinLayer.ContentMargins.Top, rect.Width - skinLayer.ContentMargins.Vertical, rect.Height - skinLayer.ContentMargins.Horizontal);
		float num = (float)value / (float)range * 100f;
		int num2 = (int)(num / 100f * (float)rectangle.Width);
		Rectangle rect2;
		if (mode == ProgressBarMode.Default)
		{
			if (num2 < skinLayer2.SizingMargins.Vertical)
			{
				num2 = skinLayer2.SizingMargins.Vertical;
			}
			rect2 = new Rectangle(rectangle.Left, rectangle.Top, num2, rectangle.Height);
		}
		else
		{
			int num3 = rectangle.Left + num2;
			if (num3 > rectangle.Left + skinLayer.ContentMargins.Left + rectangle.Width - rectangle.Width / 4)
			{
				num3 = rectangle.Left + skinLayer.ContentMargins.Left + rectangle.Width - rectangle.Width / 4;
			}
			rect2 = new Rectangle(num3, rectangle.Top, rectangle.Width / 4, rectangle.Height);
		}
		renderer.DrawLayer(this, skinLayer2, rect2);
	}

	protected internal override void Update(GameTime gameTime)
	{
		base.Update(gameTime);
		if (mode != ProgressBarMode.Infinite || !Enabled || !Visible)
		{
			return;
		}
		time += gameTime.ElapsedGameTime.TotalMilliseconds;
		if (time >= 33.0)
		{
			value += sign * (int)Math.Ceiling(time / 20.0);
			if (value >= Range - Range / 4)
			{
				value = Range - Range / 4;
				sign = -1;
			}
			else if (value <= 0)
			{
				value = 0;
				sign = 1;
			}
			time = 0.0;
			Invalidate();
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

	protected virtual void OnModeChanged(EventArgs e)
	{
		if (this.ModeChanged != null)
		{
			this.ModeChanged(this, e);
		}
	}
}
