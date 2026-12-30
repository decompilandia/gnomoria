using Game.GUI.Controls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game.GUI;

public class FactionInfoUI : Panel
{
	public FactionInfoUI(Manager manager, Faction faction)
		: base(manager)
	{
		Init();
		Margins = new Margins(2, 2, 2, 4);
		Color = Color.Transparent;
		Passive = true;
		CanFocus = false;
		SetupPanel(faction);
	}

	private void SetupPanel(Faction faction)
	{
		SpriteFont resource = Skin.Layers[0].Text.Font.Resource;
		Button button = new Button(Manager);
		button.Init();
		button.Text = faction.Name;
		button.Height = 24;
		button.Width = (int)resource.MeasureString(faction.Name).X + 12;
		button.Margins = new Margins(2, 1, 2, 1);
		button.Left = button.Margins.Left;
		button.Top = 0;
		button.Click += delegate
		{
			faction.ShowDetailsUI();
		};
		Add(button);
		Label label = new Label(Manager);
		label.Init();
		label.Text = faction.SubType();
		label.ToolTip.Text = faction.FactionDef.Description;
		label.Height = 24;
		label.Width = (int)resource.MeasureString(label.Text).X + 12;
		label.Left = button.Left + button.Width + button.Margins.Right + label.Margins.Left;
		label.Top = button.Top;
		label.Anchor = Anchors.Horizontal | Anchors.Top;
		Add(label);
		Label label2 = new Label(Manager);
		label2.Init();
		label2.Text = $"Status: {faction.FactionRelationString(Faction.PlayerFactionID)}";
		label2.Height = 24;
		label2.Width = (int)resource.MeasureString(label2.Text).X + 12;
		label2.Margins = new Margins(2, 1, 2, 1);
		label2.Left = label2.Margins.Left;
		label2.Top = button.Top + button.Height + button.Margins.Bottom + label2.Margins.Top;
		Add(label2);
		Label label3 = new Label(Manager);
		label3.Init();
		float num = (faction.Distance - (float)(int)faction.Distance) * 24f;
		label3.Text = $"Distance: {(int)faction.Distance} days {(int)num} hours";
		label3.Height = 24;
		label3.Width = (int)resource.MeasureString(label3.Text).X + 12;
		label3.Margins = new Margins(2, 1, 2, 1);
		label3.Left = label2.Left + label2.Width + label2.Margins.Right + label3.Margins.Left;
		label3.Top = label2.Top;
		label3.Anchor = Anchors.Horizontal | Anchors.Top;
		Add(label3);
		int num2 = label2.Top + label2.Height + label2.Margins.Bottom;
		if (!faction.IsHostile(Faction.PlayerFactionID))
		{
			Label label4 = new Label(Manager);
			label4.Init();
			label4.Text = "Ambassador:";
			label4.Height = 24;
			label4.Width = (int)resource.MeasureString(label4.Text).X + 12;
			label4.Margins = new Margins(2, 1, 2, 1);
			label4.Left = label4.Margins.Left;
			label4.Top = num2 + label4.Margins.Top;
			Add(label4);
			if (faction.Ambassador == null)
			{
				Label label5 = new Label(Manager);
				label5.Init();
				label5.Text = "None";
				label5.Height = 24;
				label5.Width = (int)resource.MeasureString(label4.Text).X + 12;
				label5.Margins = new Margins(2, 1, 2, 1);
				label5.Left = label4.Left + label4.Width + label4.Margins.Right + label5.Margins.Left;
				label5.Top = label4.Top;
				Add(label5);
			}
			else
			{
				Button button2 = new Button(Manager);
				button2.Init();
				button2.Text = faction.Ambassador.Name();
				button2.Width = (int)resource.MeasureString(button2.Text).X + 12;
				button2.Margins = new Margins(2, 1, 2, 1);
				button2.Left = label4.Left + label4.Width + label4.Margins.Right + button2.Margins.Left;
				button2.Top = label4.Top;
				button2.Click += delegate
				{
					faction.Ambassador.ShowDetailsUI();
				};
				Add(button2);
			}
			num2 = label4.Top + label4.Height + label4.Margins.Bottom;
		}
		Height = num2;
	}
}
