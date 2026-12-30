using System;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class NotificationUI : Panel
{
	private Notification mNotification;

	private float mTimer;

	public float Timer
	{
		get
		{
			return mTimer;
		}
		set
		{
			mTimer = value;
		}
	}

	public NotificationUI(Manager manager)
		: base(manager)
	{
		Init();
		Color = Color.Transparent;
		Passive = true;
		CanFocus = false;
		Width = 600;
#if ANDROID
		Width = Math.Max(100, Manager.TargetWidth - 12);
#endif
		Height = 16;
		Margins = new Margins(2);
		mTimer = 0f;
	}

	public void BuildNotification(Notification notification)
	{
		mNotification = notification;
		if (mNotification.HasPosition)
		{
			Button button = new Button(Manager);
			button.Init();
			button.Height = 16;
			button.Width = 16;
			button.Text = "";
			button.Click += delegate
			{
				GnomanEmpire.Instance.Camera.MoveTo(mNotification.Position);
			};
			Add(button);
		}
		Label label = new Label(Manager);
		label.Init();
		label.Height = 16;
		label.Width = Width - 20;
		label.Left = 20;
		label.Alignment = Alignment.MiddleLeft;
		label.Text = mNotification.Message;
		Add(label);
	}
}
