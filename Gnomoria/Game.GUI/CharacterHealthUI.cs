using Game.GUI.Controls;

namespace Game.GUI;

public class CharacterHealthUI : TabbedWindowPanel
{
	private Character mCharacter;

	public CharacterHealthUI(Manager manager, Character character)
		: base(manager)
	{
		mCharacter = character;
	}

	public override void SetupPanel()
	{
		Control control = null;
		mCharacter.Body.SectionStatusText(out var bleedingText, out var missingText, out var injuredText, out var destroyedText, out var prostheticText);
		if (missingText != null)
		{
			Label label = CreateLabel(missingText, control);
			Add(label);
			control = label;
		}
		if (bleedingText != null)
		{
			Label label = CreateLabel(bleedingText, control);
			Add(label);
			control = label;
		}
		if (prostheticText != null)
		{
			Label label = CreateLabel(prostheticText, control);
			Add(label);
			control = label;
		}
		if (destroyedText != null)
		{
			Label label = CreateLabel(destroyedText, control);
			Add(label);
			control = label;
		}
		if (injuredText != null)
		{
			Label label = CreateLabel(injuredText, control);
			Add(label);
			control = label;
		}
		string text = mCharacter.Body.AilmentText();
		if (text != null)
		{
			Label label2 = CreateLabel(text, control);
			Add(label2);
			control = label2;
		}
		if (control == null)
		{
			string text2 = "";
			if (!mCharacter.HasUniqueName())
			{
				text2 = "The ";
			}
			text2 += mCharacter.Name();
			Label label = CreateLabel($"{text2} is in good health", control);
			Add(label);
		}
	}

	public override void OnActivate()
	{
	}

	private Label CreateLabel(string text, Control topControl)
	{
		MultilineLabel label = new MultilineLabel(Manager);
		label.Init();
		label.Margins = new Margins(4, 0, 4, 0);
		label.Left = label.Margins.Left;
		label.Top = label.Margins.Top;
		label.Anchor = Anchors.Horizontal | Anchors.Top;
		label.Text = text;
		label.Alignment = Alignment.TopLeft;
		label.Width = Width - ClientMargins.Horizontal - label.Margins.Left;
		if (topControl != null)
		{
			label.Top += topControl.Top + topControl.Height + topControl.Margins.Bottom;
			topControl.Move += delegate
			{
				label.Top = topControl.Top + topControl.Height + topControl.Margins.Bottom + label.Margins.Top;
			};
			topControl.Resize += delegate
			{
				label.Top = topControl.Top + topControl.Height + topControl.Margins.Bottom + label.Margins.Top;
			};
		}
		return label;
	}
}
