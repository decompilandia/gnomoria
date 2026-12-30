using System.Collections.Generic;
using System.Linq;
using Game.GUI.Controls;

namespace Game.GUI;

public class PersonalQuartersOverviewUI : TabbedWindowPanel
{
	private PersonalQuarters mBedroom;

	private ComboBox mOwnerBox;

	private List<uint> mOwnerIDs;

	private ViewPersonalQuartersUI mWindow;

	public PersonalQuartersOverviewUI(Manager manager, PersonalQuarters bedroom, ViewPersonalQuartersUI window)
		: base(manager)
	{
		mBedroom = bedroom;
		mWindow = window;
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing)
		{
			mWindow = null;
		}
	}

	public override void SetupPanel()
	{
		Manager manager = GnomanEmpire.Instance.GuiManager.Manager;
		Label label = new Label(manager);
		label.Init();
		label.Text = "Assign:";
		label.Left = label.Margins.Left;
		label.Top = label.Margins.Top;
		label.Width = 75;
		Add(label);
		mOwnerBox = new ComboBox(manager);
		mOwnerBox.Init();
		mOwnerBox.ReadOnly = true;
		mOwnerBox.MaxItems = 9;
		mOwnerBox.Margins = new Margins(8, 4, 8, 6);
		mOwnerBox.Top = label.Top;
		mOwnerBox.Left = label.Left + label.Width + label.Margins.Right + mOwnerBox.Margins.Left;
		mOwnerBox.Width = ClientWidth - mOwnerBox.Left - mOwnerBox.Margins.Right;
		mOwnerIDs = new List<uint>();
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		PopulateOwnerBox();
		if (!mBedroom.Owned)
		{
			mOwnerBox.ItemIndex = 0;
		}
		Faction playerFaction = GnomanEmpire.Instance.World.AIDirector.PlayerFaction;
		IOrderedEnumerable<KeyValuePair<uint, Character>> orderedEnumerable = playerFaction.Members.OrderBy((KeyValuePair<uint, Character> kv) => kv.Key);
		foreach (KeyValuePair<uint, Character> item in orderedEnumerable)
		{
			if (item.Value == mBedroom.Owner)
			{
				mOwnerBox.ItemIndex = mOwnerIDs.IndexOf(item.Key) + 1;
				break;
			}
		}
		if (mOwnerBox.ItemIndex == -1)
		{
			Dictionary<uint, Faction> factions = GnomanEmpire.Instance.World.AIDirector.Factions;
			IOrderedEnumerable<KeyValuePair<uint, Faction>> orderedEnumerable2 = factions.OrderBy((KeyValuePair<uint, Faction> faction) => faction.Value.ID);
			foreach (KeyValuePair<uint, Faction> item2 in orderedEnumerable2)
			{
				if (item2.Key != Faction.PlayerFactionID && item2.Value.Ambassador != null)
				{
					Character ambassador = item2.Value.Ambassador;
					if (ambassador == mBedroom.Owner)
					{
						mOwnerBox.ItemIndex = mOwnerIDs.IndexOf(ambassador.ID) + 1;
						break;
					}
				}
			}
		}
		mOwnerBox.ItemIndexChanged += delegate
		{
			if (mOwnerBox.ItemIndex <= 0 || mOwnerBox.ItemIndex > mOwnerIDs.Count)
			{
				mBedroom.SetOwner(null);
				mWindow.Text = mBedroom.Name;
			}
			else
			{
				uint id = mOwnerIDs[mOwnerBox.ItemIndex - 1];
				mBedroom.SetOwner(GnomanEmpire.Instance.EntityManager.Entity(id) as Character);
				mWindow.Text = mBedroom.Name;
			}
			RePopulateOwnerBox();
			if (mOwnerBox.ItemIndex >= 0 && mOwnerBox.ItemIndex < mOwnerBox.Items.Count)
			{
				mOwnerBox.Text = mOwnerBox.Items[mOwnerBox.ItemIndex].ToString();
			}
		};
		Add(mOwnerBox);
		Label label2 = new Label(manager);
		label2.Init();
		label2.Text = $"Worth: {mBedroom.TotalWorth()}";
		label2.Left = label2.Margins.Left;
		label2.Top = label.Top + label.Height + label.Margins.Bottom + label2.Margins.Top;
		label2.Width = 150;
		Add(label2);
		Button button = new Button(Manager);
		button.Init();
		button.Margins = new Margins(4);
		button.Left = button.Margins.Left;
		button.Top = label2.Top + label2.Height * 2 + label2.Margins.Bottom + button.Margins.Top;
		button.Text = "Move To";
		button.Width = 125;
		button.Click += delegate
		{
			GnomanEmpire.Instance.Camera.MoveTo(mBedroom.CenterPosition());
		};
		Add(button);
	}

	private void PopulateOwnerBox()
	{
		mOwnerBox.Items.Clear();
		mOwnerBox.Items.Add("Vacant");
		Faction playerFaction = GnomanEmpire.Instance.World.AIDirector.PlayerFaction;
		IOrderedEnumerable<KeyValuePair<uint, Character>> orderedEnumerable = playerFaction.Members.OrderBy((KeyValuePair<uint, Character> kv) => kv.Key);
		foreach (KeyValuePair<uint, Character> item in orderedEnumerable)
		{
			mOwnerIDs.Add(item.Key);
			if (item.Value.Bedrooms.Count == 0)
			{
				mOwnerBox.Items.Add(item.Value.Name());
			}
			else
			{
				mOwnerBox.Items.Add($"{item.Value.Name()} ({item.Value.Bedrooms.Count})");
			}
		}
		Dictionary<uint, Faction> factions = GnomanEmpire.Instance.World.AIDirector.Factions;
		IOrderedEnumerable<KeyValuePair<uint, Faction>> orderedEnumerable2 = factions.OrderBy((KeyValuePair<uint, Faction> faction) => faction.Value.ID);
		foreach (KeyValuePair<uint, Faction> item2 in orderedEnumerable2)
		{
			if (item2.Key != Faction.PlayerFactionID && item2.Value.Ambassador != null)
			{
				Character ambassador = item2.Value.Ambassador;
				if (ambassador.Bedrooms.Count < 1 || ambassador.Bedrooms[0] == mBedroom)
				{
					mOwnerIDs.Add(ambassador.ID);
					mOwnerBox.Items.Add(new ListItem(ambassador.NameAndTitle(), item2.Value.Name));
				}
			}
		}
	}

	private void RePopulateOwnerBox()
	{
		int num = 1;
		Faction playerFaction = GnomanEmpire.Instance.World.AIDirector.PlayerFaction;
		IOrderedEnumerable<KeyValuePair<uint, Character>> orderedEnumerable = playerFaction.Members.OrderBy((KeyValuePair<uint, Character> kv) => kv.Key);
		foreach (KeyValuePair<uint, Character> item in orderedEnumerable)
		{
			if (item.Value.Bedrooms.Count == 0)
			{
				mOwnerBox.Items[num] = item.Value.Name();
			}
			else
			{
				mOwnerBox.Items[num] = $"{item.Value.Name()} ({item.Value.Bedrooms.Count})";
			}
			num++;
		}
		Dictionary<uint, Faction> factions = GnomanEmpire.Instance.World.AIDirector.Factions;
		IOrderedEnumerable<KeyValuePair<uint, Faction>> orderedEnumerable2 = factions.OrderBy((KeyValuePair<uint, Faction> faction) => faction.Value.ID);
		foreach (KeyValuePair<uint, Faction> item2 in orderedEnumerable2)
		{
			if (item2.Key != Faction.PlayerFactionID && item2.Value.Ambassador != null)
			{
				Character ambassador = item2.Value.Ambassador;
				if (ambassador.Bedrooms.Count < 1 || ambassador.Bedrooms[0] == mBedroom)
				{
					mOwnerIDs.Add(ambassador.ID);
					mOwnerBox.Items[num] = new ListItem(ambassador.NameAndTitle(), item2.Value.Name);
					num++;
				}
			}
		}
	}
}
