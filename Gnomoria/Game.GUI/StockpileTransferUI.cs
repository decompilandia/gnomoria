using System;
using System.Collections.Generic;
using System.Linq;
using Game.GUI.Controls;

namespace Game.GUI;

public class StockpileTransferUI : TabbedWindowPanel
{
	private Stockpile mStockpile;

	private Dictionary<int, uint> mIndexToStockpileID;

	private ComboBox mInputBox;

	private ComboBox mOutputBox;

	private LoweredPanel mStockpilePanel;

	private List<Button> mStockpileList;

	public StockpileTransferUI(Manager manager, Stockpile stockpile)
		: base(manager)
	{
		mStockpile = stockpile;
	}

	public override void SetupPanel()
	{
		Manager manager = GnomanEmpire.Instance.GuiManager.Manager;
		int val = GnomanEmpire.Instance.Fortress.StockManager.Stockpiles.Count;
		Label label = new Label(Manager);
		label.Init();
		label.Margins = new Margins(4, 4, 4, 0);
		label.Left = label.Margins.Left;
		label.Top = label.Margins.Top;
		label.Width = 210;
		label.Text = "Pull stocked goods from:";
		Add(label);
		mInputBox = new ComboBox(Manager);
		mInputBox.Init();
		mInputBox.Left = mInputBox.Margins.Left;
		mInputBox.Top = label.Top + label.Height + label.Margins.Bottom + mInputBox.Margins.Top;
		mInputBox.ReadOnly = true;
		mInputBox.Width = 210;
		mInputBox.ToolTip.Text = "This stockpile will attempt to restock goods from the selected stockpile";
		mInputBox.MaxItems = Math.Min(Math.Max(10, val), 20);
		Add(mInputBox);
		Label label2 = new Label(Manager);
		label2.Init();
		label2.Margins = new Margins(4, 4, 4, 0);
		label2.Left = label2.Margins.Left;
		label2.Top = mInputBox.Top + mInputBox.Height + mInputBox.Margins.Bottom + label2.Margins.Top;
		label2.Width = 210;
		label2.Text = "Push stocked goods to:";
		Add(label2);
		mOutputBox = new ComboBox(Manager);
		mOutputBox.Init();
		mOutputBox.Left = mOutputBox.Margins.Left;
		mOutputBox.Top = label2.Top + label2.Height + label2.Margins.Bottom + mOutputBox.Margins.Top;
		mOutputBox.Width = 210;
		mOutputBox.ToolTip.Text = "The selected stockpile will attempt to restock goods from this stockpile";
		mOutputBox.MaxItems = Math.Min(Math.Max(10, val), 20);
		Add(mOutputBox);
		PopulateComboBoxes();
		mInputBox.ItemIndexChanged += delegate
		{
			if (mInputBox.ItemIndex <= 0 || mInputBox.ItemIndex > mIndexToStockpileID.Count)
			{
				mStockpile.InputPile = null;
			}
			else
			{
				Stockpile inputPile = GnomanEmpire.Instance.Fortress.StockManager.Stockpile(mIndexToStockpileID[mInputBox.ItemIndex]);
				mStockpile.InputPile = inputPile;
			}
		};
		mOutputBox.ItemIndexChanged += delegate
		{
			if (mOutputBox.ItemIndex <= 0 || mOutputBox.ItemIndex > mIndexToStockpileID.Count)
			{
				mStockpile.OutputPile = null;
			}
			else
			{
				Stockpile outputPile = GnomanEmpire.Instance.Fortress.StockManager.Stockpile(mIndexToStockpileID[mOutputBox.ItemIndex]);
				mStockpile.OutputPile = outputPile;
			}
		};
		Label label3 = new Label(Manager);
		label3.Init();
		label3.Margins = new Margins(4, 4, 4, 0);
		label3.Left = mInputBox.Left + mInputBox.Width + mInputBox.Margins.Right + label.Margins.Left;
		label3.Top = label.Margins.Top;
		label3.Width = 210;
		label3.Text = "Stockpiles pushing here:";
		Add(label3);
		mStockpilePanel = new LoweredPanel(Manager);
		mStockpilePanel.Init();
		mStockpilePanel.Anchor = Anchors.All;
		mStockpilePanel.Left = mInputBox.Left + mInputBox.Width + mInputBox.Margins.Right + mStockpilePanel.Margins.Left;
		mStockpilePanel.Top = label3.Top + label3.Height + label3.Margins.Bottom + mStockpilePanel.Margins.Top;
		mStockpilePanel.Width = ClientWidth - mStockpilePanel.Left - mStockpilePanel.Margins.Right;
		mStockpilePanel.Height = ClientHeight - mStockpilePanel.Top - mStockpilePanel.Margins.Bottom;
		mStockpilePanel.AutoScroll = true;
		mStockpilePanel.HorizontalScrollBarEnabled = false;
		mStockpilePanel.VerticalScrollBarShow = true;
		mStockpilePanel.ScrollTo(0, 0);
		Add(mStockpilePanel);
		mStockpileList = new List<Button>();
		RebuildStocklist();
	}

	private void RebuildStocklist()
	{
		foreach (Button mStockpile in mStockpileList)
		{
			mStockpile.Dispose();
			mStockpilePanel.Remove(mStockpile);
		}
		mStockpileList.Clear();
		int num = 0;
		foreach (Stockpile reservePile in this.mStockpile.ReservePiles)
		{
			Button stockpileButton = new Button(Manager);
			stockpileButton.Init();
			stockpileButton.Margins = new Margins(4, 1, 4, 1);
			stockpileButton.Text = reservePile.Name;
			stockpileButton.Width = mStockpilePanel.ClientWidth - stockpileButton.Margins.Horizontal;
			stockpileButton.Height = 20;
			stockpileButton.Left = stockpileButton.Margins.Left;
			stockpileButton.Anchor = Anchors.Horizontal | Anchors.Top;
			stockpileButton.Tag = reservePile;
			stockpileButton.Click += delegate
			{
				(stockpileButton.Tag as Stockpile).ShowUI();
			};
			num += stockpileButton.Margins.Top;
			stockpileButton.Top = num;
			num += stockpileButton.Height + stockpileButton.Margins.Bottom;
			mStockpilePanel.Add(stockpileButton);
			mStockpileList.Add(stockpileButton);
		}
	}

	private void PopulateComboBoxes()
	{
		mIndexToStockpileID = new Dictionary<int, uint>();
		mInputBox.Items.Add("None");
		mOutputBox.Items.Add("None");
		if (mStockpile.InputPile == null)
		{
			mInputBox.ItemIndex = 0;
		}
		if (mStockpile.OutputPile == null)
		{
			mOutputBox.ItemIndex = 0;
		}
		Dictionary<uint, Stockpile> stockpiles = GnomanEmpire.Instance.Fortress.StockManager.Stockpiles;
		IOrderedEnumerable<KeyValuePair<uint, Stockpile>> orderedEnumerable = stockpiles.OrderBy((KeyValuePair<uint, Stockpile> stockPile) => stockPile.Value.Name);
		foreach (KeyValuePair<uint, Stockpile> item in orderedEnumerable)
		{
			if (item.Value != mStockpile)
			{
				mIndexToStockpileID.Add(mInputBox.Items.Count, item.Value.ID);
				mInputBox.Items.Add(item.Value.Name);
				mOutputBox.Items.Add(item.Value.Name);
				if (mStockpile.InputPile == item.Value)
				{
					mInputBox.ItemIndex = mInputBox.Items.Count - 1;
				}
				if (mStockpile.OutputPile == item.Value)
				{
					mOutputBox.ItemIndex = mInputBox.Items.Count - 1;
				}
			}
		}
	}

	public override void OnActivate()
	{
		base.OnActivate();
		RebuildStocklist();
	}
}
