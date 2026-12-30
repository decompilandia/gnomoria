using System.Collections.Generic;
using Game.GUI.Controls;

namespace Game.GUI;

public class KingdomRoomUI : TabbedWindowPanel
{
	private List<Button> mRoomList;

	private ComboBox mRoomBox;

	public KingdomRoomUI(Manager manager)
		: base(manager)
	{
	}

	public override void SetupPanel()
	{
		RoomManager roomManager = GnomanEmpire.Instance.Fortress.RoomManager;
		Map map = GnomanEmpire.Instance.Map;
		mRoomBox = new ComboBox(Manager);
		mRoomBox.Init();
		mRoomBox.Margins = new Margins(4, 4, 4, 0);
		mRoomBox.Top = mRoomBox.Margins.Top;
		mRoomBox.Left = mRoomBox.Margins.Left;
		mRoomBox.Width = 300;
		Add(mRoomBox);
		int num = roomManager.UnclaimedBedrooms.Count + roomManager.ClaimedBedrooms.Count;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		if (roomManager.CommunityRooms.TryGetValue(RoomType.DiningRoom, out var value))
		{
			num2 = value.Count;
		}
		if (roomManager.CommunityRooms.TryGetValue(RoomType.Dormitory, out value))
		{
			num3 = value.Count;
		}
		if (roomManager.CommunityRooms.TryGetValue(RoomType.Hospital, out value))
		{
			num4 = value.Count;
		}
		mRoomBox.Items.Add($"Total ({num + num2 + num3})");
		mRoomBox.Items.Add($"Personal Quarters ({roomManager.UnclaimedBedrooms.Count + roomManager.ClaimedBedrooms.Count})");
		mRoomBox.Items.Add($"Dormitories ({num3})");
		mRoomBox.Items.Add($"Dining Rooms ({num2})");
		mRoomBox.Items.Add($"Hospitals ({num4})");
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		LoweredPanel loweredPanel = new LoweredPanel(Manager);
		loweredPanel.Init();
		loweredPanel.Anchor = Anchors.Vertical | Anchors.Left;
		loweredPanel.Top = mRoomBox.Top + mRoomBox.Height + mRoomBox.Margins.Bottom + loweredPanel.Margins.Top;
		loweredPanel.Left = loweredPanel.Margins.Left;
		loweredPanel.Width = 300;
		loweredPanel.Height = ClientHeight - loweredPanel.Top - loweredPanel.Margins.Bottom;
		loweredPanel.Passive = true;
		loweredPanel.CanFocus = false;
		Add(loweredPanel);
		Label worthLabel = new Label(Manager);
		worthLabel.Init();
		worthLabel.Margins = new Margins(4, 0, 4, 0);
		worthLabel.Text = $"Worth: {0}";
		worthLabel.Left = worthLabel.Margins.Left;
		worthLabel.Top = worthLabel.Margins.Top;
		worthLabel.Width = loweredPanel.ClientWidth - worthLabel.Margins.Horizontal;
		loweredPanel.Add(worthLabel);
		LoweredPanel roomPanel = new LoweredPanel(Manager);
		roomPanel.Init();
		roomPanel.Anchor = Anchors.All;
		roomPanel.Top = mRoomBox.Top;
		roomPanel.Left = mRoomBox.Left + mRoomBox.Width + mRoomBox.Margins.Right + roomPanel.Margins.Left;
		roomPanel.Width = ClientWidth - roomPanel.Left - roomPanel.Margins.Right;
		roomPanel.Height = Height - roomPanel.Top - roomPanel.Margins.Bottom;
		roomPanel.AutoScroll = true;
		roomPanel.HorizontalScrollBarEnabled = false;
		roomPanel.VerticalScrollBarShow = true;
		roomPanel.Passive = true;
		roomPanel.CanFocus = false;
		roomPanel.ScrollTo(0, 0);
		Add(roomPanel);
		mRoomList = new List<Button>();
		mRoomBox.ItemIndexChanged += delegate
		{
			if (mRoomBox.ItemIndex != -1)
			{
				foreach (Button mRoom in mRoomList)
				{
					mRoom.Dispose();
					roomPanel.Remove(mRoom);
				}
				mRoomList.Clear();
				uint worth = 0u;
				int num5 = 0;
				if (mRoomBox.ItemIndex == 0 || mRoomBox.ItemIndex == 1)
				{
					foreach (PersonalQuarters unclaimedBedroom in roomManager.UnclaimedBedrooms)
					{
						CreateRoomButton(unclaimedBedroom, roomPanel, ref num5, ref worth);
					}
					foreach (PersonalQuarters claimedBedroom in roomManager.ClaimedBedrooms)
					{
						CreateRoomButton(claimedBedroom, roomPanel, ref num5, ref worth);
					}
				}
				if ((mRoomBox.ItemIndex == 0 || mRoomBox.ItemIndex == 2) && roomManager.CommunityRooms.TryGetValue(RoomType.Dormitory, out var value2))
				{
					foreach (CommunityRoom item in value2)
					{
						CreateRoomButton(item, roomPanel, ref num5, ref worth);
					}
				}
				if ((mRoomBox.ItemIndex == 0 || mRoomBox.ItemIndex == 3) && roomManager.CommunityRooms.TryGetValue(RoomType.DiningRoom, out value2))
				{
					foreach (CommunityRoom item2 in value2)
					{
						CreateRoomButton(item2, roomPanel, ref num5, ref worth);
					}
				}
				if ((mRoomBox.ItemIndex == 0 || mRoomBox.ItemIndex == 4) && roomManager.CommunityRooms.TryGetValue(RoomType.Hospital, out var value3))
				{
					foreach (CommunityRoom item3 in value3)
					{
						CreateRoomButton(item3, roomPanel, ref num5, ref worth);
					}
				}
				worthLabel.Text = $"Worth: {worth}";
			}
		};
		mRoomBox.ItemIndex = 0;
	}

	private Button CreateRoomButton(Room room, Panel roomPanel, ref int top, ref uint worth)
	{
		Button roomButton = new Button(Manager);
		roomButton.Init();
		roomButton.Margins = new Margins(4, 1, 4, 1);
		roomButton.Anchor = Anchors.Horizontal | Anchors.Top;
		roomButton.Text = room.Name;
		roomButton.Height = 20;
		roomButton.Left = roomButton.Margins.Left;
		roomButton.Width = roomPanel.ClientWidth - roomButton.Margins.Horizontal;
		roomButton.Tag = room;
		roomButton.Click += delegate
		{
			(roomButton.Tag as Room).ShowUI();
		};
		top += roomButton.Margins.Top;
		roomButton.Top = top;
		top += roomButton.Height + roomButton.Margins.Bottom;
		roomPanel.Add(roomButton);
		mRoomList.Add(roomButton);
		worth += room.TotalWorth();
		return roomButton;
	}

	public override void OnActivate()
	{
		base.OnActivate();
		mRoomBox.ItemIndex = 0;
	}
}
