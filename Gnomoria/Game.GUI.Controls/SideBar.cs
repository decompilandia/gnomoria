using Microsoft.Xna.Framework;

namespace Game.GUI.Controls;

public class SideBar : Panel
{
	public SideBar(Manager manager)
		: base(manager)
	{
	}

	public override void Init()
	{
		base.Init();
	}

	protected internal override void InitSkin()
	{
		base.InitSkin();
		Skin = new SkinControl(Manager.Skin.Controls["SideBar"]);
	}

	protected override void DrawControl(Renderer renderer, Rectangle rect, GameTime gameTime)
	{
		base.DrawControl(renderer, rect, gameTime);
	}
}
