using System;
using System.Collections.Generic;
using Game.GUI.Controls;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class WorkshopCraftUI : TabbedWindowPanel
{
	protected Workshop mWorkshop;

	protected CraftItemPanel mIngredientsPanel;

	protected ListBox mJobQueueBox;

	protected Button mCraftButton;

	protected ListBox mCraftableItemsPanel;

	protected CheckBox mCraftToBox;

	protected TextBox mCraftToNumber;

	protected WorkshopJob mSelectedJob;

	protected Dictionary<int, int> mCraftItemsPanelIndexToWorkshopCrafablesIndex;

	public WorkshopCraftUI(Manager manager, Workshop shop)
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
		label.Text = "Craftable Items";
		label.Anchor = Anchors.Left | Anchors.Top;
		label.Left = label.Margins.Left;
		label.Top = label.Margins.Top;
		label.Width = 250;
		Add(label);
		mCraftItemsPanelIndexToWorkshopCrafablesIndex = new Dictionary<int, int>();
		mCraftableItemsPanel = CreateCraftableItemsBox();
		mCraftableItemsPanel.Top = label.ControlRect.Bottom + label.Margins.Bottom + mCraftableItemsPanel.Margins.Top;
		mCraftableItemsPanel.Left = mCraftableItemsPanel.Margins.Left;
		Add(mCraftableItemsPanel);
		Label skillLabel = new Label(manager);
		skillLabel.Text = "Required";
		skillLabel.Anchor = Anchors.Left | Anchors.Bottom;
		skillLabel.Left = skillLabel.Margins.Left;
		skillLabel.Top = mCraftableItemsPanel.Top + mCraftableItemsPanel.Height + mCraftableItemsPanel.Margins.Top + skillLabel.Margins.Top;
		skillLabel.Width = 250;
		Add(skillLabel);
		mIngredientsPanel = new CraftItemPanel(manager);
		mIngredientsPanel.Anchor = Anchors.Left | Anchors.Bottom;
		mIngredientsPanel.Top = skillLabel.Top + skillLabel.Height + skillLabel.Margins.Bottom + mIngredientsPanel.Margins.Top;
		mIngredientsPanel.Left = mIngredientsPanel.Margins.Left;
		mIngredientsPanel.Width = 250;
		Add(mIngredientsPanel);
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		if (mCraftableItemsPanel.Items.Count > 0)
		{
			int num = mCraftItemsPanelIndexToWorkshopCrafablesIndex[0];
			mIngredientsPanel.UpdateComponent(workshopDef.CraftableItems[num]);
			skillLabel.Text = $"Required {gameDefs.SkillDef(workshopDef.CraftableItems[num].SkillUsed).Name}: {workshopDef.CraftableItems[num].RequiredSkillLevel}";
		}
		mCraftableItemsPanel.ItemIndexChanged += delegate
		{
			if (mCraftableItemsPanel.ItemIndex != -1)
			{
				int num3 = mCraftItemsPanelIndexToWorkshopCrafablesIndex[mCraftableItemsPanel.ItemIndex];
				CraftableItem craftableItem = workshopDef.CraftableItems[num3];
				mIngredientsPanel.UpdateComponent(craftableItem);
				skillLabel.Text = $"Required {gameDefs.SkillDef(craftableItem.SkillUsed).Name}: {craftableItem.RequiredSkillLevel}";
				mCraftButton.Text = $"Craft {mCraftableItemsPanel.Items[mCraftableItemsPanel.ItemIndex]}";
			}
		};
		mCraftButton = new Button(manager);
		mCraftButton.Init();
		mCraftButton.Text = "Craft";
		mCraftButton.Margins = new Margins(4);
		mCraftButton.Width = 250;
		mCraftButton.Left = mCraftButton.Margins.Left;
		mCraftButton.Top = ClientHeight - mCraftButton.Height - mCraftButton.Margins.Vertical;
		mCraftButton.Anchor = Anchors.Left | Anchors.Bottom;
		if (mCraftableItemsPanel.Items.Count > 0)
		{
			mCraftButton.Click += CraftItem;
		}
		Add(mCraftButton);
		CreateJobQueue(mIngredientsPanel.Left + mIngredientsPanel.Width + mIngredientsPanel.Margins.Right);
		CheckBox repeatButton = new CheckBox(manager);
		repeatButton.Init();
		repeatButton.Text = "Repeat";
		repeatButton.ToolTip.Text = "Leaves the job in the queue after completing";
		repeatButton.Margins = new Margins(4);
		repeatButton.Width = 175;
		repeatButton.Left = mJobQueueBox.Left + mJobQueueBox.Width + mJobQueueBox.Margins.Right + repeatButton.Margins.Left;
		repeatButton.Top = mJobQueueBox.Top + repeatButton.Margins.Top;
		repeatButton.Anchor = Anchors.Top | Anchors.Right;
		Add(repeatButton);
		mCraftToBox = new CheckBox(manager);
		mCraftToBox.Init();
		mCraftToBox.Text = "Craft To";
		mCraftToBox.ToolTip.Text = "Only crafts when the available amount is less than the specified amount";
		mCraftToBox.Margins = new Margins(4);
		mCraftToBox.Left = mJobQueueBox.Left + mJobQueueBox.Width + mJobQueueBox.Margins.Right + mCraftToBox.Margins.Left;
		mCraftToBox.Top = repeatButton.Top + repeatButton.Height + repeatButton.Margins.Bottom + mCraftToBox.Margins.Top;
		mCraftToBox.Width = ClientWidth - mCraftToBox.Margins.Right - mCraftToBox.Left;
		mCraftToBox.Anchor = Anchors.Top | Anchors.Right;
		Add(mCraftToBox);
		mCraftToNumber = new TextBox(manager);
		mCraftToNumber.Init();
		mCraftToNumber.Text = "1";
		mCraftToNumber.Width = 175;
		mCraftToNumber.Left = mJobQueueBox.Left + mJobQueueBox.Width + mJobQueueBox.Margins.Right + mCraftToNumber.Margins.Left;
		mCraftToNumber.Top = mCraftToBox.Top + mCraftToBox.Height + mCraftToBox.Margins.Bottom + mCraftToNumber.Margins.Top;
		mCraftToNumber.Anchor = Anchors.Top | Anchors.Right;
		mCraftToNumber.Enabled = false;
		mCraftToNumber.TextChanged += delegate
		{
			if (mJobQueueBox.ItemIndex != -1 && mJobQueueBox.ItemIndex < mWorkshop.JobQueue.Count)
			{
				WorkshopJob workshopJob7 = mWorkshop.JobQueue[mJobQueueBox.ItemIndex];
				if (uint.TryParse(mCraftToNumber.Text, out var result2))
				{
					if (result2 < 1)
					{
						mCraftToNumber.Text = "1";
						result2 = 1u;
					}
					workshopJob7.CraftTo = result2;
				}
				else if (mCraftToNumber.Text != "")
				{
					mCraftToNumber.Text = workshopJob7.CraftTo.ToString();
				}
				mJobQueueBox.Items[mJobQueueBox.ItemIndex] = JobName(workshopJob7);
			}
		};
		Add(mCraftToNumber);
		repeatButton.Click += delegate
		{
			if (mJobQueueBox.ItemIndex != -1 && mJobQueueBox.ItemIndex < mWorkshop.JobQueue.Count)
			{
				WorkshopJob workshopJob6 = mWorkshop.JobQueue[mJobQueueBox.ItemIndex];
				workshopJob6.Repeat = repeatButton.Checked;
				if (repeatButton.Checked)
				{
					workshopJob6.CraftTo = 0u;
					mCraftToBox.Checked = false;
				}
				mJobQueueBox.Items[mJobQueueBox.ItemIndex] = JobName(workshopJob6);
			}
		};
		mCraftToBox.CheckedChanged += delegate
		{
			mCraftToNumber.Enabled = mCraftToBox.Checked;
		};
		mCraftToBox.Click += delegate
		{
			if (mJobQueueBox.ItemIndex != -1 && mJobQueueBox.ItemIndex < mWorkshop.JobQueue.Count)
			{
				WorkshopJob workshopJob5 = mWorkshop.JobQueue[mJobQueueBox.ItemIndex];
				if (mCraftToBox.Checked)
				{
					workshopJob5.Repeat = false;
					repeatButton.Checked = false;
					if (uint.TryParse(mCraftToNumber.Text, out var result))
					{
						workshopJob5.CraftTo = result;
					}
				}
				else
				{
					workshopJob5.CraftTo = 0u;
				}
				mJobQueueBox.Items[mJobQueueBox.ItemIndex] = JobName(workshopJob5);
			}
		};
		CheckBox craftIngredients = new CheckBox(manager);
		craftIngredients.Init();
		craftIngredients.Text = "Craft Ingredients";
		craftIngredients.ToolTip.Text = "Automatically craft any missing ingredients";
		craftIngredients.Margins = new Margins(4);
		craftIngredients.Width = 175;
		craftIngredients.Left = mJobQueueBox.Left + mJobQueueBox.Width + mJobQueueBox.Margins.Right + craftIngredients.Margins.Left;
		craftIngredients.Top = mCraftToNumber.Top + mCraftToNumber.Height + mCraftToNumber.Margins.Bottom + craftIngredients.Margins.Top;
		craftIngredients.Anchor = Anchors.Top | Anchors.Right;
		craftIngredients.Click += delegate
		{
			if (mJobQueueBox.ItemIndex != -1 && mJobQueueBox.ItemIndex < mWorkshop.JobQueue.Count)
			{
				WorkshopJob workshopJob4 = mWorkshop.JobQueue[mJobQueueBox.ItemIndex];
				workshopJob4.AutoQueue = craftIngredients.Checked;
			}
		};
		Add(craftIngredients);
		Button moveToTopButton = new Button(manager);
		moveToTopButton.Init();
		moveToTopButton.Text = "Move To Top";
		moveToTopButton.Margins = new Margins(4);
		moveToTopButton.Width = 175;
		moveToTopButton.Left = mJobQueueBox.Left + mJobQueueBox.Width + mJobQueueBox.Margins.Right + moveToTopButton.Margins.Left;
		moveToTopButton.Top = craftIngredients.Top + craftIngredients.Height + craftIngredients.Margins.Bottom + moveToTopButton.Margins.Top;
		moveToTopButton.Anchor = Anchors.Top | Anchors.Right;
		moveToTopButton.Click += delegate
		{
			if (mJobQueueBox.ItemIndex > 0)
			{
				mWorkshop.MoveJobToTop(mJobQueueBox.ItemIndex);
				object item3 = mJobQueueBox.Items[mJobQueueBox.ItemIndex];
				mJobQueueBox.Items.RemoveAt(mJobQueueBox.ItemIndex);
				mJobQueueBox.Items.Insert(0, item3);
				mJobQueueBox.ItemIndex = 0;
			}
		};
		Add(moveToTopButton);
		Button moveUpButton = new Button(manager);
		moveUpButton.Init();
		moveUpButton.Text = "Move Up";
		moveUpButton.Margins = new Margins(4);
		moveUpButton.Width = 175;
		moveUpButton.Left = mJobQueueBox.Left + mJobQueueBox.Width + mJobQueueBox.Margins.Right + moveUpButton.Margins.Left;
		moveUpButton.Top = moveToTopButton.Top + moveToTopButton.Height + moveToTopButton.Margins.Bottom + moveUpButton.Margins.Top;
		moveUpButton.Anchor = Anchors.Top | Anchors.Right;
		moveUpButton.Click += delegate
		{
			if (mJobQueueBox.ItemIndex > 0)
			{
				mWorkshop.MoveJob(mJobQueueBox.ItemIndex, moveUp: true);
				object item2 = mJobQueueBox.Items[mJobQueueBox.ItemIndex];
				mJobQueueBox.Items.RemoveAt(mJobQueueBox.ItemIndex);
				mJobQueueBox.Items.Insert(mJobQueueBox.ItemIndex - 1, item2);
				mJobQueueBox.ItemIndex -= 1;
			}
		};
		Add(moveUpButton);
		Button moveDownButton = new Button(manager);
		moveDownButton.Init();
		moveDownButton.Text = "Move Down";
		moveDownButton.Margins = new Margins(4);
		moveDownButton.Width = 175;
		moveDownButton.Left = mJobQueueBox.Left + mJobQueueBox.Width + mJobQueueBox.Margins.Right + moveDownButton.Margins.Left;
		moveDownButton.Top = moveUpButton.Top + moveUpButton.Height + moveUpButton.Margins.Bottom + moveDownButton.Margins.Top;
		moveDownButton.Anchor = Anchors.Top | Anchors.Right;
		moveDownButton.Click += delegate
		{
			if (mJobQueueBox.ItemIndex != -1 && mJobQueueBox.ItemIndex < mWorkshop.JobQueue.Count && mJobQueueBox.ItemIndex < mJobQueueBox.Items.Count - 1)
			{
				mWorkshop.MoveJob(mJobQueueBox.ItemIndex, moveUp: false);
				object item = mJobQueueBox.Items[mJobQueueBox.ItemIndex];
				mJobQueueBox.Items.RemoveAt(mJobQueueBox.ItemIndex);
				mJobQueueBox.Items.Insert(mJobQueueBox.ItemIndex + 1, item);
				mJobQueueBox.ItemIndex += 1;
			}
		};
		Add(moveDownButton);
		Button cancelButton = new Button(manager);
		cancelButton.Init();
		cancelButton.Text = "Cancel";
		cancelButton.Margins = new Margins(4);
		cancelButton.Width = 175;
		cancelButton.Left = mJobQueueBox.Left + mJobQueueBox.Width + mJobQueueBox.Margins.Right + cancelButton.Margins.Left;
		cancelButton.Top = moveDownButton.Top + moveDownButton.Height + moveDownButton.Margins.Bottom + cancelButton.Margins.Top;
		cancelButton.Anchor = Anchors.Top | Anchors.Right;
		cancelButton.Click += delegate
		{
			if (mJobQueueBox.ItemIndex != -1 && mJobQueueBox.ItemIndex < mWorkshop.JobQueue.Count)
			{
				mWorkshop.CancelJob(mJobQueueBox.ItemIndex);
				mJobQueueBox.Items.RemoveAt(mJobQueueBox.ItemIndex);
				mJobQueueBox.ItemIndex = Math.Min(mJobQueueBox.ItemIndex, mJobQueueBox.Items.Count - 1);
			}
		};
		Add(cancelButton);
		Label needsLabel = new Label(manager);
		needsLabel.Init();
		needsLabel.Visible = false;
		needsLabel.Text = "Needs";
		needsLabel.Margins = new Margins(4);
		needsLabel.Width = 175;
		needsLabel.Left = mJobQueueBox.Left + mJobQueueBox.Width + mJobQueueBox.Margins.Right + cancelButton.Margins.Left;
		needsLabel.Anchor = Anchors.Top | Anchors.Right;
		Add(needsLabel);
		Button needsButton = new Button(manager);
		needsButton.Init();
		needsButton.Visible = false;
		needsButton.Text = "Needs";
		needsButton.Margins = new Margins(4);
		needsButton.Width = 175;
		needsButton.Left = mJobQueueBox.Left + mJobQueueBox.Width + mJobQueueBox.Margins.Right + cancelButton.Margins.Left;
		needsButton.Anchor = Anchors.Top | Anchors.Right;
		needsButton.Click += delegate
		{
			if (mJobQueueBox.ItemIndex != -1 && mJobQueueBox.ItemIndex < mWorkshop.JobQueue.Count)
			{
				WorkshopJob workshopJob3 = mWorkshop.JobQueue[mJobQueueBox.ItemIndex];
				if (workshopJob3.HasChildJob && GnomanEmpire.Instance.EntityManager.Entity(workshopJob3.ChildJob.Workshop) is Workshop workshop4 && workshop4 != mWorkshop)
				{
					workshop4.ShowDetailsUI();
				}
			}
		};
		Add(needsButton);
		Label forLabel = new Label(manager);
		forLabel.Init();
		forLabel.Visible = false;
		forLabel.Text = "For";
		forLabel.Margins = new Margins(4);
		forLabel.Width = 175;
		forLabel.Left = mJobQueueBox.Left + mJobQueueBox.Width + mJobQueueBox.Margins.Right + cancelButton.Margins.Left;
		forLabel.Anchor = Anchors.Top | Anchors.Right;
		Add(forLabel);
		Button forButton = new Button(manager);
		forButton.Init();
		forButton.Visible = false;
		forButton.Text = "For";
		forButton.Margins = new Margins(4);
		forButton.Width = 175;
		forButton.Left = mJobQueueBox.Left + mJobQueueBox.Width + mJobQueueBox.Margins.Right + cancelButton.Margins.Left;
		forButton.Anchor = Anchors.Top | Anchors.Right;
		forButton.Click += delegate
		{
			if (mJobQueueBox.ItemIndex != -1 && mJobQueueBox.ItemIndex < mWorkshop.JobQueue.Count)
			{
				WorkshopJob workshopJob2 = mWorkshop.JobQueue[mJobQueueBox.ItemIndex];
				if (workshopJob2.HasParent)
				{
					if (GnomanEmpire.Instance.EntityManager.Entity(workshopJob2.ParentWorkshop) is Workshop workshop3)
					{
						if (workshop3 != mWorkshop)
						{
							workshop3.ShowDetailsUI();
						}
					}
					else if (workshopJob2.ParentJob != null)
					{
						workshopJob2.ParentJob.ShowUI();
					}
				}
			}
		};
		Add(forButton);
		mJobQueueBox.ItemIndexChanged += delegate
		{
			if (mJobQueueBox.ItemIndex != -1 && mJobQueueBox.ItemIndex < mWorkshop.JobQueue.Count)
			{
				WorkshopJob workshopJob = mWorkshop.JobQueue[mJobQueueBox.ItemIndex];
				mSelectedJob = workshopJob;
				repeatButton.Checked = workshopJob.Repeat;
				mCraftToBox.Checked = workshopJob.CraftTo != 0;
				if (workshopJob.CraftTo != 0)
				{
					mCraftToNumber.Text = workshopJob.CraftTo.ToString();
				}
				craftIngredients.Checked = workshopJob.AutoQueue;
				repeatButton.Visible = !workshopJob.HasParent;
				mCraftToBox.Visible = !workshopJob.HasParent;
				mCraftToNumber.Visible = !workshopJob.HasParent;
				craftIngredients.Visible = !workshopJob.HasParent;
				cancelButton.Visible = !workshopJob.HasParent;
				if (workshopJob.HasParent)
				{
					moveToTopButton.Top = mJobQueueBox.Top + moveToTopButton.Margins.Top;
				}
				else
				{
					moveToTopButton.Top = craftIngredients.Top + craftIngredients.Height + craftIngredients.Margins.Bottom + moveToTopButton.Margins.Top;
				}
				moveUpButton.Top = moveToTopButton.Top + moveToTopButton.Height + moveToTopButton.Margins.Bottom + moveUpButton.Margins.Top;
				moveDownButton.Top = moveUpButton.Top + moveUpButton.Height + moveUpButton.Margins.Bottom + moveDownButton.Margins.Top;
				int num2 = cancelButton.Top + cancelButton.Height + cancelButton.Margins.Bottom;
				if (workshopJob.HasParent)
				{
					num2 = moveDownButton.Top + moveDownButton.Height + moveDownButton.Margins.Bottom;
				}
				needsLabel.Visible = workshopJob.HasChildJob;
				needsButton.Visible = workshopJob.HasChildJob;
				if (workshopJob.HasChildJob)
				{
					needsLabel.Text = $"Needs {workshopJob.ChildName()} at";
					needsLabel.Top = num2 + needsLabel.Margins.Top;
					num2 += needsLabel.Height + needsLabel.Margins.Bottom;
					Workshop workshop = GnomanEmpire.Instance.EntityManager.Entity(workshopJob.ChildJob.Workshop) as Workshop;
					needsButton.Text = workshop.Name();
					needsButton.Top = num2 + needsButton.Margins.Top;
					num2 += needsButton.Height + needsButton.Margins.Bottom;
				}
				forLabel.Visible = workshopJob.HasParent;
				forButton.Visible = workshopJob.HasParent;
				if (workshopJob.HasParent)
				{
					forLabel.Text = $"For {workshopJob.ParentName()} at";
					forLabel.Top = num2 + forLabel.Margins.Top;
					num2 += forLabel.Height + forLabel.Margins.Bottom;
					if (GnomanEmpire.Instance.EntityManager.Entity(workshopJob.ParentWorkshop) is Workshop workshop2)
					{
						forButton.Text = workshop2.Name();
					}
					else if (workshopJob.ParentJob != null)
					{
						forButton.Text = workshopJob.ParentJob.JobName();
					}
					forButton.Top = num2 + forButton.Margins.Top;
					num2 += forButton.Height + forButton.Margins.Bottom;
				}
			}
			else
			{
				mSelectedJob = null;
				moveToTopButton.Top = mCraftToNumber.Top + mCraftToNumber.Height + mCraftToNumber.Margins.Bottom + moveUpButton.Margins.Top;
				moveUpButton.Top = moveToTopButton.Top + moveToTopButton.Height + moveToTopButton.Margins.Bottom + moveUpButton.Margins.Top;
				moveDownButton.Top = moveUpButton.Top + moveUpButton.Height + moveUpButton.Margins.Bottom + moveDownButton.Margins.Top;
				repeatButton.Visible = true;
				mCraftToBox.Visible = true;
				mCraftToNumber.Visible = true;
				cancelButton.Visible = true;
				needsLabel.Visible = false;
				needsButton.Visible = false;
				needsLabel.Visible = false;
				needsButton.Visible = false;
			}
		};
		mJobQueueBox.Height = mCraftButton.Top - mCraftButton.Margins.Top - mJobQueueBox.Top - mJobQueueBox.Margins.Bottom;
		mIngredientsPanel.Height = mCraftButton.Top - mCraftButton.Margins.Top - mIngredientsPanel.Top - mIngredientsPanel.Margins.Bottom;
		mCraftableItemsPanel.ItemIndex = 0;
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
		foreach (WorkshopJob item in mWorkshop.JobQueue)
		{
			mJobQueueBox.Items.Add(JobName(item));
		}
		Add(mJobQueueBox);
	}

	protected virtual void RecreateJobQueue()
	{
		int itemIndex = -1;
		mJobQueueBox.Items.Clear();
		for (int i = 0; i < mWorkshop.JobQueue.Count; i++)
		{
			WorkshopJob workshopJob = mWorkshop.JobQueue[i];
			if (workshopJob == mSelectedJob)
			{
				itemIndex = i;
			}
			mJobQueueBox.Items.Add(JobName(workshopJob));
		}
		mJobQueueBox.ItemIndex = itemIndex;
	}

	protected virtual void RenameJobQueue()
	{
		for (int i = 0; i < mWorkshop.JobQueue.Count; i++)
		{
			WorkshopJob job = mWorkshop.JobQueue[i];
			mJobQueueBox.Items[i] = JobName(job);
		}
	}

	private ListBox CreateCraftableItemsBox()
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		WorkshopDef workshopDef = gameDefs.WorkshopDef(mWorkshop.WorkshopID);
		Manager manager = GnomanEmpire.Instance.GuiManager.Manager;
		ListBox craftableItemsBox = new ListBox(manager);
		craftableItemsBox.Init();
		craftableItemsBox.HideSelection = false;
		craftableItemsBox.Anchor = Anchors.Vertical | Anchors.Left;
		craftableItemsBox.Width = 250;
		craftableItemsBox.Height = 125;
		BlueprintManager blueprintManager = GnomanEmpire.Instance.Fortress.BlueprintManager;
		for (int i = 0; i < workshopDef.CraftableItems.Length; i++)
		{
			CraftableItem craftableItem = workshopDef.CraftableItems[i];
			if (!blueprintManager.UnlockedBlueprint(craftableItem.BlueprintID))
			{
				continue;
			}
			ItemDef itemDef = gameDefs.ItemDef(craftableItem.ItemID);
			if (itemDef.Name != null)
			{
				string text = "";
				if (craftableItem.Quantity > 1)
				{
					text = $"{craftableItem.Quantity}x ";
				}
				if (craftableItem.ConversionMaterial == "MATERIALID_NONE")
				{
					craftableItemsBox.Items.Add(text + Item.GroupName(craftableItem.ItemID));
				}
				else
				{
					craftableItemsBox.Items.Add(text + Item.Name(craftableItem.ItemID, craftableItem.ConversionMaterial));
				}
			}
			else
			{
				craftableItemsBox.Items.Add(itemDef.GroupName);
			}
			mCraftItemsPanelIndexToWorkshopCrafablesIndex.Add(craftableItemsBox.Items.Count - 1, i);
		}
		craftableItemsBox.ItemIndexChanged += delegate
		{
			if (craftableItemsBox.ItemIndex != -1)
			{
				int num = mCraftItemsPanelIndexToWorkshopCrafablesIndex[craftableItemsBox.ItemIndex];
				mIngredientsPanel.UpdateComponent(workshopDef.CraftableItems[num]);
				mCraftButton.Text = $"Craft {craftableItemsBox.Items[craftableItemsBox.ItemIndex]}";
			}
		};
		return craftableItemsBox;
	}

	private string JobName(WorkshopJob job)
	{
		string text = ((!(job.CraftableItem.ConversionMaterial == "MATERIALID_NONE")) ? Item.Name(job.CraftableItem.ItemID, job.CraftableItem.ConversionMaterial) : ((!(job.MaterialIDs[0] == "MATERIALID_NONE")) ? Item.Name(job.CraftableItem.ItemID, job.MaterialIDs[0]) : Item.GroupName(job.CraftableItem.ItemID)));
		if (job.Repeat)
		{
			text += " (repeat)";
		}
		else if (job.CraftTo != 0)
		{
			text += $" ({job.CraftTo})";
		}
		if (job.HasParent)
		{
			text += $" (for {job.ParentName()})";
		}
		if (job.HasChildJob)
		{
			text += $" (needs {job.ChildName()})";
		}
		return text;
	}

	private void CraftItem(object sender, Game.GUI.Controls.EventArgs args)
	{
		if (mIngredientsPanel.CanCraft())
		{
			int num = mWorkshop.JobQueue.Count;
			List<string> list = mIngredientsPanel.ComponentMaterials();
			mWorkshop.CraftItem(mIngredientsPanel.ItemToCraft, list);
			string item = ((!(mIngredientsPanel.ItemToCraft.ConversionMaterial == "MATERIALID_NONE")) ? Item.Name(mIngredientsPanel.ItemToCraft.ItemID, mIngredientsPanel.ItemToCraft.ConversionMaterial) : ((!(list[0] == "MATERIALID_NONE")) ? Item.Name(mIngredientsPanel.ItemToCraft.ItemID, list[0]) : Item.GroupName(mIngredientsPanel.ItemToCraft.ItemID)));
			mJobQueueBox.Items.Add(item);
			mJobQueueBox.ItemIndex = mJobQueueBox.Items.Count - 1;
		}
	}

	public void CompletedJob()
	{
		if (mJobQueueBox.Items.Count > mWorkshop.JobQueue.Count)
		{
			mJobQueueBox.Items.RemoveAt(0);
		}
	}

	public override void OnActivate()
	{
		if (mCraftableItemsPanel != null)
		{
			mCraftableItemsPanel.ItemIndex = 0;
		}
		if (mCraftToNumber != null && mCraftToBox != null)
		{
			mCraftToNumber.Enabled = mCraftToBox.Checked;
		}
	}

	private void OnResize(object sender, ResizeEventArgs e)
	{
		int num = ClientWidth - mCraftToBox.Margins.Right - mCraftToBox.Width - mJobQueueBox.Margins.Right;
		int num2 = (num - mCraftableItemsPanel.Left) / 2;
		mCraftableItemsPanel.Width = num2 - mCraftableItemsPanel.Margins.Right;
		mIngredientsPanel.Width = mCraftableItemsPanel.Width;
		mJobQueueBox.Left = mCraftableItemsPanel.Left + mCraftableItemsPanel.Width + mCraftableItemsPanel.Margins.Right + mJobQueueBox.Margins.Left;
		mJobQueueBox.Width = num - mJobQueueBox.Left;
	}

	protected internal override void Update(GameTime gameTime)
	{
		base.Update(gameTime);
		if (mJobQueueBox != null)
		{
			if (mWorkshop.JobQueue.Count != mJobQueueBox.Items.Count)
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
