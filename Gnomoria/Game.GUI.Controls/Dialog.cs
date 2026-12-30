namespace Game.GUI.Controls;

public class Dialog : Window
{
	private Panel pnlTop = null;

	private Label lblCapt = null;

	private Label lblDesc = null;

	private Panel pnlBottom = null;

	public Panel TopPanel => pnlTop;

	public Panel BottomPanel => pnlBottom;

	public Label Caption => lblCapt;

	public Label Description => lblDesc;

	public Dialog(Manager manager)
		: base(manager)
	{
		pnlTop = new Panel(manager);
		pnlTop.Anchor = Anchors.Horizontal | Anchors.Top;
		pnlTop.Init();
		pnlTop.Parent = this;
		pnlTop.Width = ClientWidth;
		pnlTop.Height = 64;
		pnlTop.BevelBorder = BevelBorder.Bottom;
		lblCapt = new Label(manager);
		lblCapt.Init();
		lblCapt.Parent = pnlTop;
		lblCapt.Width = lblCapt.Parent.ClientWidth - 16;
		lblCapt.Text = "Caption";
		lblCapt.Left = 8;
		lblCapt.Top = 8;
		lblCapt.Alignment = Alignment.TopLeft;
		lblCapt.Anchor = Anchors.Horizontal | Anchors.Top;
		lblDesc = new Label(manager);
		lblDesc.Init();
		lblDesc.Parent = pnlTop;
		lblDesc.Width = lblDesc.Parent.ClientWidth - 16;
		lblDesc.Left = 8;
		lblDesc.Text = "Description text.";
		lblDesc.Alignment = Alignment.TopLeft;
		lblDesc.Anchor = Anchors.Horizontal | Anchors.Top;
		pnlBottom = new Panel(manager);
		pnlBottom.Init();
		pnlBottom.Parent = this;
		pnlBottom.Width = ClientWidth;
		pnlBottom.Height = 40;
		pnlBottom.Top = ClientHeight - pnlBottom.Height;
		pnlBottom.BevelBorder = BevelBorder.Top;
		pnlBottom.Anchor = Anchors.Horizontal | Anchors.Bottom;
	}

	public override void Init()
	{
		base.Init();
		SkinLayer skinLayer = new SkinLayer(lblCapt.Skin.Layers[0]);
		skinLayer.Text.Font.Resource = Manager.Skin.Fonts[Manager.Skin.Controls["Dialog"].Layers["TopPanel"].Attributes["CaptFont"].Value].Resource;
		skinLayer.Text.Colors.Enabled = Utilities.ParseColor(Manager.Skin.Controls["Dialog"].Layers["TopPanel"].Attributes["CaptFontColor"].Value);
		SkinLayer skinLayer2 = new SkinLayer(lblDesc.Skin.Layers[0]);
		skinLayer2.Text.Font.Resource = Manager.Skin.Fonts[Manager.Skin.Controls["Dialog"].Layers["TopPanel"].Attributes["DescFont"].Value].Resource;
		skinLayer2.Text.Colors.Enabled = Utilities.ParseColor(Manager.Skin.Controls["Dialog"].Layers["TopPanel"].Attributes["DescFontColor"].Value);
		pnlTop.Color = Utilities.ParseColor(Manager.Skin.Controls["Dialog"].Layers["TopPanel"].Attributes["Color"].Value);
		pnlTop.BevelMargin = int.Parse(Manager.Skin.Controls["Dialog"].Layers["TopPanel"].Attributes["BevelMargin"].Value);
		pnlTop.BevelStyle = Utilities.ParseBevelStyle(Manager.Skin.Controls["Dialog"].Layers["TopPanel"].Attributes["BevelStyle"].Value);
		lblCapt.Skin = new SkinControl(lblCapt.Skin);
		lblCapt.Skin.Layers[0] = skinLayer;
		lblCapt.Height = Manager.Skin.Fonts[Manager.Skin.Controls["Dialog"].Layers["TopPanel"].Attributes["CaptFont"].Value].Height;
		lblDesc.Skin = new SkinControl(lblDesc.Skin);
		lblDesc.Skin.Layers[0] = skinLayer2;
		lblDesc.Height = Manager.Skin.Fonts[Manager.Skin.Controls["Dialog"].Layers["TopPanel"].Attributes["DescFont"].Value].Height;
		lblDesc.Top = lblCapt.Top + lblCapt.Height + 4;
		lblDesc.Height = lblDesc.Parent.ClientHeight - lblDesc.Top - 8;
		pnlBottom.Color = Utilities.ParseColor(Manager.Skin.Controls["Dialog"].Layers["BottomPanel"].Attributes["Color"].Value);
		pnlBottom.BevelMargin = int.Parse(Manager.Skin.Controls["Dialog"].Layers["BottomPanel"].Attributes["BevelMargin"].Value);
		pnlBottom.BevelStyle = Utilities.ParseBevelStyle(Manager.Skin.Controls["Dialog"].Layers["BottomPanel"].Attributes["BevelStyle"].Value);
	}
}
