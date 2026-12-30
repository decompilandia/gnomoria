namespace Game.GUI.Controls;

public class ResizeEventArgs : EventArgs
{
	public int Width = 0;

	public int Height = 0;

	public int OldWidth = 0;

	public int OldHeight = 0;

	public ResizeEventArgs()
	{
	}

	public ResizeEventArgs(int width, int height, int oldWidth, int oldHeight)
	{
		Width = width;
		Height = height;
		OldWidth = oldWidth;
		OldHeight = oldHeight;
	}
}
