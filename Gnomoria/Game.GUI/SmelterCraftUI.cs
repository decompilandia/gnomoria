using System;
using System.Collections.Generic;
using Game.GUI.Controls;
using GameLibrary;

namespace Game.GUI;

public class SmelterCraftUI : WorkshopCraftUI
{
	private ComboBox mQualityBox;

	public SmelterCraftUI(Manager manager, Smelter shop)
		: base(manager, shop)
	{
	}

	public override void SetupPanel()
	{
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(mWorkshop.WorkshopID);
		Manager manager = GnomanEmpire.Instance.GuiManager.Manager;
		Label label = new Label(manager);
		label.Text = "Smeltable Items";
		label.Anchor = Anchors.Left | Anchors.Top;
		label.Left = label.Margins.Left;
		label.Top = label.Margins.Top;
		label.Width = 250;
		Add(label);
		mCraftableItemsPanel = CreateCraftableItemsBox();
		mCraftableItemsPanel.Top = label.ControlRect.Bottom + label.Margins.Bottom + mCraftableItemsPanel.Margins.Top;
		mCraftableItemsPanel.Left = mCraftableItemsPanel.Margins.Left;
		Add(mCraftableItemsPanel);
		Label skillLabel = new Label(manager);
		skillLabel.Text = "Required";
		skillLabel.Anchor = Anchors.Left | Anchors.Top;
		skillLabel.Left = skillLabel.Margins.Left;
		skillLabel.Top = mCraftableItemsPanel.Top + mCraftableItemsPanel.Height + mCraftableItemsPanel.Margins.Top + skillLabel.Margins.Top;
		skillLabel.Width = 250;
		Add(skillLabel);
		mQualityBox = new ComboBox(Manager);
		mQualityBox.Init();
		mQualityBox.ReadOnly = true;
		mQualityBox.Margins = new Margins(4);
		mQualityBox.Left = skillLabel.Left;
		mQualityBox.Top = skillLabel.Top + skillLabel.Height + skillLabel.Margins.Bottom + mQualityBox.Margins.Top;
		mQualityBox.Width = 225;
		mQualityBox.MaxItems = 11;
		mQualityBox.Items.Add("any");
		mQualityBox.Items.Add("at most masterful");
		mQualityBox.Items.Add("at most superior");
		mQualityBox.Items.Add("at most fine");
		mQualityBox.Items.Add("at most average");
		mQualityBox.Items.Add("poor");
		mQualityBox.Items.Add("average");
		mQualityBox.Items.Add("fine");
		mQualityBox.Items.Add("superior");
		mQualityBox.Items.Add("masterful");
		mQualityBox.Items.Add("legendary");
		mQualityBox.ItemIndex = 0;
		Add(mQualityBox);
		mIngredientsPanel = new CraftItemPanel(manager);
		mIngredientsPanel.Anchor = Anchors.Vertical | Anchors.Left;
		mIngredientsPanel.Top = mQualityBox.Top + mQualityBox.Height + mQualityBox.Margins.Bottom + mIngredientsPanel.Margins.Top;
		mIngredientsPanel.Left = mIngredientsPanel.Margins.Left;
		mIngredientsPanel.Width = 250;
		Add(mIngredientsPanel);
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		if (mCraftableItemsPanel.Items.Count > 0)
		{
			mIngredientsPanel.UpdateComponent(workshopDef.CraftableItems[0]);
			skillLabel.Text = $"Required {gameDefs.SkillDef(workshopDef.CraftableItems[0].SkillUsed).Name}: {workshopDef.CraftableItems[0].RequiredSkillLevel}";
		}
		mCraftableItemsPanel.ItemIndexChanged += delegate
		{
			if (mCraftableItemsPanel.ItemIndex != -1)
			{
				CraftableItem craftableItem = workshopDef.CraftableItems[mCraftableItemsPanel.ItemIndex];
				mIngredientsPanel.UpdateComponent(craftableItem);
				skillLabel.Text = $"Required {gameDefs.SkillDef(craftableItem.SkillUsed).Name}: {craftableItem.RequiredSkillLevel}";
				mCraftButton.Text = $"Smelt {mCraftableItemsPanel.Items[mCraftableItemsPanel.ItemIndex]}";
				mQualityBox.ItemIndex = 0;
			}
		};
		mCraftButton = new Button(manager);
		mCraftButton.Init();
		mCraftButton.Text = "Smelt";
		mCraftButton.Margins = new Margins(4);
		mCraftButton.Width = 250;
		mCraftButton.Left = mCraftButton.Margins.Left;
		mCraftButton.Top = ClientHeight - mCraftButton.Height - mCraftButton.Margins.Vertical;
		mCraftButton.Anchor = Anchors.Left | Anchors.Bottom;
		if (mCraftableItemsPanel.Items.Count > 0)
		{
			mCraftButton.Click += SmeltItem;
		}
		Add(mCraftButton);
		CreateSmeltJobQueue(mCraftableItemsPanel.Left + mCraftableItemsPanel.Width + mCraftableItemsPanel.Margins.Right);
		Label qualityLabel = new Label(Manager);
		qualityLabel.Init();
		qualityLabel.Text = "";
		qualityLabel.Margins = new Margins(4);
		qualityLabel.Width = 160;
		qualityLabel.Left = mJobQueueBox.Left + mJobQueueBox.Width + mJobQueueBox.Margins.Right + qualityLabel.Margins.Left;
		qualityLabel.Top = mJobQueueBox.Top + qualityLabel.Margins.Top;
		qualityLabel.Anchor = Anchors.Left | Anchors.Top;
		Add(qualityLabel);
		CheckBox repeatButton = new CheckBox(manager);
		repeatButton.Init();
		repeatButton.Text = "Repeat";
		repeatButton.ToolTip.Text = "Leaves the job in the queue after completing";
		repeatButton.Margins = new Margins(4);
		repeatButton.Width = 100;
		repeatButton.Left = qualityLabel.Left;
		repeatButton.Top = qualityLabel.Top + qualityLabel.Height + qualityLabel.Margins.Bottom + repeatButton.Margins.Top;
		repeatButton.Anchor = Anchors.Left | Anchors.Top;
		Add(repeatButton);
		mCraftToBox = new CheckBox(manager);
		mCraftToBox.Init();
		mCraftToBox.Text = "Smelt To";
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
				WorkshopJob workshopJob4 = mWorkshop.JobQueue[mJobQueueBox.ItemIndex];
				if (uint.TryParse(mCraftToNumber.Text, out var result2))
				{
					if (result2 < 1)
					{
						mCraftToNumber.Text = "1";
						result2 = 1u;
					}
					workshopJob4.CraftTo = result2;
				}
				else if (mCraftToNumber.Text != "")
				{
					mCraftToNumber.Text = workshopJob4.CraftTo.ToString();
				}
				mJobQueueBox.Items[mJobQueueBox.ItemIndex] = JobName(workshopJob4);
			}
		};
		Add(mCraftToNumber);
		repeatButton.Click += delegate
		{
			if (mJobQueueBox.ItemIndex != -1 && mJobQueueBox.ItemIndex < mWorkshop.JobQueue.Count)
			{
				WorkshopJob workshopJob3 = mWorkshop.JobQueue[mJobQueueBox.ItemIndex];
				workshopJob3.Repeat = repeatButton.Checked;
				mJobQueueBox.Items[mJobQueueBox.ItemIndex] = JobName(workshopJob3);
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
				WorkshopJob workshopJob2 = mWorkshop.JobQueue[mJobQueueBox.ItemIndex];
				if (mCraftToBox.Checked)
				{
					workshopJob2.Repeat = false;
					repeatButton.Checked = false;
					if (uint.TryParse(mCraftToNumber.Text, out var result))
					{
						workshopJob2.CraftTo = result;
					}
				}
				else
				{
					workshopJob2.CraftTo = 0u;
				}
				mJobQueueBox.Items[mJobQueueBox.ItemIndex] = JobName(workshopJob2);
			}
		};
		mJobQueueBox.ItemIndexChanged += delegate
		{
			if (mJobQueueBox.ItemIndex != -1 && mJobQueueBox.ItemIndex < mWorkshop.JobQueue.Count)
			{
				WorkshopJob workshopJob = mWorkshop.JobQueue[mJobQueueBox.ItemIndex];
				repeatButton.Checked = workshopJob.Repeat;
				qualityLabel.Text = QualityText(workshopJob);
				mCraftToBox.Checked = workshopJob.CraftTo != 0;
				if (workshopJob.CraftTo != 0)
				{
					mCraftToNumber.Text = workshopJob.CraftTo.ToString();
				}
			}
			else
			{
				qualityLabel.Text = "";
			}
		};
		Button button = new Button(manager);
		button.Init();
		button.Text = "Move To Top";
		button.Margins = new Margins(4);
		button.Width = 160;
		button.Left = mJobQueueBox.Left + mJobQueueBox.Width + mJobQueueBox.Margins.Right + button.Margins.Left;
		button.Top = mCraftToNumber.Top + mCraftToNumber.Height + mCraftToNumber.Margins.Bottom + button.Margins.Top;
		button.Anchor = Anchors.Left | Anchors.Top;
		button.Click += delegate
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
		Add(button);
		Button button2 = new Button(manager);
		button2.Init();
		button2.Text = "Move Up";
		button2.Margins = new Margins(4);
		button2.Width = 160;
		button2.Left = mJobQueueBox.Left + mJobQueueBox.Width + mJobQueueBox.Margins.Right + button2.Margins.Left;
		button2.Top = button.Top + button.Height + button.Margins.Bottom + button2.Margins.Top;
		button2.Anchor = Anchors.Left | Anchors.Top;
		button2.Click += delegate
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
		Add(button2);
		Button button3 = new Button(manager);
		button3.Init();
		button3.Text = "Move Down";
		button3.Margins = new Margins(4);
		button3.Width = 160;
		button3.Left = mJobQueueBox.Left + mJobQueueBox.Width + mJobQueueBox.Margins.Right + button3.Margins.Left;
		button3.Top = button2.Top + button2.Height + button2.Margins.Bottom + button3.Margins.Top;
		button3.Anchor = Anchors.Left | Anchors.Top;
		button3.Click += delegate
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
		Add(button3);
		Button button4 = new Button(manager);
		button4.Init();
		button4.Text = "Cancel";
		button4.Margins = new Margins(4);
		button4.Width = 160;
		button4.Left = mJobQueueBox.Left + mJobQueueBox.Width + mJobQueueBox.Margins.Right + button4.Margins.Left;
		button4.Top = button3.Top + button3.Height + button3.Margins.Bottom + button4.Margins.Top;
		button4.Anchor = Anchors.Left | Anchors.Top;
		button4.Click += delegate
		{
			if (mJobQueueBox.ItemIndex != -1 && mJobQueueBox.ItemIndex < mWorkshop.JobQueue.Count)
			{
				mWorkshop.CancelJob(mJobQueueBox.ItemIndex);
				mJobQueueBox.Items.RemoveAt(mJobQueueBox.ItemIndex);
				mJobQueueBox.ItemIndex = Math.Min(mJobQueueBox.ItemIndex, mJobQueueBox.Items.Count - 1);
			}
		};
		Add(button4);
		mJobQueueBox.Height = mCraftButton.Top - mCraftButton.Margins.Top - mJobQueueBox.Top - mJobQueueBox.Margins.Bottom;
		mIngredientsPanel.Height = mCraftButton.Top - mCraftButton.Margins.Top - mIngredientsPanel.Top - mIngredientsPanel.Margins.Bottom;
		mCraftableItemsPanel.ItemIndex = 0;
	}

	protected void CreateSmeltJobQueue(int left)
	{
		Label label = new Label(Manager);
		label.Init();
		label.Text = "Job Queue";
		label.Left = left + label.Margins.Left;
		label.Top = label.Margins.Top;
		label.Width = 250;
		Add(label);
		mJobQueueBox = new ListBox(Manager);
		mJobQueueBox.Init();
		mJobQueueBox.HideSelection = false;
		mJobQueueBox.Anchor = Anchors.Vertical | Anchors.Left;
		mJobQueueBox.Top = label.ControlRect.Bottom + label.Margins.Bottom + mJobQueueBox.Margins.Top;
		mJobQueueBox.Left = left + mJobQueueBox.Margins.Left;
		mJobQueueBox.Width = 250;
		foreach (WorkshopJob item in mWorkshop.JobQueue)
		{
			mJobQueueBox.Items.Add(JobName(item));
		}
		Add(mJobQueueBox);
	}

	private ListBox CreateCraftableItemsBox()
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		WorkshopDef workshopDef = gameDefs.WorkshopDef(mWorkshop.WorkshopID);
		Manager manager = GnomanEmpire.Instance.GuiManager.Manager;
		ListBox craftableItemsBox = new ListBox(manager);
		craftableItemsBox.Init();
		craftableItemsBox.HideSelection = false;
		craftableItemsBox.Anchor = Anchors.Left | Anchors.Top;
		craftableItemsBox.Width = 250;
		craftableItemsBox.Height = 150;
		BlueprintManager blueprintManager = GnomanEmpire.Instance.Fortress.BlueprintManager;
		CraftableItem[] craftableItems = workshopDef.CraftableItems;
		foreach (CraftableItem craftableItem in craftableItems)
		{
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
		}
		craftableItemsBox.ItemIndexChanged += delegate
		{
			if (craftableItemsBox.ItemIndex != -1)
			{
				mIngredientsPanel.UpdateComponent(workshopDef.CraftableItems[craftableItemsBox.ItemIndex]);
				mCraftButton.Text = $"Smelt {craftableItemsBox.Items[craftableItemsBox.ItemIndex]}";
				mQualityBox.ItemIndex = 0;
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
		return text;
	}

	private void SmeltItem(object sender, Game.GUI.Controls.EventArgs args)
	{
		if (mIngredientsPanel.CanCraft())
		{
			List<string> list = mIngredientsPanel.ComponentMaterials();
			mWorkshop.CraftItem(mIngredientsPanel.ItemToCraft, list, Quality(), IsAtMostQuality());
			string item = ((!(mIngredientsPanel.ItemToCraft.ConversionMaterial == "MATERIALID_NONE")) ? Item.Name(mIngredientsPanel.ItemToCraft.ItemID, mIngredientsPanel.ItemToCraft.ConversionMaterial) : ((!(list[0] == "MATERIALID_NONE")) ? Item.Name(mIngredientsPanel.ItemToCraft.ItemID, list[0]) : Item.GroupName(mIngredientsPanel.ItemToCraft.ItemID)));
			mJobQueueBox.Items.Add(item);
			mJobQueueBox.ItemIndex = mJobQueueBox.Items.Count - 1;
		}
	}

	public void CompletedSmeltJob()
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

	private bool IsAtMostQuality()
	{
		if (mQualityBox == null)
		{
			return false;
		}
		return mQualityBox.ItemIndex < 5;
	}

	private ItemQuality Quality()
	{
		if (mQualityBox == null)
		{
			return ItemQuality.Legendary;
		}
		if (IsAtMostQuality())
		{
			return (ItemQuality)(5 - mQualityBox.ItemIndex);
		}
		return (ItemQuality)(mQualityBox.ItemIndex - 5);
	}

	private string QualityText(WorkshopJob job)
	{
		string text = "";
		if (job.AtMostQuality)
		{
			text = "at most ";
		}
		if (job.AtMostQuality && job.Quality == ItemQuality.Legendary)
		{
			return "any";
		}
		if (job.AtMostQuality && job.Quality == ItemQuality.Average)
		{
			return text + "average";
		}
		return text + QualityName(job.Quality);
	}

	private string QualityName(ItemQuality quality)
	{
		return quality switch
		{
			ItemQuality.Poor => "poor ", 
			ItemQuality.Fine => "fine ", 
			ItemQuality.Superior => "superior ", 
			ItemQuality.Masterful => "masterful ", 
			ItemQuality.Legendary => "legendary ", 
			_ => "", 
		};
	}
}
