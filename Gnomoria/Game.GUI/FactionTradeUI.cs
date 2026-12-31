using System;
using System.Collections.Generic;
using System.Linq;
using Game.GUI.Controls;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class FactionTradeUI : TabbedWindowPanel
{
	private List<AvailableGood> mStockedGoods;

	private Dictionary<int, Character> mIndexToCharacter;

	private TradePanelUI mMerchantStock;

	private TradePanelUI mMerchantTrade;

	private TradePanelUI mYourStock;

	private TradePanelUI mYourTrade;

	private ComboBox mMerchantBox;

	private Faction mFaction;

	private Vector3 mExitPosition;

	public FactionTradeUI(Manager manager, Faction faction)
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
		label.Width = 300;
		label.Text = $"{mFaction.Name}'s Stock";
		Add(label);
		mMerchantStock = new TradePanelUI(Manager);
		mMerchantStock.Top = label.Top + label.Height + label.Margins.Bottom;
		mMerchantStock.Left = label.Left;
		mMerchantStock.BuildItems(mFaction.FactionGoods.AvailableGoods, mFaction.FactionGoods, merchantStock: true);
		Add(mMerchantStock);
		Label merchantOfferLabel = new Label(Manager);
		merchantOfferLabel.Init();
		merchantOfferLabel.Top = mMerchantStock.Top + mMerchantStock.Height + mMerchantStock.Margins.Bottom + merchantOfferLabel.Margins.Top;
		merchantOfferLabel.Left = mMerchantStock.Left + mMerchantStock.Width + mMerchantStock.Margins.Right + merchantOfferLabel.Margins.Left + 50;
		merchantOfferLabel.Width = 320;
		merchantOfferLabel.Alignment = Alignment.TopRight;
		merchantOfferLabel.Text = $"Their Offer: {mFaction.FactionGoods.OfferAmount}";
		Add(merchantOfferLabel);
		mMerchantTrade = new TradePanelUI(Manager);
		mMerchantTrade.Top = mMerchantStock.Top;
		mMerchantTrade.Left = merchantOfferLabel.Left;
		mMerchantTrade.BuildItems(mFaction.FactionGoods.OfferedGoods, mFaction.FactionGoods, merchantStock: true);
		Add(mMerchantTrade);
		TextBox merchantQuantity = new TextBox(Manager);
		merchantQuantity.Init();
		merchantQuantity.Width = 50;
		merchantQuantity.Left = mMerchantStock.Left + mMerchantStock.Width + mMerchantStock.Margins.Right;
		merchantQuantity.Top = (mMerchantStock.Height - merchantQuantity.Height - 16) / 2 + mMerchantStock.Top;
		merchantQuantity.TextChanged += delegate
		{
			AvailableGood availableGood10 = null;
			if (mMerchantStock.SelectedIndex != -1)
			{
				availableGood10 = mFaction.FactionGoods.AvailableGoods[mMerchantStock.SelectedIndex];
			}
			else
			{
				if (mMerchantTrade.SelectedIndex == -1)
				{
					merchantQuantity.Text = "";
					return;
				}
				availableGood10 = mFaction.FactionGoods.OfferedGoods[mMerchantTrade.SelectedIndex];
			}
			if (int.TryParse(merchantQuantity.Text, out var result6))
			{
				if (result6 < 0)
				{
					merchantQuantity.Text = "0";
				}
				else if (result6 > availableGood10.mQuantity)
				{
					merchantQuantity.Text = availableGood10.mQuantity.ToString();
				}
			}
			else if (merchantQuantity.Text != "")
			{
				merchantQuantity.Text = availableGood10.mQuantity.ToString();
			}
		};
		Add(merchantQuantity);
		TradePanelUI tradePanelUI = mMerchantStock;
		tradePanelUI.OnSelectionChange = (Game.GUI.Controls.EventHandler)Delegate.Combine(tradePanelUI.OnSelectionChange, (Game.GUI.Controls.EventHandler)delegate
		{
			if (mMerchantStock.SelectedIndex != -1)
			{
				mMerchantTrade.SelectedIndex = -1;
				merchantQuantity.Text = mFaction.FactionGoods.AvailableGoods[mMerchantStock.SelectedIndex].mQuantity.ToString();
			}
		});
		TradePanelUI tradePanelUI2 = mMerchantTrade;
		tradePanelUI2.OnSelectionChange = (Game.GUI.Controls.EventHandler)Delegate.Combine(tradePanelUI2.OnSelectionChange, (Game.GUI.Controls.EventHandler)delegate
		{
			if (mMerchantTrade.SelectedIndex != -1)
			{
				mMerchantStock.SelectedIndex = -1;
				merchantQuantity.Text = mFaction.FactionGoods.OfferedGoods[mMerchantTrade.SelectedIndex].mQuantity.ToString();
			}
		});
		Button removeMerchantOffer = new Button(Manager);
		removeMerchantOffer.Init();
		removeMerchantOffer.Glyph = new Glyph(Manager.Skin.Images["Shared.ArrowLeft"].Resource);
		removeMerchantOffer.Glyph.SizeMode = SizeMode.Centered;
		removeMerchantOffer.Height = 16;
		removeMerchantOffer.Width = 16;
		removeMerchantOffer.Left = mMerchantStock.Left + mMerchantStock.Width + mMerchantStock.Margins.Right;
		removeMerchantOffer.Top = merchantQuantity.Top + merchantQuantity.Height + merchantQuantity.Margins.Bottom;
		Add(removeMerchantOffer);
		Button addMerchantOffer = new Button(Manager);
		addMerchantOffer.Init();
		addMerchantOffer.Glyph = new Glyph(Manager.Skin.Images["Shared.ArrowRight"].Resource);
		addMerchantOffer.Glyph.SizeMode = SizeMode.Centered;
		addMerchantOffer.Height = 16;
		addMerchantOffer.Width = 16;
		addMerchantOffer.Left = merchantQuantity.Left + merchantQuantity.Width - addMerchantOffer.Width;
		addMerchantOffer.Top = removeMerchantOffer.Top;
		Add(addMerchantOffer);
		Label yourLabel = new Label(Manager);
		yourLabel.Init();
		yourLabel.Top = mMerchantTrade.Top + mMerchantTrade.Height + mMerchantTrade.Margins.Bottom + yourLabel.Margins.Top;
		yourLabel.Left = yourLabel.Margins.Left;
		yourLabel.Width = 200;
		yourLabel.Text = "Your Stock";
		Add(yourLabel);
		BuildStockedGoods(mFaction.PlayerGoods);
		mYourStock = new TradePanelUI(Manager);
		mYourStock.Top = yourLabel.Top + yourLabel.Height + yourLabel.Margins.Bottom;
		mYourStock.Left = yourLabel.Left;
		mYourStock.BuildItems(mStockedGoods, mFaction.FactionGoods, merchantStock: false);
		Add(mYourStock);
		if (mFaction.PlayerEnvoy != null)
		{
			List<Item> claimedItems = null;
			if (mFaction.PlayerEnvoy.Job is ForeignTradeJob)
			{
				claimedItems = mFaction.PlayerEnvoy.Job.ClaimedComponents;
			}
			if (!mFaction.PlayerEnvoy.IsOffMap)
			{
				mFaction.PlayerGoods.CheckOfferedItems(mFaction.PlayerEnvoy.Position, mFaction.FactionGoods, claimedItems);
			}
		}
		else if (mFaction.Ambassador != null)
		{
			mFaction.PlayerGoods.CheckOfferedItems(mFaction.Ambassador.Position, mFaction.FactionGoods);
		}
		Label yourOfferLabel = new Label(Manager);
		yourOfferLabel.Init();
		yourOfferLabel.Top = mYourStock.Top + mYourStock.Height + mYourStock.Margins.Bottom + yourOfferLabel.Margins.Top;
		yourOfferLabel.Left = mYourStock.Left + mYourStock.Width + mYourStock.Margins.Right + yourOfferLabel.Margins.Left + 50;
		yourOfferLabel.Width = 320;
		yourOfferLabel.Alignment = Alignment.TopRight;
		yourOfferLabel.Text = $"Your Offer: {mFaction.PlayerGoods.YourOfferAmount}";
		Add(yourOfferLabel);
		mYourTrade = new TradePanelUI(Manager);
		mYourTrade.Top = mYourStock.Top;
		mYourTrade.Left = yourOfferLabel.Left;
		mYourTrade.BuildItems(mFaction.PlayerGoods.OfferedItems, mFaction.FactionGoods, merchantStock: false);
		Add(mYourTrade);
		TextBox yourQuantity = new TextBox(Manager);
		yourQuantity.Init();
		yourQuantity.Width = 50;
		yourQuantity.Left = mYourStock.Left + mYourStock.Width + mYourStock.Margins.Right;
		yourQuantity.Top = (mYourStock.Height - yourQuantity.Height - 16) / 2 + mYourStock.Top;
		yourQuantity.TextChanged += delegate
		{
			AvailableGood availableGood9 = null;
			if (mYourStock.SelectedIndex != -1)
			{
				availableGood9 = mStockedGoods[mYourStock.SelectedIndex];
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
				availableGood9 = mFaction.PlayerGoods.OfferedItems[mYourTrade.SelectedIndex];
			}
			if (int.TryParse(yourQuantity.Text, out var result5))
			{
				if (result5 < 0)
				{
					yourQuantity.Text = "0";
				}
				else if (result5 > availableGood9.mQuantity)
				{
					yourQuantity.Text = availableGood9.mQuantity.ToString();
				}
			}
			else if (yourQuantity.Text != "")
			{
				yourQuantity.Text = availableGood9.mQuantity.ToString();
			}
		};
		Add(yourQuantity);
		TradePanelUI tradePanelUI3 = mYourStock;
		tradePanelUI3.OnSelectionChange = (Game.GUI.Controls.EventHandler)Delegate.Combine(tradePanelUI3.OnSelectionChange, (Game.GUI.Controls.EventHandler)delegate
		{
			if (mYourStock.SelectedIndex != -1)
			{
				mYourTrade.SelectedIndex = -1;
				yourQuantity.Text = mStockedGoods[mYourStock.SelectedIndex].mQuantity.ToString();
			}
		});
		TradePanelUI tradePanelUI4 = mYourTrade;
		tradePanelUI4.OnSelectionChange = (Game.GUI.Controls.EventHandler)Delegate.Combine(tradePanelUI4.OnSelectionChange, (Game.GUI.Controls.EventHandler)delegate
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
					mMerchantTrade.RemoveAllGoods();
					mYourTrade.RemoveAllGoods();
					mYourStock.RemoveAllGoods();
					BuildStockedGoods(mFaction.PlayerGoods);
					mYourStock.BuildItems(mStockedGoods, mFaction.FactionGoods, merchantStock: false);
					merchantOfferLabel.Text = $"Their Offer: {mFaction.FactionGoods.OfferAmount}";
					yourOfferLabel.Text = $"Your Offer: {mFaction.PlayerGoods.YourOfferAmount}";
					tradeButton.Text = "Send";
					tradeButton.Enabled = false;
					removeMerchantOffer.Enabled = true;
					addMerchantOffer.Enabled = true;
					removeYourOffer.Enabled = true;
					addYourOffer.Enabled = true;
				}
				else
				{
					Character character = mIndexToCharacter[mMerchantBox.ItemIndex - 1];
					ForeignTradeJob foreignTradeJob = new ForeignTradeJob(mExitPosition, new ForeignTradeJobData(mFaction.ID));
					StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
					foreach (AvailableGood offeredItem in mFaction.PlayerGoods.OfferedItems)
					{
						ItemsByQuality itemsByQuality = stockManager.ItemsByQuality(offeredItem.ItemID);
						Dictionary<string, List<Item>> items = itemsByQuality.ItemsOfQuality(offeredItem.Quality, atLeastQuality: false).Items;
						int num5 = 0;
						for (int j = 0; j < offeredItem.mQuantity; j++)
						{
							Item item = items[offeredItem.MaterialID][num5];
							int claimGuard = 0;
							while (item.Claimed && num5 + 1 < items[offeredItem.MaterialID].Count)
							{
								if (++claimGuard > 100000)
								{
									FreezeWatchdog.BoundHit("FactionTradeUI", claimGuard, "item=" + offeredItem.ItemID);
									break;
								}
								item = items[offeredItem.MaterialID][++num5];
							}
							if (item is StorageContainer)
							{
								(item as StorageContainer).DropAllItems();
							}
							item.Claim(character);
							foreignTradeJob.ClaimedComponents.Add(item);
						}
					}
					character.TakeJob(foreignTradeJob);
					mFaction.PlayerEnvoy = character;
					tradeButton.Text = "Cancel";
					removeMerchantOffer.Enabled = false;
					addMerchantOffer.Enabled = false;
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
				removeMerchantOffer.Enabled = mFaction.PlayerEnvoy == null;
				addMerchantOffer.Enabled = mFaction.PlayerEnvoy == null;
				removeYourOffer.Enabled = mFaction.PlayerEnvoy == null;
				addYourOffer.Enabled = mFaction.PlayerEnvoy == null;
			}
		};
		removeMerchantOffer.Click += delegate
		{
			if (!TradeInProgress() && mMerchantTrade.SelectedIndex != -1 && mMerchantTrade.SelectedIndex < mFaction.FactionGoods.OfferedGoods.Count)
			{
				AvailableGood availableGood7 = mFaction.FactionGoods.OfferedGoods[mMerchantTrade.SelectedIndex];
				if (!int.TryParse(merchantQuantity.Text, out var result4))
				{
					result4 = 0;
				}
				int num4 = mFaction.FactionGoods.RetractGood(mMerchantTrade.SelectedIndex, result4);
				tradeButton.Enabled = CanSendMerchant();
				if (availableGood7.mQuantity > 0)
				{
					mMerchantTrade.SelectedItem().Quantity(availableGood7.mQuantity);
					if (availableGood7.mQuantity < result4)
					{
						merchantQuantity.Text = availableGood7.mQuantity.ToString();
					}
				}
				else
				{
					mMerchantTrade.RemoveAt(mMerchantTrade.SelectedIndex);
				}
				if (num4 >= 0)
				{
					AvailableGood availableGood8 = mFaction.FactionGoods.AvailableGoods[num4];
					mMerchantStock.Items[num4].Quantity(availableGood8.mQuantity);
				}
				else
				{
					mMerchantStock.AddGood(new AvailableGood(availableGood7, result4), mFaction.FactionGoods, merchantStock: true);
				}
				merchantOfferLabel.Text = $"Their Offer: {mFaction.FactionGoods.OfferAmount}";
			}
		};
		addMerchantOffer.Click += delegate
		{
			if (!TradeInProgress() && mMerchantStock.SelectedIndex != -1 && mMerchantStock.SelectedIndex < mFaction.FactionGoods.AvailableGoods.Count)
			{
				AvailableGood availableGood5 = mFaction.FactionGoods.AvailableGoods[mMerchantStock.SelectedIndex];
				if (!int.TryParse(merchantQuantity.Text, out var result3))
				{
					result3 = 0;
				}
				int num3 = mFaction.FactionGoods.OfferGood(mMerchantStock.SelectedIndex, result3);
				tradeButton.Enabled = CanSendMerchant();
				if (availableGood5.mQuantity > 0)
				{
					mMerchantStock.SelectedItem().Quantity(availableGood5.mQuantity);
					if (availableGood5.mQuantity < result3)
					{
						merchantQuantity.Text = availableGood5.mQuantity.ToString();
					}
				}
				else
				{
					mMerchantStock.RemoveAt(mMerchantStock.SelectedIndex);
				}
				if (num3 >= 0)
				{
					AvailableGood availableGood6 = mFaction.FactionGoods.OfferedGoods[num3];
					mMerchantTrade.Items[num3].Quantity(availableGood6.mQuantity);
				}
				else
				{
					mMerchantTrade.AddGood(new AvailableGood(availableGood5, result3), mFaction.FactionGoods, merchantStock: true);
				}
				merchantOfferLabel.Text = $"Their Offer: {mFaction.FactionGoods.OfferAmount}";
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
				yourOfferLabel.Text = $"Your Offer: {mFaction.PlayerGoods.YourOfferAmount}";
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
				yourOfferLabel.Text = $"Your Offer: {mFaction.PlayerGoods.YourOfferAmount}";
			}
		};
		mMerchantStock.Resize += delegate
		{
			merchantQuantity.Left = mMerchantStock.Left + mMerchantStock.Width + mMerchantStock.Margins.Right;
			merchantQuantity.Top = (mMerchantStock.Height - merchantQuantity.Height - 16) / 2 + mMerchantStock.Top;
			removeMerchantOffer.Left = mMerchantStock.Left + mMerchantStock.Width + mMerchantStock.Margins.Right;
			removeMerchantOffer.Top = merchantQuantity.Top + merchantQuantity.Height + merchantQuantity.Margins.Bottom;
			addMerchantOffer.Left = merchantQuantity.Left + merchantQuantity.Width - addMerchantOffer.Width;
			addMerchantOffer.Top = removeMerchantOffer.Top;
			yourLabel.Top = mMerchantStock.Top + mMerchantStock.Height + mMerchantStock.Margins.Bottom + yourLabel.Margins.Top;
			merchantOfferLabel.Top = mMerchantStock.Top + mMerchantStock.Height + mMerchantStock.Margins.Bottom + merchantOfferLabel.Margins.Top;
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
			tradeButton.Top = mYourStock.Top + mYourStock.Height + mYourStock.Margins.Bottom + tradeButton.Margins.Top;
			mMerchantBox.Top = mYourStock.Top + mYourStock.Height + mYourStock.Margins.Bottom + tradeButton.Margins.Top;
		};
		Width = mYourTrade.Left + mYourTrade.Width + mYourTrade.Margins.Right + ClientMargins.Horizontal;
		base.Resize += delegate
		{
			merchantOfferLabel.Left = ClientWidth - merchantOfferLabel.Margins.Right - merchantOfferLabel.Width;
			yourOfferLabel.Left = ClientWidth - yourOfferLabel.Margins.Right - yourOfferLabel.Width;
		};
	}

	private bool CanSendMerchant()
	{
		if (mFaction.CanSendMerchant() && mMerchantBox.ItemIndex != 0 && mMerchantBox.ItemIndex != -1)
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

	private void BuildStockedGoods(MarketStallGoods marketGoods)
	{
		mStockedGoods.Clear();
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		ItemSettings itemSettings = gameDefs.ItemSettings;
		foreach (KeyValuePair<string, ItemDef> itemDef in gameDefs.ItemDefs)
		{
			string key = itemDef.Key;
			if (itemSettings.IsResourcePile(key) || itemSettings.CorpseItemID == key || itemSettings.LimbItemID == key)
			{
				continue;
			}
			ItemsByQuality itemsByQuality = stockManager.ItemsByQuality(key);
			if (itemsByQuality == null)
			{
				continue;
			}
			foreach (KeyValuePair<ItemQuality, ItemsByMaterial> item in itemsByQuality.Items)
			{
				foreach (KeyValuePair<string, List<Item>> item2 in item.Value.Items)
				{
					Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
					foreach (Item item3 in item2.Value)
					{
						if (!item3.Claimed)
						{
							uint key2 = item3.Value();
							if (dictionary.TryGetValue(key2, out var value))
							{
								dictionary[key2] = value + 1;
							}
							else
							{
								dictionary[key2] = 1;
							}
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

	private void OnResize(object sender, ResizeEventArgs e)
	{
		int num = ClientWidth - mMerchantTrade.Margins.Right;
		int num2 = (num - mMerchantStock.Left) / 2;
		int num3 = mMerchantTrade.Left - (mMerchantStock.Left + mMerchantStock.Width);
		mMerchantStock.Width = num2 - num3 / 2;
		mYourStock.Width = mMerchantStock.Width;
		mMerchantTrade.Left = mMerchantStock.Left + mMerchantStock.Width + num3;
		mMerchantTrade.Width = num - mMerchantTrade.Left;
		mYourTrade.Left = mMerchantTrade.Left;
		mYourTrade.Width = mMerchantTrade.Width;
		int num4 = e.OldHeight - (mYourStock.Top + mYourStock.Height);
		int num5 = ClientHeight - num4;
		int num6 = (num5 - mMerchantStock.Top) / 2;
		int num7 = mYourStock.Top - (mMerchantStock.Top + mMerchantStock.Height);
		mMerchantStock.Height = num6 - num7 / 2;
		mMerchantTrade.Height = mMerchantStock.Height;
		mYourStock.Top = mMerchantStock.Top + mMerchantStock.Height + num7;
		mYourStock.Height = num5 - mYourStock.Top;
		mYourTrade.Top = mYourStock.Top;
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
