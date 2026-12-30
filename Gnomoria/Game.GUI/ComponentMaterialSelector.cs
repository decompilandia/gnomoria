using System.Collections.Generic;
using Game.GUI.Controls;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class ComponentMaterialSelector : Panel
{
	private List<Label> mIngredientLabels;

	private List<ComboBox> mIngredientMaterials;

	private List<Dictionary<int, string>> mIngredientItemMaterialMap;

	public ComponentMaterialSelector(Manager manager)
		: base(manager)
	{
		AutoScroll = true;
		Anchor = Anchors.Vertical;
		Color = Color.Transparent;
		mIngredientLabels = new List<Label>();
		mIngredientMaterials = new List<ComboBox>();
	}

	public void CreateComponentSelectors(ItemComponent[] components)
	{
		CreateComponentSelectors(components, 1u);
	}

	public void CreateComponentSelectors(ItemComponent[] components, uint buildQuantity)
	{
		foreach (Label mIngredientLabel in mIngredientLabels)
		{
			mIngredientLabel.Dispose();
			Remove(mIngredientLabel);
		}
		foreach (ComboBox mIngredientMaterial in mIngredientMaterials)
		{
			mIngredientMaterial.Dispose();
			Remove(mIngredientMaterial);
		}
		mIngredientLabels.Clear();
		mIngredientMaterials.Clear();
		mIngredientItemMaterialMap = new List<Dictionary<int, string>>();
		Manager manager = GnomanEmpire.Instance.GuiManager.Manager;
		int num = 0;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		foreach (ItemComponent itemComponent in components)
		{
			string itemID = itemComponent.ItemID;
			ItemDef itemDef = gameDefs.ItemDef(itemID);
			uint num2 = buildQuantity * itemComponent.Quantity;
			Label label = new Label(manager);
			label.Text = $"{num2}x";
			label.Margins = new Margins(0, 4, 0, 4);
			label.Width = 40;
			label.Alignment = Alignment.MiddleRight;
			Label label2 = label;
			num = (label2.Top = num + label2.Margins.Top);
			label2.Init();
			mIngredientLabels.Add(label2);
			Add(label2);
			ComboBox comboBox = new ComboBox(manager);
			comboBox.Init();
			comboBox.ReadOnly = true;
			comboBox.Margins = new Margins(8, 4, 8, 6);
			bool flag = itemComponent.AllowedMaterials.Count > 0;
			Dictionary<string, List<Item>> dictionary = stockManager.ItemsByItemID(itemID);
			Dictionary<int, string> dictionary2 = new Dictionary<int, string>();
			if (flag)
			{
				foreach (string allowedMaterial in itemComponent.AllowedMaterials)
				{
					if (!itemComponent.RestrictedMaterials.Contains(allowedMaterial))
					{
						dictionary2.Add(comboBox.Items.Count, allowedMaterial);
						MaterialProperty materialProperty = gameDefs.MaterialDef(allowedMaterial);
						if (dictionary != null && dictionary.TryGetValue(allowedMaterial, out var value))
						{
							comboBox.Items.Add($"{Item.Name(itemID, allowedMaterial)} ({value.Count})");
						}
						else
						{
							comboBox.Items.Add($"{Item.Name(itemID, allowedMaterial)} ({0})");
						}
					}
				}
				if (dictionary2.Count > 0)
				{
					mIngredientItemMaterialMap.Add(dictionary2);
				}
			}
			else if (dictionary != null)
			{
				int num4 = 0;
				foreach (KeyValuePair<string, List<Item>> item in dictionary)
				{
					if (!itemComponent.RestrictedMaterials.Contains(item.Key))
					{
						num4 += item.Value.Count;
					}
				}
				dictionary2.Add(0, "MATERIALID_NONE");
				comboBox.Items.Add($"any {Item.GroupName(itemID)} ({num4})");
				foreach (KeyValuePair<string, List<Item>> item2 in dictionary)
				{
					if (!itemComponent.RestrictedMaterials.Contains(item2.Key))
					{
						MaterialProperty materialProperty = gameDefs.MaterialDef(item2.Key);
						dictionary2.Add(comboBox.Items.Count, item2.Key);
						if (item2.Value.Count > 0)
						{
							comboBox.Items.Add($"{item2.Value[0].Name()} ({item2.Value.Count})");
						}
						else
						{
							comboBox.Items.Add($"{Item.Name(itemID, item2.Key)} ({item2.Value.Count})");
						}
					}
				}
				if (dictionary2.Count > 0)
				{
					mIngredientItemMaterialMap.Add(dictionary2);
				}
			}
			if (dictionary2.Count == 0)
			{
				dictionary2.Add(0, "MATERIALID_NONE");
				comboBox.Items.Add($"any {Item.GroupName(itemID)} ({0})");
				mIngredientItemMaterialMap.Add(dictionary2);
			}
			comboBox.ItemIndex = 0;
			comboBox.Left = label2.Left + label2.Width + label2.Margins.Right + comboBox.Margins.Left;
			comboBox.Top = num;
			comboBox.Width = ClientRect.Right - comboBox.Left - comboBox.Margins.Right - (10 + comboBox.Margins.Left);
			if (comboBox.Width < 300)
			{
				comboBox.ListBox.Width = 300;
			}
			comboBox.Anchor = Anchors.Horizontal | Anchors.Top;
			mIngredientMaterials.Add(comboBox);
			Add(comboBox);
			if (itemDef.ObtainDescription != null)
			{
				Label label3 = new Label(manager);
				label3.Init();
				label3.Top = num;
				label3.Left = comboBox.Left + comboBox.Width + comboBox.Margins.Left;
				label3.Alignment = Alignment.MiddleLeft;
				label3.Text = "?";
				label3.ToolTip.Text = itemDef.ObtainDescription;
				label3.Width = 10;
				label3.Height = comboBox.Height;
				label3.Anchor = Anchors.Top | Anchors.Right;
				mIngredientLabels.Add(label3);
				Add(label3);
			}
			num += label2.Height + label2.Margins.Bottom;
		}
	}

	public bool HasAllIngredients()
	{
		for (int i = 0; i < mIngredientMaterials.Count; i++)
		{
			if (!mIngredientMaterials[i].Enabled || !mIngredientItemMaterialMap[i].ContainsKey(mIngredientMaterials[i].ItemIndex))
			{
				return false;
			}
		}
		return true;
	}

	public List<string> ComponentMaterials()
	{
		if (!HasAllIngredients())
		{
			return null;
		}
		List<string> list = new List<string>();
		for (int i = 0; i < mIngredientMaterials.Count; i++)
		{
			list.Add(mIngredientItemMaterialMap[i][mIngredientMaterials[i].ItemIndex]);
		}
		return list;
	}
}
