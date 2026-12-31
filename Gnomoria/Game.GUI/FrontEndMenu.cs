namespace Game.GUI;

public class FrontEndMenu : MenuStack
{
	public FrontEndMenu()
	{
#if ANDROID
		Mobile.MobileUI.Instance?.ShowMainMenu();
#else
		PushWindow(new MainMenuWindow(GnomanEmpire.Instance.GuiManager.Manager));
#endif
	}
}
