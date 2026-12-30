using Game.GUI.Controls;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class SquadUI : TabbedWindowPanel
{
	private ComboBox mSquadBox;

	private FormationSlotUI mFormation;

	private MemberSlotUI[] mMembers;

	public SquadUI(Manager manager)
		: base(manager)
	{
	}

	public override void SetupPanel()
	{
		mSquadBox = new ComboBox(Manager);
		mSquadBox.Init();
		mSquadBox.ReadOnly = false;
		mSquadBox.Left = mSquadBox.Margins.Left;
		mSquadBox.Top = mSquadBox.Margins.Top;
		mSquadBox.Width = ClientWidth - mSquadBox.Left - mSquadBox.Margins.Right;
		mSquadBox.TextChanged += delegate
		{
			if (mSquadBox.ItemIndex != -1)
			{
				Squad squad3 = GnomanEmpire.Instance.Fortress.Military.Squads[mSquadBox.ItemIndex];
				string value = (squad3.Name = ((mSquadBox.Text == "") ? " " : mSquadBox.Text));
				mSquadBox.Items[mSquadBox.ItemIndex] = value;
			}
		};
		mSquadBox.ItemIndexChanged += delegate
		{
			if (mSquadBox.ItemIndex == -1)
			{
				mSquadBox.Text = "";
				mFormation.Clear();
				for (int l = 0; l < mMembers.Length; l++)
				{
					mMembers[l].mPositionBox.Items.Clear();
					mMembers[l].mPositionBox.ItemIndex = -1;
					mMembers[l].mPositionBox.Text = "";
				}
			}
			else
			{
				mFormation.SelectFormation(mSquadBox.ItemIndex);
				Squad squad2 = GnomanEmpire.Instance.Fortress.Military.Squads[mSquadBox.ItemIndex];
				for (uint num4 = 0u; num4 < squad2.Members.Length; num4++)
				{
					mMembers[num4].SelectMember(mSquadBox.ItemIndex, num4);
				}
			}
		};
		foreach (Squad squad4 in GnomanEmpire.Instance.Fortress.Military.Squads)
		{
			mSquadBox.Items.Add(squad4.Name);
		}
		Add(mSquadBox);
		Button button = new Button(Manager);
		button.Init();
		button.Text = "New Squad";
		button.Left = mSquadBox.Left;
		button.Top = mSquadBox.Top + mSquadBox.Height + mSquadBox.Margins.Bottom + button.Margins.Top;
		button.Height = mSquadBox.Height;
		button.Width = 125;
		button.Click += delegate
		{
			mSquadBox.Items.Clear();
			Faction playerFaction2 = GnomanEmpire.Instance.World.AIDirector.PlayerFaction;
			GnomanEmpire.Instance.Fortress.Military.AddSquad(new Squad(GnomanEmpire.Instance.GameDefs.LanguageSettings.RandomSquadName(playerFaction2.FactionDef.LanguageID)));
			foreach (Squad squad5 in GnomanEmpire.Instance.Fortress.Military.Squads)
			{
				mSquadBox.Items.Add(squad5.Name);
			}
			mSquadBox.ItemIndex = mSquadBox.Items.Count - 1;
		};
		Add(button);
		Button button2 = new Button(Manager);
		button2.Init();
		button2.Text = "Randomize Name";
		button2.Left = button.Left + button.Width + button.Margins.Right + button2.Margins.Left;
		button2.Top = button.Top;
		button2.Height = mSquadBox.Height;
		button2.Width = 150;
		button2.Click += delegate
		{
			Faction playerFaction = GnomanEmpire.Instance.World.AIDirector.PlayerFaction;
			mSquadBox.Text = GnomanEmpire.Instance.GameDefs.LanguageSettings.RandomSquadName(playerFaction.FactionDef.LanguageID);
		};
		Add(button2);
		Button button3 = new Button(Manager);
		button3.Init();
		button3.Text = "Disband";
		button3.Left = button2.Left + button2.Width + button2.Margins.Right + button3.Margins.Left;
		button3.Top = button.Top;
		button3.Height = mSquadBox.Height;
		button3.Width = 125;
		button3.Click += delegate
		{
			if (mSquadBox.ItemIndex != -1)
			{
				GnomanEmpire.Instance.Fortress.Military.RemoveSquad(mSquadBox.ItemIndex);
				mSquadBox.Items.RemoveAt(mSquadBox.ItemIndex);
				if (mSquadBox.Items.Count > 0)
				{
					mSquadBox.ItemIndex = 0;
				}
				else
				{
					mSquadBox.ItemIndex = -1;
				}
			}
		};
		Add(button3);
		Panel panel = new Panel(Manager);
		panel.Init();
		panel.Left = panel.Margins.Left;
		panel.Top = button.Top + button.Height + button.Margins.Bottom + panel.Margins.Top;
		panel.Width = ClientWidth - ClientMargins.Horizontal - panel.Margins.Horizontal;
		panel.Height = Height - ClientMargins.Bottom - panel.Top;
		panel.Color = Color.Transparent;
		Add(panel);
		int num = 0;
		Label label = new Label(Manager);
		label.Init();
		label.Text = "Formation";
		label.Left = label.Margins.Left;
		num = (label.Top = num + label.Margins.Top);
		num += label.Height + label.Margins.Bottom;
		label.Width = 125;
		panel.Add(label);
		mFormation = new FormationSlotUI(Manager);
		mFormation.mFormationBox.Left = label.Left + label.Width + label.Margins.Right + mFormation.mFormationBox.Margins.Left;
		mFormation.mFormationBox.Top = label.Top;
		panel.Add(mFormation.mFormationBox);
		mMembers = new MemberSlotUI[5];
		mFormation.mPositionLabels = new Label[5];
		for (int i = 0; i < mMembers.Length; i++)
		{
			MemberSlotUI memberSlot = new MemberSlotUI(Manager);
			mMembers[i] = memberSlot;
			memberSlot.mPositionBox.Left = memberSlot.mPositionBox.Margins.Left;
			num += memberSlot.mPositionBox.Margins.Top;
			memberSlot.mPositionBox.Top = num;
			num += memberSlot.mPositionBox.Height + memberSlot.mPositionBox.Margins.Bottom;
			memberSlot.mPositionBox.Tag = i;
			memberSlot.mPositionBox.ItemIndexChanged += delegate
			{
				if (memberSlot.mPositionBox.ItemIndex != -1 && memberSlot.mPositionBox.ItemIndex != 0)
				{
					int num3 = (int)memberSlot.mPositionBox.Tag;
					Squad squad = GnomanEmpire.Instance.Fortress.Military.Squads[memberSlot.SquadIndex];
					for (int j = 0; j < mMembers.Length; j++)
					{
						if (j != num3 && memberSlot.SquadIndex == mMembers[j].SquadIndex && squad.Members[j] == null && mMembers[j].mPositionBox.ItemIndex != 0)
						{
							mMembers[j].mPositionBox.ItemIndex = 0;
						}
					}
					for (int k = 0; k < mMembers.Length; k++)
					{
						mMembers[k].RepopulateMembers();
					}
					if (memberSlot.mPositionBox.ItemIndex >= 1 && memberSlot.mPositionBox.ItemIndex < memberSlot.mPositionBox.Items.Count)
					{
						memberSlot.mPositionBox.Text = memberSlot.IndexToCharacter[memberSlot.mPositionBox.ItemIndex - 1].NameAndTitle();
					}
				}
			};
			panel.Add(memberSlot.mPositionBox);
			mFormation.mPositionLabels[i] = new Label(Manager);
			mFormation.mPositionLabels[i].Init();
			mFormation.mPositionLabels[i].Width = ClientWidth - mFormation.mPositionLabels[i].Left - mFormation.mPositionLabels[i].Margins.Right;
			mFormation.mPositionLabels[i].Left = memberSlot.mPositionBox.Left + memberSlot.mPositionBox.Width + memberSlot.mPositionBox.Margins.Right + mFormation.mPositionLabels[i].Margins.Left;
			mFormation.mPositionLabels[i].Top = memberSlot.mPositionBox.Top;
			panel.Add(mFormation.mPositionLabels[i]);
		}
		mSquadBox.ItemIndex = 0;
	}

	public override void OnActivate()
	{
		mFormation.PopulateFormations();
		MemberSlotUI[] array = mMembers;
		foreach (MemberSlotUI memberSlotUI in array)
		{
			memberSlotUI.PopulateMembers();
		}
		mSquadBox.ItemIndex = 0;
	}
}
