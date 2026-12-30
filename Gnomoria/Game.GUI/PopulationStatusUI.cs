using System.Collections.Generic;
using System.Linq;
using Game.GUI.Controls;

namespace Game.GUI;

public class PopulationStatusUI : TabbedWindowPanel
{
	private List<Control> mControls;

	public PopulationStatusUI(Manager manager)
		: base(manager)
	{
	}

	public override void SetupPanel()
	{
		mControls = new List<Control>();
		BuildPanel();
	}

	private void BuildPanel()
	{
		mControls.Clear();
		int num = 0;
		Faction playerFaction = GnomanEmpire.Instance.World.AIDirector.PlayerFaction;
		IOrderedEnumerable<KeyValuePair<uint, Character>> orderedEnumerable = playerFaction.Members.OrderBy((KeyValuePair<uint, Character> kv) => kv.Key);
		foreach (KeyValuePair<uint, Character> item in orderedEnumerable)
		{
			Button button = CreateDetailsButton(item.Value.Name(), item.Value);
			num = (button.Top = num + button.Margins.Top);
			num += button.Height + button.Margins.Bottom;
			mControls.Add(button);
			if (item.Value.Job != null && !item.Value.Body.IsSleeping)
			{
				Button jobButton = new Button(Manager);
				jobButton.Init();
				jobButton.Text = item.Value.Job.JobActionName();
				jobButton.Left = button.Left + button.Width + button.Margins.Right + jobButton.Margins.Left;
				jobButton.Top = button.Top;
				jobButton.Height = 24;
				jobButton.Width = 200;
				jobButton.Tag = item.Value.Job;
				jobButton.Click += delegate
				{
					((Job)jobButton.Tag).ShowUI();
				};
				mControls.Add(jobButton);
			}
			else
			{
				Label label = new Label(Manager);
				label.Init();
				label.Text = item.Value.StatusText();
				label.Alignment = Alignment.MiddleCenter;
				label.Left = button.Left + button.Width + button.Margins.Right + label.Margins.Left;
				label.Top = button.Top;
				label.Height = 24;
				label.Width = 200;
				mControls.Add(label);
			}
		}
		AddRange(mControls);
	}

	public override void OnActivate()
	{
		foreach (Control mControl in mControls)
		{
			mControl.Dispose();
			Remove(mControl);
		}
		BuildPanel();
	}

	private Button CreateDetailsButton(string name, GameEntity ent)
	{
		Button button = new Button(GnomanEmpire.Instance.GuiManager.Manager);
		button.Init();
		button.Text = name;
		button.Margins = new Margins(2, 1, 2, 1);
		button.Left = button.Margins.Left;
		button.Height = 24;
		button.Width = 200;
		button.Tag = ent;
		button.Click += delegate
		{
			((GameEntity)button.Tag).ShowDetailsUI();
		};
		return button;
	}
}
