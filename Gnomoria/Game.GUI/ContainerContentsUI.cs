using Game.GUI.Controls;

namespace Game.GUI;

public class ContainerContentsUI : TabbedWindowPanel
{
	private StorageContainer mContainer;

	public ContainerContentsUI(Manager manager, StorageContainer container)
		: base(manager)
	{
		mContainer = container;
	}

	public override void SetupPanel()
	{
		int num = 0;
		LoweredPanel loweredPanel = new LoweredPanel(Manager);
		loweredPanel.Init();
		loweredPanel.Anchor = Anchors.All;
		loweredPanel.Left = loweredPanel.Margins.Left;
		loweredPanel.Top = loweredPanel.Margins.Top;
		loweredPanel.Width = ClientWidth - loweredPanel.Left - loweredPanel.Margins.Right;
		loweredPanel.Height = ClientHeight - loweredPanel.Top - loweredPanel.Margins.Bottom;
		loweredPanel.AutoScroll = true;
		Add(loweredPanel);
		foreach (Item containedResource in mContainer.ContainedResources)
		{
			Button button = CreateEntityButton(containedResource.Name(), containedResource);
			button.Left = button.Margins.Left;
			num = (button.Top = num + button.Margins.Top);
			num += button.Height + button.Margins.Bottom;
			loweredPanel.Add(button);
		}
	}

	private Button CreateTextButton(string name)
	{
		Button button = new Button(Manager);
		button.Text = name;
		Button button2 = button;
		button2.Init();
		button2.Margins = new Margins(4, 1, 4, 1);
		button2.Width = 350;
		return button2;
	}

	private Button CreateEntityButton(string name, GameEntity ent)
	{
		Button button = CreateTextButton(name);
		button.Tag = ent;
		button.Click += delegate
		{
			((GameEntity)button.Tag).ShowDetailsUI();
		};
		return button;
	}
}
