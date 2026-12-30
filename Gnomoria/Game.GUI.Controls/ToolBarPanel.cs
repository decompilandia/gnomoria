using Microsoft.Xna.Framework;

namespace Game.GUI.Controls;

public class ToolBarPanel : Control
{
	public ToolBarPanel(Manager manager)
		: base(manager)
	{
		Width = 64;
		Height = 25;
	}

	public override void Init()
	{
		base.Init();
	}

	protected internal override void InitSkin()
	{
		base.InitSkin();
		Skin = new SkinControl(Manager.Skin.Controls["ToolBarPanel"]);
	}

	protected override void DrawControl(Renderer renderer, Rectangle rect, GameTime gameTime)
	{
		base.DrawControl(renderer, rect, gameTime);
	}

	protected override void OnResize(ResizeEventArgs e)
	{
		base.OnResize(e);
	}

	protected internal override void Update(GameTime gameTime)
	{
		base.Update(gameTime);
		AlignBars();
	}

	private void AlignBars()
	{
		int[] array = new int[8];
		int num = 0;
		int num2 = -1;
		foreach (Control control in Controls)
		{
			if (control is ToolBar)
			{
				ToolBar toolBar = control as ToolBar;
				if (toolBar.FullRow)
				{
					toolBar.Width = Width;
				}
				toolBar.Left = array[toolBar.Row];
				toolBar.Top = toolBar.Row * toolBar.Height + ((toolBar.Row > 0) ? 1 : 0);
				array[toolBar.Row] += toolBar.Width + 1;
				if (toolBar.Row > num2)
				{
					num2 = toolBar.Row;
					num = toolBar.Top + toolBar.Height + 1;
				}
			}
		}
		Height = num;
	}
}
