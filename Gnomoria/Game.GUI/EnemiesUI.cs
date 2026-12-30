using System.Collections.Generic;
using Game.GUI.Controls;

namespace Game.GUI;

public class EnemiesUI : TabbedWindowPanel
{
	private ComboBox mEnemyBox;

	private Button mViewEnemyButton;

	private LoweredPanel mSquadPanel;

	private CheckBoxTree mMainCheckBox;

	private List<Character> mEnemies;

	public EnemiesUI(Manager manager)
		: base(manager)
	{
	}

	public override void SetupPanel()
	{
		mEnemyBox = new ComboBox(Manager);
		mEnemyBox.Init();
		mEnemyBox.Left = mEnemyBox.Margins.Left;
		mEnemyBox.Top = mEnemyBox.Margins.Top;
		mEnemyBox.Width = ClientWidth - mEnemyBox.Left - mEnemyBox.Margins.Right - 200;
		mEnemyBox.ItemIndexChanged += delegate
		{
			if (mEnemyBox.ItemIndex == -1)
			{
				mEnemyBox.Text = "";
			}
			else
			{
				CreateViewEnemyButton();
				PopulateSquadPanel();
			}
		};
		mEnemies = new List<Character>();
		Faction playerFaction = GnomanEmpire.Instance.World.AIDirector.PlayerFaction;
		foreach (KeyValuePair<uint, Faction> faction in GnomanEmpire.Instance.World.AIDirector.Factions)
		{
			if (!playerFaction.IsHostile(faction.Key))
			{
				continue;
			}
			foreach (KeyValuePair<uint, Character> member in faction.Value.Members)
			{
				if (member.Value.HasBeenSpotted)
				{
					mEnemies.Add(member.Value);
					mEnemyBox.Items.Add(member.Value.Name());
				}
			}
		}
		Add(mEnemyBox);
		mSquadPanel = new LoweredPanel(Manager);
		mSquadPanel.Init();
		mSquadPanel.Anchor = Anchors.All;
		mSquadPanel.Left = mSquadPanel.Margins.Left;
		mSquadPanel.Top = mEnemyBox.Top + mEnemyBox.Height + mEnemyBox.Margins.Bottom + mSquadPanel.Margins.Top;
		mSquadPanel.Width = ClientWidth - mSquadPanel.Left - mSquadPanel.Margins.Right;
		mSquadPanel.Height = Height - mSquadPanel.Top - mSquadPanel.Margins.Bottom;
		mSquadPanel.AutoScroll = true;
		mSquadPanel.HorizontalScrollBarEnabled = false;
		Add(mSquadPanel);
		mEnemyBox.ItemIndex = 0;
	}

	public override void OnActivate()
	{
		PopulateSquadPanel();
	}

	private void CreateViewEnemyButton()
	{
		if (mViewEnemyButton != null)
		{
			Remove(mViewEnemyButton);
		}
		if (mEnemyBox.ItemIndex < 0 || mEnemyBox.ItemIndex >= mEnemies.Count)
		{
			mViewEnemyButton = null;
			return;
		}
		mViewEnemyButton = new Button(Manager);
		mViewEnemyButton.Init();
		mViewEnemyButton.Text = "View";
		mViewEnemyButton.Margins = new Margins(4, 4, 4, 1);
		mViewEnemyButton.Left = mEnemyBox.Left + mEnemyBox.Width + mEnemyBox.Margins.Right + mViewEnemyButton.Margins.Left;
		mViewEnemyButton.Top = mViewEnemyButton.Margins.Top;
		mViewEnemyButton.Width = ClientWidth - mViewEnemyButton.Left - mViewEnemyButton.Margins.Right;
		mViewEnemyButton.Click += delegate
		{
			if (mEnemyBox.ItemIndex >= 0 && mEnemyBox.ItemIndex < mEnemies.Count)
			{
				mEnemies[mEnemyBox.ItemIndex].ShowDetailsUI();
			}
		};
		Add(mViewEnemyButton);
	}

	private void PopulateSquadPanel()
	{
		if (mMainCheckBox != null)
		{
			mSquadPanel.Remove(mMainCheckBox);
		}
		if (mEnemyBox.ItemIndex < 0 || mEnemyBox.ItemIndex >= mEnemies.Count)
		{
			mMainCheckBox = null;
			return;
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		mMainCheckBox = new CheckBoxTree(Manager);
		mMainCheckBox.Top = mMainCheckBox.Margins.Top;
		mMainCheckBox.Left = mMainCheckBox.Margins.Left;
		mMainCheckBox.Width = mSquadPanel.ClientWidth - mMainCheckBox.Left - mMainCheckBox.Margins.Right;
		mMainCheckBox.Text = "All Squads";
		mMainCheckBox.Anchor = Anchors.Horizontal | Anchors.Top;
		foreach (Squad squad in GnomanEmpire.Instance.Fortress.Military.Squads)
		{
			if (squad.Formation != null && (squad.Formation.CarryOutAttackOrders || squad.Formation.DefendGnomes))
			{
				mMainCheckBox.AddChild(CreateCheckBox(squad));
			}
		}
		mMainCheckBox.EvaluateState();
		mSquadPanel.Add(mMainCheckBox);
		RefreshOnChange(mSquadPanel, mMainCheckBox);
	}

	private CheckBox CreateCheckBox(Squad squad)
	{
		if (mEnemyBox.ItemIndex < 0 || mEnemyBox.ItemIndex >= mEnemies.Count)
		{
			return null;
		}
		Character character = mEnemies[mEnemyBox.ItemIndex];
		CheckBox checkBox = new CheckBox(Manager);
		checkBox.Init();
		checkBox.Text = squad.Name;
		checkBox.Margins = new Margins(3);
		checkBox.Width = Width - ClientMargins.Horizontal;
		checkBox.Checked = squad.IsAttackTarget(character);
		checkBox.Tag = squad;
		checkBox.CheckedChanged += delegate
		{
			Squad squad2 = checkBox.Tag as Squad;
			if (checkBox.Checked)
			{
				squad2.AddAttackTarget(character);
			}
			else
			{
				squad2.RemoveAttackTarget(character);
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
