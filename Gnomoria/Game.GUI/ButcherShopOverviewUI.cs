using System;
using System.Collections.Generic;
using System.Linq;
using Game.GUI.Controls;
using GameLibrary;

namespace Game.GUI;

public class ButcherShopOverviewUI : TabbedWindowPanel
{
	protected ButcherShop mWorkshop;

	private ComboBox mOwnerBox;

	private List<uint> mOwnerIDs;

	public ButcherShopOverviewUI(Manager manager, ButcherShop shop)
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
		mOwnerBox.Anchor = Anchors.Horizontal | Anchors.Top;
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
		SpinBox priorityBox = new SpinBox(Manager, SpinBoxMode.Range);
		priorityBox.Init();
		priorityBox.Top = label.Top + label.Height + label.Margins.Bottom + priorityBox.Margins.Top;
		priorityBox.Left = priorityBox.Margins.Left;
		priorityBox.Width = 75;
		priorityBox.Step = 1f;
		priorityBox.Minimum = 1f;
		priorityBox.Maximum = 100f;
		priorityBox.Rounding = 0;
		priorityBox.ReverseDirection = true;
		priorityBox.Value = mWorkshop.Priority;
		priorityBox.ValueChanged += delegate
		{
			mWorkshop.Priority = (int)priorityBox.Value;
		};
		Add(priorityBox);
		Label label2 = new Label(Manager);
		label2.Init();
		label2.Left = priorityBox.Left + priorityBox.Width + priorityBox.Margins.Right + label2.Margins.Left;
		label2.Top = priorityBox.Top;
		label2.Width = 200 - label2.Left;
		label2.Text = "Priority";
		Add(label2);
		CheckBox suspendBox = new CheckBox(Manager);
		suspendBox.Init();
		suspendBox.Left = suspendBox.Margins.Left;
		suspendBox.Top = priorityBox.Top + priorityBox.Height + priorityBox.Margins.Bottom + suspendBox.Margins.Top;
		suspendBox.Width = 200;
		suspendBox.Text = "Suspend";
		suspendBox.Checked = mWorkshop.Suspended;
		suspendBox.CheckedChanged += delegate
		{
			mWorkshop.Suspended = suspendBox.Checked;
		};
		Add(suspendBox);
		CheckBox autoButcherBox = new CheckBox(Manager);
		autoButcherBox.Init();
		autoButcherBox.Left = autoButcherBox.Margins.Left;
		autoButcherBox.Top = suspendBox.Top + suspendBox.Height + suspendBox.Margins.Bottom + autoButcherBox.Margins.Top;
		autoButcherBox.Width = 400;
		autoButcherBox.Text = "Automatically butcher excess livestock";
		autoButcherBox.Checked = mWorkshop.AutoButcherLivestock;
		autoButcherBox.CheckedChanged += delegate
		{
			mWorkshop.AutoButcherLivestock = autoButcherBox.Checked;
		};
		Add(autoButcherBox);
		CheckBox autoButcherCorpseBox = new CheckBox(Manager);
		autoButcherCorpseBox.Init();
		autoButcherCorpseBox.Left = autoButcherCorpseBox.Margins.Left;
		autoButcherCorpseBox.Top = autoButcherBox.Top + autoButcherBox.Height + autoButcherBox.Margins.Bottom + autoButcherCorpseBox.Margins.Top;
		autoButcherCorpseBox.Width = 300;
		autoButcherCorpseBox.Text = "Automatically butcher corpses";
		autoButcherCorpseBox.Checked = mWorkshop.AutoButcherCorpses;
		autoButcherCorpseBox.CheckedChanged += delegate
		{
			mWorkshop.AutoButcherCorpses = autoButcherCorpseBox.Checked;
		};
		Add(autoButcherCorpseBox);
		Label label3 = new Label(Manager);
		label3.Init();
		label3.Left = label3.Margins.Left;
		label3.Top = autoButcherCorpseBox.Top + autoButcherCorpseBox.Height * 2 + autoButcherCorpseBox.Margins.Bottom + label3.Margins.Top;
		label3.Width = 200;
		label3.Text = $"Efficiency: {mWorkshop.Efficiency():##0%}";
		Add(label3);
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(mWorkshop.NewItemPos());
		Label label4 = new Label(Manager);
		label4.Init();
		label4.Left = label4.Margins.Left;
		label4.Top = label3.Top + label3.Height + label3.Margins.Bottom + label4.Margins.Top;
		label4.Width = 200;
		label4.Text = $"Available Space: {Math.Max(workshopDef.MaxCapacity - cell.Objects.Count, 0)} / {workshopDef.MaxCapacity}";
		Add(label4);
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
