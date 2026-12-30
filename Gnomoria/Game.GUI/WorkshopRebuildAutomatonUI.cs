using System;
using System.Collections.Generic;
using Game.GUI.Controls;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class WorkshopRebuildAutomatonUI : TabbedWindowPanel
{
	protected Workshop mWorkshop;

	protected CraftItemPanel mIngredientsPanel;

	protected ListBox mJobQueueBox;

	protected Button mCraftButton;

	protected Button mMoveUpButton;

	protected Button mMoveToTopButton;

	protected ComboBox mCoreBox;

	protected WorkshopJob mSelectedJob;

	protected List<AutomatonCore> mAutomatonCores;

	public WorkshopRebuildAutomatonUI(Manager manager, Workshop shop)
		: base(manager)
	{
		mWorkshop = shop;
	}

	public override void SetupPanel()
	{
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(mWorkshop.WorkshopID);
		base.Resize += OnResize;
		mSelectedJob = null;
		Manager manager = GnomanEmpire.Instance.GuiManager.Manager;
		Label label = new Label(manager);
		label.Text = "Required";
		label.Anchor = Anchors.Left | Anchors.Top;
		label.Left = label.Margins.Left;
		label.Top = label.Margins.Top;
		label.Width = 250;
		Add(label);
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		AutomatonSettings automatonSettings = gameDefs.AutomatonSettings;
		CraftableItem craftableItem = new CraftableItem();
		CraftableItem[] craftableItems = workshopDef.CraftableItems;
		foreach (CraftableItem craftableItem2 in craftableItems)
		{
			if (craftableItem2.ItemID == automatonSettings.AutomatonItemID)
			{
				craftableItem.Copy(craftableItem2);
				break;
			}
		}
		label.Text = $"Required {gameDefs.SkillDef(craftableItem.SkillUsed).Name}: {craftableItem.RequiredSkillLevel}";
		Label label2 = new Label(manager);
		label2.Init();
		label2.Margins = new Margins(4, 4, 0, 4);
		label2.Top = label.Top + label.Height + label.Margins.Bottom + label2.Margins.Top;
		label2.Left = label2.Margins.Left;
		label2.Width = 40;
		label2.Text = $"{1}x";
		label2.Alignment = Alignment.MiddleRight;
		Add(label2);
		Dictionary<string, List<Item>> dictionary = GnomanEmpire.Instance.Fortress.StockManager.ItemsByItemID(automatonSettings.CoreItemID);
		mAutomatonCores = new List<AutomatonCore>();
		mCoreBox = new ComboBox(manager);
		mCoreBox.Init();
		mCoreBox.ReadOnly = true;
		mCoreBox.Margins = new Margins(8, 4, 4, 0);
		if (dictionary != null)
		{
			foreach (KeyValuePair<string, List<Item>> item4 in dictionary)
			{
				foreach (Item item5 in item4.Value)
				{
					AutomatonCore automatonCore = item5 as AutomatonCore;
					if (automatonCore.Workshop == null)
					{
						mCoreBox.Items.Add(item5.Name());
						mAutomatonCores.Add(item5 as AutomatonCore);
					}
				}
			}
		}
		if (mAutomatonCores.Count == 0)
		{
			mCoreBox.Items.Add("automaton core");
		}
		mCoreBox.ItemIndex = 0;
		mCoreBox.Left = label2.Left + label2.Width + label2.Margins.Right + mCoreBox.Margins.Left;
		mCoreBox.Top = label2.Top;
		mCoreBox.Width = 250 - mCoreBox.Left - mCoreBox.Margins.Right - 10 - mCoreBox.Margins.Left;
		mCoreBox.Anchor = Anchors.Left | Anchors.Top;
		Add(mCoreBox);
		mIngredientsPanel = new CraftItemPanel(manager);
		mIngredientsPanel.Anchor = Anchors.Vertical | Anchors.Left;
		mIngredientsPanel.Top = mCoreBox.Top + mCoreBox.Height + mCoreBox.Margins.Bottom + mIngredientsPanel.Margins.Top;
		mIngredientsPanel.Left = mIngredientsPanel.Margins.Left;
		mIngredientsPanel.Width = 250;
		Add(mIngredientsPanel);
		GolemSettings golemSettings = GnomanEmpire.Instance.GameDefs.GolemSettings;
		ItemComponent[] array = new ItemComponent[craftableItem.Components.Length - 1];
		int num = 0;
		for (int j = 0; j < craftableItem.Components.Length; j++)
		{
			if (craftableItem.Components[j].ItemID != golemSettings.CoreItemID)
			{
				array[num++] = craftableItem.Components[j];
			}
		}
		craftableItem.Components = array;
		mIngredientsPanel.UpdateComponent(craftableItem);
		mCraftButton = new Button(manager);
		mCraftButton.Init();
		mCraftButton.Text = "Rebuild";
		mCraftButton.Margins = new Margins(4);
		mCraftButton.Width = 250;
		mCraftButton.Left = mCraftButton.Margins.Left;
		mCraftButton.Top = ClientHeight - mCraftButton.Height - mCraftButton.Margins.Vertical;
		mCraftButton.Anchor = Anchors.Left | Anchors.Bottom;
		mCraftButton.Click += CraftItem;
		Add(mCraftButton);
		CreateJobQueue(mIngredientsPanel.Left + mIngredientsPanel.Width + mIngredientsPanel.Margins.Right);
		mMoveToTopButton = new Button(manager);
		mMoveToTopButton.Init();
		mMoveToTopButton.Text = "Move To Top";
		mMoveToTopButton.Margins = new Margins(4);
		mMoveToTopButton.Left = mJobQueueBox.Left + mJobQueueBox.Width + mJobQueueBox.Margins.Right + mMoveToTopButton.Margins.Left;
		mMoveToTopButton.Top = mJobQueueBox.Top + mMoveToTopButton.Margins.Top;
		mMoveToTopButton.Width = ClientWidth - mMoveToTopButton.Margins.Right - mMoveToTopButton.Left;
		mMoveToTopButton.Anchor = Anchors.Top | Anchors.Right;
		mMoveToTopButton.Click += delegate
		{
			if (mJobQueueBox.ItemIndex > 0)
			{
				mWorkshop.MoveRebuildAutomatonJobToTop(mJobQueueBox.ItemIndex);
				object item3 = mJobQueueBox.Items[mJobQueueBox.ItemIndex];
				mJobQueueBox.Items.RemoveAt(mJobQueueBox.ItemIndex);
				mJobQueueBox.Items.Insert(0, item3);
				mJobQueueBox.ItemIndex = 0;
			}
		};
		Add(mMoveToTopButton);
		mMoveUpButton = new Button(manager);
		mMoveUpButton.Init();
		mMoveUpButton.Text = "Move Up";
		mMoveUpButton.Margins = new Margins(4);
		mMoveUpButton.Left = mJobQueueBox.Left + mJobQueueBox.Width + mJobQueueBox.Margins.Right + mMoveUpButton.Margins.Left;
		mMoveUpButton.Top = mMoveToTopButton.Top + mMoveToTopButton.Height + mMoveToTopButton.Margins.Bottom + mMoveUpButton.Margins.Top;
		mMoveUpButton.Width = ClientWidth - mMoveUpButton.Margins.Right - mMoveUpButton.Left;
		mMoveUpButton.Anchor = Anchors.Top | Anchors.Right;
		mMoveUpButton.Click += delegate
		{
			if (mJobQueueBox.ItemIndex > 0)
			{
				mWorkshop.MoveRebuildAutomatonJob(mJobQueueBox.ItemIndex, moveUp: true);
				object item2 = mJobQueueBox.Items[mJobQueueBox.ItemIndex];
				mJobQueueBox.Items.RemoveAt(mJobQueueBox.ItemIndex);
				mJobQueueBox.Items.Insert(mJobQueueBox.ItemIndex - 1, item2);
				mJobQueueBox.ItemIndex -= 1;
			}
		};
		Add(mMoveUpButton);
		Button button = new Button(manager);
		button.Init();
		button.Text = "Move Down";
		button.Margins = new Margins(4);
		button.Width = mMoveUpButton.Width;
		button.Left = mJobQueueBox.Left + mJobQueueBox.Width + mJobQueueBox.Margins.Right + button.Margins.Left;
		button.Top = mMoveUpButton.Top + mMoveUpButton.Height + mMoveUpButton.Margins.Bottom + button.Margins.Top;
		button.Anchor = Anchors.Top | Anchors.Right;
		button.Click += delegate
		{
			if (mJobQueueBox.ItemIndex != -1 && mJobQueueBox.ItemIndex < mWorkshop.RebuildAutomatonJobQueue.Count && mJobQueueBox.ItemIndex < mJobQueueBox.Items.Count - 1)
			{
				mWorkshop.MoveRebuildAutomatonJob(mJobQueueBox.ItemIndex, moveUp: false);
				object item = mJobQueueBox.Items[mJobQueueBox.ItemIndex];
				mJobQueueBox.Items.RemoveAt(mJobQueueBox.ItemIndex);
				mJobQueueBox.Items.Insert(mJobQueueBox.ItemIndex + 1, item);
				mJobQueueBox.ItemIndex += 1;
			}
		};
		Add(button);
		Button button2 = new Button(manager);
		button2.Init();
		button2.Text = "Cancel";
		button2.Margins = new Margins(4);
		button2.Width = mMoveUpButton.Width;
		button2.Left = mJobQueueBox.Left + mJobQueueBox.Width + mJobQueueBox.Margins.Right + button2.Margins.Left;
		button2.Top = button.Top + button.Height + button.Margins.Bottom + button2.Margins.Top;
		button2.Anchor = Anchors.Top | Anchors.Right;
		button2.Click += delegate
		{
			if (mJobQueueBox.ItemIndex != -1 && mJobQueueBox.ItemIndex < mWorkshop.RebuildAutomatonJobQueue.Count)
			{
				RebuildAutomotonWorkshopJob rebuildAutomotonWorkshopJob = mWorkshop.RebuildAutomatonJobQueue[mJobQueueBox.ItemIndex];
				mWorkshop.CancelRebuildAutomatonJob(mJobQueueBox.ItemIndex);
				mJobQueueBox.Items.RemoveAt(mJobQueueBox.ItemIndex);
				mJobQueueBox.ItemIndex = Math.Min(mJobQueueBox.ItemIndex, mJobQueueBox.Items.Count - 1);
				if (mAutomatonCores.Count == 0)
				{
					mCoreBox.Items.Clear();
				}
				mCoreBox.Items.Add(rebuildAutomotonWorkshopJob.Core.Name());
				mAutomatonCores.Add(rebuildAutomotonWorkshopJob.Core);
				if (mCoreBox.ItemIndex == -1)
				{
					mCoreBox.ItemIndex = 0;
				}
				else
				{
					mCoreBox.ItemIndex = mCoreBox.ItemIndex;
				}
				mCoreBox.Enabled = true;
				mCraftButton.Enabled = true;
			}
		};
		Add(button2);
		mJobQueueBox.ItemIndexChanged += delegate
		{
			if (mJobQueueBox.ItemIndex != -1 && mJobQueueBox.ItemIndex < mWorkshop.RebuildAutomatonJobQueue.Count)
			{
				WorkshopJob workshopJob = mWorkshop.RebuildAutomatonJobQueue[mJobQueueBox.ItemIndex];
				mSelectedJob = workshopJob;
			}
			else
			{
				mSelectedJob = null;
			}
		};
		mJobQueueBox.Height = mCraftButton.Top - mCraftButton.Margins.Top - mJobQueueBox.Top - mJobQueueBox.Margins.Bottom;
		mIngredientsPanel.Height = mCraftButton.Top - mCraftButton.Margins.Top - mIngredientsPanel.Top - mIngredientsPanel.Margins.Bottom;
	}

	protected void CreateJobQueue(int left)
	{
		Label jobLabel = new Label(Manager);
		jobLabel.Init();
		jobLabel.Text = "Job Queue";
		jobLabel.Left = left + jobLabel.Margins.Left;
		jobLabel.Top = jobLabel.Margins.Top;
		jobLabel.Width = 250;
		Add(jobLabel);
		mJobQueueBox = new ListBox(Manager);
		mJobQueueBox.Init();
		mJobQueueBox.HideSelection = false;
		mJobQueueBox.Anchor = Anchors.Vertical | Anchors.Left;
		mJobQueueBox.Top = jobLabel.ControlRect.Bottom + jobLabel.Margins.Bottom + mJobQueueBox.Margins.Top;
		mJobQueueBox.Left = left + mJobQueueBox.Margins.Left;
		mJobQueueBox.Width = 250;
		mJobQueueBox.Resize += delegate
		{
			jobLabel.Width = mJobQueueBox.Width;
			jobLabel.Left = mJobQueueBox.Left;
		};
		foreach (RebuildAutomotonWorkshopJob item in mWorkshop.RebuildAutomatonJobQueue)
		{
			mJobQueueBox.Items.Add($"rebuild {item.Core.CrafterHistory.Name()}");
		}
		Add(mJobQueueBox);
	}

	protected virtual void RecreateJobQueue()
	{
		int itemIndex = -1;
		mJobQueueBox.Items.Clear();
		for (int i = 0; i < mWorkshop.RebuildAutomatonJobQueue.Count; i++)
		{
			RebuildAutomotonWorkshopJob rebuildAutomotonWorkshopJob = mWorkshop.RebuildAutomatonJobQueue[i];
			if (rebuildAutomotonWorkshopJob == mSelectedJob)
			{
				itemIndex = i;
			}
			mJobQueueBox.Items.Add($"rebuild {rebuildAutomotonWorkshopJob.Core.CrafterHistory.Name()}");
		}
		mJobQueueBox.ItemIndex = itemIndex;
	}

	protected virtual void RenameJobQueue()
	{
		for (int i = 0; i < mWorkshop.RebuildAutomatonJobQueue.Count; i++)
		{
			RebuildAutomotonWorkshopJob rebuildAutomotonWorkshopJob = mWorkshop.RebuildAutomatonJobQueue[i];
			mJobQueueBox.Items[i] = $"rebuild {rebuildAutomotonWorkshopJob.Core.CrafterHistory.Name()}";
		}
	}

	private void CraftItem(object sender, Game.GUI.Controls.EventArgs args)
	{
		if (mIngredientsPanel.CanCraft() && mAutomatonCores.Count > 0 && mCoreBox.ItemIndex != -1)
		{
			int num = mWorkshop.RebuildAutomatonJobQueue.Count;
			List<string> materialIDs = mIngredientsPanel.ComponentMaterials();
			AutomatonCore automatonCore = mAutomatonCores[mCoreBox.ItemIndex];
			mWorkshop.RebuildAutomaton(mIngredientsPanel.ItemToCraft, materialIDs, automatonCore);
			mJobQueueBox.Items.Add($"rebuild {automatonCore.CrafterHistory.Name()}");
			mJobQueueBox.ItemIndex = mJobQueueBox.Items.Count - 1;
			mAutomatonCores.RemoveAt(mCoreBox.ItemIndex);
			mCoreBox.Items.RemoveAt(mCoreBox.ItemIndex);
			if (mAutomatonCores.Count == 0)
			{
				mCoreBox.Items.Add("automaton core");
				mCoreBox.Enabled = false;
				mCraftButton.Enabled = false;
			}
			mCoreBox.ItemIndex = mCoreBox.ItemIndex;
		}
	}

	public void CompletedJob()
	{
		if (mJobQueueBox.Items.Count > mWorkshop.RebuildAutomatonJobQueue.Count)
		{
			mJobQueueBox.Items.RemoveAt(0);
		}
	}

	public override void OnActivate()
	{
		if (mAutomatonCores.Count == 0)
		{
			mCoreBox.Enabled = false;
			mCraftButton.Enabled = false;
		}
		else
		{
			mCoreBox.Enabled = true;
			mCraftButton.Enabled = true;
		}
	}

	private void OnResize(object sender, ResizeEventArgs e)
	{
		int num = ClientWidth - mMoveUpButton.Margins.Right - mMoveUpButton.Width - mJobQueueBox.Margins.Right;
		int num2 = (num - mIngredientsPanel.Left) / 2;
		mIngredientsPanel.Width = num2 - mIngredientsPanel.Margins.Right;
		mCoreBox.Width = mIngredientsPanel.Width - mCoreBox.Left - mCoreBox.Margins.Right - (10 + mCoreBox.Margins.Left);
		mJobQueueBox.Left = mIngredientsPanel.Left + mIngredientsPanel.Width + mIngredientsPanel.Margins.Right + mJobQueueBox.Margins.Left - 4;
		mJobQueueBox.Width = num - mJobQueueBox.Left;
	}

	protected internal override void Update(GameTime gameTime)
	{
		base.Update(gameTime);
		if (mJobQueueBox != null)
		{
			if (mWorkshop.RebuildAutomatonJobQueue.Count != mJobQueueBox.Items.Count)
			{
				RecreateJobQueue();
			}
			else
			{
				RenameJobQueue();
			}
		}
	}
}
