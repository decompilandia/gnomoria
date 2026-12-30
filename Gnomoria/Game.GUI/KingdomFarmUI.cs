using System.Collections.Generic;
using Game.GUI.Controls;

namespace Game.GUI;

public class KingdomFarmUI : TabbedWindowPanel
{
	private List<string> mIndexToSeedMap;

	private List<Button> mFarmList;

	private ComboBox mFarmBox;

	public KingdomFarmUI(Manager manager)
		: base(manager)
	{
	}

	public override void SetupPanel()
	{
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		Map map = GnomanEmpire.Instance.Map;
		mFarmList = null;
		int totalTotal = 0;
		int tilledTotal = 0;
		int plantedTotal = 0;
		int readyToHarvestTotal = 0;
		List<Farm> farms = fortress.FarmManager.Farms;
		SortedDictionary<string, List<Farm>> farmTypes = new SortedDictionary<string, List<Farm>>();
		mIndexToSeedMap = new List<string>();
		string TOTAL_FARMS = "TOTAL_FARMS";
		mIndexToSeedMap.Add(TOTAL_FARMS);
		foreach (Farm item in farms)
		{
			if (farmTypes.TryGetValue(item.SeedMaterialID, out var value))
			{
				value.Add(item);
				continue;
			}
			value = new List<Farm>();
			value.Add(item);
			farmTypes[item.SeedMaterialID] = value;
			mIndexToSeedMap.Add(item.SeedMaterialID);
		}
		mFarmBox = new ComboBox(Manager);
		mFarmBox.Init();
		mFarmBox.Margins = new Margins(4, 4, 4, 0);
		mFarmBox.Top = mFarmBox.Margins.Top;
		mFarmBox.Left = mFarmBox.Margins.Left;
		mFarmBox.Width = 300;
		Add(mFarmBox);
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		foreach (string item2 in mIndexToSeedMap)
		{
			if (item2 == TOTAL_FARMS)
			{
				mFarmBox.Items.Add($"Total ({farms.Count})");
			}
			else if (item2 == "MATERIALID_NONE")
			{
				mFarmBox.Items.Add($"open ({farmTypes[item2].Count})");
			}
			else
			{
				mFarmBox.Items.Add($"{gameDefs.MaterialDef(item2).Name} ({farmTypes[item2].Count})");
			}
		}
		LoweredPanel loweredPanel = new LoweredPanel(Manager);
		loweredPanel.Init();
		loweredPanel.Anchor = Anchors.Vertical | Anchors.Left;
		loweredPanel.Top = mFarmBox.Top + mFarmBox.Height + mFarmBox.Margins.Bottom + loweredPanel.Margins.Top;
		loweredPanel.Left = loweredPanel.Margins.Left;
		loweredPanel.Width = 300;
		loweredPanel.Height = ClientHeight - loweredPanel.Top - loweredPanel.Margins.Bottom;
		loweredPanel.Passive = true;
		loweredPanel.CanFocus = false;
		Add(loweredPanel);
		Label tilledLabel = new Label(Manager);
		tilledLabel.Init();
		tilledLabel.Margins = new Margins(4, 0, 4, 0);
		tilledLabel.Text = $"Tilled Plots: {tilledTotal}/{totalTotal}";
		tilledLabel.Left = tilledLabel.Margins.Left;
		tilledLabel.Top = tilledLabel.Margins.Top;
		tilledLabel.Width = loweredPanel.ClientWidth - tilledLabel.Margins.Horizontal;
		loweredPanel.Add(tilledLabel);
		Label plantedLabel = new Label(Manager);
		plantedLabel.Init();
		plantedLabel.Margins = new Margins(4, 0, 4, 0);
		plantedLabel.Text = "Seeds Planted: " + plantedTotal;
		plantedLabel.Left = tilledLabel.Margins.Left;
		plantedLabel.Top = tilledLabel.Top + tilledLabel.Height + tilledLabel.Margins.Bottom + plantedLabel.Margins.Top;
		plantedLabel.Width = loweredPanel.ClientWidth - plantedLabel.Margins.Horizontal;
		loweredPanel.Add(plantedLabel);
		Label harvestLabel = new Label(Manager);
		harvestLabel.Init();
		harvestLabel.Margins = new Margins(4, 0, 4, 0);
		harvestLabel.Text = "Crops Ready: " + readyToHarvestTotal;
		harvestLabel.Left = tilledLabel.Margins.Left;
		harvestLabel.Top = plantedLabel.Top + plantedLabel.Height + plantedLabel.Margins.Bottom + harvestLabel.Margins.Top;
		harvestLabel.Width = loweredPanel.ClientWidth - harvestLabel.Margins.Horizontal;
		loweredPanel.Add(harvestLabel);
		LoweredPanel farmsPanel = new LoweredPanel(Manager);
		farmsPanel.Init();
		farmsPanel.Anchor = Anchors.All;
		farmsPanel.Top = mFarmBox.Top;
		farmsPanel.Left = mFarmBox.Left + mFarmBox.Width + mFarmBox.Margins.Right + farmsPanel.Margins.Left;
		farmsPanel.Width = ClientWidth - farmsPanel.Left - farmsPanel.Margins.Right;
		farmsPanel.Height = Height - farmsPanel.Top - farmsPanel.Margins.Bottom;
		farmsPanel.AutoScroll = true;
		farmsPanel.HorizontalScrollBarEnabled = false;
		farmsPanel.VerticalScrollBarShow = true;
		farmsPanel.Passive = true;
		farmsPanel.CanFocus = false;
		farmsPanel.ScrollTo(0, 0);
		Add(farmsPanel);
		mFarmList = new List<Button>();
		mFarmBox.ItemIndexChanged += delegate
		{
			if (mFarmBox.ItemIndex != -1)
			{
				string text = mIndexToSeedMap[mFarmBox.ItemIndex];
				foreach (Button mFarm in mFarmList)
				{
					mFarm.Dispose();
					farmsPanel.Remove(mFarm);
				}
				mFarmList.Clear();
				List<Farm> list = farms;
				if (text != TOTAL_FARMS)
				{
					list = farmTypes[text];
				}
				totalTotal = 0;
				tilledTotal = 0;
				plantedTotal = 0;
				readyToHarvestTotal = 0;
				int num = 0;
				foreach (Farm item3 in list)
				{
					item3.CountPlots(out var total, out var tilled, out var planted, out var readyToHarvest);
					totalTotal += total;
					tilledTotal += tilled;
					plantedTotal += planted;
					readyToHarvestTotal += readyToHarvest;
					Button farmButton = new Button(Manager);
					farmButton.Init();
					farmButton.Margins = new Margins(4, 1, 4, 1);
					farmButton.Anchor = Anchors.Horizontal | Anchors.Top;
					farmButton.Text = item3.Name;
					farmButton.Width = farmsPanel.ClientWidth - farmButton.Margins.Horizontal;
					farmButton.Height = 20;
					farmButton.Left = farmButton.Margins.Left;
					farmButton.Tag = item3;
					farmButton.Click += delegate
					{
						(farmButton.Tag as Farm).ShowUI();
					};
					num += farmButton.Margins.Top;
					farmButton.Top = num;
					num += farmButton.Height + farmButton.Margins.Bottom;
					farmsPanel.Add(farmButton);
					mFarmList.Add(farmButton);
				}
				tilledLabel.Text = $"Tilled Plots: {tilledTotal}/{totalTotal}";
				plantedLabel.Text = "Seeds Planted: " + plantedTotal;
				harvestLabel.Text = "Crops Ready: " + readyToHarvestTotal;
			}
		};
		mFarmBox.ItemIndex = 0;
	}

	public override void OnActivate()
	{
		base.OnActivate();
		mFarmBox.ItemIndex = 0;
	}
}
