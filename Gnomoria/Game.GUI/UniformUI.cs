using Game.GUI.Controls;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class UniformUI : TabbedWindowPanel
{
	private EquipmentSlotUI[] mEquipmentSlots;

	public UniformUI(Manager manager)
		: base(manager)
	{
	}

	public override void SetupPanel()
	{
		ComboBox box = new ComboBox(Manager);
		box.Init();
		box.ReadOnly = false;
		box.Left = box.Margins.Left;
		box.Top = box.Margins.Top;
		box.Width = 300;
		box.TextChanged += delegate
		{
			if (box.ItemIndex != -1)
			{
				Uniform uniform2 = GnomanEmpire.Instance.Fortress.Military.Uniforms[box.ItemIndex];
				string value = (uniform2.Name = ((box.Text == "") ? " " : box.Text));
				box.Items[box.ItemIndex] = value;
			}
		};
		box.ItemIndexChanged += delegate
		{
			if (box.ItemIndex == -1)
			{
				box.Text = "";
				EquipmentSlotUI[] array = mEquipmentSlots;
				foreach (EquipmentSlotUI equipmentSlotUI2 in array)
				{
					equipmentSlotUI2.Clear();
				}
			}
			else
			{
				Uniform uniform = GnomanEmpire.Instance.Fortress.Military.Uniforms[box.ItemIndex];
				mEquipmentSlots[7].PositionIndex = -1;
				for (int j = 0; j < uniform.EquipmentSlots.Length; j++)
				{
					mEquipmentSlots[j].SelectOptions(box.ItemIndex, j);
				}
				string itemID5 = mEquipmentSlots[6].ItemID;
				if (GnomanEmpire.Instance.GameDefs.UniformSettings.Is2HWeapon(itemID5))
				{
					mEquipmentSlots[7].MaterialBox.ItemIndex = mEquipmentSlots[6].MaterialBox.ItemIndex;
				}
			}
		};
		foreach (Uniform uniform3 in GnomanEmpire.Instance.Fortress.Military.Uniforms)
		{
			box.Items.Add(uniform3.Name);
		}
		Add(box);
		Button button = new Button(Manager);
		button.Init();
		button.Text = "New";
		button.Left = box.Left + box.Width + box.Margins.Right + button.Margins.Left;
		button.Top = box.Top;
		button.Height = box.Height;
		button.Width = 100;
		button.Click += delegate
		{
			box.Items.Clear();
			GnomanEmpire.Instance.Fortress.Military.AddUniform(new Uniform("New Uniform"));
			foreach (Uniform uniform4 in GnomanEmpire.Instance.Fortress.Military.Uniforms)
			{
				box.Items.Add(uniform4.Name);
			}
			box.ItemIndex = box.Items.Count - 1;
		};
		Add(button);
		Button button2 = new Button(Manager);
		button2.Init();
		button2.Text = "Remove";
		button2.Left = button.Left + button.Width + button.Margins.Right + button2.Margins.Left;
		button2.Top = button.Top;
		button2.Height = box.Height;
		button2.Width = 100;
		button2.Click += delegate
		{
			if (box.ItemIndex != -1)
			{
				GnomanEmpire.Instance.Fortress.Military.RemoveUniform(box.ItemIndex);
				box.Items.RemoveAt(box.ItemIndex);
				if (box.Items.Count > 0)
				{
					box.ItemIndex = 0;
				}
				else
				{
					box.ItemIndex = -1;
				}
			}
		};
		Add(button2);
		Panel panel = new Panel(Manager);
		panel.Init();
		panel.Left = panel.Margins.Left;
		panel.Top = box.Top + box.Height + box.Margins.Bottom + panel.Margins.Top;
		panel.Height = ClientHeight - panel.Top - panel.Margins.Bottom;
		panel.Color = Color.Transparent;
		Add(panel);
		mEquipmentSlots = new EquipmentSlotUI[8];
		mEquipmentSlots[0] = new EquipmentSlotUI(panel, "Head", EquipmentType.Head);
		mEquipmentSlots[1] = new EquipmentSlotUI(panel, "Body", EquipmentType.Body);
		mEquipmentSlots[2] = new EquipmentSlotUI(panel, "Arms", EquipmentType.Arm);
		mEquipmentSlots[3] = new EquipmentSlotUI(panel, "Legs", EquipmentType.Leg);
		mEquipmentSlots[4] = new EquipmentSlotUI(panel, "Hands", EquipmentType.Glove);
		mEquipmentSlots[5] = new EquipmentSlotUI(panel, "Feet", EquipmentType.Foot);
		mEquipmentSlots[6] = new EquipmentSlotUI(panel, "Left Hand", EquipmentType.LeftHand);
		mEquipmentSlots[7] = new EquipmentSlotUI(panel, "Right Hand", EquipmentType.RightHand);
		ComboBox leftHandBox = mEquipmentSlots[6].ItemBox;
		ComboBox rightHandBox = mEquipmentSlots[7].ItemBox;
		ComboBox leftHandMaterialBox = mEquipmentSlots[6].MaterialBox;
		ComboBox rightHandMaterialBox = mEquipmentSlots[7].MaterialBox;
		UniformSettings uniformSettings = GnomanEmpire.Instance.GameDefs.UniformSettings;
		leftHandBox.ItemIndexChanged += delegate
		{
			if (leftHandBox.ItemIndex != -1)
			{
				StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
				string itemID3 = mEquipmentSlots[6].ItemID;
				if (uniformSettings.Is2HWeapon(itemID3))
				{
					if (rightHandBox.ItemIndex != leftHandBox.ItemIndex)
					{
						rightHandBox.ItemIndex = leftHandBox.ItemIndex;
					}
				}
				else
				{
					string itemID4 = mEquipmentSlots[7].ItemID;
					if (uniformSettings.Is2HWeapon(itemID4))
					{
						rightHandBox.ItemIndex = 0;
					}
				}
			}
		};
		rightHandBox.ItemIndexChanged += delegate
		{
			if (rightHandBox.ItemIndex != -1)
			{
				string itemID2 = mEquipmentSlots[7].ItemID;
				if (uniformSettings.Is2HWeapon(itemID2))
				{
					if (rightHandBox.Enabled && leftHandBox.ItemIndex != rightHandBox.ItemIndex)
					{
						leftHandBox.ItemIndex = rightHandBox.ItemIndex;
					}
					rightHandBox.Enabled = false;
					rightHandMaterialBox.Enabled = false;
				}
				else
				{
					rightHandBox.Enabled = true;
					rightHandMaterialBox.Enabled = true;
				}
			}
		};
		leftHandMaterialBox.ItemIndexChanged += delegate
		{
			if (leftHandMaterialBox.ItemIndex != -1)
			{
				string itemID = mEquipmentSlots[6].ItemID;
				if (uniformSettings.Is2HWeapon(itemID) && rightHandMaterialBox.ItemIndex != leftHandMaterialBox.ItemIndex)
				{
					rightHandMaterialBox.ItemIndex = leftHandMaterialBox.ItemIndex;
				}
			}
		};
		box.ItemIndex = 0;
		EquipmentSlotUI equipmentSlotUI = mEquipmentSlots[7];
		Label label = equipmentSlotUI.Label;
		ComboBox materialBox = equipmentSlotUI.MaterialBox;
		panel.Width = ClientWidth - panel.Left - panel.Margins.Right;
	}

	public override void OnActivate()
	{
		string itemID = mEquipmentSlots[7].ItemID;
		if (GnomanEmpire.Instance.GameDefs.UniformSettings.Is2HWeapon(itemID))
		{
			ComboBox itemBox = mEquipmentSlots[6].ItemBox;
			ComboBox itemBox2 = mEquipmentSlots[7].ItemBox;
			if (itemBox.ItemIndex != itemBox2.ItemIndex)
			{
				itemBox.ItemIndex = itemBox2.ItemIndex;
			}
			itemBox2.Enabled = false;
			mEquipmentSlots[7].MaterialBox.Enabled = false;
		}
	}
}
