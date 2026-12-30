using System.Collections.Generic;
using Game.GUI.Controls;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class ButcherShopCraftUI : WorkshopCraftUI
{
	private List<BodyPartItem> mButcherableItems;

	private List<Character> mButcherableAnimals;

	private ListBox mButcherBox;

	private ComboBox mButcherSourceBox;

	public ButcherShopCraftUI(Manager manager, ButcherShop shop)
		: base(manager, shop)
	{
	}

	public override void SetupPanel()
	{
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(mWorkshop.WorkshopID);
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Manager manager = GnomanEmpire.Instance.GuiManager.Manager;
		base.Resize += OnResize;
		mButcherSourceBox = new ComboBox(Manager);
		mButcherSourceBox.Init();
		mButcherSourceBox.ReadOnly = true;
		mButcherSourceBox.Left = mButcherSourceBox.Margins.Left;
		mButcherSourceBox.Tag = mButcherSourceBox.Margins.Top;
		mButcherSourceBox.Width = 250;
		mButcherSourceBox.Items.Add("Corpses");
		foreach (Pasture pasture in GnomanEmpire.Instance.Fortress.PastureManager.Pastures)
		{
			mButcherSourceBox.Items.Add(pasture.Name);
		}
		mButcherSourceBox.ItemIndexChanged += delegate
		{
			PopulateButcherList();
		};
		Add(mButcherSourceBox);
		mButcherBox = new ListBox(manager);
		mButcherBox.Init();
		mButcherBox.HideSelection = false;
		mButcherBox.Anchor = Anchors.Vertical | Anchors.Left;
		mButcherBox.Width = 250;
		mButcherBox.Left = mButcherBox.Margins.Left;
		mButcherBox.Top = mButcherSourceBox.ControlRect.Bottom + mButcherSourceBox.Margins.Bottom + mButcherBox.Margins.Top;
		mButcherableItems = new List<BodyPartItem>();
		CreateJobQueue(mButcherBox.Left + mButcherBox.Width + mButcherBox.Margins.Right);
		ButcherShop butcherShop = mWorkshop as ButcherShop;
		foreach (GameEntity butcher in butcherShop.ButcherList)
		{
			if (butcher is Character)
			{
				Character character = butcher as Character;
				if (character.HasUniqueName())
				{
					mJobQueueBox.Items.Add(character.Name());
				}
				else
				{
					mJobQueueBox.Items.Add(CharacterHistory.GenderPlusName(character.RaceID, character.History.Gender));
				}
			}
			else
			{
				mJobQueueBox.Items.Add(butcher.Name());
			}
		}
		mButcherableAnimals = new List<Character>();
		mButcherSourceBox.ItemIndex = 0;
		mCraftButton = new Button(manager);
		mCraftButton.Init();
		mCraftButton.Text = "Butcher";
		mCraftButton.Margins = new Margins(4);
		mCraftButton.Width = 100;
		mCraftButton.Left = mButcherBox.Left + mButcherBox.Width / 2 - mCraftButton.Width / 2;
		mCraftButton.Top = ClientHeight - mCraftButton.Height - mCraftButton.Margins.Bottom;
		mCraftButton.Anchor = Anchors.Left | Anchors.Bottom;
		mCraftButton.Click += Butcher;
		Add(mCraftButton);
		Button cancelButton = new Button(Manager);
		cancelButton.Init();
		cancelButton.Text = "Cancel";
		cancelButton.Margins = new Margins(4);
		cancelButton.Width = 100;
		cancelButton.Left = mJobQueueBox.Left + mJobQueueBox.Width / 2 - cancelButton.Width / 2;
		cancelButton.Top = ClientHeight - cancelButton.Height - cancelButton.Margins.Bottom;
		cancelButton.Anchor = Anchors.Left | Anchors.Bottom;
		cancelButton.Click += delegate
		{
			if (mJobQueueBox.ItemIndex != -1)
			{
				mWorkshop.CancelJob(mJobQueueBox.ItemIndex);
				mJobQueueBox.Items.RemoveAt(mJobQueueBox.ItemIndex);
				mJobQueueBox.ItemIndex = (int)MathHelper.Clamp(mJobQueueBox.ItemIndex, 0f, mJobQueueBox.Items.Count - 1);
				PopulateButcherList();
			}
		};
		Add(cancelButton);
		mJobQueueBox.Resize += delegate
		{
			cancelButton.Left = mJobQueueBox.Left + mJobQueueBox.Width / 2 - cancelButton.Width / 2;
		};
		Add(mButcherBox);
		mJobQueueBox.Height = cancelButton.Top - cancelButton.Margins.Top - mJobQueueBox.Top - mJobQueueBox.Margins.Bottom;
		mButcherBox.Height = mCraftButton.Top - mCraftButton.Margins.Top - mButcherBox.Top - mButcherBox.Margins.Bottom;
	}

	private void PopulateButcherListFromCorpses(string itemID)
	{
		Dictionary<string, List<Item>> dictionary = GnomanEmpire.Instance.Fortress.StockManager.ItemsByItemID(itemID);
		Faction playerFaction = GnomanEmpire.Instance.World.AIDirector.PlayerFaction;
		if (dictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<string, List<Item>> item in dictionary)
		{
			foreach (Item item2 in item.Value)
			{
				if (item2 is BodyPartItem { ButcherShop: null } bodyPartItem && bodyPartItem.HarvestableItemsCount() > 0 && bodyPartItem.CharacterHistory.FactionID != Faction.PlayerFactionID && playerFaction.FactionRelation(bodyPartItem.CharacterHistory.FactionID) <= 0f)
				{
					mButcherableItems.Add(bodyPartItem);
					mButcherBox.Items.Add(bodyPartItem.Name());
				}
			}
		}
	}

	private void PopulateButcherList()
	{
		if (mButcherSourceBox.ItemIndex == -1)
		{
			return;
		}
		mButcherBox.Items.Clear();
		mButcherableAnimals.Clear();
		mButcherableItems.Clear();
		if (mButcherSourceBox.ItemIndex == 0)
		{
			ItemSettings itemSettings = GnomanEmpire.Instance.GameDefs.ItemSettings;
			PopulateButcherListFromCorpses(itemSettings.CorpseItemID);
			PopulateButcherListFromCorpses(itemSettings.LimbItemID);
			return;
		}
		string butcherShopID = GnomanEmpire.Instance.GameDefs.WorkshopSettings.ButcherShopID;
		List<ButcherShop> list = new List<ButcherShop>();
		foreach (Workshop workshop in GnomanEmpire.Instance.Fortress.Workshops)
		{
			if (workshop.WorkshopID == butcherShopID)
			{
				list.Add(workshop as ButcherShop);
			}
		}
		Pasture pasture = GnomanEmpire.Instance.Fortress.PastureManager.Pastures[mButcherSourceBox.ItemIndex - 1];
		foreach (Character pasturedAnimal in pasture.PasturedAnimals)
		{
			if (pasturedAnimal.Claimed)
			{
				continue;
			}
			bool flag = false;
			foreach (ButcherShop item in list)
			{
				if (item.ButcherList.Contains(pasturedAnimal))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				mButcherableAnimals.Add(pasturedAnimal);
				if (pasturedAnimal.HasUniqueName())
				{
					mButcherBox.Items.Add(pasturedAnimal.Name());
				}
				else
				{
					mButcherBox.Items.Add(CharacterHistory.GenderPlusName(pasturedAnimal.RaceID, pasturedAnimal.History.Gender));
				}
			}
		}
	}

	private void Butcher(object sender, EventArgs args)
	{
		if (mButcherBox.ItemIndex == -1 || mButcherSourceBox.ItemIndex == -1)
		{
			return;
		}
		if (mButcherSourceBox.ItemIndex == 0)
		{
			ButcherShop butcherShop = mWorkshop as ButcherShop;
			BodyPartItem bodyPartItem = mButcherableItems[mButcherBox.ItemIndex];
			butcherShop.Butcher(bodyPartItem);
			mButcherBox.Items.RemoveAt(mButcherBox.ItemIndex);
			mButcherableItems.RemoveAt(mButcherBox.ItemIndex);
			mJobQueueBox.Items.Add(bodyPartItem.Name());
			mJobQueueBox.ItemIndex = mJobQueueBox.Items.Count - 1;
		}
		else
		{
			ButcherShop butcherShop = mWorkshop as ButcherShop;
			Character character = mButcherableAnimals[mButcherBox.ItemIndex];
			butcherShop.Butcher(character);
			mButcherBox.Items.RemoveAt(mButcherBox.ItemIndex);
			mButcherableAnimals.RemoveAt(mButcherBox.ItemIndex);
			if (character.HasUniqueName())
			{
				mJobQueueBox.Items.Add(character.Name());
			}
			else
			{
				mJobQueueBox.Items.Add(CharacterHistory.GenderPlusName(character.RaceID, character.History.Gender));
			}
			mJobQueueBox.ItemIndex = mJobQueueBox.Items.Count - 1;
		}
		if (mButcherBox.ItemIndex >= mButcherBox.Items.Count)
		{
			mButcherBox.ItemIndex = mButcherBox.Items.Count - 1;
		}
		else
		{
			mButcherBox.ItemIndex = mButcherBox.ItemIndex;
		}
	}

	protected override void RecreateJobQueue()
	{
	}

	protected override void RenameJobQueue()
	{
	}

	private void OnResize(object sender, ResizeEventArgs e)
	{
		int num = ClientWidth - mJobQueueBox.Margins.Right;
		int num2 = (num - mButcherBox.Left) / 2;
		mButcherBox.Width = num2 - mButcherBox.Margins.Right;
		mButcherSourceBox.Width = mButcherBox.Width;
		mCraftButton.Left = mButcherBox.Left + mButcherBox.Width / 2 - mCraftButton.Width / 2;
		mJobQueueBox.Left = mButcherBox.Left + mButcherBox.Width + mButcherBox.Margins.Right + mJobQueueBox.Margins.Left;
		mJobQueueBox.Width = num - mJobQueueBox.Left;
	}
}
