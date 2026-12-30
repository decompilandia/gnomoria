namespace Game.GUI.Controls;

public abstract class ButtonBase : Control
{
	public override ControlState ControlState
	{
		get
		{
			if (DesignMode)
			{
				return ControlState.Enabled;
			}
			if (Suspended)
			{
				return ControlState.Disabled;
			}
			if (!Enabled)
			{
				return ControlState.Disabled;
			}
			if ((Pressed[1] && Inside) || (Focused && (Pressed[(int)GamePadActions.Press] || Pressed[0])))
			{
				return ControlState.Pressed;
			}
			if (Hovered && Inside)
			{
				return ControlState.Hovered;
			}
			if ((Focused && !Inside) || (Hovered && !Inside) || (Focused && !Hovered && Inside))
			{
				return ControlState.Focused;
			}
			return ControlState.Enabled;
		}
	}

	protected ButtonBase(Manager manager)
		: base(manager)
	{
		SetDefaultSize(72, 24);
		DoubleClicks = false;
	}

	public override void Init()
	{
		base.Init();
	}

	protected override void OnClick(EventArgs e)
	{
		MouseEventArgs mouseEventArgs = ((e is MouseEventArgs) ? ((MouseEventArgs)e) : new MouseEventArgs());
		if (mouseEventArgs.Button == MouseButton.Left || mouseEventArgs.Button == MouseButton.None)
		{
			base.OnClick(e);
		}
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
