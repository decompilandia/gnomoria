using Game.GUI.Controls;
using GameLibrary;
using Microsoft.Xna.Framework.Graphics;

namespace Game.GUI;

public class CharacterOverviewUI : TabbedWindowPanel
{
	private Character mCharacter;

	private Label mProfessionLabel;

	private Button mDismissButton;

	private Button mDisassembleButton;

	public CharacterOverviewUI(Manager manager, Character character)
		: base(manager)
	{
		mCharacter = character;
	}

	public override void SetupPanel()
	{
		Label label = CreateLabel($"Name:", 0, 0);
		label.Width = 50;
		Add(label);
		int num = 0;
		if (mCharacter.FactionID == Faction.PlayerFactionID)
		{
			TextBox nameBox = new TextBox(Manager);
			nameBox.Init();
			nameBox.Top = label.Top;
			nameBox.Left = label.Left + label.Width + label.Margins.Right + nameBox.Margins.Left;
			nameBox.Width = 300 - nameBox.Left;
			nameBox.Text = mCharacter.Name();
			nameBox.TextChanged += delegate
			{
				mCharacter.SetName(nameBox.Text);
			};
			Add(nameBox);
			label.Height = nameBox.Height;
			num = nameBox.Top + nameBox.Height + nameBox.Margins.Bottom;
		}
		else
		{
			Label label2 = new Label(Manager);
			label2.Init();
			label2.Margins = new Margins(4, 0, 4, 0);
			label2.Top = label.Top;
			label2.Left = label.Left + label.Width + label.Margins.Right + label2.Margins.Left;
			label2.Width = 300 - label2.Left;
			label2.Height = 20;
			label2.Text = mCharacter.Name();
			Add(label2);
			num = label2.Top + label2.Height + label2.Margins.Bottom;
		}
		Faction faction = GnomanEmpire.Instance.World.AIDirector.Faction(mCharacter.FactionID);
		if (faction.IsKingdom())
		{
			if (faction.FactionDef.Type == FactionType.FriendlyCiv)
			{
				SpriteFont resource = Skin.Layers[0].Text.Font.Resource;
				Button button = new Button(Manager);
				button.Init();
				button.Margins = new Margins(4, 0, 4, 0);
				button.Left = button.Margins.Left;
				button.Top = num + button.Margins.Top;
				button.Text = faction.Name;
				button.Width = (int)resource.MeasureString(faction.Name).X + 12;
				button.Height = 20;
				button.Click += delegate
				{
					faction.ShowDetailsUI();
				};
				Add(button);
				num += button.Height + button.Margins.Bottom;
			}
			else
			{
				Label label3 = CreateLabel($"Kingdom: {faction.Name}", 0, num);
				label3.Width = 300;
				Add(label3);
				num += label3.Height + label3.Margins.Bottom;
			}
			if (faction.FactionDef.Type == FactionType.PlayerCiv)
			{
				Label label4 = CreateLabel($"Joined: {Region.DayString(mCharacter.History.JoinDate)}", 0, num);
				label4.Width = 300;
				Add(label4);
				num += label4.Height + label4.Margins.Bottom;
			}
		}
		Label label5 = CreateLabel($"Race: {mCharacter.RaceDef.Name}", 0, num);
		label5.Width = 300;
		Add(label5);
		num += label5.Height + label5.Margins.Bottom;
		Label label6 = CreateLabel($"Gender: {mCharacter.History.Gender.ToString()}", 0, num);
		label6.Width = 300;
		Add(label6);
		num += label6.Height + label6.Margins.Bottom;
		Label label7 = CreateLabel("Health: ", 0, num);
		label7.Width = 300;
		if (mCharacter.Body.IsSuffocating)
		{
			label7.Text += "Suffocating";
		}
		else if (mCharacter.Body.IsBleeding)
		{
			label7.Text += "Bleeding";
		}
		else if (mCharacter.Body.IsDyingOfThirst)
		{
			label7.Text += "Dying of Thirst";
		}
		else if (mCharacter.Body.IsStarving)
		{
			label7.Text += "Starving";
		}
		else if (mCharacter.Body.IsExhausted)
		{
			label7.Text += "Exhausted";
		}
		else if (mCharacter.Mind.IsUpset)
		{
			label7.Text += "Upset";
		}
		else if (mCharacter.Body.IsThirsty)
		{
			label7.Text += "Thirsty";
		}
		else if (mCharacter.Body.IsHungry)
		{
			label7.Text += "Hungry";
		}
		else if (mCharacter.Body.IsTired)
		{
			label7.Text += "Tired";
		}
		else if (mCharacter.Mind.IsUnhappy)
		{
			label7.Text += "Unhappy";
		}
		else
		{
			label7.Text += "Good";
		}
		Add(label7);
		num += label7.Height + label7.Margins.Bottom;
		if (mCharacter.Title() != "")
		{
			mProfessionLabel = CreateLabel($"Profession: {mCharacter.Title()}", 0, num);
			mProfessionLabel.Width = 300;
			Add(mProfessionLabel);
			num += mProfessionLabel.Margins.Top + mProfessionLabel.Height + mProfessionLabel.Margins.Bottom;
		}
		if (mCharacter is Automaton)
		{
			Automaton automaton = mCharacter as Automaton;
			Label label8 = CreateLabel($"Fuel: {automaton.FuelPercent() * 100f:0.#}%", 0, num);
			label8.Width = 300;
			Add(label8);
			num += label8.Margins.Top + label8.Height + label8.Margins.Bottom;
			Label label9 = CreateLabel($"Worth: {(uint)automaton.Value()}", 0, num);
			label9.Width = 300;
			Add(label9);
			num += label9.Margins.Top + label9.Height + label9.Margins.Bottom;
		}
		if (mCharacter.FactionID == Faction.PlayerFactionID)
		{
			Label label10 = CreateLabel("Status:", 0, num);
			label10.Width = 75;
			Add(label10);
			num += label10.Margins.Top + label10.Height + label10.Margins.Bottom;
			if (mCharacter.Job != null && !mCharacter.Body.IsSleeping)
			{
				Button button2 = CreateJobButton();
				button2.Top = label10.Top;
				button2.Left = label10.Left + label10.Width + label10.Margins.Right + button2.Margins.Left;
				Add(button2);
			}
			else
			{
				Label label11 = CreateLabel(mCharacter.StatusText(), label10.Left + label10.Width + label10.Margins.Right, label10.Top);
				label11.Width = 125;
				Add(label11);
			}
		}
		if (faction.Ambassador == mCharacter)
		{
			Ambassador ambassador2 = mCharacter as Ambassador;
			Label label12 = CreateLabel($"Requires: {ambassador2.RequiresString()}", 0, num);
			label12.Width = 400;
			Add(label12);
			num += label12.Margins.Top + label12.Height + label12.Margins.Bottom;
		}
		int num2 = 0;
		if ((mCharacter.FactionID == Faction.PlayerFactionID || mCharacter.Cell().AreEnemiesVisible()) && !mCharacter.IsOffMap)
		{
			Button button3 = new Button(Manager);
			button3.Init();
			button3.Margins = new Margins(4);
			button3.Left = button3.Margins.Left;
			button3.Top = num + button3.Margins.Top;
			button3.Text = "Move To";
			button3.Width = 125;
			button3.Click += delegate
			{
				GnomanEmpire.Instance.Camera.MoveTo(mCharacter.Position);
			};
			Add(button3);
			num2 = button3.Left + button3.Width + button3.Margins.Right;
		}
		if (faction.Ambassador == mCharacter)
		{
			mDismissButton = new Button(Manager);
			mDismissButton.Init();
			mDismissButton.Margins = new Margins(4);
			mDismissButton.Left = mDismissButton.Margins.Left;
			mDismissButton.Top = num + mDismissButton.Margins.Top;
			Ambassador ambassador = mCharacter as Ambassador;
			if (ambassador != null && ambassador.IsLeaving())
			{
				mDismissButton.Text = "Leaving";
			}
			else
			{
				mDismissButton.Text = "Dismiss";
			}
			mDismissButton.Width = 125;
			mDismissButton.Click += delegate
			{
				ambassador.Dismiss();
				mDismissButton.Text = "Leaving";
				mDismissButton.Enabled = false;
			};
			Add(mDismissButton);
			num2 = mDismissButton.Left + mDismissButton.Width + mDismissButton.Margins.Right;
		}
		if (mCharacter.FactionID == Faction.PlayerFactionID && !mCharacter.IsOffMap)
		{
			Button button4 = new Button(Manager);
			button4.Init();
			button4.Margins = new Margins(4);
			button4.Left = num2 + button4.Margins.Left;
			button4.Top = num + button4.Margins.Top;
			button4.Text = "Follow";
			button4.Width = 125;
			button4.Click += delegate
			{
				GnomanEmpire.Instance.Camera.FollowTarget = mCharacter;
			};
			Add(button4);
			num2 = 0;
			num += button4.Margins.Top + button4.Height + button4.Margins.Bottom;
		}
		if (mCharacter is Automaton)
		{
			mDisassembleButton = new Button(Manager);
			mDisassembleButton.Init();
			mDisassembleButton.Margins = new Margins(4);
			mDisassembleButton.Left = num2 + mDisassembleButton.Margins.Left;
			mDisassembleButton.Top = num + mDisassembleButton.Margins.Top;
			mDisassembleButton.Text = "Disassemble";
			mDisassembleButton.Enabled = !(mCharacter as Automaton).WaitingToDisassemble();
			mDisassembleButton.Width = 125;
			mDisassembleButton.Click += delegate
			{
				(mCharacter as Automaton).RequestDisassemble();
				mDisassembleButton.Enabled = false;
			};
			Add(mDisassembleButton);
		}
	}

	public override void OnActivate()
	{
		if (mProfessionLabel != null)
		{
			mProfessionLabel.Text = $"Profession: {mCharacter.Title()}";
		}
		Faction faction = GnomanEmpire.Instance.World.AIDirector.Faction(mCharacter.FactionID);
		if (faction.Ambassador == mCharacter && mCharacter is Ambassador ambassador && ambassador.IsLeaving())
		{
			mDismissButton.Enabled = false;
		}
		if (mDisassembleButton != null)
		{
			mDisassembleButton.Enabled = !(mCharacter as Automaton).WaitingToDisassemble();
		}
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
		label.Height = 20;
		return label;
	}

	private Button CreateJobButton()
	{
		Button button = new Button(Manager);
		button.Init();
		button.Text = mCharacter.Job.JobActionName();
		button.Height = 20;
		button.Width = 200;
		button.Left = button.Margins.Left;
		button.Click += delegate
		{
			mCharacter.Job.ShowUI();
		};
		return button;
	}
}
