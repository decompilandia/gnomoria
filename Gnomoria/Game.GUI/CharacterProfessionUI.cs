using System.Collections.Generic;
using Game.GUI.Controls;
using GameLibrary;

namespace Game.GUI;

internal class CharacterProfessionUI : TabbedWindowPanel
{
	private Character mCharacter;

	private List<CheckBox> mSkillBoxes;

	private ComboBox mProfessionBox;

	private ComboBox mUniformBox;

	private ListBox mJobPriorityList;

	public CharacterProfessionUI(Manager manager, Character character)
		: base(manager)
	{
		mCharacter = character;
	}

	public override void SetupPanel()
	{
		Label label = new Label(Manager);
		label.Init();
		label.Text = "Profession:";
		label.Left = label.Margins.Left;
		label.Top = label.Margins.Top;
		label.Width = 125;
		Add(label);
		bool flag = !GnomanEmpire.Instance.Fortress.Professions.Contains(mCharacter.Mind.Profession);
		mProfessionBox = new ComboBox(Manager);
		mProfessionBox.Init();
		mProfessionBox.ReadOnly = !flag;
		mProfessionBox.Left = label.Left + label.Width + label.Margins.Right + mProfessionBox.Margins.Left;
		mProfessionBox.Top = label.Top;
		mProfessionBox.Width = 200;
		mProfessionBox.TextChanged += delegate
		{
			if (mProfessionBox.ItemIndex != -1 && !GnomanEmpire.Instance.Fortress.Professions.Contains(mCharacter.Mind.Profession))
			{
				string text = ((mProfessionBox.Text == "") ? " " : mProfessionBox.Text);
				mCharacter.Mind.Profession.Title = text;
				mProfessionBox.Items[0] = text;
			}
		};
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		mProfessionBox.ItemIndexChanged += delegate
		{
			if (mProfessionBox.ItemIndex != -1)
			{
				bool flag2 = !GnomanEmpire.Instance.Fortress.Professions.Contains(mCharacter.Mind.Profession);
				if (mProfessionBox.ItemIndex == 0 && flag2)
				{
					PopulateJobPriorityList();
				}
				else
				{
					int index = (flag2 ? (mProfessionBox.ItemIndex - 1) : mProfessionBox.ItemIndex);
					mProfessionBox.ReadOnly = true;
					mCharacter.Mind.Profession = GnomanEmpire.Instance.Fortress.Professions[index];
					List<string> laborSkills2 = gameDefs.CharacterSettings.LaborSkills;
					for (int j = 0; j < laborSkills2.Count; j++)
					{
						mSkillBoxes[j].Checked = mCharacter.Mind.Profession.AllowedSkills.IsSkillAllowed(laborSkills2[j]);
					}
					SetUniform();
					if (flag2)
					{
						mProfessionBox.Items.RemoveAt(0);
					}
					PopulateJobPriorityList();
				}
			}
		};
		if (flag)
		{
			mProfessionBox.Items.Add(mCharacter.Mind.Profession.Title);
		}
		foreach (Profession profession in GnomanEmpire.Instance.Fortress.Professions)
		{
			mProfessionBox.Items.Add(profession.Title);
		}
		Add(mProfessionBox);
		List<string> laborSkills = gameDefs.CharacterSettings.LaborSkills;
		mSkillBoxes = new List<CheckBox>(laborSkills.Count);
		for (int i = 0; i < laborSkills.Count; i++)
		{
			mSkillBoxes.Add(null);
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		LoweredPanel skillsPanel = new LoweredPanel(Manager);
		skillsPanel.Init();
		skillsPanel.Anchor = Anchors.All;
		skillsPanel.Left = skillsPanel.Margins.Left;
		skillsPanel.Top = label.Top + label.Height + label.Margins.Bottom + skillsPanel.Margins.Top;
		skillsPanel.Width = ClientWidth / 2 - skillsPanel.Left - skillsPanel.Margins.Right;
		skillsPanel.Height = Height - skillsPanel.Top - skillsPanel.Margins.Bottom;
		skillsPanel.AutoScroll = true;
		skillsPanel.HorizontalScrollBarEnabled = false;
		Add(skillsPanel);
		CheckBoxTree checkBoxTree = BuildCheckboxes();
		checkBoxTree.Width = skillsPanel.Width;
		skillsPanel.Add(checkBoxTree);
		checkBoxTree.Resize += delegate
		{
			skillsPanel.Refresh();
		};
		Label label2 = new Label(Manager);
		label2.Init();
		label2.Left = skillsPanel.Left + skillsPanel.Width + skillsPanel.Margins.Right + label2.Margins.Left;
		label2.Top = skillsPanel.Top;
		label2.Text = "Uniform";
		label2.Width = 150;
		label2.Height = 20;
		label2.Margins = new Margins(4, 4, 4, 0);
		label2.Anchor = Anchors.Top | Anchors.Right;
		Add(label2);
		mUniformBox = new ComboBox(Manager);
		mUniformBox.Init();
		mUniformBox.Top = label2.Top + label2.Height + label2.Margins.Bottom + mUniformBox.Margins.Top;
		mUniformBox.Left = label2.Left;
		mUniformBox.Width = ClientWidth - label2.Left - mUniformBox.Margins.Right;
		mUniformBox.Anchor = Anchors.Top | Anchors.Right;
		mUniformBox.Items.Clear();
		mUniformBox.Items.Add("Default");
		mUniformBox.Items.Add("None");
		foreach (Uniform uniform in GnomanEmpire.Instance.Fortress.Military.Uniforms)
		{
			mUniformBox.Items.Add(uniform.Name);
		}
		SetUniform();
		mUniformBox.ItemIndexChanged += delegate
		{
			if (mUniformBox.ItemIndex != -1 && mCharacter.Mind.Profession != null)
			{
				if (GnomanEmpire.Instance.Fortress.Professions.Contains(mCharacter.Mind.Profession))
				{
					switch (mUniformBox.ItemIndex)
					{
					case 0:
						if (mCharacter.Mind.Profession.IsUsingDefaultUniform)
						{
							return;
						}
						break;
					case 1:
						if (!mCharacter.Mind.Profession.IsUsingDefaultUniform && mCharacter.Mind.Profession.Uniform == null)
						{
							return;
						}
						break;
					default:
						if (GnomanEmpire.Instance.Fortress.Military.Uniforms[mUniformBox.ItemIndex - 2] == mCharacter.Mind.Profession.Uniform)
						{
							return;
						}
						break;
					}
					CreateCustomProfession();
				}
				if (mUniformBox.ItemIndex == 0)
				{
					mCharacter.Mind.Profession.UseDefaultUniform();
				}
				else if (mUniformBox.ItemIndex == 1)
				{
					mCharacter.Mind.Profession.RemoveUniform();
				}
				else
				{
					mCharacter.Mind.Profession.SetUniform(GnomanEmpire.Instance.Fortress.Military.Uniforms[mUniformBox.ItemIndex - 2]);
				}
			}
		};
		Add(mUniformBox);
		Label label3 = new Label(Manager);
		label3.Init();
		label3.Left = label2.Left;
		label3.Top = mUniformBox.Top + mUniformBox.Height + mUniformBox.Margins.Bottom + label3.Margins.Top;
		label3.Text = "Job Type Priority";
		label3.Width = 150;
		label3.Height = 20;
		label3.Anchor = Anchors.Top | Anchors.Right;
		Add(label3);
		mJobPriorityList = new ListBox(Manager);
		mJobPriorityList.Init();
		mJobPriorityList.Left = label3.Left;
		mJobPriorityList.Top = label3.Top + label3.Height + mJobPriorityList.Margins.Top;
		mJobPriorityList.Width = ClientWidth - mJobPriorityList.Left - mJobPriorityList.Margins.Right - 108;
		mJobPriorityList.Height = ClientHeight - mJobPriorityList.Top - mJobPriorityList.Margins.Bottom;
		mJobPriorityList.Anchor = Anchors.Vertical | Anchors.Right;
		mJobPriorityList.HideSelection = false;
		Add(mJobPriorityList);
		Button button = new Button(Manager);
		button.Init();
		button.Left = mJobPriorityList.Left + mJobPriorityList.Width + mJobPriorityList.Margins.Right + button.Margins.Left;
		button.Top = mJobPriorityList.Top;
		button.Width = 100;
		button.Text = "Move Up";
		button.Anchor = Anchors.Top | Anchors.Right;
		button.Click += delegate
		{
			if (mJobPriorityList.ItemIndex > 0)
			{
				if (GnomanEmpire.Instance.Fortress.Professions.Contains(mCharacter.Mind.Profession))
				{
					int itemIndex2 = mJobPriorityList.ItemIndex;
					CreateCustomProfession();
					mJobPriorityList.ItemIndex = itemIndex2;
				}
				JobGroup jobGroup2 = mCharacter.Mind.Profession.JobGroupOrder[mJobPriorityList.ItemIndex];
				mCharacter.Mind.Profession.JobGroupOrder.RemoveAt(mJobPriorityList.ItemIndex);
				mCharacter.Mind.Profession.JobGroupOrder.Insert(mJobPriorityList.ItemIndex - 1, jobGroup2);
				mJobPriorityList.Items.RemoveAt(mJobPriorityList.ItemIndex);
				mJobPriorityList.Items.Insert(mJobPriorityList.ItemIndex - 1, jobGroup2);
				mJobPriorityList.ItemIndex -= 1;
			}
		};
		Add(button);
		Button button2 = new Button(Manager);
		button2.Init();
		button2.Left = mJobPriorityList.Left + mJobPriorityList.Width + mJobPriorityList.Margins.Right + button2.Margins.Left;
		button2.Top = button.Top + button.Height + button.Margins.Bottom + button2.Margins.Top;
		button2.Width = 100;
		button2.Text = "Move Down";
		button2.Anchor = Anchors.Top | Anchors.Right;
		button2.Click += delegate
		{
			if (mJobPriorityList.ItemIndex != mJobPriorityList.Items.Count - 1 && mJobPriorityList.ItemIndex != -1)
			{
				if (GnomanEmpire.Instance.Fortress.Professions.Contains(mCharacter.Mind.Profession))
				{
					int itemIndex = mJobPriorityList.ItemIndex;
					CreateCustomProfession();
					mJobPriorityList.ItemIndex = itemIndex;
				}
				JobGroup jobGroup = mCharacter.Mind.Profession.JobGroupOrder[mJobPriorityList.ItemIndex];
				mCharacter.Mind.Profession.JobGroupOrder.RemoveAt(mJobPriorityList.ItemIndex);
				mCharacter.Mind.Profession.JobGroupOrder.Insert(mJobPriorityList.ItemIndex + 1, jobGroup);
				mJobPriorityList.Items.RemoveAt(mJobPriorityList.ItemIndex);
				mJobPriorityList.Items.Insert(mJobPriorityList.ItemIndex + 1, jobGroup);
				mJobPriorityList.ItemIndex += 1;
			}
		};
		Add(button2);
		if (flag)
		{
			mProfessionBox.ItemIndex = 0;
		}
		else
		{
			mProfessionBox.ItemIndex = GnomanEmpire.Instance.Fortress.Professions.IndexOf(mCharacter.Mind.Profession);
		}
	}

	private CheckBoxTree BuildCheckboxes()
	{
		ProfessionMenuSettings professionMenuSettings = GnomanEmpire.Instance.GameDefs.ProfessionMenuSettings;
		CheckBoxTree checkBoxTree = new CheckBoxTree(Manager);
		checkBoxTree.Left = checkBoxTree.Margins.Left;
		checkBoxTree.Top = checkBoxTree.Margins.Top;
		checkBoxTree.Expanded = true;
		checkBoxTree.Anchor = Anchors.Horizontal | Anchors.Top;
		foreach (ProfessionMenuSettings.MenuItem menuItem in professionMenuSettings.MenuItems)
		{
			CheckBoxTree checkBoxTree2 = new CheckBoxTree(Manager);
			checkBoxTree2.Width = Width - ClientMargins.Horizontal;
			checkBoxTree2.Text = menuItem.Text;
			foreach (string skillID in menuItem.SkillIDs)
			{
				checkBoxTree2.AddChild(CreateCheckBox(skillID));
			}
			checkBoxTree.AddChild(checkBoxTree2);
			checkBoxTree2.EvaluateState();
		}
		return checkBoxTree;
	}

	private CheckBox CreateCheckBox(string skillID)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		CheckBox checkBox = new CheckBox(Manager);
		checkBox.Init();
		checkBox.Text = $"({mCharacter.SkillLevel(skillID)}) {gameDefs.SkillDef(skillID).Name}";
		checkBox.Margins = new Margins(3);
		checkBox.Width = Width - ClientMargins.Horizontal;
		checkBox.Checked = mCharacter.Mind.IsSkillAllowed(skillID);
		checkBox.Tag = skillID;
		checkBox.CheckedChanged += delegate
		{
			if (GnomanEmpire.Instance.Fortress.Professions.Contains(mCharacter.Mind.Profession))
			{
				if ((checkBox.Checked && mCharacter.Mind.Profession.AllowedSkills.IsSkillAllowed((string)checkBox.Tag)) || (!checkBox.Checked && !mCharacter.Mind.Profession.AllowedSkills.IsSkillAllowed((string)checkBox.Tag)))
				{
					return;
				}
				CreateCustomProfession();
			}
			if (checkBox.Checked)
			{
				mCharacter.Mind.Profession.AllowedSkills.AddSkill((string)checkBox.Tag);
			}
			else
			{
				mCharacter.Mind.Profession.AllowedSkills.RemoveSkill((string)checkBox.Tag);
			}
		};
		int index = gameDefs.CharacterSettings.LaborSkills.IndexOf(skillID);
		mSkillBoxes[index] = checkBox;
		return checkBox;
	}

	private void CreateCustomProfession()
	{
		Profession profession = mCharacter.Mind.Profession;
		mCharacter.Mind.Profession = new Profession("Custom");
		mCharacter.Mind.Profession.AllowedSkills = new SkillGroup(profession.AllowedSkills.AllowedSkills);
		mProfessionBox.Items.Clear();
		mProfessionBox.Items.Add(mCharacter.Mind.Profession.Title);
		foreach (Profession profession2 in GnomanEmpire.Instance.Fortress.Professions)
		{
			mProfessionBox.Items.Add(profession2.Title);
		}
		mProfessionBox.ReadOnly = false;
		mProfessionBox.ItemIndex = 0;
		mUniformBox.ItemIndex = 0;
	}

	private void SetUniform()
	{
		if (mCharacter.Mind.Profession == null)
		{
			mUniformBox.ItemIndex = 0;
			return;
		}
		if (mCharacter.Mind.Profession.IsUsingDefaultUniform)
		{
			mUniformBox.ItemIndex = 0;
			return;
		}
		if (mCharacter.Mind.Profession.Uniform == null)
		{
			mUniformBox.ItemIndex = 1;
			return;
		}
		Military military = GnomanEmpire.Instance.Fortress.Military;
		for (int i = 0; i < military.Uniforms.Count; i++)
		{
			if (mCharacter.Mind.Profession.Uniform == military.Uniforms[i])
			{
				mUniformBox.ItemIndex = i + 2;
				break;
			}
		}
	}

	private void PopulateJobPriorityList()
	{
		mJobPriorityList.Items.Clear();
		foreach (JobGroup item in mCharacter.Mind.Profession.JobGroupOrder)
		{
			mJobPriorityList.Items.Add(item.ToString());
		}
		mJobPriorityList.ItemIndex = -1;
	}
}
