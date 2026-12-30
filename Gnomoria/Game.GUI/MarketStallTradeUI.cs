using System;
using System.Collections.Generic;
using Game.GUI.Controls;
using GameLibrary;

namespace Game.GUI;

public class MarketStallTradeUI : WorkshopCraftUI
{
	private List<AvailableGood> mStockedGoods;

	private TradePanelUI mMerchantStock;

	private TradePanelUI mMerchantTrade;

	private TradePanelUI mYourStock;

	private TradePanelUI mYourTrade;

	public MarketStallTradeUI(Manager manager, MarketStall shop)
		: base(manager, shop)
	{
	}

	public override void SetupPanel()
	{
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(mWorkshop.WorkshopID);
		MarketStall marketStall = mWorkshop as MarketStall;
		if (!marketStall.HasMerchant)
		{
			Label label = new Label(Manager);
			label.Init();
			label.Top = label.Margins.Top;
			label.Left = label.Margins.Left;
			label.Width = 200;
			label.Text = "Market Stall is vacant.";
			Add(label);
			return;
		}
		base.Resize += OnResize;
		mStockedGoods = new List<AvailableGood>();
		Merchant merchant = marketStall.Merchant;
		Label label2 = new Label(Manager);
		label2.Init();
		label2.Top = label2.Margins.Top;
		label2.Left = label2.Margins.Left;
		label2.Width = 200;
		label2.Text = $"{merchant.Name()}'s Stock";
		Add(label2);
		mMerchantStock = new TradePanelUI(Manager);
		mMerchantStock.Top = label2.Top + label2.Height + label2.Margins.Bottom;
		mMerchantStock.Left = label2.Left;
		mMerchantStock.BuildItems(merchant.AvailableGoods, merchant.TradeGoods, merchantStock: true);
		Add(mMerchantStock);
		Label merchantOfferLabel = new Label(Manager);
		merchantOfferLabel.Init();
		merchantOfferLabel.Top = mMerchantStock.Top + mMerchantStock.Height + mMerchantStock.Margins.Bottom + merchantOfferLabel.Margins.Top;
		merchantOfferLabel.Left = mMerchantStock.Left + mMerchantStock.Width + mMerchantStock.Margins.Right + merchantOfferLabel.Margins.Left + 50;
		merchantOfferLabel.Width = 320;
		merchantOfferLabel.Alignment = Alignment.TopRight;
		merchantOfferLabel.Text = $"{merchant.Name()}'s Offer: {merchant.OfferAmount}";
		Add(merchantOfferLabel);
		mMerchantTrade = new TradePanelUI(Manager);
		mMerchantTrade.Top = mMerchantStock.Top;
		mMerchantTrade.Left = merchantOfferLabel.Left;
		mMerchantTrade.BuildItems(merchant.OfferedGoods, merchant.TradeGoods, merchantStock: true);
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
				availableGood10 = merchant.AvailableGoods[mMerchantStock.SelectedIndex];
			}
			else
			{
				if (mMerchantTrade.SelectedIndex == -1)
				{
					if (merchantQuantity.Text != "")
					{
						merchantQuantity.Text = "";
					}
					return;
				}
				availableGood10 = merchant.OfferedGoods[mMerchantTrade.SelectedIndex];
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
				merchantQuantity.Text = merchant.AvailableGoods[mMerchantStock.SelectedIndex].mQuantity.ToString();
			}
		});
		TradePanelUI tradePanelUI2 = mMerchantTrade;
		tradePanelUI2.OnSelectionChange = (Game.GUI.Controls.EventHandler)Delegate.Combine(tradePanelUI2.OnSelectionChange, (Game.GUI.Controls.EventHandler)delegate
		{
			if (mMerchantTrade.SelectedIndex != -1)
			{
				mMerchantStock.SelectedIndex = -1;
				merchantQuantity.Text = merchant.OfferedGoods[mMerchantTrade.SelectedIndex].mQuantity.ToString();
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
		BuildStockedGoods(marketStall);
		mYourStock = new TradePanelUI(Manager);
		mYourStock.Top = yourLabel.Top + yourLabel.Height + yourLabel.Margins.Bottom;
		mYourStock.Left = yourLabel.Left;
		mYourStock.BuildItems(mStockedGoods, merchant.TradeGoods, merchantStock: false);
		Add(mYourStock);
		marketStall.CheckOfferedItems();
		Label yourOfferLabel = new Label(Manager);
		yourOfferLabel.Init();
		yourOfferLabel.Top = mYourStock.Top + mYourStock.Height + mYourStock.Margins.Bottom + yourOfferLabel.Margins.Top;
		yourOfferLabel.Left = mYourStock.Left + mYourStock.Width + mYourStock.Margins.Right + yourOfferLabel.Margins.Left + 50;
		yourOfferLabel.Width = 320;
		yourOfferLabel.Alignment = Alignment.TopRight;
		yourOfferLabel.Text = $"Your Offer: {marketStall.YourOfferAmount}";
		Add(yourOfferLabel);
		mYourTrade = new TradePanelUI(Manager);
		mYourTrade.Top = mYourStock.Top;
		mYourTrade.Left = yourOfferLabel.Left;
		mYourTrade.BuildItems(marketStall.OfferedItems, merchant.TradeGoods, merchantStock: false);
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
				availableGood9 = marketStall.OfferedItems[mYourTrade.SelectedIndex];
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
				yourQuantity.Text = marketStall.OfferedItems[mYourTrade.SelectedIndex].mQuantity.ToString();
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
		tradeButton.Top = mYourTrade.Top + mYourTrade.Height + mYourTrade.Margins.Bottom + tradeButton.Margins.Top;
		tradeButton.Left = mYourTrade.Left + mYourTrade.Width - tradeButton.Width;
		if (marketStall.Trading)
		{
			tradeButton.Text = "Trading";
			tradeButton.Enabled = false;
		}
		else
		{
			tradeButton.Text = "Trade";
			tradeButton.Enabled = marketStall.CanTrade();
		}
		tradeButton.Click += delegate
		{
			bool flag = marketStall.CanTrade();
			marketStall.Trade();
			if (flag)
			{
				mMerchantTrade.RemoveAllGoods();
				mYourTrade.RemoveAllGoods();
				mYourStock.RemoveAllGoods();
				BuildStockedGoods(marketStall);
				mYourStock.BuildItems(mStockedGoods, merchant.TradeGoods, merchantStock: false);
				merchantOfferLabel.Text = $"{merchant.Name()}'s Offer: {merchant.OfferAmount}";
				yourOfferLabel.Text = $"Your Offer: {marketStall.YourOfferAmount}";
			}
		};
		Add(tradeButton);
		removeMerchantOffer.Click += delegate
		{
			if (!marketStall.Trading && mMerchantTrade.SelectedIndex != -1 && mMerchantTrade.SelectedIndex < merchant.OfferedGoods.Count)
			{
				AvailableGood availableGood7 = merchant.OfferedGoods[mMerchantTrade.SelectedIndex];
				if (!int.TryParse(merchantQuantity.Text, out var result4))
				{
					result4 = 0;
				}
				int num4 = merchant.RetractGood(mMerchantTrade.SelectedIndex, result4);
				tradeButton.Enabled = marketStall.CanTrade();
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
					AvailableGood availableGood8 = merchant.AvailableGoods[num4];
					mMerchantStock.Items[num4].Quantity(availableGood8.mQuantity);
				}
				else
				{
					mMerchantStock.AddGood(new AvailableGood(availableGood7, result4), merchant.TradeGoods, merchantStock: true);
				}
				merchantOfferLabel.Text = $"{merchant.Name()}'s Offer: {merchant.OfferAmount}";
			}
		};
		addMerchantOffer.Click += delegate
		{
			if (!marketStall.Trading && mMerchantStock.SelectedIndex != -1 && mMerchantStock.SelectedIndex < merchant.AvailableGoods.Count)
			{
				AvailableGood availableGood5 = merchant.AvailableGoods[mMerchantStock.SelectedIndex];
				if (!int.TryParse(merchantQuantity.Text, out var result3))
				{
					result3 = 0;
				}
				int num3 = merchant.OfferGood(mMerchantStock.SelectedIndex, result3);
				tradeButton.Enabled = marketStall.CanTrade();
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
					AvailableGood availableGood6 = merchant.OfferedGoods[num3];
					mMerchantTrade.Items[num3].Quantity(availableGood6.mQuantity);
				}
				else
				{
					mMerchantTrade.AddGood(new AvailableGood(availableGood5, result3), merchant.TradeGoods, merchantStock: true);
				}
				merchantOfferLabel.Text = $"{merchant.Name()}'s Offer: {merchant.OfferAmount}";
			}
		};
		removeYourOffer.Click += delegate
		{
			if (!marketStall.Trading && mYourTrade.SelectedIndex != -1 && mYourTrade.SelectedIndex < marketStall.OfferedItems.Count)
			{
				if (!int.TryParse(yourQuantity.Text, out var result2))
				{
					result2 = 0;
				}
				AvailableGood availableGood2 = marketStall.OfferedItems[mYourTrade.SelectedIndex];
				int num2 = marketStall.RemoveItem(mYourTrade.SelectedIndex, result2);
				tradeButton.Enabled = marketStall.CanTrade();
				yourOfferLabel.Text = $"Your Offer: {marketStall.YourOfferAmount}";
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
				mYourStock.AddGood(availableGood4, merchant.TradeGoods, merchantStock: false);
			}
		};
		addYourOffer.Click += delegate
		{
			if (!marketStall.Trading && mYourStock.SelectedIndex != -1 && mYourStock.SelectedIndex < mStockedGoods.Count)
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
				int num = marketStall.OfferNewItem(availableGood, result);
				tradeButton.Enabled = marketStall.CanTrade();
				if (num == -1)
				{
					mYourTrade.AddGood(new AvailableGood(availableGood, result), merchant.TradeGoods, merchantStock: false);
				}
				else
				{
					mYourTrade.Items[num].Quantity(marketStall.OfferedItems[num].mQuantity);
				}
				yourOfferLabel.Text = $"Your Offer: {marketStall.YourOfferAmount}";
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
		};
		Width = mYourTrade.Left + mYourTrade.Width + mYourTrade.Margins.Right + ClientMargins.Horizontal;
		tradeButton.Left = (Width - tradeButton.Width - ClientMargins.Horizontal) / 2;
		base.Resize += delegate
		{
			tradeButton.Left = (Width - tradeButton.Width - ClientMargins.Horizontal) / 2;
			merchantOfferLabel.Left = ClientWidth - merchantOfferLabel.Margins.Right - merchantOfferLabel.Width;
			yourOfferLabel.Left = ClientWidth - yourOfferLabel.Margins.Right - yourOfferLabel.Width;
		};
	}

	private void BuildStockedGoods(MarketStall marketStall)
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
						foreach (AvailableGood offeredItem in marketStall.OfferedItems)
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
}
