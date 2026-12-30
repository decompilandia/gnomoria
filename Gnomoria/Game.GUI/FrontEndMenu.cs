namespace Game.GUI;

public class FrontEndMenu : MenuStack
{
	public FrontEndMenu()
	{
		PushWindow(new MainMenuWindow(GnomanEmpire.Instance.GuiManager.Manager));
	}
}
