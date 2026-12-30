using System.Collections.Generic;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class NotificationOverviewUI : TabbedWindowPanel
{
	private LoweredPanel mNotifPanel;

	private List<uint> mIndexToDay;

	public NotificationOverviewUI(Manager manager)
		: base(manager)
	{
		mNotifPanel = null;
		mIndexToDay = new List<uint>();
	}

	public override void SetupPanel()
	{
		LinkedList<Notification> recentNotifications = GnomanEmpire.Instance.World.NotificationManager.RecentNotifications;
		Dictionary<uint, List<Notification>> notifications = GnomanEmpire.Instance.World.NotificationManager.Notifications;
		ComboBox filterBox = new ComboBox(Manager);
		filterBox.Init();
		filterBox.ReadOnly = true;
		filterBox.Items.Add("Recent");
		filterBox.Left = filterBox.Margins.Left;
		filterBox.Top = filterBox.Margins.Top;
		filterBox.Height = 24;
		filterBox.Width = 250;
		filterBox.ListBox.Width = 300;
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<uint, List<Notification>> item in notifications)
		{
			list.Insert(0, item.Key);
		}
		foreach (uint item2 in list)
		{
			filterBox.Items.Add(Region.DayString(item2));
			mIndexToDay.Add(item2);
		}
		filterBox.ItemIndexChanged += delegate
		{
			BuildPanel(filterBox.ItemIndex - 1);
		};
		filterBox.ItemIndex = 0;
		Add(filterBox);
	}

	private void BuildPanel(int index)
	{
		LinkedList<Notification> recentNotifications = GnomanEmpire.Instance.World.NotificationManager.RecentNotifications;
		Dictionary<uint, List<Notification>> notifications = GnomanEmpire.Instance.World.NotificationManager.Notifications;
		if (mNotifPanel != null)
		{
			mNotifPanel.Dispose();
			Remove(mNotifPanel);
		}
		mNotifPanel = new LoweredPanel(Manager);
		mNotifPanel.Init();
		mNotifPanel.Left = mNotifPanel.Margins.Left;
		mNotifPanel.Top = 36;
		mNotifPanel.Width = Width - mNotifPanel.Left - mNotifPanel.Margins.Right;
		mNotifPanel.AutoScroll = true;
		mNotifPanel.Height = Height - mNotifPanel.Top - ClientMargins.Vertical - mNotifPanel.Margins.Bottom;
		int num = 0;
		if (index < 0)
		{
			foreach (Notification item in recentNotifications)
			{
				Panel panel = CreateNotificationPanel(item);
				panel.Top = num;
				num += panel.Height + panel.Margins.Vertical;
				mNotifPanel.Add(panel);
			}
		}
		else
		{
			List<Notification> list = notifications[mIndexToDay[index]];
			foreach (Notification item2 in list)
			{
				Panel panel = CreateNotificationPanel(item2);
				panel.Top = num;
				num += panel.Height + panel.Margins.Vertical;
				mNotifPanel.Add(panel);
			}
		}
		mNotifPanel.ScrollTo(0, num);
		Add(mNotifPanel);
	}

	private Panel CreateNotificationPanel(Notification notification)
	{
		Panel panel = new Panel(Manager);
		panel.Init();
		panel.Color = Color.Transparent;
		panel.Passive = true;
		panel.CanFocus = false;
		panel.Width = Width - 25;
		panel.Anchor = Anchors.Horizontal | Anchors.Top;
		panel.Height = 16;
		panel.Margins = new Margins(2);
		if (notification.HasPosition)
		{
			Button button = new Button(Manager);
			button.Init();
			button.Height = 16;
			button.Width = 16;
			button.Text = "";
			button.Click += delegate
			{
				GnomanEmpire.Instance.Camera.MoveTo(notification.Position);
			};
			panel.Add(button);
		}
		Label label = new Label(Manager);
		label.Init();
		label.Height = 16;
		label.Width = panel.Width - 20;
		label.Left = 20;
		label.Alignment = Alignment.MiddleLeft;
		label.Text = notification.Message;
		panel.Add(label);
		return panel;
	}
}
