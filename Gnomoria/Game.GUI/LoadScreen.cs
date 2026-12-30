using Game.GUI.Controls;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public abstract class LoadScreen : Panel
{
	public LoadScreen(Manager manager)
		: base(manager)
	{
		Init();
		Color = Color.Transparent;
	}

	public virtual void Update(float dt)
	{
	}
}
