using System.Collections.Generic;
using Game.GUI.Controls;
using GameLibrary;

namespace Game.GUI;

public class KingdomPastureUI : TabbedWindowPanel
{
	private List<string> mIndexToRaceMap;

	private List<Button> mPastureList;

	private ComboBox mPastureBox;

	public KingdomPastureUI(Manager manager)
		: base(manager)
	{
	}

	public override void SetupPanel()
	{
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		Map map = GnomanEmpire.Instance.Map;
		mPastureList = null;
		List<Pasture> pastures = fortress.PastureManager.Pastures;
		SortedDictionary<string, List<Pasture>> pastureTypes = new SortedDictionary<string, List<Pasture>>();
		mIndexToRaceMap = new List<string>();
		mIndexToRaceMap.Add("RACEID_TOTAL");
		foreach (Pasture item in pastures)
		{
			if (pastureTypes.TryGetValue(item.AnimalID, out var value))
			{
				value.Add(item);
				continue;
			}
			value = new List<Pasture>();
			value.Add(item);
			pastureTypes[item.AnimalID] = value;
			mIndexToRaceMap.Add(item.AnimalID);
		}
		mPastureBox = new ComboBox(Manager);
		mPastureBox.Init();
		mPastureBox.Margins = new Margins(4, 4, 4, 0);
		mPastureBox.Top = mPastureBox.Margins.Top;
		mPastureBox.Left = mPastureBox.Margins.Left;
		mPastureBox.Width = 300;
		Add(mPastureBox);
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		foreach (string item2 in mIndexToRaceMap)
		{
			if (item2 == "RACEID_TOTAL")
			{
				mPastureBox.Items.Add($"Total ({pastures.Count})");
			}
			else if (item2 == "RACEID_NONE")
			{
				mPastureBox.Items.Add($"open ({pastureTypes[item2].Count})");
			}
			else
			{
				mPastureBox.Items.Add($"{gameDefs.RaceDef(item2).Name} ({pastureTypes[item2].Count})");
			}
		}
		LoweredPanel loweredPanel = new LoweredPanel(Manager);
		loweredPanel.Init();
		loweredPanel.Anchor = Anchors.Vertical | Anchors.Left;
		loweredPanel.Top = mPastureBox.Top + mPastureBox.Height + mPastureBox.Margins.Bottom + loweredPanel.Margins.Top;
		loweredPanel.Left = loweredPanel.Margins.Left;
		loweredPanel.Width = 300;
		loweredPanel.Height = ClientHeight - loweredPanel.Top - loweredPanel.Margins.Bottom;
		loweredPanel.Passive = true;
		loweredPanel.CanFocus = false;
		Add(loweredPanel);
		Label pasturedLabel = new Label(Manager);
		pasturedLabel.Init();
		pasturedLabel.Margins = new Margins(4, 0, 4, 0);
		pasturedLabel.Text = $"Pastured: {0}/{0}";
		pasturedLabel.Left = pasturedLabel.Margins.Left;
		pasturedLabel.Top = pasturedLabel.Margins.Top;
		pasturedLabel.Width = loweredPanel.ClientWidth - pasturedLabel.Margins.Horizontal;
		loweredPanel.Add(pasturedLabel);
		Label malesLabel = new Label(Manager);
		malesLabel.Init();
		malesLabel.Margins = new Margins(4, 0, 4, 0);
		malesLabel.Text = $"Males: {0}";
		malesLabel.Left = malesLabel.Margins.Left;
		malesLabel.Top = pasturedLabel.Top + pasturedLabel.Height + pasturedLabel.Margins.Bottom + malesLabel.Margins.Top;
		malesLabel.Width = loweredPanel.ClientWidth - malesLabel.Margins.Horizontal;
		loweredPanel.Add(malesLabel);
		Label femalesLabel = new Label(Manager);
		femalesLabel.Init();
		femalesLabel.Margins = new Margins(4, 0, 4, 0);
		femalesLabel.Text = $"Females: {0}";
		femalesLabel.Left = femalesLabel.Margins.Left;
		femalesLabel.Top = malesLabel.Top + malesLabel.Height + malesLabel.Margins.Bottom + femalesLabel.Margins.Top;
		femalesLabel.Width = loweredPanel.ClientWidth - pasturedLabel.Margins.Horizontal;
		loweredPanel.Add(femalesLabel);
		LoweredPanel pasturesPanel = new LoweredPanel(Manager);
		pasturesPanel.Init();
		pasturesPanel.Anchor = Anchors.All;
		pasturesPanel.Top = mPastureBox.Top;
		pasturesPanel.Left = mPastureBox.Left + mPastureBox.Width + mPastureBox.Margins.Right + pasturesPanel.Margins.Left;
		pasturesPanel.Width = ClientWidth - pasturesPanel.Left - pasturesPanel.Margins.Right;
		pasturesPanel.Height = Height - pasturesPanel.Top - pasturesPanel.Margins.Bottom;
		pasturesPanel.AutoScroll = true;
		pasturesPanel.HorizontalScrollBarEnabled = false;
		pasturesPanel.VerticalScrollBarShow = true;
		pasturesPanel.Passive = true;
		pasturesPanel.CanFocus = false;
		pasturesPanel.ScrollTo(0, 0);
		Add(pasturesPanel);
		mPastureList = new List<Button>();
		mPastureBox.ItemIndexChanged += delegate
		{
			if (mPastureBox.ItemIndex != -1)
			{
				string text = mIndexToRaceMap[mPastureBox.ItemIndex];
				foreach (Button mPasture in mPastureList)
				{
					mPasture.Dispose();
					pasturesPanel.Remove(mPasture);
				}
				mPastureList.Clear();
				List<Pasture> list = pastures;
				if (text != "RACEID_TOTAL")
				{
					list = pastureTypes[text];
				}
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				int num5 = 0;
				foreach (Pasture item3 in list)
				{
					num2 += item3.PasturedAnimals.Count;
					num3 += item3.MaxCapacity();
					foreach (Character pasturedAnimal in item3.PasturedAnimals)
					{
						if (pasturedAnimal.History.Gender == GenderType.Male)
						{
							num4++;
						}
						else if (pasturedAnimal.History.Gender == GenderType.Female)
						{
							num5++;
						}
					}
					Button pastureButton = new Button(Manager);
					pastureButton.Init();
					pastureButton.Margins = new Margins(4, 1, 4, 1);
					pastureButton.Anchor = Anchors.Horizontal | Anchors.Top;
					pastureButton.Text = item3.Name;
					pastureButton.Width = pasturesPanel.ClientWidth - pastureButton.Margins.Horizontal;
					pastureButton.Height = 20;
					pastureButton.Left = pastureButton.Margins.Left;
					pastureButton.Tag = item3;
					pastureButton.Click += delegate
					{
						(pastureButton.Tag as Pasture).ShowUI();
					};
					num += pastureButton.Margins.Top;
					pastureButton.Top = num;
					num += pastureButton.Height + pastureButton.Margins.Bottom;
					pasturesPanel.Add(pastureButton);
					mPastureList.Add(pastureButton);
				}
				pasturedLabel.Text = $"Pastured: {num2}/{num3}";
				malesLabel.Text = $"Males: {num4}";
				femalesLabel.Text = $"Females: {num5}";
			}
		};
		mPastureBox.ItemIndex = 0;
	}

	public override void OnActivate()
	{
		base.OnActivate();
		mPastureBox.ItemIndex = 0;
	}
}
