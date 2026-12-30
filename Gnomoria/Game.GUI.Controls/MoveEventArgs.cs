namespace Game.GUI.Controls;

public class MoveEventArgs : EventArgs
{
	public int Left = 0;

	public int Top = 0;

	public int OldLeft = 0;

	public int OldTop = 0;

	public MoveEventArgs()
	{
	}

	public MoveEventArgs(int left, int top, int oldLeft, int oldTop)
	{
		Left = left;
		Top = top;
		OldLeft = oldLeft;
		OldTop = oldTop;
	}
}
