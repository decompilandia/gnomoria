using System;
using System.Collections.Generic;
using System.Linq;
using Game.GUI.Controls;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class FactionThreatenUI : TabbedWindowPanel
{
	private List<AvailableGood> mStockedGoods;

	private Dictionary<int, Character> mIndexToCharacter;

	private TradePanelUI mYourStock;

	private TradePanelUI mYourTrade;

	private ComboBox mMerchantBox;

	private Faction mFaction;

	private Vector3 mExitPosition;

	public FactionThreatenUI(Manager manager, Faction faction)
		: base(manager)
	{
		mFaction = faction;
		mExitPosition = -Vector3.One;
	}

	public override void SetupPanel()
	{
		base.Resize += OnResize;
		mStockedGoods = new List<AvailableGood>();
		Label label = new Label(Manager);
		label.Init();
		label.Top = label.Margins.Top;
		label.Left = label.Margins.Left;
		label.Width = 200;
		label.Text = "Your Stock";
		Add(label);
		FilterInvalidGoods();
		BuildStockedGoods(mFaction.PlayerGoods);
		mYourStock = new TradePanelUI(Manager);
		mYourStock.Top = label.Top + label.Height + label.Margins.Bottom;
		mYourStock.Left = label.Left;
		mYourStock.Height = 200;
		mYourStock.BuildItems(mStockedGoods, mFaction.FactionGoods, merchantStock: false);
		Add(mYourStock);
		if (mFaction.PlayerEnvoy != null && !mFaction.PlayerEnvoy.IsOffMap)
		{
			List<Item> claimedItems = null;
			if (mFaction.PlayerEnvoy.Job is SendInsultJob)
			{
				claimedItems = mFaction.PlayerEnvoy.Job.ClaimedComponents;
			}
			mFaction.PlayerGoods.CheckOfferedItems(mFaction.PlayerEnvoy.Position, mFaction.FactionGoods, claimedItems);
		}
		else if (mFaction.Ambassador != null)
		{
			mFaction.PlayerGoods.CheckOfferedItems(mFaction.Ambassador.Position, mFaction.FactionGoods);
		}
		Label yourOfferLabel = new Label(Manager);
		yourOfferLabel.Init();
		yourOfferLabel.Margins = new Margins(4, 4, 4, 0);
		yourOfferLabel.Top = mYourStock.Top + mYourStock.Height + mYourStock.Margins.Bottom + yourOfferLabel.Margins.Top;
		yourOfferLabel.Width = 320;
		yourOfferLabel.Left = mYourStock.Left + mYourStock.Width + mYourStock.Margins.Right + yourOfferLabel.Margins.Left + 50;
		yourOfferLabel.Alignment = Alignment.TopRight;
		yourOfferLabel.Text = $"Insult Amount: {mFaction.PlayerGoods.YourOfferAmount}";
		Add(yourOfferLabel);
		Label offerReaction = new Label(Manager);
		offerReaction.Init();
		offerReaction.Height = 20;
		offerReaction.Margins = new Margins(4, 0, 4, 4);
		offerReaction.Top = yourOfferLabel.Top + yourOfferLabel.Height + yourOfferLabel.Margins.Bottom + offerReaction.Margins.Top;
		offerReaction.Left = yourOfferLabel.Left;
		offerReaction.Width = 320;
		offerReaction.Alignment = Alignment.TopRight;
		offerReaction.Text = OfferReaction(mFaction.PlayerGoods.YourOfferAmount);
		Add(offerReaction);
		mYourTrade = new TradePanelUI(Manager);
		mYourTrade.Top = mYourStock.Top;
		mYourTrade.Left = yourOfferLabel.Left;
		mYourTrade.Height = mYourStock.Height;
		mYourTrade.BuildItems(mFaction.PlayerGoods.OfferedItems, mFaction.FactionGoods, merchantStock: false);
		Add(mYourTrade);
		TextBox yourQuantity = new TextBox(Manager);
		yourQuantity.Init();
		yourQuantity.Width = 50;
		yourQuantity.Left = mYourStock.Left + mYourStock.Width + mYourStock.Margins.Right;
		yourQuantity.Top = (mYourStock.Height - yourQuantity.Height - 16) / 2 + mYourStock.Top;
		yourQuantity.TextChanged += delegate
		{
			AvailableGood availableGood5 = null;
			if (mYourStock.SelectedIndex != -1)
			{
				availableGood5 = mStockedGoods[mYourStock.SelectedIndex];
			}
			else
			{
				if (mYourTrade.SelectedIndex == -1)
				{
					if (yourQuantity.Text != "")
					{
						yourQuantity.Text = "";
					}
					return;
				}
				availableGood5 = mFaction.PlayerGoods.OfferedItems[mYourTrade.SelectedIndex];
			}
			if (int.TryParse(yourQuantity.Text, out var result3))
			{
				if (result3 < 0)
				{
					yourQuantity.Text = "0";
				}
				else if (result3 > availableGood5.mQuantity)
				{
					yourQuantity.Text = availableGood5.mQuantity.ToString();
				}
			}
			else if (yourQuantity.Text != "")
			{
				yourQuantity.Text = availableGood5.mQuantity.ToString();
			}
		};
		Add(yourQuantity);
		TradePanelUI tradePanelUI = mYourStock;
		tradePanelUI.OnSelectionChange = (Game.GUI.Controls.EventHandler)Delegate.Combine(tradePanelUI.OnSelectionChange, (Game.GUI.Controls.EventHandler)delegate
		{
			if (mYourStock.SelectedIndex != -1)
			{
				mYourTrade.SelectedIndex = -1;
				yourQuantity.Text = mStockedGoods[mYourStock.SelectedIndex].mQuantity.ToString();
			}
		});
		TradePanelUI tradePanelUI2 = mYourTrade;
		tradePanelUI2.OnSelectionChange = (Game.GUI.Controls.EventHandler)Delegate.Combine(tradePanelUI2.OnSelectionChange, (Game.GUI.Controls.EventHandler)delegate
		{
			if (mYourTrade.SelectedIndex != -1)
			{
				mYourStock.SelectedIndex = -1;
				yourQuantity.Text = mFaction.PlayerGoods.OfferedItems[mYourTrade.SelectedIndex].mQuantity.ToString();
			}
		});
		Button removeYourOffer = new Button(Manager);
		removeYourOffer.Init();
		removeYourOffer.Glyph = new Glyph(Manager.Skin.Images["Shared.ArrowLeft"].Resource);
		removeYourOffer.Glyph.SizeMode = SizeMode.Centered;
		removeYourOffer.Height = 16;
		removeYourOffer.Width = 16;
		removeYourOffer.Left = mYourStock.Left + mYourStock.Width + mYourStock.Margins.Right;
		removeYourOffer.Top = yourQuantity.Top + yourQuantity.Height + yourQuantity.Margins.Bottom;
		Add(removeYourOffer);
		Button addYourOffer = new Button(Manager);
		addYourOffer.Init();
		addYourOffer.Glyph = new Glyph(Manager.Skin.Images["Shared.ArrowRight"].Resource);
		addYourOffer.Glyph.SizeMode = SizeMode.Centered;
		addYourOffer.Height = 16;
		addYourOffer.Width = 16;
		addYourOffer.Left = yourQuantity.Left + yourQuantity.Width - addYourOffer.Width;
		addYourOffer.Top = removeYourOffer.Top;
		Add(addYourOffer);
		Button tradeButton = new Button(Manager);
		tradeButton.Init();
		tradeButton.Width = 100;
		tradeButton.Top = mYourStock.Top + mYourStock.Height + mYourStock.Margins.Bottom + tradeButton.Margins.Top;
		tradeButton.Left = mYourStock.Left;
		tradeButton.Click += delegate
		{
			if (CanSendMerchant())
			{
				if (mFaction.PlayerEnvoy != null && !mFaction.PlayerEnvoy.IsOffMap)
				{
					mFaction.PlayerEnvoy.CancelJob();
					mYourTrade.RemoveAllGoods();
					mYourStock.RemoveAllGoods();
					BuildStockedGoods(mFaction.PlayerGoods);
					mYourStock.BuildItems(mStockedGoods, mFaction.FactionGoods, merchantStock: false);
					yourOfferLabel.Text = $"Insult Amount: {mFaction.PlayerGoods.YourOfferAmount}";
					offerReaction.Text = OfferReaction(mFaction.PlayerGoods.YourOfferAmount);
					tradeButton.Text = "Send";
					tradeButton.Enabled = true;
					removeYourOffer.Enabled = true;
					addYourOffer.Enabled = true;
				}
				else
				{
					Character character = mIndexToCharacter[mMerchantBox.ItemIndex - 1];
					SendInsultJob sendInsultJob = new SendInsultJob(mExitPosition, new SendInsultJobData(mFaction.ID));
					StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
					foreach (AvailableGood offeredItem in mFaction.PlayerGoods.OfferedItems)
					{
						ItemsByQuality itemsByQuality = stockManager.ItemsByQuality(offeredItem.ItemID);
						Dictionary<string, List<Item>> items = itemsByQuality.ItemsOfQuality(offeredItem.Quality, atLeastQuality: false).Items;
						int num3 = 0;
						for (int j = 0; j < offeredItem.mQuantity; j++)
						{
							Item item = items[offeredItem.MaterialID][num3];
							int claimGuard = 0;
							while (item.Claimed && num3 + 1 < items[offeredItem.MaterialID].Count)
							{
								if (++claimGuard > 100000)
								{
									FreezeWatchdog.BoundHit("FactionThreatenUI", claimGuard, "item=" + offeredItem.ItemID);
									break;
								}
								item = items[offeredItem.MaterialID][++num3];
							}
							if (item is StorageContainer)
							{
								(item as StorageContainer).DropAllItems();
							}
							item.Claim(character);
							sendInsultJob.ClaimedComponents.Add(item);
						}
					}
					character.TakeJob(sendInsultJob);
					mFaction.PlayerEnvoy = character;
					tradeButton.Text = "Cancel";
					removeYourOffer.Enabled = false;
					addYourOffer.Enabled = false;
				}
			}
		};
		Add(tradeButton);
		mIndexToCharacter = new Dictionary<int, Character>();
		mMerchantBox = new ComboBox(Manager);
		mMerchantBox.Init();
		mMerchantBox.Width = 300;
		mMerchantBox.ListBox.Width = 300;
		mMerchantBox.MaxItems = 9;
		mMerchantBox.Top = tradeButton.Top;
		mMerchantBox.Left = tradeButton.Left + tradeButton.Width + tradeButton.Margins.Right + mMerchantBox.Margins.Left;
		Add(mMerchantBox);
		if (TradeInProgress())
		{
			tradeButton.Text = "En Route";
			tradeButton.Enabled = false;
		}
		else if (mFaction.PlayerEnvoy == null)
		{
			tradeButton.Text = "Send";
			tradeButton.Enabled = CanSendMerchant();
		}
		else
		{
			tradeButton.Text = "Cancel";
			tradeButton.Enabled = true;
		}
		mMerchantBox.ItemIndexChanged += delegate
		{
			if (mMerchantBox.ItemIndex == 0)
			{
				tradeButton.Enabled = false;
			}
			else
			{
				mExitPosition = -Vector3.One;
				tradeButton.Enabled = CanSendMerchant() && !TradeInProgress();
				removeYourOffer.Enabled = mFaction.PlayerEnvoy == null;
				addYourOffer.Enabled = mFaction.PlayerEnvoy == null;
			}
		};
		removeYourOffer.Click += delegate
		{
			if (!TradeInProgress() && mYourTrade.SelectedIndex != -1 && mYourTrade.SelectedIndex < mFaction.PlayerGoods.OfferedItems.Count)
			{
				if (!int.TryParse(yourQuantity.Text, out var result2))
				{
					result2 = 0;
				}
				AvailableGood availableGood2 = mFaction.PlayerGoods.OfferedItems[mYourTrade.SelectedIndex];
				int num2 = mFaction.PlayerGoods.RemoveItem(mYourTrade.SelectedIndex, mFaction.FactionGoods, result2);
				tradeButton.Enabled = CanSendMerchant();
				yourOfferLabel.Text = $"Insult Amount: {mFaction.PlayerGoods.YourOfferAmount}";
				offerReaction.Text = OfferReaction(mFaction.PlayerGoods.YourOfferAmount);
				if (num2 > 0)
				{
					mYourTrade.SelectedItem().Quantity(availableGood2.mQuantity);
					if (availableGood2.mQuantity < result2)
					{
						yourQuantity.Text = availableGood2.mQuantity.ToString();
					}
				}
				else
				{
					mYourTrade.RemoveAt(mYourTrade.SelectedIndex);
				}
				for (int i = 0; i < mStockedGoods.Count; i++)
				{
					if (mStockedGoods[i].Equals(availableGood2))
					{
						AvailableGood availableGood3 = mStockedGoods[i];
						availableGood3.mQuantity += result2;
						mYourStock.Items[i].Quantity(availableGood3.mQuantity);
						return;
					}
				}
				AvailableGood availableGood4 = new AvailableGood(availableGood2, result2);
				mStockedGoods.Add(availableGood4);
				mYourStock.AddGood(availableGood4, mFaction.FactionGoods, merchantStock: false);
			}
		};
		addYourOffer.Click += delegate
		{
			if (!TradeInProgress() && mYourStock.SelectedIndex != -1 && mYourStock.SelectedIndex < mStockedGoods.Count)
			{
				if (!int.TryParse(yourQuantity.Text, out var result))
				{
					result = 0;
				}
				AvailableGood availableGood = mStockedGoods[mYourStock.SelectedIndex];
				availableGood.mQuantity -= result;
				if (availableGood.mQuantity > 0)
				{
					mYourStock.SelectedItem().Quantity(availableGood.mQuantity);
					if (availableGood.mQuantity < result)
					{
						yourQuantity.Text = availableGood.mQuantity.ToString();
					}
				}
				else
				{
					mStockedGoods.RemoveAt(mYourStock.SelectedIndex);
					mYourStock.RemoveAt(mYourStock.SelectedIndex);
				}
				int num = mFaction.PlayerGoods.OfferNewItem(availableGood, mFaction.FactionGoods, result);
				tradeButton.Enabled = CanSendMerchant();
				if (num == -1)
				{
					mYourTrade.AddGood(new AvailableGood(availableGood, result), mFaction.FactionGoods, merchantStock: false);
				}
				else
				{
					mYourTrade.Items[num].Quantity(mFaction.PlayerGoods.OfferedItems[num].mQuantity);
				}
				yourOfferLabel.Text = $"Insult Amount: {mFaction.PlayerGoods.YourOfferAmount}";
				offerReaction.Text = OfferReaction(mFaction.PlayerGoods.YourOfferAmount);
			}
		};
		mYourStock.Resize += delegate
		{
			yourQuantity.Left = mYourStock.Left + mYourStock.Width + mYourStock.Margins.Right;
			yourQuantity.Top = (mYourStock.Height - yourQuantity.Height - 16) / 2 + mYourStock.Top;
			removeYourOffer.Left = mYourStock.Left + mYourStock.Width + mYourStock.Margins.Right;
			removeYourOffer.Top = yourQuantity.Top + yourQuantity.Height + yourQuantity.Margins.Bottom;
			addYourOffer.Left = yourQuantity.Left + yourQuantity.Width - addYourOffer.Width;
			addYourOffer.Top = removeYourOffer.Top;
			yourOfferLabel.Top = mYourStock.Top + mYourStock.Height + mYourStock.Margins.Bottom + yourOfferLabel.Margins.Top;
			offerReaction.Top = yourOfferLabel.Top + yourOfferLabel.Height + yourOfferLabel.Margins.Bottom + offerReaction.Margins.Top;
			tradeButton.Top = mYourStock.Top + mYourStock.Height + mYourStock.Margins.Bottom + tradeButton.Margins.Top;
			mMerchantBox.Top = mYourStock.Top + mYourStock.Height + mYourStock.Margins.Bottom + tradeButton.Margins.Top;
		};
		base.Resize += delegate
		{
			yourOfferLabel.Left = ClientWidth - yourOfferLabel.Margins.Right - yourOfferLabel.Width;
			offerReaction.Left = yourOfferLabel.Left;
		};
		Width = mYourTrade.Left + mYourTrade.Width + mYourTrade.Margins.Right + ClientMargins.Horizontal;
	}

	private bool CanSendMerchant()
	{
		if (mMerchantBox.ItemIndex != 0 && mMerchantBox.ItemIndex != -1)
		{
			if (mExitPosition != -Vector3.One)
			{
				return true;
			}
			Character character = mIndexToCharacter[mMerchantBox.ItemIndex - 1];
			mExitPosition = mFaction.FindRegionExitPosition(character);
			if (mExitPosition == -Vector3.One)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	private bool TradeInProgress()
	{
		return mFaction.PlayerEnvoy != null && mFaction.PlayerEnvoy.IsOffMap;
	}

	private void FilterInvalidGoods()
	{
		List<AvailableGood> offeredItems = mFaction.PlayerGoods.OfferedItems;
		int num = 0;
		while (num < offeredItems.Count)
		{
			AvailableGood availableGood = offeredItems[num];
			if (!GoblinFaction.IsInsultingItem(availableGood.ItemID))
			{
				mFaction.PlayerGoods.RemoveItem(num, mFaction.FactionGoods, availableGood.mQuantity);
			}
			else
			{
				num++;
			}
		}
	}

	private void BuildStockedGoods(MarketStallGoods marketGoods)
	{
		mStockedGoods.Clear();
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		GoblinSettings goblinSettings = GnomanEmpire.Instance.GameDefs.GoblinSettings;
		foreach (KeyValuePair<string, uint> insultAmount in goblinSettings.InsultAmounts)
		{
			string key = insultAmount.Key;
			ItemsByQuality itemsByQuality = stockManager.ItemsByQuality(key);
			if (itemsByQuality == null)
			{
				continue;
			}
			foreach (KeyValuePair<ItemQuality, ItemsByMaterial> item in itemsByQuality.Items)
			{
				foreach (KeyValuePair<string, List<Item>> item2 in item.Value.Items)
				{
					if (!GoblinFaction.IsGoblinMaterial(item2.Key))
					{
						continue;
					}
					Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
					foreach (Item item3 in item2.Value)
					{
						if (item3.Claimed)
						{
							continue;
						}
						if (item3 is BodyPartItem)
						{
							BodyPartItem bodyPartItem = item3 as BodyPartItem;
							if (mFaction.ID != bodyPartItem.CharacterHistory.FactionID)
							{
								continue;
							}
						}
						uint value = insultAmount.Value;
						if (dictionary.TryGetValue(value, out var value2))
						{
							dictionary[value] = value2 + 1;
						}
						else
						{
							dictionary[value] = 1;
						}
					}
					foreach (KeyValuePair<uint, int> item4 in dictionary)
					{
						int num = item4.Value;
						foreach (AvailableGood offeredItem in marketGoods.OfferedItems)
						{
							if (offeredItem.ItemID == key && offeredItem.MaterialID == item2.Key && offeredItem.Quality == item.Key && offeredItem.mFixedValue == item4.Key)
							{
								num = item4.Value - offeredItem.mQuantity;
								break;
							}
						}
						if (num > 0)
						{
							mStockedGoods.Add(new AvailableGood(key, item2.Key, item.Key, num, item4.Key));
						}
					}
				}
			}
		}
	}

	private void PopulateMembers()
	{
		mIndexToCharacter.Clear();
		mMerchantBox.Items.Clear();
		mMerchantBox.Items.Add("Vacant");
		int num = 0;
		Faction playerFaction = GnomanEmpire.Instance.World.AIDirector.PlayerFaction;
		IOrderedEnumerable<KeyValuePair<uint, Character>> orderedEnumerable = playerFaction.Members.OrderBy((KeyValuePair<uint, Character> kv) => kv.Key);
		foreach (KeyValuePair<uint, Character> item in orderedEnumerable)
		{
			mIndexToCharacter[num++] = item.Value;
			mMerchantBox.Items.Add(new ListItem(item.Value.NameAndTitle()));
		}
	}

	private void RepopulateMembers()
	{
		if (mMerchantBox.Items.Count == 0)
		{
			return;
		}
		int num = 1;
		Faction playerFaction = GnomanEmpire.Instance.World.AIDirector.PlayerFaction;
		IOrderedEnumerable<KeyValuePair<uint, Character>> orderedEnumerable = playerFaction.Members.OrderBy((KeyValuePair<uint, Character> kv) => kv.Key);
		foreach (KeyValuePair<uint, Character> item in orderedEnumerable)
		{
			if (item.Value.Squad == null)
			{
				mMerchantBox.Items[num++] = new ListItem(item.Value.NameAndTitle());
			}
		}
	}

	private string OfferReaction(float offerAmount)
	{
		if (offerAmount <= 0f)
		{
			return "Annoy";
		}
		if (offerAmount < 100f)
		{
			return "Anger";
		}
		return "Infuriate";
	}

	private void OnResize(object sender, ResizeEventArgs e)
	{
		int num = ClientWidth - mYourTrade.Margins.Right;
		int num2 = (num - mYourStock.Left) / 2;
		int num3 = mYourTrade.Left - (mYourStock.Left + mYourStock.Width);
		mYourStock.Width = num2 - num3 / 2;
		mYourTrade.Left = mYourStock.Left + mYourStock.Width + num3;
		mYourTrade.Width = num - mYourTrade.Left;
		int num4 = e.OldHeight - (mYourStock.Top + mYourStock.Height);
		int num5 = ClientHeight - num4;
		int num6 = num5 - mYourStock.Top;
		mYourStock.Height = num6;
		mYourTrade.Height = mYourStock.Height;
	}

	public override void OnActivate()
	{
		base.OnActivate();
		PopulateMembers();
		if (mFaction.PlayerEnvoy != null)
		{
			for (int i = 0; i < mIndexToCharacter.Count; i++)
			{
				if (mIndexToCharacter[i] == mFaction.PlayerEnvoy)
				{
					mMerchantBox.ItemIndex = i + 1;
					mMerchantBox.Enabled = !TradeInProgress();
					break;
				}
			}
		}
		else
		{
			mMerchantBox.ItemIndex = 0;
		}
	}
}
