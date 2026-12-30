using System.Collections.Generic;
using System.Linq;
using Game.GUI.Controls;

namespace Game.GUI;

public class PopulationProfessionStatusUI : TabbedWindowPanel
{
	private List<GnomeProfessionStatus> mStatusPanels;

	public PopulationProfessionStatusUI(Manager manager)
		: base(manager)
	{
	}

	public override void SetupPanel()
	{
		mStatusPanels = new List<GnomeProfessionStatus>();
		int num = 0;
		Faction playerFaction = GnomanEmpire.Instance.World.AIDirector.PlayerFaction;
		IOrderedEnumerable<KeyValuePair<uint, Character>> orderedEnumerable = playerFaction.Members.OrderBy((KeyValuePair<uint, Character> kv) => kv.Value.Mind.Profession.Title);
		foreach (KeyValuePair<uint, Character> item in orderedEnumerable)
		{
			GnomeProfessionStatus gnomeProfessionStatus = new GnomeProfessionStatus(Manager);
			gnomeProfessionStatus.Setup(item.Value);
			gnomeProfessionStatus.Left = gnomeProfessionStatus.Margins.Left;
			gnomeProfessionStatus.Top = num + gnomeProfessionStatus.Margins.Top;
			gnomeProfessionStatus.Width = ClientWidth - gnomeProfessionStatus.Margins.Right - gnomeProfessionStatus.Left;
			Add(gnomeProfessionStatus);
			mStatusPanels.Add(gnomeProfessionStatus);
			num += gnomeProfessionStatus.Height + gnomeProfessionStatus.Margins.Bottom;
		}
	}

	public override void OnActivate()
	{
		int num = 0;
		IOrderedEnumerable<GnomeProfessionStatus> orderedEnumerable = mStatusPanels.OrderBy((GnomeProfessionStatus panel) => panel.Gnome.Mind.Profession.Title);
		foreach (GnomeProfessionStatus item in orderedEnumerable)
		{
			item.OnActivate();
			item.Top = num + item.Margins.Top;
			num += item.Height + item.Margins.Bottom;
		}
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing)
		{
			mStatusPanels.Clear();
		}
	}
}
