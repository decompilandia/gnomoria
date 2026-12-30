namespace Game.GUI.Controls;

public class ExitDialog : Dialog
{
	private Button btnYes;

	private Button btnNo;

	private Label lblMessage;

	private ImageBox imgIcon;

	public ExitDialog(Manager manager)
		: base(manager)
	{
		string text = "Do you really want to exit " + Manager.Game.Window.Title + "?";
		ClientWidth = (int)Manager.Skin.Controls["Label"].Layers[0].Text.Font.Resource.MeasureString(text).X + 48 + 16 + 16 + 16;
		ClientHeight = 120;
		base.TopPanel.Visible = false;
		IconVisible = true;
		Resizable = false;
		Text = Manager.Game.Window.Title;
		Center();
		imgIcon = new ImageBox(Manager);
		imgIcon.Init();
		imgIcon.Image = Manager.Skin.Images["Icon.Question"].Resource;
		imgIcon.Left = 16;
		imgIcon.Top = 16;
		imgIcon.Width = 48;
		imgIcon.Height = 48;
		imgIcon.SizeMode = SizeMode.Stretched;
		lblMessage = new Label(Manager);
		lblMessage.Init();
		lblMessage.Left = 80;
		lblMessage.Top = 16;
		lblMessage.Width = ClientWidth - lblMessage.Left;
		lblMessage.Height = 48;
		lblMessage.Alignment = Alignment.TopLeft;
		lblMessage.Text = text;
		btnYes = new Button(Manager);
		btnYes.Init();
		btnYes.Left = base.BottomPanel.ClientWidth / 2 - btnYes.Width - 4;
		btnYes.Top = 8;
		btnYes.Text = "Yes";
		btnYes.ModalResult = ModalResult.Yes;
		btnNo = new Button(Manager);
		btnNo.Init();
		btnNo.Left = base.BottomPanel.ClientWidth / 2 + 4;
		btnNo.Top = 8;
		btnNo.Text = "No";
		btnNo.ModalResult = ModalResult.No;
		Add(imgIcon);
		Add(lblMessage);
		base.BottomPanel.Add(btnYes);
		base.BottomPanel.Add(btnNo);
		DefaultControl = btnNo;
	}

	public override void Init()
	{
		base.Init();
	}
}
