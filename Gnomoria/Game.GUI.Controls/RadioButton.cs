using Microsoft.Xna.Framework;

namespace Game.GUI.Controls;

public class RadioButton : CheckBox
{
	private const string skRadioButton = "RadioButton";

	private RadioButtonMode mode = RadioButtonMode.Auto;

	public RadioButtonMode Mode
	{
		get
		{
			return mode;
		}
		set
		{
			mode = value;
		}
	}

	public RadioButton(Manager manager)
		: base(manager)
	{
	}

	public override void Init()
	{
		base.Init();
	}

	protected internal override void InitSkin()
	{
		base.InitSkin();
		Skin = new SkinControl(Manager.Skin.Controls["RadioButton"]);
	}

	protected override void DrawControl(Renderer renderer, Rectangle rect, GameTime gameTime)
	{
		base.DrawControl(renderer, rect, gameTime);
	}

	protected override void OnClick(EventArgs e)
	{
		MouseEventArgs mouseEventArgs = ((e is MouseEventArgs) ? ((MouseEventArgs)e) : new MouseEventArgs());
		if ((mouseEventArgs.Button == MouseButton.Left || mouseEventArgs.Button == MouseButton.None) && mode == RadioButtonMode.Auto)
		{
			if (Parent != null)
			{
				ControlsList controlsList = Parent.Controls as ControlsList;
				for (int i = 0; i < controlsList.Count; i++)
				{
					if (controlsList[i] is RadioButton)
					{
						(controlsList[i] as RadioButton).Checked = false;
					}
				}
			}
			else if (Parent == null && Manager != null)
			{
				ControlsList controlsList = Manager.Controls as ControlsList;
				for (int i = 0; i < controlsList.Count; i++)
				{
					if (controlsList[i] is RadioButton)
					{
						(controlsList[i] as RadioButton).Checked = false;
					}
				}
			}
		}
		base.OnClick(e);
	}
}
