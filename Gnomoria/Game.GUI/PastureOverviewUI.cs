using System.Collections.Generic;
using Game.GUI.Controls;
using GameLibrary;

namespace Game.GUI;

public class PastureOverviewUI : TabbedWindowPanel
{
	private Pasture mPasture;

	private ComboBox mAnimalBox;

	private List<string> mRaceList;

	private ComboBox mFoodBox;

	private List<string> mMaterialList;

	private PastureUI mWindow;

	public PastureOverviewUI(Manager manager, Pasture pasture, PastureUI window)
		: base(manager)
	{
		mPasture = pasture;
		mWindow = window;
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing)
		{
			mWindow = null;
		}
	}

	public override void SetupPanel()
	{
		Manager manager = GnomanEmpire.Instance.GuiManager.Manager;
		TextBox nameTextBox = new TextBox(manager);
		nameTextBox.Init();
		nameTextBox.Text = mPasture.Name;
		nameTextBox.Top = nameTextBox.Margins.Top;
		nameTextBox.Left = nameTextBox.Margins.Left;
		nameTextBox.TextChanged += delegate
		{
			mPasture.Name = nameTextBox.Text;
			mWindow.Text = mPasture.Name;
		};
		Add(nameTextBox);
		Label label = new Label(manager);
		label.Init();
		label.Text = "Animal:";
		label.Alignment = Alignment.MiddleRight;
		label.Left = nameTextBox.Left + nameTextBox.Width + nameTextBox.Margins.Right + label.Margins.Left;
		label.Top = label.Margins.Top;
		label.Width = 60;
		Add(label);
		mAnimalBox = new ComboBox(manager);
		mAnimalBox.Init();
		mAnimalBox.ReadOnly = true;
		mAnimalBox.Margins = new Margins(4, 4, 4, 6);
		mAnimalBox.Top = label.Top;
		mAnimalBox.Left = label.Left + label.Width + label.Margins.Right + mAnimalBox.Margins.Left;
		mAnimalBox.Width = ClientWidth - mAnimalBox.Left - mAnimalBox.Margins.Right;
		Label label2 = new Label(Manager);
		label2.Init();
		label2.Text = "Food:";
		label2.Alignment = Alignment.MiddleRight;
		label2.Width = 60;
		label2.Top = label.Top + label.Height + label.Margins.Bottom + label2.Margins.Top;
		label2.Left = label.Left;
		Add(label2);
		mFoodBox = new ComboBox(Manager);
		mFoodBox.Init();
		mFoodBox.ReadOnly = true;
		mFoodBox.Margins = new Margins(4, 4, 4, 6);
		mFoodBox.Top = label2.Top;
		mFoodBox.Left = mAnimalBox.Left;
		mFoodBox.Width = mAnimalBox.Width;
		mFoodBox.ReadOnly = true;
		mMaterialList = new List<string>();
		PopulateFoodBox();
		mFoodBox.ItemIndexChanged += delegate
		{
			if (mFoodBox.ItemIndex != -1 && mMaterialList.Count > 0 && mFoodBox.ItemIndex < mMaterialList.Count)
			{
				mPasture.SetFoodMaterial(mMaterialList[mFoodBox.ItemIndex]);
			}
		};
		Add(mFoodBox);
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		mRaceList = new List<string>();
		foreach (KeyValuePair<string, RaceDef> raceDef in gameDefs.RaceDefs)
		{
			if (raceDef.Value.Livestock)
			{
				mAnimalBox.Items.Add($"{raceDef.Value.Name} ({CountAnimal(raceDef.Key)})");
				mRaceList.Add(raceDef.Key);
				if (raceDef.Key == mPasture.AnimalID)
				{
					mAnimalBox.ItemIndex = mAnimalBox.Items.Count - 1;
				}
			}
		}
		mAnimalBox.ItemIndexChanged += delegate
		{
			if (mRaceList.Count > 0)
			{
				mPasture.AnimalID = mRaceList[mAnimalBox.ItemIndex];
				PopulateFoodBox();
			}
		};
		Add(mAnimalBox);
		LoweredPanel loweredPanel = new LoweredPanel(Manager);
		loweredPanel.Init();
		loweredPanel.Left = mFoodBox.Left;
		loweredPanel.Top = mFoodBox.Top + mFoodBox.Height + mFoodBox.Margins.Bottom + loweredPanel.Margins.Top;
		loweredPanel.Width = ClientWidth - loweredPanel.Left - loweredPanel.Margins.Right;
		loweredPanel.Height = ClientHeight - loweredPanel.Top - loweredPanel.Margins.Bottom;
		Add(loweredPanel);
		Label capacityLabel = new Label(Manager);
		capacityLabel.Init();
		capacityLabel.Top = capacityLabel.Margins.Top;
		capacityLabel.Left = capacityLabel.Margins.Left;
		capacityLabel.Width = loweredPanel.ClientWidth - capacityLabel.Left - capacityLabel.Margins.Right;
		capacityLabel.Height = 16;
		capacityLabel.Text = $"Pastured Animals: {mPasture.PasturedAnimals.Count}/{mPasture.MaxCapacity()}";
		mAnimalBox.ItemIndexChanged += delegate
		{
			capacityLabel.Text = $"Pastured Animals: {mPasture.PasturedAnimals.Count}/{mPasture.MaxCapacity()}";
		};
		loweredPanel.Add(capacityLabel);
		Label label3 = new Label(Manager);
		label3.Init();
		label3.Top = capacityLabel.Top + capacityLabel.Height + capacityLabel.Margins.Bottom + label3.Margins.Top;
		label3.Left = label3.Margins.Left;
		label3.Width = loweredPanel.ClientWidth - label3.Left - label3.Margins.Right;
		label3.Height = 16;
		label3.Text = $"Pasture Size: {mPasture.TotalSpace}";
		loweredPanel.Add(label3);
		Label animalSizeLabel = new Label(Manager);
		animalSizeLabel.Init();
		animalSizeLabel.Top = label3.Top + label3.Height + label3.Margins.Bottom + animalSizeLabel.Margins.Top;
		animalSizeLabel.Left = animalSizeLabel.Margins.Left;
		animalSizeLabel.Width = loweredPanel.ClientWidth - animalSizeLabel.Left - animalSizeLabel.Margins.Right;
		animalSizeLabel.Height = 16;
		animalSizeLabel.Text = $"Animal Size: {mPasture.AnimalSize()}";
		mAnimalBox.ItemIndexChanged += delegate
		{
			animalSizeLabel.Text = $"Animal Size: {mPasture.AnimalSize()}";
		};
		loweredPanel.Add(animalSizeLabel);
		Label foodAmountLabel = new Label(Manager);
		foodAmountLabel.Init();
		foodAmountLabel.Top = animalSizeLabel.Top + animalSizeLabel.Height + animalSizeLabel.Margins.Bottom + foodAmountLabel.Margins.Top;
		foodAmountLabel.Left = foodAmountLabel.Margins.Left;
		foodAmountLabel.Width = loweredPanel.ClientWidth - foodAmountLabel.Left - foodAmountLabel.Margins.Right;
		foodAmountLabel.Height = 16;
		foodAmountLabel.Text = $"Total Food: {mPasture.TotalFood()}";
		mFoodBox.ItemIndexChanged += delegate
		{
			foodAmountLabel.Text = $"Total Food: {mPasture.TotalFood()}";
		};
		loweredPanel.Add(foodAmountLabel);
		SpinBox priorityBox = new SpinBox(Manager, SpinBoxMode.Range);
		priorityBox.Init();
		priorityBox.Top = label2.Top + label2.Height + label2.Margins.Bottom + priorityBox.Margins.Top;
		priorityBox.Left = priorityBox.Margins.Left;
		priorityBox.Width = 75;
		priorityBox.Step = 1f;
		priorityBox.Minimum = 1f;
		priorityBox.Maximum = 100f;
		priorityBox.Rounding = 0;
		priorityBox.ReverseDirection = true;
		priorityBox.Value = mPasture.Priority;
		priorityBox.ValueChanged += delegate
		{
			mPasture.Priority = (int)priorityBox.Value;
		};
		Add(priorityBox);
		Label label4 = new Label(Manager);
		label4.Init();
		label4.Left = priorityBox.Left + priorityBox.Width + priorityBox.Margins.Right + label4.Margins.Left;
		label4.Top = priorityBox.Top;
		label4.Width = 200 - label4.Left;
		label4.Text = "Priority";
		Add(label4);
		CheckBox suspendBox = new CheckBox(Manager);
		suspendBox.Init();
		suspendBox.Left = suspendBox.Margins.Left;
		suspendBox.Top = priorityBox.Top + priorityBox.Height + priorityBox.Margins.Bottom + suspendBox.Margins.Top;
		suspendBox.Width = 200;
		suspendBox.Text = "Suspend";
		suspendBox.Checked = mPasture.Suspended;
		suspendBox.CheckedChanged += delegate
		{
			mPasture.Suspended = suspendBox.Checked;
		};
		Add(suspendBox);
		SpinBox maxMalesBox = new SpinBox(Manager, SpinBoxMode.Range);
		maxMalesBox.Init();
		maxMalesBox.Top = suspendBox.Top + suspendBox.Height * 2 + suspendBox.Margins.Bottom + maxMalesBox.Margins.Top;
		maxMalesBox.Left = maxMalesBox.Margins.Left;
		maxMalesBox.Width = 75;
		maxMalesBox.Step = 1f;
		maxMalesBox.Maximum = mPasture.MaxCapacity();
		maxMalesBox.Rounding = 0;
		maxMalesBox.Value = mPasture.MaxMales;
		maxMalesBox.ValueChanged += delegate
		{
			mPasture.MaxMales = (int)maxMalesBox.Value;
		};
		Add(maxMalesBox);
		Label label5 = new Label(Manager);
		label5.Init();
		label5.Left = maxMalesBox.Left + maxMalesBox.Width + maxMalesBox.Margins.Right + label5.Margins.Left;
		label5.Top = maxMalesBox.Top;
		label5.Width = 200 - label5.Left;
		label5.Text = "Max Males";
		Add(label5);
		SpinBox maxFemalesBox = new SpinBox(Manager, SpinBoxMode.Range);
		maxFemalesBox.Init();
		maxFemalesBox.Top = label5.Top + label5.Height + label5.Margins.Bottom + maxFemalesBox.Margins.Top;
		maxFemalesBox.Left = maxFemalesBox.Margins.Left;
		maxFemalesBox.Width = 75;
		maxFemalesBox.Step = 1f;
		maxFemalesBox.Maximum = mPasture.MaxCapacity();
		maxFemalesBox.Rounding = 0;
		maxFemalesBox.Value = mPasture.MaxFemales;
		maxFemalesBox.ValueChanged += delegate
		{
			mPasture.MaxFemales = (int)maxFemalesBox.Value;
		};
		Add(maxFemalesBox);
		Label label6 = new Label(Manager);
		label6.Init();
		label6.Left = maxFemalesBox.Left + maxFemalesBox.Width + maxFemalesBox.Margins.Right + label6.Margins.Left;
		label6.Top = maxFemalesBox.Top;
		label6.Width = 200 - label6.Left;
		label6.Text = "Max Females";
		Add(label6);
		mAnimalBox.ItemIndexChanged += delegate
		{
			maxMalesBox.Value = mPasture.MaxMales;
			maxMalesBox.Maximum = mPasture.MaxCapacity();
			maxFemalesBox.Value = mPasture.MaxFemales;
			maxFemalesBox.Maximum = mPasture.MaxCapacity();
		};
		Button button = new Button(Manager);
		button.Init();
		button.Margins = new Margins(4, 2, 4, 4);
		button.Left = button.Margins.Left;
		button.Top = label6.Top + label6.Height * 2 + label6.Margins.Bottom + button.Margins.Top;
		button.Text = "Move To";
		button.Width = 125;
		button.Click += delegate
		{
			GnomanEmpire.Instance.Camera.MoveTo(mPasture.CenterPosition());
		};
		Add(button);
	}

	private int CountAnimal(string raceID)
	{
		int num = 0;
		Faction neutralFaction = GnomanEmpire.Instance.World.AIDirector.NeutralFaction;
		foreach (KeyValuePair<uint, Character> member in neutralFaction.Members)
		{
			if (member.Value.RaceID == raceID && member.Value.Pasture == null)
			{
				num++;
			}
		}
		return num;
	}

	private void PopulateFoodBox()
	{
		mMaterialList.Clear();
		mFoodBox.Items.Clear();
		if (!(mPasture.FoodItemID != "ITEMID_NONE"))
		{
			return;
		}
		Dictionary<string, List<Item>> dictionary = GnomanEmpire.Instance.Fortress.StockManager.ItemsByItemID(mPasture.FoodItemID);
		int num = 0;
		if (dictionary != null)
		{
			foreach (KeyValuePair<string, List<Item>> item in dictionary)
			{
				num += item.Value.Count;
			}
		}
		mMaterialList.Add("MATERIALID_NONE");
		mFoodBox.Items.Add($"any {Item.GroupName(mPasture.FoodItemID)} ({num})");
		if (mPasture.FoodMaterial == "MATERIALID_NONE")
		{
			mFoodBox.ItemIndex = 0;
		}
		if (dictionary == null || dictionary.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<string, List<Item>> item2 in dictionary)
		{
			mMaterialList.Add(item2.Key);
			mFoodBox.Items.Add($"{Item.Name(mPasture.FoodItemID, item2.Key)} ({item2.Value.Count})");
			if (item2.Key == mPasture.FoodMaterial)
			{
				mFoodBox.ItemIndex = mFoodBox.Items.Count - 1;
			}
		}
	}
}
