using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace XnaInput;

public interface IInputService
{
	MouseHelper Mouse { get; }

	KeyboardHelper Keyboard { get; }

	InputMethod ControlGen(PlayerIndex player, Pad.Generator gen);

	InputMethod ControlGen(PlayerIndex player, Buttons button);

	InputMethod ControlGen(PlayerIndex player, Buttons high, Buttons low);

	InputMethod ControlGen(Keys key);

	InputMethod ControlGen(Keys high, Keys low);

	InputMethod ControlGen(PlayerIndex player, string source);

	InputMethod ControlGen(PlayerIndex player, string high, string low);

	InputMethod MapPadString(PlayerIndex player, string source);

	InputMethod MapKeyboardString(string source);

	InputMethod MapMouseString(string source);

	void AssignControl(PlayerIndex player, string name, InputMethod method);

	void AssignControl(PlayerIndex player, string name, Pad.Generator gen);

	void AssignControl(PlayerIndex player, string name, PlayerIndex padPlayer, Pad.Generator gen);

	void AssignControl(PlayerIndex player, string name, Buttons button);

	void AssignControl(PlayerIndex player, string name, Buttons high, Buttons low);

	void AssignControl(PlayerIndex player, string name, Keys key);

	void AssignControl(PlayerIndex player, string name, Keys high, Keys low);

	void AssignControl(PlayerIndex player, string name, string source);

	void AssignControl(PlayerIndex player, string name, string high, string low);

	void AssignControl(string name, InputMethod method);

	void AssignControl(string name, Pad.Generator gen);

	void AssignControl(string name, PlayerIndex padPlayer, Pad.Generator gen);

	void AssignControl(string name, Buttons button);

	void AssignControl(string name, Buttons high, Buttons low);

	void AssignControl(string name, Keys key);

	void AssignControl(string name, Keys high, Keys low);

	void AssignControl(string name, string source);

	void AssignControl(string name, string high, string low);

	float ControlState(PlayerIndex player, string name);
}
