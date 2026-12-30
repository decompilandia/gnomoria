using Microsoft.Xna.Framework;

namespace Game.GUI.Controls;

public class DrawEventArgs : EventArgs
{
	public Renderer Renderer = null;

	public Rectangle Rectangle = Rectangle.Empty;

	public GameTime GameTime = null;

	public DrawEventArgs()
	{
	}

	public DrawEventArgs(Renderer renderer, Rectangle rectangle, GameTime gameTime)
	{
		Renderer = renderer;
		Rectangle = rectangle;
		GameTime = gameTime;
	}
}
