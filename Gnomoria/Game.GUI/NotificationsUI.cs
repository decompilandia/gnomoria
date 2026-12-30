using System;
using System.Collections.Generic;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class NotificationsUI : Panel
{
	private const float mHoldTime = 5f;

	private const float mFadeTime = 1f;

	private const int mLineHeight = 20;

	private const int mMaxActiveNotifications = 10;

	private List<NotificationUI> mActiveNotifications;

	private int mMobileBottomLimit = -1;

	public NotificationsUI(Manager manager)
		: base(manager)
	{
		Init();
		Color = Color.Transparent;
		Passive = true;
		CanFocus = false;
		Anchor = Anchors.Left | Anchors.Bottom;
		Height = 0;
		Width = 600;
#if ANDROID
		Width = Math.Max(100, Manager.TargetWidth - 12);
#endif
		Margins = new Margins(4, 4, 4, 12);
		Left = Margins.Left;
#if ANDROID
		Left = 6;
#endif
		Top = Manager.ScreenHeight - Margins.Bottom;
		mActiveNotifications = new List<NotificationUI>();
	}

	public void SetBottomLimit(int limit)
	{
		mMobileBottomLimit = limit;
		Width = Math.Max(100, Manager.TargetWidth - 12);
		Left = 6;
	}

	private int BottomLimit => mMobileBottomLimit > 0 ? mMobileBottomLimit : Manager.ScreenHeight;

	public void AddNotification(Notification notification)
	{
		if (mActiveNotifications.Count == 10)
		{
			mActiveNotifications[0].Dispose();
			Remove(mActiveNotifications[0]);
			mActiveNotifications.RemoveAt(0);
			for (int i = 0; i < mActiveNotifications.Count; i++)
			{
				mActiveNotifications[i].Top = i * 20;
			}
		}
		NotificationUI notificationUI = new NotificationUI(Manager);
		notificationUI.BuildNotification(notification);
		notificationUI.Timer = 5f;
		notificationUI.Top = mActiveNotifications.Count * 20;
		Add(notificationUI);
		mActiveNotifications.Add(notificationUI);
		Height = mActiveNotifications.Count * 20;
		Top = BottomLimit - Height - Margins.Bottom;
	}

	public void Update(float dt)
	{
		if ((bool)GnomanEmpire.Instance.World.Paused)
		{
			return;
		}
		int num = 0;
		while (num < mActiveNotifications.Count)
		{
			mActiveNotifications[num].Timer -= dt;
			if (mActiveNotifications[num].Timer < 0f)
			{
				if (mActiveNotifications[num].Alpha != byte.MaxValue)
				{
					mActiveNotifications[num].Dispose();
					Remove(mActiveNotifications[num]);
					mActiveNotifications.RemoveAt(num);
					continue;
				}
				mActiveNotifications[num].Timer += 1f;
				mActiveNotifications[num].Alpha = Math.Min((byte)(255f * (mActiveNotifications[num].Timer / 1f)), (byte)254);
			}
			else if (mActiveNotifications[num].Alpha < byte.MaxValue)
			{
				mActiveNotifications[num].Alpha = (byte)(255f * (mActiveNotifications[num].Timer / 1f));
			}
			mActiveNotifications[num].Top = num * 20;
			num++;
		}
		Height = mActiveNotifications.Count * 20;
		Top = BottomLimit - Height - Margins.Bottom;
	}
}
