using Game.GUI.Controls;

namespace Game.GUI;

public class ViewCharacterHistoryUI : TabbedWindow
{
	public ViewCharacterHistoryUI(Manager manager, CharacterHistory history)
		: base(manager)
	{
		Text = history.Name();
		Height = 420;
		Width = 550;
		Resizable = false;
		Center();
		AddPage("Overview", new CharacterHistoryOverviewUI(Manager, history));
		AddPage("Skills", new CharacterSkillsUI(Manager, history));
		if (history.Kills.Count > 0)
		{
			AddPage("Kills", new CharacterKillsUI(Manager, history));
		}
	}
}
