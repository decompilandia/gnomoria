using Microsoft.Xna.Framework;

namespace Game.GUI.Controls;

public class CheckBox : ButtonBase
{
	private const string skCheckBox = "CheckBox";

	private const string lrCheckBox = "Control";

	private const string lrChecked = "Checked";

	private const string lrPartialChecked = "PartialChecked";

	private bool state = false;

	private bool partialChecked = false;

	public virtual bool Checked
	{
		get
		{
			return state;
		}
		set
		{
			if (state != value)
			{
				state = value;
				Invalidate();
				if (!Suspended)
				{
					OnCheckedChanged(new EventArgs());
				}
			}
		}
	}

	public virtual bool PartialChecked
	{
		get
		{
			return partialChecked;
		}
		set
		{
			if (partialChecked != value)
			{
				partialChecked = value;
				Invalidate();
				if (!Suspended)
				{
					OnPartialCheckedChanged(new EventArgs());
				}
			}
		}
	}

	public event EventHandler CheckedChanged;

	public event EventHandler PartialCheckedChanged;

	public CheckBox(Manager manager)
		: base(manager)
	{
		CheckLayer(Skin, "Checked");
		Width = 64;
		Height = 16;
	}

	public override void Init()
	{
		base.Init();
	}

	protected internal override void InitSkin()
	{
		base.InitSkin();
		Skin = new SkinControl(Manager.Skin.Controls["CheckBox"]);
	}

	protected override void DrawControl(Renderer renderer, Rectangle rect, GameTime gameTime)
	{
		SkinLayer skinLayer = Skin.Layers["Checked"];
		SkinText skinText = Skin.Layers["Checked"].Text;
		if (partialChecked)
		{
			skinLayer = Skin.Layers["PartialChecked"];
			skinText = Skin.Layers["PartialChecked"].Text;
		}
		else if (!state)
		{
			skinLayer = Skin.Layers["Control"];
			skinText = Skin.Layers["Control"].Text;
		}
		rect.Width = skinLayer.Width;
		rect.Height = skinLayer.Height;
		Rectangle rect2 = new Rectangle(rect.Left + rect.Width + 4, rect.Y, Width - (skinLayer.Width + 4), rect.Height);
		renderer.DrawLayer(this, skinLayer, rect);
		renderer.DrawString(this, skinLayer, Text, rect2, margins: false, 0, 0);
	}

	protected override void OnClick(EventArgs e)
	{
		MouseEventArgs mouseEventArgs = ((e is MouseEventArgs) ? ((MouseEventArgs)e) : new MouseEventArgs());
		if (mouseEventArgs.Button == MouseButton.Left || mouseEventArgs.Button == MouseButton.None)
		{
			Checked = !Checked;
		}
		base.OnClick(e);
	}

	protected virtual void OnCheckedChanged(EventArgs e)
	{
		if (this.CheckedChanged != null)
		{
			this.CheckedChanged(this, e);
		}
	}

	protected virtual void OnPartialCheckedChanged(EventArgs e)
	{
		if (this.PartialCheckedChanged != null)
		{
			this.PartialCheckedChanged(this, e);
		}
	}
}
