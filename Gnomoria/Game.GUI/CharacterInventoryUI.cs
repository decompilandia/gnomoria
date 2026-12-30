using System.Collections.Generic;
using Game.GUI.Controls;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class CharacterInventoryUI : TabbedWindowPanel
{
	private Character mCharacter;

	public CharacterInventoryUI(Manager manager, Character character)
		: base(manager)
	{
		mCharacter = character;
	}

	public override void SetupPanel()
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Label label = CreateHeldItemLabel("Carrying:", null);
		Add(label);
		CreateHeldItemButton(label);
		Label label2 = CreateHeldItemLabel("Equipped:", null);
		label2.Top = label.Top + label.Height + label.Margins.Bottom;
		Add(label2);
		int num = label2.Left + label2.Width + label2.Margins.Left;
		Label label3 = CreateHeldItemLabel("Head:", label2);
		Add(label3);
		Panel panel = CreateGroupPanel(CreateEquipmentButton(EquipmentType.Head, 0, 0, 0), null);
		panel.Left = num;
		panel.Top = label3.Top;
		Add(panel);
		Label label4 = CreateHeldItemLabel("Body:", label3);
		Add(label4);
		Panel panel2 = CreateGroupPanel(CreateEquipmentButton(EquipmentType.Body, 0, 0, 0), null);
		panel2.Left = num;
		panel2.Top = label4.Top;
		Add(panel2);
		Label label5 = CreateHeldItemLabel("Arms:", label4);
		Add(label5);
		Panel panel3 = CreateGroupPanel(CreateEquipmentButton(EquipmentType.Arm, 0, 0, 0), CreateEquipmentButton(EquipmentType.Arm, 201, 0, 1));
		panel3.Left = num;
		panel3.Top = label5.Top;
		Add(panel3);
		Label label6 = CreateHeldItemLabel("Hands:", label5);
		Add(label6);
		Panel panel4 = CreateGroupPanel(CreateEquipmentButton(EquipmentType.Glove, 0, 0, 0), CreateEquipmentButton(EquipmentType.Glove, 201, 0, 1));
		panel4.Left = num;
		panel4.Top = label6.Top;
		Add(panel4);
		Label label7 = CreateHeldItemLabel("Legs:", label6);
		Add(label7);
		Panel panel5 = CreateGroupPanel(CreateEquipmentButton(EquipmentType.Leg, 0, 0, 0), CreateEquipmentButton(EquipmentType.Leg, 201, 0, 1));
		panel5.Left = num;
		panel5.Top = label7.Top;
		Add(panel5);
		Label label8 = CreateHeldItemLabel("Feet:", label7);
		Add(label8);
		Panel panel6 = CreateGroupPanel(CreateEquipmentButton(EquipmentType.Foot, 0, 0, 0), CreateEquipmentButton(EquipmentType.Foot, 201, 0, 1));
		panel6.Left = num;
		panel6.Top = label8.Top;
		Add(panel6);
		Label label9 = CreateHeldItemLabel("Back:", label8);
		Add(label9);
		Panel panel7 = CreateGroupPanel(CreateAdditionalEquipmentButton(EquipmentType.Back, 0, 0), null);
		panel7.Left = num;
		panel7.Top = label9.Top;
		Add(panel7);
	}

	private Panel CreateGroupPanel(Control leftControl, Control rightControl)
	{
		Panel groupPanel = new Panel(Manager);
		groupPanel.Init();
		groupPanel.Color = Color.Transparent;
		groupPanel.Passive = false;
		groupPanel.CanFocus = true;
		groupPanel.Margins = new Margins(0, 0, 0, 0);
		groupPanel.Anchor = Anchors.Horizontal | Anchors.Top;
		groupPanel.Height = leftControl.Height;
		groupPanel.Width = leftControl.Width * 2 + 1;
		groupPanel.Add(leftControl);
		if (rightControl != null)
		{
			groupPanel.Add(rightControl);
		}
		groupPanel.Resize += delegate
		{
			leftControl.Width = (int)((float)groupPanel.Width / 2f);
			if (rightControl != null)
			{
				rightControl.Left = leftControl.Width + 1;
				rightControl.Width = groupPanel.Width - rightControl.Left;
			}
		};
		return groupPanel;
	}

	private Label CreateHeldItemLabel(string text, Label anchorlabel)
	{
		Label label = new Label(Manager);
		label.Init();
		label.Margins = new Margins(4, 0, 4, 0);
		label.Height = 20;
		if (anchorlabel != null)
		{
			label.Top = anchorlabel.Top + anchorlabel.Height + anchorlabel.Margins.Bottom + label.Margins.Top;
		}
		else
		{
			label.Top = label.Margins.Top;
		}
		label.Left = label.Margins.Left;
		label.Text = text;
		label.Width = 95;
		return label;
	}

	private void CreateHeldItemButton(Label anchorlabel)
	{
		List<Item> heldItems = mCharacter.Body.HeldItems;
		if (heldItems.Count == 0)
		{
			Label label = new Label(Manager);
			label.Init();
			label.Anchor = Anchors.Horizontal | Anchors.Top;
			label.Top = anchorlabel.Top;
			label.Left = anchorlabel.Left + anchorlabel.Width + anchorlabel.Margins.Right + label.Margins.Left;
			label.Text = "Nothing";
			label.Width = 100;
			label.Height = 20;
			Add(label);
			return;
		}
		List<Button> list = new List<Button>();
		int num = anchorlabel.Left + anchorlabel.Width + anchorlabel.Margins.Right;
		for (int i = 0; i < heldItems.Count; i++)
		{
			Button button = CreateDetailsButton(heldItems[i].Name(), heldItems[i]);
			button.Top = anchorlabel.Top;
			button.Top = 0;
			button.Left = i * 201;
			list.Add(button);
		}
		Panel panel = CreateGroupPanel(list[0], (list.Count == 1) ? null : list[1]);
		panel.Left = num;
		panel.Top = anchorlabel.Top;
		Add(panel);
	}

	private Control CreateEquipmentButton(EquipmentType equipType, int left, int top, int symmetryIndex)
	{
		List<BodySection> list = mCharacter.Body.EquipmentSlots[equipType];
		BodySection bodySection = list[symmetryIndex];
		if (bodySection.Status.HasFlag(BodySectionStatus.Missing))
		{
			Label label = new Label(Manager);
			label.Init();
			label.Alignment = Alignment.MiddleCenter;
			label.Top = top;
			label.Left = left;
			label.Text = "Missing";
			label.Width = 200;
			label.Height = 20;
			return label;
		}
		Button button;
		if (bodySection.Status.HasFlag(BodySectionStatus.Artificial))
		{
			button = CreateDetailsButton(bodySection.BodyPart.ProstheticPart.Name(), bodySection.BodyPart.ProstheticPart);
			button.Top = top;
			button.Left = left;
			return button;
		}
		if (bodySection.EquippedItem == null)
		{
			Label label = new Label(Manager);
			label.Init();
			label.Alignment = Alignment.MiddleCenter;
			label.Top = top;
			label.Left = left;
			label.Text = "Nothing";
			label.Width = 200;
			label.Height = 20;
			return label;
		}
		button = CreateDetailsButton(bodySection.EquippedItem.Name(), bodySection.EquippedItem);
		button.Top = top;
		button.Left = left;
		return button;
	}

	private Control CreateAdditionalEquipmentButton(EquipmentType equipType, int left, int top)
	{
		List<Item> list = mCharacter.Body.EquippedItemsInSlot(equipType);
		Item item = ((list.Count > 0) ? list[0] : null);
		if (item == null)
		{
			Label label = new Label(Manager);
			label.Init();
			label.Alignment = Alignment.MiddleCenter;
			label.Top = top;
			label.Left = left;
			label.Text = "Nothing";
			label.Width = 200;
			label.Height = 20;
			return label;
		}
		Button button = CreateDetailsButton(item.Name(), item);
		button.Top = top;
		button.Left = left;
		return button;
	}

	private Button CreateDetailsButton(string name, GameEntity ent)
	{
		Button button = new Button(Manager);
		button.Init();
		button.Text = name;
		button.Height = 20;
		button.Width = 200;
		button.Margins = new Margins(0, 1, 0, 1);
		button.Left = button.Margins.Left;
		button.Tag = ent;
		button.Click += delegate
		{
			((GameEntity)button.Tag).ShowDetailsUI();
		};
		return button;
	}
}
