using System.Collections.Generic;
using System.Linq;
using Game.GUI.Controls;
using GameLibrary;

namespace Game.GUI;

public class TinkerBenchOverviewUI : TabbedWindowPanel
{
	protected TinkerBench mWorkshop;

	private ComboBox mOwnerBox;

	private List<uint> mOwnerIDs;

	public TinkerBenchOverviewUI(Manager manager, TinkerBench shop)
		: base(manager)
	{
		mWorkshop = shop;
	}

	public override void SetupPanel()
	{
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(mWorkshop.WorkshopID);
		Manager manager = GnomanEmpire.Instance.GuiManager.Manager;
		Label label = new Label(manager);
		label.Init();
		label.Text = "Assign:";
		label.Left = label.Margins.Left;
		label.Top = label.Margins.Top;
		label.Width = 75;
		Add(label);
		mOwnerBox = new ComboBox(manager);
		mOwnerBox.Init();
		mOwnerBox.ReadOnly = true;
		mOwnerBox.MaxItems = 9;
		mOwnerBox.Margins = new Margins(8, 4, 8, 6);
		mOwnerBox.Top = label.Top;
		mOwnerBox.Left = label.Left + label.Width + label.Margins.Right + mOwnerBox.Margins.Left;
		mOwnerBox.Width = ClientWidth - mOwnerBox.Left - mOwnerBox.Margins.Right;
		mOwnerIDs = new List<uint>();
		PopulateOwnerBox();
		if (!mWorkshop.HasAssignedWorker)
		{
			mOwnerBox.ItemIndex = 0;
		}
		Faction playerFaction = GnomanEmpire.Instance.World.AIDirector.PlayerFaction;
		IOrderedEnumerable<KeyValuePair<uint, Character>> orderedEnumerable = playerFaction.Members.OrderBy((KeyValuePair<uint, Character> kv) => kv.Key);
		foreach (KeyValuePair<uint, Character> item in orderedEnumerable)
		{
			if (item.Value == mWorkshop.Worker)
			{
				mOwnerBox.ItemIndex = mOwnerIDs.IndexOf(item.Key) + 1;
				break;
			}
		}
		mOwnerBox.ItemIndexChanged += delegate
		{
			if (mOwnerBox.ItemIndex <= 0 || mOwnerBox.ItemIndex > mOwnerIDs.Count)
			{
				mWorkshop.SetWorker(null);
			}
			else
			{
				uint key = mOwnerIDs[mOwnerBox.ItemIndex - 1];
				mWorkshop.SetWorker(GnomanEmpire.Instance.World.AIDirector.PlayerFaction.Members[key]);
			}
			RePopulateOwnerBox();
			if (mOwnerBox.ItemIndex >= 0 && mOwnerBox.ItemIndex < mOwnerBox.Items.Count)
			{
				mOwnerBox.Text = mOwnerBox.Items[mOwnerBox.ItemIndex].ToString();
			}
		};
		Add(mOwnerBox);
		CheckBox suspendBox = new CheckBox(Manager);
		suspendBox.Init();
		suspendBox.Left = suspendBox.Margins.Left;
		suspendBox.Top = mOwnerBox.Top + mOwnerBox.Height + mOwnerBox.Margins.Bottom + suspendBox.Margins.Top;
		suspendBox.Width = 200;
		suspendBox.Text = "Suspend";
		suspendBox.Checked = mWorkshop.Suspended;
		suspendBox.CheckedChanged += delegate
		{
			mWorkshop.Suspended = suspendBox.Checked;
		};
		Add(suspendBox);
		Label label2 = new Label(Manager);
		label2.Init();
		label2.Left = label2.Margins.Left;
		label2.Top = suspendBox.Top + suspendBox.Height + suspendBox.Margins.Bottom + label2.Margins.Top;
		label2.Width = 175;
		label2.Text = "Invention Progress";
		Add(label2);
		ProgressBar progressBar = new ProgressBar(Manager);
		progressBar.Init();
		progressBar.Left = label2.Left + label2.Width + label2.Margins.Right + progressBar.Margins.Left;
		progressBar.Top = label2.Top + (label2.Height - progressBar.Height) / 2;
		progressBar.Width = ClientWidth - progressBar.Left - progressBar.Margins.Right;
		progressBar.Value = (int)(GnomanEmpire.Instance.Fortress.BlueprintManager.ProgressToNextLevel(workshopDef.ResearchID) * 100f);
		Add(progressBar);
	}

	private void PopulateOwnerBox()
	{
		mOwnerBox.Items.Clear();
		mOwnerBox.Items.Add("Unassigned");
		Faction playerFaction = GnomanEmpire.Instance.World.AIDirector.PlayerFaction;
		IOrderedEnumerable<KeyValuePair<uint, Character>> orderedEnumerable = playerFaction.Members.OrderBy((KeyValuePair<uint, Character> kv) => kv.Key);
		foreach (KeyValuePair<uint, Character> item in orderedEnumerable)
		{
			mOwnerIDs.Add(item.Key);
			if (item.Value.Bedrooms.Count == 0)
			{
				mOwnerBox.Items.Add(item.Value.Name());
			}
			else
			{
				mOwnerBox.Items.Add($"{item.Value.Name()} ({item.Value.Bedrooms.Count})");
			}
		}
	}

	private void RePopulateOwnerBox()
	{
		int num = 1;
		Faction playerFaction = GnomanEmpire.Instance.World.AIDirector.PlayerFaction;
		IOrderedEnumerable<KeyValuePair<uint, Character>> orderedEnumerable = playerFaction.Members.OrderBy((KeyValuePair<uint, Character> kv) => kv.Key);
		foreach (KeyValuePair<uint, Character> item in orderedEnumerable)
		{
			if (item.Value.Bedrooms.Count == 0)
			{
				mOwnerBox.Items[num] = item.Value.Name();
			}
			else
			{
				mOwnerBox.Items[num] = $"{item.Value.Name()} ({item.Value.Bedrooms.Count})";
			}
			num++;
		}
	}
}
