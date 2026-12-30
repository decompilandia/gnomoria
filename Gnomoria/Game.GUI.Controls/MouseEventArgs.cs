using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Game.GUI.Controls;

public class MouseEventArgs : EventArgs
{
	public MouseState State = default(MouseState);

	public MouseButton Button = MouseButton.None;

	public int ScrollWheelValue = 0;

	public int DeltaScrollWheelValue = 0;

	public Point Position = new Point(0, 0);

	public Point Difference = new Point(0, 0);

	public MouseEventArgs()
	{
	}

	public MouseEventArgs(MouseState state, MouseButton button, int scrollWheel, Point position)
	{
		State = state;
		Button = button;
		ScrollWheelValue = scrollWheel;
		Position = position;
	}

	public MouseEventArgs(MouseEventArgs e)
	{
		State = e.State;
		Button = e.Button;
		ScrollWheelValue = e.ScrollWheelValue;
		DeltaScrollWheelValue = e.DeltaScrollWheelValue;
		Position = e.Position;
		Difference = e.Difference;
	}
}
