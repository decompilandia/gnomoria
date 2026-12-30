using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Game.GUI.Controls;

public class GamePadEventArgs : EventArgs
{
	public PlayerIndex PlayerIndex = PlayerIndex.One;

	public GamePadState State = default(GamePadState);

	public GamePadButton Button = GamePadButton.None;

	public GamePadVectors Vectors;

	public GamePadEventArgs(PlayerIndex playerIndex)
	{
		PlayerIndex = playerIndex;
	}

	public GamePadEventArgs(PlayerIndex playerIndex, GamePadButton button)
	{
		PlayerIndex = playerIndex;
		Button = button;
	}
}
