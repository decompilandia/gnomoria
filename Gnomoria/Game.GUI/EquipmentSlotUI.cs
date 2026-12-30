using System.Collections.Generic;
using Game.GUI.Controls;
using GameLibrary;

namespace Game.GUI;

public class EquipmentSlotUI
{
	private Label mLabel;

	private ComboBox mItemBox;

	private ComboBox mMaterialBox;

	private ComboBox mQualityBox;

	private int mPositionIndex;

	private int mEquipSlotIndex;

	private List<string> mItemIDs;

	private string mItemID;

	private List<string> mMaterialList;

	public Label Label => mLabel;

	public ComboBox ItemBox => mItemBox;

	public ComboBox MaterialBox => mMaterialBox;

	public ComboBox QualityBox => mQualityBox;

	public int PositionIndex
	{
		get
		{
			return mPositionIndex;
		}
		set
		{
			mPositionIndex = value;
		}
	}

	public string ItemID => mItemID;

	public EquipmentSlotUI(Panel panel, string text, EquipmentType equipType)
	{
		mItemIDs = new List<string>();
		mItemID = "ITEMID_NONE";
		mMaterialList = new List<string>();
		mPositionIndex = -1;
		mEquipSlotIndex = -1;
		panel.Add(CreateLabel(text, (int)equipType));
		panel.Add(CreateItemBox(equipType));
		panel.Add(CreateMaterialBox());
		panel.Add(CreateQualityBox());
	}

	public void SelectOptions(int squadIndex, int equipSlotIndex)
	{
		mPositionIndex = squadIndex;
		mEquipSlotIndex = equipSlotIndex;
		Uniform uniform = GnomanEmpire.Instance.Fortress.Military.Uniforms[mPositionIndex];
		EquipmentSlot equipmentSlot = uniform.EquipmentSlots[mEquipSlotIndex];
		if (mItemID != equipmentSlot.mItemID || mItemBox.Items.Count == 0)
		{
			PopulateItemBox((EquipmentType)mEquipSlotIndex);
		}
		if (equipmentSlot.mAtLeastQuality)
		{
			mQualityBox.ItemIndex = (int)equipmentSlot.mQuality;
		}
		else
		{
			mQualityBox.ItemIndex = (int)(5 - equipmentSlot.mQuality + 5);
		}
		string mMaterialID = equipmentSlot.mMaterialID;
		if (equipmentSlot.mItemID == "ITEMID_NONE")
		{
			mItemBox.ItemIndex = 0;
			return;
		}
		if (equipmentSlot.mItemID == "ITEMID_ANY")
		{
			mItemBox.ItemIndex = 1;
		}
		else
		{
			for (int i = 0; i < mItemIDs.Count; i++)
			{
				if (mItemIDs[i] == equipmentSlot.mItemID)
				{
					mItemBox.ItemIndex = i;
					break;
				}
			}
		}
		if (!(mMaterialID != "MATERIALID_NONE"))
		{
			return;
		}
		for (int i = 0; i < mMaterialList.Count; i++)
		{
			if (mMaterialID == mMaterialList[i])
			{
				mMaterialBox.ItemIndex = i;
				break;
			}
		}
	}

	public void Clear()
	{
		mItemBox.Items.Clear();
		mItemBox.ItemIndex = -1;
		mItemBox.Text = "";
		mMaterialBox.Items.Clear();
		mMaterialBox.ItemIndex = -1;
		mMaterialBox.Text = "";
	}

	private Label CreateLabel(string text, int stack)
	{
		mLabel = new Label(GnomanEmpire.Instance.GuiManager.Manager);
		mLabel.Init();
		mLabel.Margins = new Margins(4, 2, 4, 2);
		mLabel.Text = text;
		mLabel.Width = 100;
		mLabel.Left = mLabel.Margins.Left;
		mLabel.Top = mLabel.Margins.Top + stack * (mLabel.Margins.Vertical + mLabel.Height);
		return mLabel;
	}

	private ComboBox CreateItemBox(EquipmentType equip)
	{
		mItemBox = new ComboBox(GnomanEmpire.Instance.GuiManager.Manager);
		mItemBox.Init();
		mItemBox.Margins = new Margins(2);
		mItemBox.ReadOnly = true;
		mItemBox.Width = 175;
		mItemBox.Top = mLabel.Top;
		mItemBox.Left = mLabel.Left + mLabel.Width + mLabel.Margins.Right + mLabel.Margins.Left;
		PopulateItemBox(equip);
		mItemBox.ItemIndex = 0;
		mItemID = mItemIDs[mItemBox.ItemIndex];
		mItemBox.ItemIndexChanged += delegate
		{
			if (mItemBox.ItemIndex != -1 && mPositionIndex != -1)
			{
				mItemID = mItemIDs[mItemBox.ItemIndex];
				Uniform uniform = GnomanEmpire.Instance.Fortress.Military.Uniforms[mPositionIndex];
				uniform.EquipmentSlots[mEquipSlotIndex].mItemID = mItemID;
				PopulateMaterialBox();
			}
		};
		return mItemBox;
	}

	private void PopulateItemBox(EquipmentType equip)
	{
		mItemBox.Items.Clear();
		mItemIDs.Clear();
		mItemBox.Items.Add("none");
		mItemIDs.Add("ITEMID_NONE");
		mItemBox.Items.Add("any");
		mItemIDs.Add("ITEMID_ANY");
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		UniformSettings uniformSettings = gameDefs.UniformSettings;
		if (equip == EquipmentType.LeftHand || equip == EquipmentType.RightHand)
		{
			mItemBox.Items.Add("any two-hand");
			mItemIDs.Add("ITEMID_ANY2H");
			{
				foreach (string allWeapon in uniformSettings.AllWeapons)
				{
					mItemBox.Items.Add(Item.GroupName(allWeapon));
					mItemIDs.Add(allWeapon);
				}
				return;
			}
		}
		foreach (string item in uniformSettings.Armor)
		{
			ItemDef itemDef = gameDefs.ItemDef(item);
			if (itemDef.EquipSlot == equip)
			{
				mItemBox.Items.Add(itemDef.Name);
				mItemIDs.Add(item);
			}
		}
	}

	private ComboBox CreateMaterialBox()
	{
		mMaterialBox = new ComboBox(GnomanEmpire.Instance.GuiManager.Manager);
		mMaterialBox.Init();
		mMaterialBox.Margins = new Margins(2);
		mMaterialBox.ReadOnly = true;
		mMaterialBox.Width = 150;
		mMaterialBox.Top = mItemBox.Top;
		mMaterialBox.Left = mItemBox.Left + mItemBox.Width + mItemBox.Margins.Right + mMaterialBox.Margins.Left;
		mMaterialBox.ItemIndexChanged += delegate
		{
			if (mMaterialList.Count != 0 && mMaterialBox.ItemIndex != -1 && mPositionIndex != -1)
			{
				Uniform uniform = GnomanEmpire.Instance.Fortress.Military.Uniforms[mPositionIndex];
				uniform.EquipmentSlots[mEquipSlotIndex].mMaterialID = mMaterialList[mMaterialBox.ItemIndex];
			}
		};
		return mMaterialBox;
	}

	private void PopulateMaterialBox()
	{
		mMaterialList = new List<string>();
		mMaterialBox.Items.Clear();
		mMaterialBox.ItemIndex = 0;
		if (mItemID == "ITEMID_NONE")
		{
			mMaterialBox.ItemIndex = 0;
			mMaterialBox.Text = "";
			return;
		}
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		List<string> list = MaterialRange();
		mMaterialBox.Items.Add("any");
		mMaterialList.Add("MATERIALID_NONE");
		if (list.Count > 0 && list[0] != "MATERIALID_NONE")
		{
			foreach (string item in list)
			{
				MaterialProperty materialProperty = gameDefs.MaterialDef(item);
				mMaterialBox.Items.Add(materialProperty.Name);
				mMaterialList.Add(item);
			}
		}
		mMaterialBox.ItemIndex = 0;
	}

	private List<string> MaterialRange()
	{
		UniformSettings uniformSettings = GnomanEmpire.Instance.GameDefs.UniformSettings;
		if (uniformSettings.AllowedMaterialsPerItemIDs.TryGetValue(mItemID, out var value))
		{
			return value;
		}
		List<string> list = new List<string>();
		list.Add("MATERIALID_NONE");
		return list;
	}

	private ComboBox CreateQualityBox()
	{
		mQualityBox = new ComboBox(GnomanEmpire.Instance.GuiManager.Manager);
		mQualityBox.Init();
		mQualityBox.Margins = new Margins(2);
		mQualityBox.ReadOnly = true;
		mQualityBox.Width = 200;
		mQualityBox.MaxItems = 11;
		mQualityBox.Top = mMaterialBox.Top;
		mQualityBox.Left = mMaterialBox.Left + mMaterialBox.Width + mMaterialBox.Margins.Right + mQualityBox.Margins.Left;
		mQualityBox.ItemIndexChanged += delegate
		{
			if (mQualityBox.ItemIndex != -1 && mPositionIndex != -1)
			{
				Uniform uniform = GnomanEmpire.Instance.Fortress.Military.Uniforms[mPositionIndex];
				bool flag = mQualityBox.ItemIndex < 5;
				uniform.EquipmentSlots[mEquipSlotIndex].mAtLeastQuality = flag;
				if (flag)
				{
					uniform.EquipmentSlots[mEquipSlotIndex].mQuality = (ItemQuality)mQualityBox.ItemIndex;
				}
				else
				{
					uniform.EquipmentSlots[mEquipSlotIndex].mQuality = (ItemQuality)(10 - mQualityBox.ItemIndex);
				}
			}
		};
		PopulateQualityBox();
		return mQualityBox;
	}

	private void PopulateQualityBox()
	{
		mQualityBox.Items.Clear();
		mQualityBox.Items.Add("any");
		mQualityBox.Items.Add("at least average");
		mQualityBox.Items.Add("at least fine");
		mQualityBox.Items.Add("at least superior");
		mQualityBox.Items.Add("at least masterful");
		mQualityBox.Items.Add("legendary");
		mQualityBox.Items.Add("masterful");
		mQualityBox.Items.Add("superior");
		mQualityBox.Items.Add("fine");
		mQualityBox.Items.Add("average");
		mQualityBox.Items.Add("poor");
		mQualityBox.ItemIndex = 0;
	}
}
