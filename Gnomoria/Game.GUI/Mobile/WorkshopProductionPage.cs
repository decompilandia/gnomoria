#if ANDROID
using System;
using System.Collections.Generic;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game.GUI.Mobile;

public sealed class WorkshopPage : MobilePage
{
	private readonly Workshop mWorkshop;
	public override string Key => "workshop:" + mWorkshop.ID;
	public WorkshopPage(MobileUI ui, Workshop workshop) : base(ui, workshop.Name()) { mWorkshop = workshop; }

	protected override void DrawContent(Rectangle body)
	{
		Workshop w = mWorkshop;
		Section("Production");
		ButtonRow("Add production order", () => UI.PushPage(new WorkshopProductionPage(UI, w)), accent: true);
		if (w.Suspended) ParagraphRow("Workshop suspended. Resume it to allow production.", MobileColors.Accent);
		if (w.IsCluttered()) ParagraphRow("Output is full. Move finished goods into storage to make room.", MobileColors.Accent);
		if (w.JobQueue.Count > 0)
			ButtonRow(w.Suspended ? "Resume workshop & run" : "Run production", delegate
			{
				w.Suspended = false;
				UI.ReturnToMap();
				GnomanEmpire.Instance.World.Paused.Value = false;
			});
		Section("Production queue (" + w.JobQueue.Count + ")");
		if (w.JobQueue.Count == 0) ParagraphRow("No orders yet. Add a production order to choose an item, materials and quantity.");
		foreach (WorkshopJob job in w.JobQueue)
		{
			WorkshopJob captured = job;
			Rectangle row = NextRow(RowH);
			string subtitle = ProductionMaterials.Status(w, job) + (job.Repeat ? " · Repeat" : "");
			C.ListRow(row, ProductionMaterials.JobName(job), subtitle, null, -1,
				() => UI.PushPage(new WorkshopOrderPage(UI, w, captured)), chevron: true);
		}
		ButtonRow("Workshop settings", () => UI.PushPage(new WorkshopSettingsPage(UI, w)));
		ButtonRow("Return to map", UI.ReturnToMap);
	}
}

public sealed class WorkshopProductionPage : MobilePage
{
	private readonly Workshop mWorkshop;
	private CraftableItem mRecipe;
	private readonly List<string> mMaterials = new List<string>();
	private int mBatches = 1;
	public override string Key => "production:" + mWorkshop.ID;
	public WorkshopProductionPage(MobileUI ui, Workshop workshop) : base(ui, "Add production order") { mWorkshop = workshop; }

	private void Select(CraftableItem recipe)
	{
		mRecipe = recipe;
		mMaterials.Clear();
		mBatches = 1;
		foreach (ItemComponent component in recipe.Components)
		{
			List<string> options = ProductionMaterials.Options(component);
			string selected = options.Count > 0 ? options[0] : null;
			foreach (string material in options)
				if (GnomanEmpire.Instance.Fortress.StockManager.AreItemsAvailable(mWorkshop.CraftPos(), component.ItemID, component.Quantity, material)) { selected = material; break; }
			mMaterials.Add(selected);
		}
		Title = Item.GroupName(recipe.ItemID);
	}

	private void AddOrder()
	{
		if (mRecipe == null || !ProductionMaterials.Unlocked(mRecipe) || mBatches < 1 || mBatches > 100) return;
		for (int i = 0; i < mRecipe.Components.Length; i++)
			if (!ProductionMaterials.Options(mRecipe.Components[i]).Contains(mMaterials[i])) return;
		// Append through the same overload as desktop. The string overload inserts at
		// the head and cancels the active job; each component needs its own material.
		for (int i = 0; i < mBatches; i++) mWorkshop.CraftItem(mRecipe, new List<string>(mMaterials));
		UI.PopPage();
		UI.Toast("Added " + ((ulong)mBatches * mRecipe.Quantity) + " × " + Item.GroupName(mRecipe.ItemID));
	}

	protected override void DrawContent(Rectangle body)
	{
		if (mRecipe == null)
		{
			Section("Choose item");
			int shown = 0;
			foreach (CraftableItem recipe in GnomanEmpire.Instance.GameDefs.WorkshopDef(mWorkshop.WorkshopID).CraftableItems)
			{
				if (!ProductionMaterials.Unlocked(recipe)) continue;
				CraftableItem captured = recipe;
				Rectangle row = NextRow(RowH);
				C.ListRow(row, Item.GroupName(recipe.ItemID), recipe.Quantity + " per batch · " + ProductionMaterials.Skill(recipe), null, -1,
					() => { Select(captured); UI.ResetPageScroll(this); }, chevron: true);
				shown++;
			}
			if (shown == 0) ParagraphRow("No recipes unlocked for this workshop.");
			return;
		}
		Section("Production order");
		InfoRow("Item", Item.GroupName(mRecipe.ItemID));
		StepperRow("Batches", mBatches.ToString(), () => mBatches = Math.Max(1, mBatches - 1), () => mBatches = Math.Min(100, mBatches + 1));
		InfoRow("Total output", ((ulong)mBatches * mRecipe.Quantity) + " (" + mRecipe.Quantity + " per batch)");
		ParagraphRow(ProductionMaterials.Skill(mRecipe));
		Section("Materials");
		for (int i = 0; i < mRecipe.Components.Length; i++)
		{
			int index = i;
			ItemComponent component = mRecipe.Components[i];
			string material = mMaterials[i];
			PickerRow(((ulong)component.Quantity * (uint)mBatches) + " × " + Item.GroupName(component.ItemID), ProductionMaterials.Name(component, material), delegate
			{
				List<string> options = ProductionMaterials.Options(component);
				UI.OpenPicker("Choose material", options.ConvertAll(m => ProductionMaterials.Name(component, m)).ToArray(), options.IndexOf(mMaterials[index]), choice => mMaterials[index] = options[choice]);
			});
			InfoRow("In stock / needed", ProductionMaterials.InStock(component, material) + " / " + ((ulong)component.Quantity * (uint)mBatches));
			if (material == null) ParagraphRow("No permitted material in stock. Obtain materials before adding this order.", MobileColors.Accent);
			else if (!GnomanEmpire.Instance.Fortress.StockManager.AreItemsAvailable(mWorkshop.CraftPos(), component.ItemID, component.Quantity, material))
				ParagraphRow("Waiting for available, reachable " + ProductionMaterials.Name(component, material) + ". The order can wait in the queue.", MobileColors.Accent);
		}
		if (!mMaterials.Contains(null)) ButtonRow("Add to production queue", AddOrder, accent: true);
		ButtonRow("Choose another item", delegate { mRecipe = null; Title = "Add production order"; UI.ResetPageScroll(this); });
	}
}

public sealed class WorkshopOrderPage : MobilePage
{
	private readonly Workshop mWorkshop;
	private readonly WorkshopJob mJob;
	public override string Key => "production-order:" + mWorkshop.ID;
	public WorkshopOrderPage(MobileUI ui, Workshop workshop, WorkshopJob job) : base(ui, ProductionMaterials.JobName(job)) { mWorkshop = workshop; mJob = job; }
	protected override void DrawContent(Rectangle body)
	{
		if (!mWorkshop.JobQueue.Contains(mJob)) { ParagraphRow("This order has finished or was removed."); return; }
		Section("Production order");
		ParagraphRow(ProductionMaterials.Status(mWorkshop, mJob));
		InfoRow("Output per batch", mJob.CraftableItem.Quantity.ToString());
		for (int i = 0; i < mJob.CraftableItem.Components.Length; i++)
			InfoRow(mJob.CraftableItem.Components[i].Quantity + " × " + Item.GroupName(mJob.CraftableItem.Components[i].ItemID), ProductionMaterials.Name(mJob.CraftableItem.Components[i], mJob.MaterialIDs[i]));
		ToggleRow("Repeat", mJob.Repeat, value => mJob.Repeat = value);
		ToggleRow("Produce missing ingredients", mJob.AutoQueue, value => mJob.AutoQueue = value);
		if (mJob.CraftTo > 0) InfoRow("Maintain stock", mJob.CraftTo.ToString());
		if (mWorkshop.JobQueue.IndexOf(mJob) > 0) ButtonRow("Move to front", () => { mWorkshop.MoveJobToTop(mWorkshop.JobQueue.IndexOf(mJob)); UI.PopPage(); });
		ButtonRow("Cancel this order", () => { mJob.RemoveJob(); UI.PopPage(); });
	}
}

public sealed class WorkshopSettingsPage : MobilePage
{
	private readonly Workshop mWorkshop;
	public override string Key => "workshop-settings:" + mWorkshop.ID;
	public WorkshopSettingsPage(MobileUI ui, Workshop workshop) : base(ui, "Workshop settings") { mWorkshop = workshop; }
	protected override void DrawContent(Rectangle body)
	{
		ToggleRow("Suspended", mWorkshop.Suspended, value => mWorkshop.Suspended = value);
		ToggleRow("Accept generated jobs", mWorkshop.AcceptGeneratedJobs, value => mWorkshop.AcceptGeneratedJobs = value);
		StepperRow("Priority", mWorkshop.Priority.ToString(), () => mWorkshop.Priority = Math.Max(1, mWorkshop.Priority - 1), () => mWorkshop.Priority = Math.Min(100, mWorkshop.Priority + 1));
		PickerRow("Worker", mWorkshop.Worker?.Name() ?? "Any available gnome", delegate
		{
			List<Character> workers = new List<Character>(GnomanEmpire.Instance.World.AIDirector.PlayerFaction.Members.Values);
			List<string> names = workers.ConvertAll(c => c.Name()); names.Insert(0, "Any available gnome");
			UI.OpenPicker("Assign worker", names.ToArray(), workers.IndexOf(mWorkshop.Worker) + 1, choice => mWorkshop.SetWorker(choice == 0 ? null : workers[choice - 1]));
		});
		InfoRow("Output space", GnomanEmpire.Instance.Map.GetCell(mWorkshop.NewItemPos()).Objects.Count + " / " + GnomanEmpire.Instance.GameDefs.WorkshopDef(mWorkshop.WorkshopID).MaxCapacity);
	}
}

internal static class ProductionMaterials
{
	internal static bool Unlocked(CraftableItem recipe) => string.IsNullOrEmpty(recipe.BlueprintID) || recipe.BlueprintID == "BLUEPRINTID_NONE" || GnomanEmpire.Instance.Fortress.BlueprintManager.UnlockedBlueprint(recipe.BlueprintID);
	internal static string Skill(CraftableItem recipe) => "Requires " + (GnomanEmpire.Instance.GameDefs.SkillDef(recipe.SkillUsed)?.Name ?? recipe.SkillUsed) + " " + recipe.RequiredSkillLevel;
	internal static List<string> Options(ItemComponent component)
	{
		List<string> options = new List<string>();
		if (component.AllowedMaterials.Count > 0)
		{
			foreach (string material in component.AllowedMaterials)
				if (!component.RestrictedMaterials.Contains(material) && !options.Contains(material)) options.Add(material);
		}
		else
		{
			// Any is safe only when the recipe has no restrictions. The job API takes
			// material IDs, so a wildcard cannot encode excluded materials.
			if (component.RestrictedMaterials.Count == 0) options.Add("MATERIALID_NONE");
			Dictionary<string, List<Item>> stock = GnomanEmpire.Instance.Fortress.StockManager.ItemsByItemID(component.ItemID);
			if (stock != null) foreach (string material in stock.Keys)
				if (!component.RestrictedMaterials.Contains(material) && !options.Contains(material)) options.Add(material);
		}
		return options;
	}
	internal static string Name(ItemComponent component, string material) => material == null ? "No permitted materials" : material == "MATERIALID_NONE" ? "Any material" : Item.Name(component.ItemID, material);
	internal static int InStock(ItemComponent component, string material) => material == null ? 0 : GnomanEmpire.Instance.Fortress.StockManager.QuantityInStock(component.ItemID, material);
	internal static string JobName(WorkshopJob job) => job.CraftableItem.ConversionMaterial != "MATERIALID_NONE" ? Item.Name(job.CraftableItem.ItemID, job.CraftableItem.ConversionMaterial) : job.MaterialIDs.Count > 0 && job.MaterialIDs[0] != "MATERIALID_NONE" ? Item.Name(job.CraftableItem.ItemID, job.MaterialIDs[0]) : Item.GroupName(job.CraftableItem.ItemID);
	internal static string Status(Workshop workshop, WorkshopJob job)
	{
		if (workshop.Suspended) return "Suspended";
		if (workshop.IsCluttered()) return "Output full — move goods to storage";
		if (workshop.Cell() != null && GnomanEmpire.Instance.Map.GetCell(workshop.CraftPos())?.ProposedJob is CraftItemJob current &&
			current.Data is CraftItemJobData data && data.WorkshopID == workshop.ID && workshop.CurrentOrder == job)
			return current.Claimed ? "In progress" : "Ready for a gnome";
		for (int i = 0; i < job.CraftableItem.Components.Length; i++)
		{
			ItemComponent component = job.CraftableItem.Components[i];
			if (!GnomanEmpire.Instance.Fortress.StockManager.AreItemsAvailable(workshop.CraftPos(), component.ItemID, component.Quantity, job.MaterialIDs[i]))
				return "Waiting for " + Name(component, job.MaterialIDs[i]) + " / access";
		}
		return "Needs available gnome · " + Skill(job.CraftableItem);
	}
}
#endif
