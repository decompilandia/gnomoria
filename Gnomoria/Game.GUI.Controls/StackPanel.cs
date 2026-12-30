using Microsoft.Xna.Framework;

namespace Game.GUI.Controls;

public class StackPanel : Container
{
	private Orientation orientation;

	private int mChildrenWidth;

	private int mChildrenHeight;

	public int ChildrenWidth => mChildrenWidth;

	public int ChildrenHeight => mChildrenHeight;

	public StackPanel(Manager manager, Orientation orientation)
		: base(manager)
	{
		this.orientation = orientation;
		Color = Color.Transparent;
	}

	private void CalcLayout()
	{
		int num = 0;
		int num2 = 0;
		foreach (Control control in ClientArea.Controls)
		{
			Margins margins = control.Margins;
			if (orientation == Orientation.Vertical)
			{
				num = (control.Top = num + margins.Top);
				num += control.Height;
				num += margins.Bottom;
				control.Left = 0;
				if (num2 < control.Width + margins.Horizontal)
				{
					num2 = control.Width + margins.Horizontal;
				}
			}
			if (orientation == Orientation.Horizontal)
			{
				num2 = (control.Left = num2 + margins.Left);
				num2 += control.Width;
				num2 += margins.Right;
				control.Top = 0;
				if (num < control.Height + margins.Vertical)
				{
					num = control.Height + margins.Vertical;
				}
			}
		}
		mChildrenHeight = num;
		mChildrenWidth = num2;
	}

	public void ResizeToChildren()
	{
		ClientWidth = ((MinimumWidth > mChildrenWidth) ? MinimumWidth : mChildrenWidth);
		ClientHeight = ((MinimumHeight > mChildrenHeight) ? MinimumHeight : mChildrenHeight);
	}

	protected override void DrawControl(Renderer renderer, Rectangle rect, GameTime gameTime)
	{
		base.DrawControl(renderer, rect, gameTime);
	}

	protected override void OnResize(ResizeEventArgs e)
	{
		CalcLayout();
		base.OnResize(e);
	}
}
