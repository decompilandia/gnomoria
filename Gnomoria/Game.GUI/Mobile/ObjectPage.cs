#if ANDROID
using System.Collections.Generic;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game.GUI.Mobile;

/// <summary>Ready objects share the same tap, page, controls and contents pattern.</summary>
public sealed class ObjectPage : MobilePage
{
	private readonly GameEntity mEntity;
	public override string Key => "object:" + mEntity.ID;
	public ObjectPage(MobileUI ui, GameEntity entity) : base(ui, entity.Name()) { mEntity = entity; }

	protected override void DrawContent(Rectangle body)
	{
		GameDefs defs = GnomanEmpire.Instance.GameDefs;
		StorageContainer container = mEntity is ConstructedContainer built ? built.Container : mEntity as StorageContainer;
		if (container != null)
		{
			Section("Contents (" + container.ContainedResources.Count + ")");
			if (container.ContainedResources.Count == 0) ParagraphRow("Empty. Gnomes fill storage containers assigned to a stockpile.");
			DrawContents(container.ContainedResources);
		}
		else if (mEntity is Trough trough)
		{
			Section("Contents (" + trough.ContainedResources.Count + ")");
			if (trough.ContainedResources.Count == 0) EmptyRow("Empty");
			DrawContents(trough.ContainedResources);
			InfoRow("Feed", trough.FoodItemID == "ITEMID_NONE" ? "Assigned by pasture" : Item.GroupName(trough.FoodItemID));
		}
		if (mEntity is Mechanism mechanism)
		{
			Section("Controls");
			if (mechanism is ToggleSwitch toggle)
			{
				bool pressure = defs.MechanismDef(toggle.MechanismID).PressureSwitch;
				InfoRow("State", toggle.Engaged ? "Engaged" : "Disengaged");
				if (pressure) InfoRow("When pressed", toggle.Reversed ? "Disengaged" : "Engaged");
				ButtonRow(toggle.Job != null ? "Cancel pending change" : pressure ? "Change pressure setting" : "Pull lever", delegate
				{
					if (pressure) toggle.ToggleReverseJob(); else toggle.ToggleJob();
				}, accent: true);
			}
			else if (mechanism is Handcrank crank)
				ButtonRow(crank.Job == null ? "Turn crank" : "Stop turning crank", crank.ToggleCrank, accent: true);
			else if (mechanism is SteamEngine engine)
			{
				InfoRow("Engine", engine.IsOn() ? "On" : "Off");
				InfoRow("Fuel", engine.FuelAmount().ToString("0.##"));
				ButtonRow(engine.Job != null ? "Cancel pending change" : engine.IsOn() ? "Turn off" : "Turn on", engine.CreateToggleEngineJob, accent: true);
			}
			if (mechanism is Trap trap) InfoRow("Trap", trap.Triggered ? "Triggered — waiting for reset" : "Set");
			InfoRow("Power", (mechanism.System?.Power ?? 0f).ToString("0.##"));
			InfoRow("Required power", (mechanism.System?.PowerRequired ?? 0f).ToString("0.##"));
			if (mechanism.Job != null) ParagraphRow("Order queued. A gnome will carry it out when the game is running.");
		}
		if (mEntity is AlarmBell bell)
		{
			Section("Controls");
			bool pending = bell.Cell()?.ProposedJob is SoundAlarm;
			ButtonRow(pending ? "Cancel signal" : GnomanEmpire.Instance.Fortress.LockDown ? "Sound all clear" : "Sound alarm", bell.ToggleAlarm, accent: true);
		}
		if (mEntity is Construction construction)
		{
			Section("Details");
			InfoRow("Quality", construction.Quality.ToString());
			InfoRow("Worth", construction.Value().ToString());
		}
		ButtonRow("Return to map", UI.ReturnToMap);
	}

	private void DrawContents(List<Item> items)
	{
		foreach (Item item in items)
		{
			Item captured = item;
			Rectangle row = NextRow(RowH);
			C.ListRow(row, item.Name(), null, null, -1, () => UI.OpenItemDetail(captured), chevron: true);
		}
	}
}
#endif
