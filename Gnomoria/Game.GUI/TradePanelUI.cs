using System;
using System.Collections.Generic;
using Game.GUI.Controls;

namespace Game.GUI;

public class TradePanelUI : LoweredPanel
{
	private List<TradeItemUI> mItems;

	private int mSelectedIndex;

	public List<TradeItemUI> Items => mItems;

	public int SelectedIndex
	{
		get
		{
			return mSelectedIndex;
		}
		set
		{
			SetSelectedIndex(value);
		}
	}

	public Game.GUI.Controls.EventHandler OnSelectionChange
	{
		get
		{
			return this.mOnSelectionChange;
		}
		set
		{
			this.mOnSelectionChange = value;
		}
	}

	private event Game.GUI.Controls.EventHandler mOnSelectionChange;

	public TradePanelUI(Manager manager)
		: base(manager)
	{
		Init();
		Height = 100;
		Width = 330;
		AutoScroll = true;
		VerticalScrollBarShow = true;
		mItems = new List<TradeItemUI>();
		mSelectedIndex = -1;
	}

	public void BuildItems(List<AvailableGood> goods, MerchantGoods tradeGoods, bool merchantStock)
	{
		foreach (AvailableGood good in goods)
		{
			AddGood(good, tradeGoods, merchantStock);
		}
	}

	public void AddGood(AvailableGood good, MerchantGoods tradeGoods, bool merchantStock)
	{
		int num = 0;
		if (mItems.Count > 0)
		{
			num = mItems[mItems.Count - 1].Top + mItems[mItems.Count - 1].Height;
		}
		TradeItemUI tradeItem = new TradeItemUI(Manager, ClientWidth, good, tradeGoods, merchantStock);
		tradeItem.Top = num;
		Add(tradeItem);
		tradeItem.Click += delegate
		{
			SelectedIndex = mItems.IndexOf(tradeItem);
		};
		mItems.Add(tradeItem);
	}

	public void RemoveAt(int index)
	{
		if (index >= 0 && index < mItems.Count)
		{
			mItems[index].Dispose();
			Remove(mItems[index]);
			mItems.RemoveAt(index);
			for (int i = index; i < mItems.Count; i++)
			{
				mItems[i].Top = i * 16;
			}
			SetSelectedIndex(Math.Min(index, mItems.Count - 1), force: true);
		}
	}

	public void RemoveAllGoods()
	{
		foreach (TradeItemUI mItem in mItems)
		{
			mItem.Dispose();
			Remove(mItem);
		}
		mItems.Clear();
		mSelectedIndex = -1;
	}

	public TradeItemUI SelectedItem()
	{
		if (mSelectedIndex <= -1 || mSelectedIndex >= mItems.Count)
		{
			return null;
		}
		return mItems[mSelectedIndex];
	}

	private void SetSelectedIndex(int index, bool force = false)
	{
		if (force || mSelectedIndex != index)
		{
			if (mSelectedIndex >= 0 && mSelectedIndex < mItems.Count)
			{
				mItems[mSelectedIndex].Unselect();
			}
			if (index < 0 || index >= mItems.Count)
			{
				index = -1;
			}
			mSelectedIndex = index;
			if (mSelectedIndex >= 0)
			{
				mItems[mSelectedIndex].Select();
			}
			if (this.mOnSelectionChange != null)
			{
				this.mOnSelectionChange(this, new Game.GUI.Controls.EventArgs());
			}
		}
	}
}
