using Microsoft.Xna.Framework.Input;

namespace Game.GUI.Controls;

public class ModalContainer : Container
{
	private ModalResult modalResult = ModalResult.None;

	private ModalContainer lastModal = null;

	public override bool Visible
	{
		get
		{
			return base.Visible;
		}
		set
		{
			if (value)
			{
				Focused = true;
			}
			base.Visible = value;
		}
	}

	public virtual bool IsModal => Manager.ModalWindow == this;

	public virtual ModalResult ModalResult
	{
		get
		{
			return modalResult;
		}
		set
		{
			modalResult = value;
		}
	}

	public event WindowClosingEventHandler Closing;

	public event WindowClosedEventHandler Closed;

	public ModalContainer(Manager manager)
		: base(manager)
	{
	}

	public virtual void ShowModal()
	{
		lastModal = Manager.ModalWindow;
		Manager.ModalWindow = this;
		Manager.Input.KeyDown += Input_KeyDown;
	}

	public virtual void Close()
	{
		WindowClosingEventArgs windowClosingEventArgs = new WindowClosingEventArgs();
		OnClosing(windowClosingEventArgs);
		if (!windowClosingEventArgs.Cancel)
		{
			Manager.Input.KeyDown -= Input_KeyDown;
			Manager.Input.GamePadDown -= Input_GamePadDown;
			Manager.ModalWindow = lastModal;
			if (lastModal != null)
			{
				lastModal.Focused = true;
			}
			Hide();
			WindowClosedEventArgs windowClosedEventArgs = new WindowClosedEventArgs();
			OnClosed(windowClosedEventArgs);
			if (windowClosedEventArgs.Dispose)
			{
				Dispose();
			}
		}
	}

	public virtual void Close(ModalResult modalResult)
	{
		ModalResult = modalResult;
		Close();
	}

	protected virtual void OnClosing(WindowClosingEventArgs e)
	{
		if (this.Closing != null)
		{
			this.Closing(this, e);
		}
	}

	protected virtual void OnClosed(WindowClosedEventArgs e)
	{
		if (this.Closed != null)
		{
			this.Closed(this, e);
		}
	}

	private void Input_KeyDown(object sender, KeyEventArgs e)
	{
		if (Visible && Manager.FocusedControl != null && Manager.FocusedControl.Root == this && e.Key != Keys.Escape)
		{
		}
	}

	private void Input_GamePadDown(object sender, GamePadEventArgs e)
	{
		if (Visible && Manager.FocusedControl != null && Manager.FocusedControl.Root == this)
		{
			if (e.Button == (GamePadActions as WindowGamePadActions).Accept)
			{
				Close(ModalResult.Ok);
			}
			else if (e.Button == (GamePadActions as WindowGamePadActions).Cancel)
			{
				Close(ModalResult.Cancel);
			}
		}
	}
}
