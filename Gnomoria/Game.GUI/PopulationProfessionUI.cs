using System.Collections.Generic;
using Game.GUI.Controls;
using GameLibrary;

namespace Game.GUI;

public class PopulationProfessionUI : TabbedWindowPanel
{
	private Profession mSelectedProfession;

	private List<CheckBox> mSkillBoxes;

	private ComboBox mUniformBox;

	private ListBox mJobPriorityList;

	public PopulationProfessionUI(Manager manager)
		: base(manager)
	{
		mSelectedProfession = null;
	}

	public override void SetupPanel()
	{
		ComboBox professionBox = new ComboBox(Manager);
		professionBox.Init();
		professionBox.ReadOnly = false;
		professionBox.Left = professionBox.Margins.Left;
		professionBox.Top = professionBox.Margins.Top;
		professionBox.Width = 200;
		professionBox.MaxItems = 10;
		professionBox.TextChanged += delegate
		{
			if (professionBox.ItemIndex != -1)
			{
				Profession profession = GnomanEmpire.Instance.Fortress.Professions[professionBox.ItemIndex];
				string value = (profession.Title = ((professionBox.Text == "") ? " " : professionBox.Text));
				professionBox.Items[professionBox.ItemIndex] = value;
			}
		};
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		professionBox.ItemIndexChanged += delegate
		{
			if (professionBox.ItemIndex == -1)
			{
				mSelectedProfession = null;
				professionBox.Text = "";
				foreach (CheckBox mSkillBox in mSkillBoxes)
				{
					mSkillBox.Enabled = false;
					mSkillBox.Checked = false;
				}
				mUniformBox.ItemIndex = 0;
				mJobPriorityList.Items.Clear();
			}
			else
			{
				mSelectedProfession = GnomanEmpire.Instance.Fortress.Professions[professionBox.ItemIndex];
				List<string> laborSkills2 = gameDefs.CharacterSettings.LaborSkills;
				for (int j = 0; j < laborSkills2.Count; j++)
				{
					mSkillBoxes[j].Enabled = true;
					mSkillBoxes[j].Checked = mSelectedProfession.AllowedSkills.IsSkillAllowed(laborSkills2[j]);
				}
				SetUniform();
				mJobPriorityList.Items.Clear();
				foreach (JobGroup item in mSelectedProfession.JobGroupOrder)
				{
					mJobPriorityList.Items.Add(item.ToString());
				}
				mJobPriorityList.ItemIndex = -1;
			}
		};
		foreach (Profession profession2 in GnomanEmpire.Instance.Fortress.Professions)
		{
			professionBox.Items.Add(profession2.Title);
		}
		Add(professionBox);
		Button button = new Button(Manager);
		button.Init();
		button.Text = "New";
		button.Left = professionBox.Left + professionBox.Width + professionBox.Margins.Right + button.Margins.Left;
		button.Top = professionBox.Top;
		button.Height = professionBox.Height;
		button.Width = 100;
		button.Click += delegate
		{
			professionBox.Items.Clear();
			GnomanEmpire.Instance.Fortress.AddProfession(new Profession("New Profession"));
			foreach (Profession profession3 in GnomanEmpire.Instance.Fortress.Professions)
			{
				professionBox.Items.Add(profession3.Title);
			}
			professionBox.ItemIndex = professionBox.Items.Count - 1;
		};
		Add(button);
		Button button2 = new Button(Manager);
		button2.Init();
		button2.Text = "Remove";
		button2.Left = button.Left + button.Width + button.Margins.Right + button2.Margins.Left;
		button2.Top = button.Top;
		button2.Height = professionBox.Height;
		button2.Width = 100;
		button2.Click += delegate
		{
			if (professionBox.ItemIndex != -1)
			{
				GnomanEmpire.Instance.Fortress.RemoveProfession(professionBox.ItemIndex);
				professionBox.Items.RemoveAt(professionBox.ItemIndex);
				if (professionBox.Items.Count > 0)
				{
					professionBox.ItemIndex = 0;
				}
				else
				{
					professionBox.ItemIndex = -1;
				}
			}
		};
		Add(button2);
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
		skillsPanel.Top = professionBox.Top + professionBox.Height + professionBox.Margins.Bottom + skillsPanel.Margins.Top;
		skillsPanel.Width = ClientWidth / 2 - skillsPanel.Left - skillsPanel.Margins.Right;
		skillsPanel.Height = Height - ClientMargins.Vertical - skillsPanel.Top - skillsPanel.Margins.Bottom;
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
		Label label = new Label(Manager);
		label.Init();
		label.Left = skillsPanel.Left + skillsPanel.Width + skillsPanel.Margins.Right + label.Margins.Left;
		label.Top = skillsPanel.Top;
		label.Text = "Uniform";
		label.Width = 150;
		label.Height = 20;
		label.Margins = new Margins(4, 4, 4, 0);
		label.Anchor = Anchors.Top | Anchors.Right;
		Add(label);
		mUniformBox = new ComboBox(Manager);
		mUniformBox.Init();
		mUniformBox.Top = label.Top + label.Height + label.Margins.Bottom + mUniformBox.Margins.Top;
		mUniformBox.Left = label.Left;
		mUniformBox.Width = ClientWidth - label.Left - mUniformBox.Margins.Right;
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
			if (mUniformBox.ItemIndex != -1 && mSelectedProfession != null)
			{
				if (mUniformBox.ItemIndex == 0)
				{
					mSelectedProfession.UseDefaultUniform();
				}
				else if (mUniformBox.ItemIndex == 1)
				{
					mSelectedProfession.RemoveUniform();
				}
				else
				{
					mSelectedProfession.SetUniform(GnomanEmpire.Instance.Fortress.Military.Uniforms[mUniformBox.ItemIndex - 2]);
				}
			}
		};
		Add(mUniformBox);
		Label label2 = new Label(Manager);
		label2.Init();
		label2.Left = label.Left;
		label2.Top = mUniformBox.Top + mUniformBox.Height + mUniformBox.Margins.Bottom + label2.Margins.Top;
		label2.Text = "Job Type Priority";
		label2.Width = 150;
		label2.Height = 20;
		label2.Anchor = Anchors.Top | Anchors.Right;
		Add(label2);
		mJobPriorityList = new ListBox(Manager);
		mJobPriorityList.Init();
		mJobPriorityList.Left = label2.Left;
		mJobPriorityList.Top = label2.Top + label2.Height + mJobPriorityList.Margins.Top;
		mJobPriorityList.Width = ClientWidth - mJobPriorityList.Left - mJobPriorityList.Margins.Right - 108;
		mJobPriorityList.Height = ClientHeight - mJobPriorityList.Top - mJobPriorityList.Margins.Bottom;
		mJobPriorityList.Anchor = Anchors.Vertical | Anchors.Right;
		mJobPriorityList.HideSelection = false;
		Add(mJobPriorityList);
		Button button3 = new Button(Manager);
		button3.Init();
		button3.Left = mJobPriorityList.Left + mJobPriorityList.Width + mJobPriorityList.Margins.Right + button3.Margins.Left;
		button3.Top = mJobPriorityList.Top;
		button3.Width = 100;
		button3.Text = "Move Up";
		button3.Anchor = Anchors.Top | Anchors.Right;
		button3.Click += delegate
		{
			if (mJobPriorityList.ItemIndex > 0)
			{
				JobGroup jobGroup2 = mSelectedProfession.JobGroupOrder[mJobPriorityList.ItemIndex];
				mSelectedProfession.JobGroupOrder.RemoveAt(mJobPriorityList.ItemIndex);
				mSelectedProfession.JobGroupOrder.Insert(mJobPriorityList.ItemIndex - 1, jobGroup2);
				mJobPriorityList.Items.RemoveAt(mJobPriorityList.ItemIndex);
				mJobPriorityList.Items.Insert(mJobPriorityList.ItemIndex - 1, jobGroup2);
				mJobPriorityList.ItemIndex -= 1;
			}
		};
		Add(button3);
		Button button4 = new Button(Manager);
		button4.Init();
		button4.Left = mJobPriorityList.Left + mJobPriorityList.Width + mJobPriorityList.Margins.Right + button4.Margins.Left;
		button4.Top = button3.Top + button3.Height + button3.Margins.Bottom + button4.Margins.Top;
		button4.Width = 100;
		button4.Text = "Move Down";
		button4.Anchor = Anchors.Top | Anchors.Right;
		button4.Click += delegate
		{
			if (mJobPriorityList.ItemIndex != mJobPriorityList.Items.Count - 1 && mJobPriorityList.ItemIndex != -1)
			{
				JobGroup jobGroup = mSelectedProfession.JobGroupOrder[mJobPriorityList.ItemIndex];
				mSelectedProfession.JobGroupOrder.RemoveAt(mJobPriorityList.ItemIndex);
				mSelectedProfession.JobGroupOrder.Insert(mJobPriorityList.ItemIndex + 1, jobGroup);
				mJobPriorityList.Items.RemoveAt(mJobPriorityList.ItemIndex);
				mJobPriorityList.Items.Insert(mJobPriorityList.ItemIndex + 1, jobGroup);
				mJobPriorityList.ItemIndex += 1;
			}
		};
		Add(button4);
		professionBox.ItemIndex = 0;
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
		checkBox.Text = gameDefs.SkillDef(skillID).Name;
		checkBox.Margins = new Margins(3);
		checkBox.Width = Width - ClientMargins.Horizontal;
		checkBox.Checked = mSelectedProfession != null && mSelectedProfession.AllowedSkills.IsSkillAllowed(skillID);
		checkBox.Tag = skillID;
		checkBox.CheckedChanged += delegate
		{
			if (mSelectedProfession != null)
			{
				if (checkBox.Checked)
				{
					mSelectedProfession.AllowedSkills.AddSkill((string)checkBox.Tag);
				}
				else
				{
					mSelectedProfession.AllowedSkills.RemoveSkill((string)checkBox.Tag);
				}
			}
		};
		int index = gameDefs.CharacterSettings.LaborSkills.IndexOf(skillID);
		mSkillBoxes[index] = checkBox;
		return checkBox;
	}

	private void SetUniform()
	{
		if (mSelectedProfession == null)
		{
			mUniformBox.ItemIndex = 0;
			return;
		}
		if (mSelectedProfession.IsUsingDefaultUniform)
		{
			mUniformBox.ItemIndex = 0;
			return;
		}
		if (mSelectedProfession.Uniform == null)
		{
			mUniformBox.ItemIndex = 1;
			return;
		}
		Military military = GnomanEmpire.Instance.Fortress.Military;
		for (int i = 0; i < military.Uniforms.Count; i++)
		{
			if (mSelectedProfession.Uniform == military.Uniforms[i])
			{
				mUniformBox.ItemIndex = i + 2;
				break;
			}
		}
	}
}
