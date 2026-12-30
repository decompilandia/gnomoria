using System;
using System.Collections.Generic;
using Game.GUI.Controls;
using GameLibrary;

namespace Game.GUI;

public class CharacterSkillsUI : TabbedWindowPanel
{
	private CharacterHistory mHistory;

	public CharacterSkillsUI(Manager manager, CharacterHistory history)
		: base(manager)
	{
		mHistory = history;
	}

	public override void SetupPanel()
	{
		Label label = CreateLabel("Attributes", 0, 0);
		Add(label);
		LoweredPanel attributePanel = new LoweredPanel(Manager);
		attributePanel.Init();
		attributePanel.Top = label.Top + label.Height + label.Margins.Bottom;
		attributePanel.Left = attributePanel.Margins.Left;
		attributePanel.Width = 200;
		attributePanel.Passive = true;
		attributePanel.CanFocus = false;
		int num = 0;
		for (CharacterAttributeType characterAttributeType = CharacterAttributeType.Fitness; characterAttributeType < CharacterAttributeType.Count; characterAttributeType++)
		{
			Label label2 = CreateLabel($"{characterAttributeType.ToString()}:", 0, num);
			label2.Width = 125;
			num += label2.Height + label2.Margins.Bottom;
			attributePanel.Add(label2);
			Label label3 = CreateLabel(mHistory.RawAttributeLevel(characterAttributeType).ToString(), 0, 0);
			label3.Alignment = Alignment.MiddleRight;
			label3.Anchor = Anchors.Horizontal | Anchors.Top;
			label3.Top = label2.Top;
			label3.Left = label2.Left + label2.Width + label2.Margins.Right + label3.Margins.Left;
			label3.Width = attributePanel.ClientWidth - label3.Left - label3.Margins.Right;
			attributePanel.Add(label3);
		}
		attributePanel.Height = num + attributePanel.ClientMargins.Bottom + 4;
		Add(attributePanel);
		Label label4 = CreateLabel("Combat Skills", 0, attributePanel.Top + attributePanel.Height + attributePanel.Margins.Bottom);
		Add(label4);
		LoweredPanel combatPanel = new LoweredPanel(Manager);
		combatPanel.Init();
		combatPanel.Anchor = Anchors.Vertical | Anchors.Left;
		combatPanel.Top = label4.Top + label4.Height + label4.Margins.Bottom;
		combatPanel.Left = label4.Margins.Left;
		combatPanel.Width = 200;
		combatPanel.Height = Height - combatPanel.Top - combatPanel.Margins.Bottom;
		combatPanel.AutoScroll = true;
		combatPanel.HorizontalScrollBarEnabled = false;
		combatPanel.Passive = true;
		combatPanel.CanFocus = false;
		Add(combatPanel);
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		num = 0;
		List<string> combatSkills = gameDefs.CharacterSettings.CombatSkills;
		foreach (string item in combatSkills)
		{
			Label label2 = CreateLabel($"{gameDefs.SkillDef(item).Name}:", 0, num);
			label2.Width = 125;
			num += label2.Height + label2.Margins.Bottom;
			combatPanel.Add(label2);
			Label label3 = CreateLabel(mHistory.SkillLevel(item).ToString(), 0, 0);
			label3.Margins = new Margins(4, 0, 8, 0);
			label3.Alignment = Alignment.MiddleRight;
			label3.Anchor = Anchors.Horizontal | Anchors.Top;
			label3.Top = label2.Top;
			label3.Left = label2.Left + label2.Width + label2.Margins.Right + label3.Margins.Left;
			label3.Width = combatPanel.ClientWidth - label3.Left - label3.Margins.Right;
			combatPanel.Add(label3);
		}
		if (mHistory.FactionID != Faction.PlayerFactionID)
		{
			return;
		}
		Label taskLabel = CreateLabel("Task Skills", attributePanel.Left + attributePanel.Width + attributePanel.Margins.Right, 0);
		Add(taskLabel);
		LoweredPanel taskPanel = new LoweredPanel(Manager);
		taskPanel.Init();
		taskPanel.Anchor = Anchors.Vertical | Anchors.Left;
		taskPanel.Top = taskLabel.Top + taskLabel.Height + taskLabel.Margins.Bottom;
		taskPanel.Left = taskLabel.Left;
		taskPanel.Width = ClientWidth - taskPanel.Left - taskPanel.Margins.Right;
		taskPanel.Height = Height - taskPanel.Top - taskPanel.Margins.Bottom;
		taskPanel.AutoScroll = true;
		taskPanel.VerticalScrollBarShow = true;
		taskPanel.HorizontalScrollBarEnabled = false;
		Add(taskPanel);
		num = 0;
		List<string> laborSkills = gameDefs.CharacterSettings.LaborSkills;
		foreach (string item2 in laborSkills)
		{
			Label label2 = CreateLabel($"{gameDefs.SkillDef(item2).Name}:", 0, num);
			label2.Width = 200;
			num += label2.Height + label2.Margins.Bottom;
			taskPanel.Add(label2);
			Label label3 = CreateLabel(mHistory.SkillLevel(item2).ToString(), 0, 0);
			label3.Margins = new Margins(4, 0, 8, 0);
			label3.Alignment = Alignment.MiddleRight;
			label3.Anchor = Anchors.Horizontal | Anchors.Top;
			label3.Top = label2.Top;
			label3.Left = label2.Left + label2.Width + label2.Margins.Right + label3.Margins.Left;
			label3.Width = taskPanel.ClientWidth - label3.Left - label3.Margins.Right;
			taskPanel.Add(label3);
		}
		base.Resize += delegate
		{
			float num2 = (float)attributePanel.Width / (float)(attributePanel.Width + taskPanel.Width);
			int num3 = ClientWidth - taskPanel.Margins.Right;
			int val = (int)((float)(num3 - attributePanel.Left - attributePanel.Margins.Horizontal) * num2);
			attributePanel.Width = Math.Max(val, 200);
			combatPanel.Width = attributePanel.Width;
			taskPanel.Left = attributePanel.Left + attributePanel.Width + attributePanel.Margins.Right + taskPanel.Margins.Left;
			taskPanel.Width = num3 - taskPanel.Left;
			taskLabel.Left = taskPanel.Left;
		};
	}

	public override void OnActivate()
	{
	}

	private Label CreateLabel(string text, int left, int top)
	{
		Label label = new Label(Manager);
		label.Init();
		label.Margins = new Margins(4, 0, 4, 0);
		label.Left = left + label.Margins.Left;
		label.Top = top + label.Margins.Top;
		label.Text = text;
		label.Width = 125;
		label.Height = 16;
		return label;
	}
}
