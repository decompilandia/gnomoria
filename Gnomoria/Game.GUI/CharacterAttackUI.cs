using Game.GUI.Controls;

namespace Game.GUI;

public class CharacterAttackUI : TabbedWindowPanel
{
	private Character mCharacter;

	public CharacterAttackUI(Manager manager, Character character)
		: base(manager)
	{
		mCharacter = character;
	}

	public override void SetupPanel()
	{
		LoweredPanel loweredPanel = new LoweredPanel(Manager);
		loweredPanel.Init();
		loweredPanel.Anchor = Anchors.All;
		loweredPanel.Left = loweredPanel.Margins.Left;
		loweredPanel.Top = loweredPanel.Margins.Top;
		loweredPanel.Width = ClientWidth - loweredPanel.Left - loweredPanel.Margins.Right;
		loweredPanel.Height = Height - loweredPanel.Top - loweredPanel.Margins.Bottom;
		loweredPanel.AutoScroll = true;
		loweredPanel.HorizontalScrollBarEnabled = false;
		Add(loweredPanel);
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		CheckBoxTree checkBoxTree = new CheckBoxTree(Manager);
		checkBoxTree.Top = checkBoxTree.Margins.Top;
		checkBoxTree.Left = checkBoxTree.Margins.Left;
		checkBoxTree.Width = loweredPanel.ClientWidth - checkBoxTree.Left - checkBoxTree.Margins.Right;
		checkBoxTree.Text = "All Squads";
		checkBoxTree.Anchor = Anchors.Horizontal | Anchors.Top;
		foreach (Squad squad in GnomanEmpire.Instance.Fortress.Military.Squads)
		{
			if (squad.Formation != null && (squad.Formation.CarryOutAttackOrders || squad.Formation.DefendGnomes))
			{
				checkBoxTree.AddChild(CreateCheckBox(squad));
			}
		}
		checkBoxTree.EvaluateState();
		loweredPanel.Add(checkBoxTree);
		RefreshOnChange(loweredPanel, checkBoxTree);
	}

	public override void OnActivate()
	{
	}

	private CheckBox CreateCheckBox(Squad squad)
	{
		CheckBox checkBox = new CheckBox(Manager);
		checkBox.Init();
		checkBox.Text = squad.Name;
		checkBox.Margins = new Margins(3);
		checkBox.Width = Width - ClientMargins.Horizontal;
		checkBox.Checked = squad.IsAttackTarget(mCharacter);
		checkBox.Tag = squad;
		checkBox.CheckedChanged += delegate
		{
			Squad squad2 = checkBox.Tag as Squad;
			if (checkBox.Checked)
			{
				squad2.AddAttackTarget(mCharacter);
			}
			else
			{
				squad2.RemoveAttackTarget(mCharacter);
			}
		};
		return checkBox;
	}

	private void RefreshOnChange(Control parent, Control child)
	{
		child.Resize += delegate
		{
			parent.Refresh();
		};
		child.Move += delegate
		{
			parent.Refresh();
		};
	}
}
