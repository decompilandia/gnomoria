using System.Collections.Generic;
using Game.GUI.Controls;

namespace Game.GUI;

public class PopulationOverviewUI : TabbedWindowPanel
{
	private List<Label> mWorkerLabels;

	private Panel mTaskPanel;

	public PopulationOverviewUI(Manager manager)
		: base(manager)
	{
	}

	public override void SetupPanel()
	{
		Faction playerFaction = GnomanEmpire.Instance.World.AIDirector.PlayerFaction;
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Label label = new Label(Manager);
		label.Init();
		label.Text = $"Population: {playerFaction.Members.Count}";
		label.Left = label.Margins.Left;
		label.Top = label.Margins.Top;
		label.Width = 200;
		label.Height = 20;
		Add(label);
		Label label2 = new Label(Manager);
		label2.Init();
		label2.Text = $"Deceased: {playerFaction.DeceasedMembers.Count}";
		label2.Left = label.Left;
		label2.Top = label.Top + label.Height;
		label2.Width = 200;
		label2.Height = 20;
		Add(label2);
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<uint, Character> member in playerFaction.Members)
		{
			if (member.Value.Job == null && !member.Value.Body.IsSleeping)
			{
				num++;
			}
			if (!member.Value.IsHealthy())
			{
				num2++;
			}
		}
		Label label3 = new Label(Manager);
		label3.Init();
		label3.Text = $"Idle: {num}";
		label3.Left = label.Left;
		label3.Top = label2.Top + label2.Height;
		label3.Width = 200;
		label3.Height = 20;
		Add(label3);
		Label label4 = new Label(Manager);
		label4.Init();
		label4.Text = $"Injured: {num2}";
		label4.Left = label.Left;
		label4.Top = label3.Top + label3.Height;
		label4.Width = 200;
		label4.Height = 20;
		Add(label4);
		Label label5 = new Label(Manager);
		label5.Init();
		label5.Text = "Default Uniform";
		label5.Left = label.Left;
		label5.Top = label4.Top + label4.Height + label4.Margins.Bottom + label5.Margins.Top;
		label5.Width = 200;
		label5.Height = 20;
		Add(label5);
		ComboBox uniformBox = new ComboBox(Manager);
		uniformBox.Init();
		uniformBox.Top = label5.Top + label5.Height + label5.Margins.Bottom;
		uniformBox.Left = label5.Left;
		uniformBox.Width = 200;
		uniformBox.Items.Clear();
		uniformBox.Items.Add("None");
		foreach (Uniform uniform in GnomanEmpire.Instance.Fortress.Military.Uniforms)
		{
			uniformBox.Items.Add(uniform.Name);
		}
		uniformBox.ItemIndex = 0;
		Military military = GnomanEmpire.Instance.Fortress.Military;
		for (int i = 0; i < military.Uniforms.Count; i++)
		{
			if (military.DefaultUniform == military.Uniforms[i])
			{
				uniformBox.ItemIndex = i + 1;
				break;
			}
		}
		uniformBox.ItemIndexChanged += delegate
		{
			if (uniformBox.ItemIndex == 0)
			{
				military.DefaultUniform = null;
			}
			else
			{
				military.DefaultUniform = military.Uniforms[uniformBox.ItemIndex - 1];
			}
		};
		Add(uniformBox);
		Label label6 = new Label(Manager);
		label6.Init();
		label6.Text = "Population Cap";
		label6.Left = label.Left;
		label6.Top = uniformBox.Top + uniformBox.Height + uniformBox.Margins.Bottom + label6.Margins.Top;
		label6.Width = 200;
		label6.Height = 20;
		Add(label6);
		TextBox popCapBox = new TextBox(Manager);
		popCapBox.Init();
		popCapBox.Text = playerFaction.PopulationCap.ToString();
		popCapBox.Width = 200;
		popCapBox.Left = label.Left;
		popCapBox.Top = label6.Top + label6.Height + label6.Margins.Bottom;
		popCapBox.Enabled = false;
		popCapBox.ToolTip.Text = "A setting of 0 will have no cap.";
		popCapBox.TextChanged += delegate
		{
			if (uint.TryParse(popCapBox.Text, out var result))
			{
				if (result < 0)
				{
					popCapBox.Text = "0";
					result = 0u;
				}
				playerFaction.PopulationCap = result;
			}
			else if (popCapBox.Text != "")
			{
				popCapBox.Text = playerFaction.PopulationCap.ToString();
			}
		};
		Add(popCapBox);
		int num3 = 204;
		int num4 = label.Top;
		mWorkerLabels = new List<Label>();
		Label label7 = new Label(Manager);
		label7.Init();
		label7.Left = num3 + label7.Margins.Left;
		label7.Top = num4;
		label7.Width = 150;
		label7.Height = 20;
		label7.Text = "Assigned Skills";
		Add(label7);
		mTaskPanel = new LoweredPanel(Manager);
		mTaskPanel.Init();
		mTaskPanel.Anchor = Anchors.All;
		mTaskPanel.Top = label7.Top + label7.Height + label7.Margins.Bottom;
		mTaskPanel.Left = label7.Left;
		mTaskPanel.Width = ClientWidth - mTaskPanel.Left - mTaskPanel.Margins.Right;
		mTaskPanel.Height = ClientHeight - mTaskPanel.Top - mTaskPanel.Margins.Bottom;
		mTaskPanel.AutoScroll = true;
		mTaskPanel.HorizontalScrollBarEnabled = false;
		Add(mTaskPanel);
		num4 = 0;
		num3 = 0;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		List<string> laborSkills = gameDefs.CharacterSettings.LaborSkills;
		foreach (string item in laborSkills)
		{
			Label label8 = new Label(Manager);
			label8.Init();
			label8.Height = 20;
			label8.Left = num3 + label8.Margins.Left;
			label8.Width = 200;
			label8.Text = $"{gameDefs.SkillDef(item).Title}:";
			label8.Top = num4;
			num4 += label8.Height;
			mTaskPanel.Add(label8);
			int num5 = 0;
			foreach (KeyValuePair<uint, Character> member2 in playerFaction.Members)
			{
				if (member2.Value.Mind.IsSkillAllowed(item))
				{
					num5++;
				}
			}
			Label label9 = new Label(Manager);
			label9.Init();
			label9.Height = 20;
			label9.Left = label8.Left + label8.Width + label8.Margins.Right;
			label9.Top = label8.Top;
			label9.Text = num5.ToString();
			label9.Width = mTaskPanel.Width - label9.Left;
			mTaskPanel.Add(label9);
			mWorkerLabels.Add(label9);
		}
	}

	public override void OnActivate()
	{
		int num = mWorkerLabels[0].Left;
		int num2 = mWorkerLabels[0].Top;
		foreach (Label mWorkerLabel in mWorkerLabels)
		{
			mWorkerLabel.Dispose();
			mTaskPanel.Remove(mWorkerLabel);
		}
		mWorkerLabels.Clear();
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Faction playerFaction = GnomanEmpire.Instance.World.AIDirector.PlayerFaction;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		List<string> laborSkills = gameDefs.CharacterSettings.LaborSkills;
		foreach (string item in laborSkills)
		{
			int num3 = 0;
			foreach (KeyValuePair<uint, Character> member in playerFaction.Members)
			{
				if (member.Value.Mind.IsSkillAllowed(item))
				{
					num3++;
				}
			}
			Label current = new Label(Manager);
			current.Init();
			current.Height = 20;
			current.Left = num;
			current.Top = num2;
			current.Text = num3.ToString();
			current.Width = mTaskPanel.Width - current.Left;
			mTaskPanel.Add(current);
			mWorkerLabels.Add(current);
			num2 += current.Height;
		}
	}
}
