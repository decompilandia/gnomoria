using System;
using Game.GUI.Controls;

namespace Game.GUI;

public class SquadPositionUI : TabbedWindowPanel
{
	private ComboBox mPositionBox;

	private UniformSlotUI mUniform;

	public SquadPositionUI(Manager manager)
		: base(manager)
	{
	}

	public override void SetupPanel()
	{
		mPositionBox = new ComboBox(Manager);
		mPositionBox.Init();
		mPositionBox.ReadOnly = false;
		mPositionBox.Left = mPositionBox.Margins.Left;
		mPositionBox.Top = mPositionBox.Margins.Top;
		mPositionBox.Width = 300;
		mPositionBox.TextChanged += delegate
		{
			if (mPositionBox.ItemIndex != -1)
			{
				SquadPosition squadPosition = GnomanEmpire.Instance.Fortress.Military.Positions[mPositionBox.ItemIndex];
				string value = (squadPosition.Name = ((mPositionBox.Text == "") ? " " : mPositionBox.Text));
				mPositionBox.Items[mPositionBox.ItemIndex] = value;
			}
		};
		foreach (SquadPosition position in GnomanEmpire.Instance.Fortress.Military.Positions)
		{
			mPositionBox.Items.Add(position.Name);
		}
		Add(mPositionBox);
		Button button = new Button(Manager);
		button.Init();
		button.Text = "New";
		button.Left = mPositionBox.Left + mPositionBox.Width + mPositionBox.Margins.Right + button.Margins.Left;
		button.Top = mPositionBox.Top;
		button.Height = mPositionBox.Height;
		button.Width = 100;
		button.Click += delegate
		{
			mPositionBox.Items.Clear();
			GnomanEmpire.Instance.Fortress.Military.AddPosition(new SquadPosition("New Position"));
			foreach (SquadPosition position2 in GnomanEmpire.Instance.Fortress.Military.Positions)
			{
				mPositionBox.Items.Add(position2.Name);
			}
			mPositionBox.ItemIndex = mPositionBox.Items.Count - 1;
		};
		Add(button);
		Button button2 = new Button(Manager);
		button2.Init();
		button2.Text = "Remove";
		button2.Left = button.Left + button.Width + button.Margins.Right + button2.Margins.Left;
		button2.Top = button.Top;
		button2.Height = mPositionBox.Height;
		button2.Width = 100;
		button2.Click += delegate
		{
			if (mPositionBox.ItemIndex != -1)
			{
				GnomanEmpire.Instance.Fortress.Military.RemovePosition(mPositionBox.ItemIndex);
				mPositionBox.Items.RemoveAt(mPositionBox.ItemIndex);
				if (mPositionBox.Items.Count > 0)
				{
					mPositionBox.ItemIndex = 0;
				}
				else
				{
					mPositionBox.ItemIndex = -1;
				}
			}
		};
		Add(button2);
		SquadPosition squadPos = null;
		Military military = GnomanEmpire.Instance.Fortress.Military;
		if (mPositionBox.ItemIndex >= 0 && mPositionBox.ItemIndex < military.Positions.Count)
		{
			squadPos = military.Positions[mPositionBox.ItemIndex];
		}
		Label label = new Label(Manager);
		label.Init();
		label.Left = label.Margins.Left;
		label.Top = mPositionBox.Top + mPositionBox.Height + mPositionBox.Margins.Bottom + label.Margins.Top;
		label.Text = "Perk";
		label.Width = 75;
		Add(label);
		ComboBox perkBox = new ComboBox(Manager);
		perkBox.Init();
		perkBox.Left = label.Left + label.Width + label.Margins.Right + perkBox.Margins.Left;
		perkBox.Top = mPositionBox.Top + mPositionBox.Height + mPositionBox.Margins.Bottom + perkBox.Margins.Top;
		perkBox.Width = 300;
		foreach (SquadPositionPerk value2 in Enum.GetValues(typeof(SquadPositionPerk)))
		{
			perkBox.Items.Add(new ListItem(SquadPosition.PerkName(value2), SquadPosition.PerkDescription(value2)));
		}
		perkBox.ItemIndexChanged += delegate
		{
			if (mPositionBox.ItemIndex >= 0 && mPositionBox.ItemIndex < military.Positions.Count)
			{
				squadPos = military.Positions[mPositionBox.ItemIndex];
			}
			if (squadPos != null)
			{
				squadPos.Perk = (SquadPositionPerk)perkBox.ItemIndex;
			}
		};
		Add(perkBox);
		Label label2 = new Label(Manager);
		label2.Init();
		label2.Left = label2.Margins.Left;
		label2.Top = label.Top + label.Height + label.Margins.Bottom + label2.Margins.Top;
		label2.Text = "Uniform";
		label2.Width = 75;
		Add(label2);
		mUniform = new UniformSlotUI(Manager);
		mUniform.mUniformBox.Left = label2.Left + label2.Width + label2.Margins.Right + mUniform.mUniformBox.Margins.Left;
		mUniform.mUniformBox.Top = label.Top + label.Height + label.Margins.Bottom + mUniform.mUniformBox.Margins.Top;
		Add(mUniform.mUniformBox);
		CheckBox pursueBox = new CheckBox(Manager);
		pursueBox.Init();
		pursueBox.Left = pursueBox.Margins.Left;
		pursueBox.Top = label2.Top + label2.Height + label2.Margins.Bottom + pursueBox.Margins.Top;
		pursueBox.Width = 200;
		pursueBox.Text = "Pursue lost targets";
		pursueBox.ToolTip.Text = "If line of sight with the target is lost,\nmove to the last known position";
		pursueBox.Click += delegate
		{
			if (mPositionBox.ItemIndex >= 0 && mPositionBox.ItemIndex < military.Positions.Count)
			{
				squadPos = military.Positions[mPositionBox.ItemIndex];
			}
			if (squadPos != null)
			{
				squadPos.PursueEnemies = pursueBox.Checked;
			}
		};
		Add(pursueBox);
		CheckBox maxRangeBox = new CheckBox(Manager);
		maxRangeBox.Init();
		maxRangeBox.Left = maxRangeBox.Margins.Left;
		maxRangeBox.Top = pursueBox.Top + pursueBox.Height + pursueBox.Margins.Bottom + maxRangeBox.Margins.Top;
		maxRangeBox.Width = 200;
		maxRangeBox.Text = "Maintain distance";
		maxRangeBox.ToolTip.Text = "Attempt to move to the maximum range of the current weapon";
		maxRangeBox.Click += delegate
		{
			if (mPositionBox.ItemIndex >= 0 && mPositionBox.ItemIndex < military.Positions.Count)
			{
				squadPos = military.Positions[mPositionBox.ItemIndex];
			}
			if (squadPos != null)
			{
				squadPos.StayAtMaxRange = maxRangeBox.Checked;
			}
		};
		Add(maxRangeBox);
		CheckBox retreatWhenBleedingBox = new CheckBox(Manager);
		retreatWhenBleedingBox.Init();
		retreatWhenBleedingBox.Left = retreatWhenBleedingBox.Margins.Left;
		retreatWhenBleedingBox.Top = maxRangeBox.Top + maxRangeBox.Height + maxRangeBox.Margins.Bottom + retreatWhenBleedingBox.Margins.Top;
		retreatWhenBleedingBox.Width = 200;
		retreatWhenBleedingBox.Text = "Retreat if bleeding";
		retreatWhenBleedingBox.ToolTip.Text = "Attempt to retreat during combat to stop bleeding";
		retreatWhenBleedingBox.Click += delegate
		{
			if (mPositionBox.ItemIndex >= 0 && mPositionBox.ItemIndex < military.Positions.Count)
			{
				squadPos = military.Positions[mPositionBox.ItemIndex];
			}
			if (squadPos != null)
			{
				squadPos.RetreatWhenBleeding = retreatWhenBleedingBox.Checked;
			}
		};
		Add(retreatWhenBleedingBox);
		CheckBox retreatToEquipBox = new CheckBox(Manager);
		retreatToEquipBox.Init();
		retreatToEquipBox.Left = retreatToEquipBox.Margins.Left;
		retreatToEquipBox.Top = retreatWhenBleedingBox.Top + retreatWhenBleedingBox.Height + retreatWhenBleedingBox.Margins.Bottom + retreatToEquipBox.Margins.Top;
		retreatToEquipBox.Width = 250;
		retreatToEquipBox.Text = "Retreat to equip uniform";
		retreatToEquipBox.ToolTip.Text = "Attempt to retreat during combat to equip weapons and armor";
		retreatToEquipBox.Click += delegate
		{
			if (mPositionBox.ItemIndex >= 0 && mPositionBox.ItemIndex < military.Positions.Count)
			{
				squadPos = military.Positions[mPositionBox.ItemIndex];
			}
			if (squadPos != null)
			{
				squadPos.RetreatToEquip = retreatToEquipBox.Checked;
			}
		};
		Add(retreatToEquipBox);
		CheckBox retreatToFillAmmo = new CheckBox(Manager);
		retreatToFillAmmo.Init();
		retreatToFillAmmo.Left = retreatToFillAmmo.Margins.Left;
		retreatToFillAmmo.Top = retreatToEquipBox.Top + retreatToEquipBox.Height + retreatToEquipBox.Margins.Bottom + retreatToFillAmmo.Margins.Top;
		retreatToFillAmmo.Width = 250;
		retreatToFillAmmo.Text = "Retreat to refill ammo";
		retreatToFillAmmo.ToolTip.Text = "Attempt to retreat during combat to refill ammo";
		retreatToFillAmmo.Click += delegate
		{
			if (mPositionBox.ItemIndex >= 0 && mPositionBox.ItemIndex < military.Positions.Count)
			{
				squadPos = military.Positions[mPositionBox.ItemIndex];
			}
			if (squadPos != null)
			{
				squadPos.RetreatToFillAmmo = retreatToFillAmmo.Checked;
			}
		};
		Add(retreatToFillAmmo);
		CheckBox assistBox = new CheckBox(Manager);
		assistBox.Init();
		assistBox.Left = assistBox.Margins.Left;
		assistBox.Top = retreatToFillAmmo.Top + retreatToFillAmmo.Height + retreatToFillAmmo.Margins.Bottom + assistBox.Margins.Top;
		assistBox.Width = 200;
		assistBox.Text = "Assist Squad Leader";
		assistBox.ToolTip.Text = "Always target the Squad Leader's target";
		assistBox.Click += delegate
		{
			if (mPositionBox.ItemIndex >= 0 && mPositionBox.ItemIndex < military.Positions.Count)
			{
				squadPos = military.Positions[mPositionBox.ItemIndex];
			}
			if (squadPos != null)
			{
				squadPos.AttackSquadLeaderTarget = assistBox.Checked;
			}
		};
		Add(assistBox);
		mPositionBox.ItemIndexChanged += delegate
		{
			if (mPositionBox.ItemIndex == -1)
			{
				mPositionBox.Text = "";
				mUniform.mUniformBox.Items.Clear();
				mUniform.mUniformBox.ItemIndex = -1;
				mUniform.mUniformBox.Text = "";
				perkBox.ItemIndex = 0;
				pursueBox.Checked = false;
				maxRangeBox.Checked = false;
				retreatWhenBleedingBox.Checked = false;
				retreatToEquipBox.Checked = false;
				retreatToFillAmmo.Checked = false;
				assistBox.Checked = false;
			}
			else
			{
				mUniform.SelectUniform(mPositionBox.ItemIndex);
				squadPos = military.Positions[mPositionBox.ItemIndex];
				perkBox.ItemIndex = (int)squadPos.Perk;
				pursueBox.Checked = squadPos.PursueEnemies;
				maxRangeBox.Checked = squadPos.StayAtMaxRange;
				retreatWhenBleedingBox.Checked = squadPos.RetreatWhenBleeding;
				retreatToEquipBox.Checked = squadPos.RetreatToEquip;
				retreatToFillAmmo.Checked = squadPos.RetreatToFillAmmo;
				assistBox.Checked = squadPos.AttackSquadLeaderTarget;
			}
		};
		mPositionBox.ItemIndex = 0;
	}

	public override void OnActivate()
	{
		mUniform.PopulateUniforms();
		mPositionBox.ItemIndex = 0;
	}
}
