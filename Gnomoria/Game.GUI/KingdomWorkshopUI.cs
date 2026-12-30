using System.Collections.Generic;
using Game.GUI.Controls;

namespace Game.GUI;

public class KingdomWorkshopUI : TabbedWindowPanel
{
	private List<string> mIndexToWorkshopMap;

	private List<Button> mWorkshopList;

	private ComboBox mWorkshopBox;

	public KingdomWorkshopUI(Manager manager)
		: base(manager)
	{
	}

	public override void SetupPanel()
	{
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		Map map = GnomanEmpire.Instance.Map;
		List<Workshop> workshops = fortress.Workshops;
		SortedDictionary<string, List<Workshop>> workshopTypes = new SortedDictionary<string, List<Workshop>>();
		mIndexToWorkshopMap = new List<string>();
		mIndexToWorkshopMap.Add("WORKSHOPID_NONE");
		foreach (Workshop item in workshops)
		{
			if (workshopTypes.TryGetValue(item.WorkshopID, out var value))
			{
				value.Add(item);
				continue;
			}
			value = new List<Workshop>();
			value.Add(item);
			workshopTypes.Add(item.WorkshopID, value);
			mIndexToWorkshopMap.Add(item.WorkshopID);
		}
		mWorkshopBox = new ComboBox(Manager);
		mWorkshopBox.Init();
		mWorkshopBox.Margins = new Margins(4, 4, 4, 0);
		mWorkshopBox.Top = mWorkshopBox.Margins.Top;
		mWorkshopBox.Left = mWorkshopBox.Margins.Left;
		mWorkshopBox.Width = 300;
		Add(mWorkshopBox);
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		foreach (string item2 in mIndexToWorkshopMap)
		{
			if (item2 == "WORKSHOPID_NONE")
			{
				mWorkshopBox.Items.Add($"Total ({workshops.Count})");
			}
			else
			{
				mWorkshopBox.Items.Add($"{gameDefs.WorkshopDef(item2).Name} ({workshopTypes[item2].Count})");
			}
		}
		LoweredPanel loweredPanel = new LoweredPanel(Manager);
		loweredPanel.Init();
		loweredPanel.Anchor = Anchors.Vertical | Anchors.Left;
		loweredPanel.Top = mWorkshopBox.Top + mWorkshopBox.Height + mWorkshopBox.Margins.Bottom + loweredPanel.Margins.Top;
		loweredPanel.Left = loweredPanel.Margins.Left;
		loweredPanel.Width = 300;
		loweredPanel.Height = ClientHeight - loweredPanel.Top - loweredPanel.Margins.Bottom;
		loweredPanel.Passive = true;
		loweredPanel.CanFocus = false;
		Add(loweredPanel);
		Label idleLabel = new Label(Manager);
		idleLabel.Init();
		idleLabel.Margins = new Margins(4, 0, 4, 0);
		idleLabel.Text = $"Idle: {0}";
		idleLabel.Left = idleLabel.Margins.Left;
		idleLabel.Top = idleLabel.Margins.Top;
		idleLabel.Width = loweredPanel.ClientWidth - idleLabel.Margins.Horizontal;
		loweredPanel.Add(idleLabel);
		Label clutteredLabel = new Label(Manager);
		clutteredLabel.Init();
		clutteredLabel.Margins = new Margins(4, 0, 4, 0);
		clutteredLabel.Text = "No Room: " + 0;
		clutteredLabel.Left = idleLabel.Margins.Left;
		clutteredLabel.Top = idleLabel.Top + idleLabel.Height + idleLabel.Margins.Bottom + clutteredLabel.Margins.Top;
		clutteredLabel.Width = loweredPanel.ClientWidth - clutteredLabel.Margins.Horizontal;
		loweredPanel.Add(clutteredLabel);
		LoweredPanel workshopPanel = new LoweredPanel(Manager);
		workshopPanel.Init();
		workshopPanel.Anchor = Anchors.All;
		workshopPanel.Top = mWorkshopBox.Top;
		workshopPanel.Left = mWorkshopBox.Left + mWorkshopBox.Width + mWorkshopBox.Margins.Right + workshopPanel.Margins.Left;
		workshopPanel.Width = ClientWidth - workshopPanel.Left - workshopPanel.Margins.Right;
		workshopPanel.Height = Height - workshopPanel.Top - workshopPanel.Margins.Bottom;
		workshopPanel.AutoScroll = true;
		workshopPanel.HorizontalScrollBarEnabled = false;
		workshopPanel.VerticalScrollBarShow = true;
		workshopPanel.Passive = true;
		workshopPanel.CanFocus = false;
		workshopPanel.ScrollTo(0, 0);
		Add(workshopPanel);
		mWorkshopList = new List<Button>();
		mWorkshopBox.ItemIndexChanged += delegate
		{
			if (mWorkshopBox.ItemIndex != -1)
			{
				string text = mIndexToWorkshopMap[mWorkshopBox.ItemIndex];
				foreach (Button mWorkshop in mWorkshopList)
				{
					mWorkshop.Dispose();
					workshopPanel.Remove(mWorkshop);
				}
				mWorkshopList.Clear();
				List<Workshop> list = workshops;
				if (text != "WORKSHOPID_NONE")
				{
					list = workshopTypes[text];
				}
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				foreach (Workshop item3 in list)
				{
					string text2 = item3.Name();
					if (item3.IsCluttered())
					{
						num2++;
						text2 += " (No Room)";
					}
					else if (item3.IsIdle())
					{
						num++;
						text2 += " (Idle)";
					}
					Button workshopButton = new Button(Manager);
					workshopButton.Init();
					workshopButton.Margins = new Margins(4, 1, 4, 1);
					workshopButton.Anchor = Anchors.Horizontal | Anchors.Top;
					workshopButton.Text = text2;
					workshopButton.Width = workshopPanel.ClientWidth - workshopButton.Margins.Horizontal;
					workshopButton.Height = 20;
					workshopButton.Left = workshopButton.Margins.Left;
					workshopButton.Tag = item3;
					workshopButton.Click += delegate
					{
						(workshopButton.Tag as Workshop).ShowDetailsUI();
					};
					num3 += workshopButton.Margins.Top;
					workshopButton.Top = num3;
					num3 += workshopButton.Height + workshopButton.Margins.Bottom;
					workshopPanel.Add(workshopButton);
					mWorkshopList.Add(workshopButton);
				}
				idleLabel.Text = $"Idle: {num}";
				clutteredLabel.Text = $"No Room: {num2}";
			}
		};
		mWorkshopBox.ItemIndex = 0;
	}

	public override void OnActivate()
	{
		base.OnActivate();
		mWorkshopBox.ItemIndex = 0;
	}
}
