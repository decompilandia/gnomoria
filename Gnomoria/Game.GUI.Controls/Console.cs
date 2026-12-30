using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Game.GUI.Controls;

public class Console : Container
{
	private TextBox txtMain = null;

	private ComboBox cmbMain;

	private ScrollBar sbVert;

	private EventedList<ConsoleMessage> buffer = new EventedList<ConsoleMessage>();

	private ChannelList channels = new ChannelList();

	private List<byte> filter = new List<byte>();

	private ConsoleMessageFormats messageFormat = ConsoleMessageFormats.None;

	private bool channelsVisible = true;

	private bool textBoxVisible = true;

	public virtual EventedList<ConsoleMessage> MessageBuffer
	{
		get
		{
			return buffer;
		}
		set
		{
			buffer.ItemAdded -= buffer_ItemAdded;
			buffer = value;
			buffer.ItemAdded += buffer_ItemAdded;
		}
	}

	public virtual ChannelList Channels
	{
		get
		{
			return channels;
		}
		set
		{
			channels.ItemAdded -= channels_ItemAdded;
			channels = value;
			channels.ItemAdded += channels_ItemAdded;
			channels_ItemAdded(null, null);
		}
	}

	public virtual List<byte> ChannelFilter
	{
		get
		{
			return filter;
		}
		set
		{
			filter = value;
		}
	}

	public virtual byte SelectedChannel
	{
		get
		{
			return channels[cmbMain.Text].Index;
		}
		set
		{
			cmbMain.Text = channels[value].Name;
		}
	}

	public virtual ConsoleMessageFormats MessageFormat
	{
		get
		{
			return messageFormat;
		}
		set
		{
			messageFormat = value;
		}
	}

	public virtual bool ChannelsVisible
	{
		get
		{
			return channelsVisible;
		}
		set
		{
			cmbMain.Visible = (channelsVisible = value);
			if (value && !textBoxVisible)
			{
				TextBoxVisible = false;
			}
			PositionControls();
		}
	}

	public virtual bool TextBoxVisible
	{
		get
		{
			return textBoxVisible;
		}
		set
		{
			txtMain.Visible = (textBoxVisible = value);
			if (!value && channelsVisible)
			{
				ChannelsVisible = false;
			}
			PositionControls();
		}
	}

	public event ConsoleMessageEventHandler MessageSent;

	public Console(Manager manager)
		: base(manager)
	{
		Width = 320;
		Height = 160;
		MinimumHeight = 64;
		MinimumWidth = 64;
		CanFocus = false;
		Resizable = false;
		Movable = false;
		cmbMain = new ComboBox(manager);
		cmbMain.Init();
		cmbMain.Top = Height - cmbMain.Height;
		cmbMain.Left = 0;
		cmbMain.Width = 128;
		cmbMain.Anchor = Anchors.Left | Anchors.Bottom;
		cmbMain.Detached = false;
		cmbMain.DrawSelection = false;
		cmbMain.Visible = channelsVisible;
		Add(cmbMain, client: false);
		txtMain = new TextBox(manager);
		txtMain.Init();
		txtMain.Top = Height - txtMain.Height;
		txtMain.Left = cmbMain.Width + 1;
		txtMain.Anchor = Anchors.Horizontal | Anchors.Bottom;
		txtMain.Detached = false;
		txtMain.Visible = textBoxVisible;
		txtMain.KeyDown += txtMain_KeyDown;
		txtMain.FocusGained += txtMain_FocusGained;
		Add(txtMain, client: false);
		sbVert = new ScrollBar(manager, Orientation.Vertical);
		sbVert.Init();
		sbVert.Top = 2;
		sbVert.Left = Width - 18;
		sbVert.Anchor = Anchors.Vertical | Anchors.Right;
		sbVert.Range = 1;
		sbVert.PageSize = 1;
		sbVert.Value = 0;
		sbVert.ValueChanged += sbVert_ValueChanged;
		Add(sbVert, client: false);
		ClientArea.Draw += ClientArea_Draw;
		buffer.ItemAdded += buffer_ItemAdded;
		channels.ItemAdded += channels_ItemAdded;
		channels.ItemRemoved += channels_ItemRemoved;
		PositionControls();
	}

	private void PositionControls()
	{
		if (txtMain != null)
		{
			txtMain.Left = (channelsVisible ? (cmbMain.Width + 1) : 0);
			txtMain.Width = (channelsVisible ? (Width - cmbMain.Width - 1) : Width);
			if (textBoxVisible)
			{
				ClientMargins = new Margins(Skin.ClientMargins.Left, Skin.ClientMargins.Top + 4, sbVert.Width + 6, txtMain.Height + 4);
				sbVert.Height = Height - txtMain.Height - 5;
			}
			else
			{
				ClientMargins = new Margins(Skin.ClientMargins.Left, Skin.ClientMargins.Top + 4, sbVert.Width + 6, 2);
				sbVert.Height = Height - 4;
			}
			Invalidate();
		}
	}

	public override void Init()
	{
		base.Init();
	}

	protected internal override void InitSkin()
	{
		base.InitSkin();
		Skin = new SkinControl(Manager.Skin.Controls["Console"]);
		PositionControls();
	}

	protected internal override void Update(GameTime gameTime)
	{
		base.Update(gameTime);
	}

	private void ClientArea_Draw(object sender, DrawEventArgs e)
	{
		SpriteFont resource = Skin.Layers[0].Text.Font.Resource;
		int num = new Rectangle(e.Rectangle.Left, e.Rectangle.Top, e.Rectangle.Width, e.Rectangle.Height).Bottom;
		if (buffer.Count <= 0)
		{
			return;
		}
		EventedList<ConsoleMessage> filteredBuffer = GetFilteredBuffer(filter);
		int num2 = filteredBuffer.Count;
		int num3 = sbVert.Value + sbVert.PageSize;
		int num4 = num3 - sbVert.PageSize;
		int num5 = sbVert.Range;
		for (int num6 = filteredBuffer.Count - 1; num6 >= 0; num6--)
		{
			int num7 = 4;
			string text = filteredBuffer[num6].Text;
			string text2 = "";
			ConsoleChannel consoleChannel = channels[filteredBuffer[num6].Channel];
			if ((messageFormat & ConsoleMessageFormats.ChannelName) == ConsoleMessageFormats.ChannelName)
			{
				text2 += $"[{channels[filteredBuffer[num6].Channel].Name}]";
			}
			if ((messageFormat & ConsoleMessageFormats.TimeStamp) == ConsoleMessageFormats.TimeStamp)
			{
				text2 = $"[{filteredBuffer[num6].Time.ToLongTimeString()}]" + text2;
			}
			if (text2 != "")
			{
				text = text2 + ": " + text;
			}
			num5--;
			if (num5 < num3)
			{
				num -= resource.LineSpacing;
			}
			List<string> list = TextBox.WrapText(text, ClientWidth, resource);
			for (int num8 = list.Count - 1; num8 >= 0; num8--)
			{
				num5--;
				if (num5 < num3)
				{
					num -= resource.LineSpacing;
					e.Renderer.DrawString(resource, list[num8], num7, num, consoleChannel.Color);
				}
			}
			if (num5 < num4)
			{
				break;
			}
		}
	}

	protected override void DrawControl(Renderer renderer, Rectangle rect, GameTime gameTime)
	{
		int num = (txtMain.Visible ? (txtMain.Height + 1) : 0);
		Rectangle rect2 = new Rectangle(rect.Left, rect.Top, rect.Width, rect.Height - num);
		base.DrawControl(renderer, rect2, gameTime);
	}

	private void txtMain_FocusGained(object sender, EventArgs e)
	{
		ConsoleChannel consoleChannel = channels[cmbMain.Text];
		if (consoleChannel != null)
		{
			txtMain.TextColor = consoleChannel.Color;
		}
	}

	private void txtMain_KeyDown(object sender, KeyEventArgs e)
	{
		SendMessage(e);
	}

	private void txtMain_GamePadDown(object sender, GamePadEventArgs e)
	{
		SendMessage(e);
	}

	private void SendMessage(EventArgs x)
	{
		_ = Manager.UseGuide;
		bool flag = 0 == 0;
		KeyEventArgs keyEventArgs = new KeyEventArgs();
		GamePadEventArgs gamePadEventArgs = new GamePadEventArgs(PlayerIndex.One);
		if (x is KeyEventArgs)
		{
			keyEventArgs = x as KeyEventArgs;
		}
		else if (x is GamePadEventArgs)
		{
			gamePadEventArgs = x as GamePadEventArgs;
		}
		ConsoleChannel consoleChannel = channels[cmbMain.Text];
		if (consoleChannel != null)
		{
			txtMain.TextColor = consoleChannel.Color;
			string text = txtMain.Text;
			if ((keyEventArgs.Key == Keys.Enter || gamePadEventArgs.Button == GamePadActions.Press) && text != null && text != "")
			{
				x.Handled = true;
				ConsoleMessageEventArgs consoleMessageEventArgs = new ConsoleMessageEventArgs(new ConsoleMessage(text, consoleChannel.Index));
				OnMessageSent(consoleMessageEventArgs);
				buffer.Add(new ConsoleMessage(consoleMessageEventArgs.Message.Text, consoleMessageEventArgs.Message.Channel));
				txtMain.Text = "";
				ClientArea.Invalidate();
				CalcScrolling();
			}
		}
	}

	protected virtual void OnMessageSent(ConsoleMessageEventArgs e)
	{
		if (this.MessageSent != null)
		{
			this.MessageSent(this, e);
		}
	}

	private void channels_ItemAdded(object sender, EventArgs e)
	{
		cmbMain.Items.Clear();
		for (int i = 0; i < channels.Count; i++)
		{
			cmbMain.Items.Add(channels[i].Name);
		}
	}

	private void channels_ItemRemoved(object sender, EventArgs e)
	{
		cmbMain.Items.Clear();
		for (int i = 0; i < channels.Count; i++)
		{
			cmbMain.Items.Add(channels[i].Name);
		}
	}

	private void buffer_ItemAdded(object sender, EventArgs e)
	{
		CalcScrolling();
		ClientArea.Invalidate();
	}

	private void CalcScrolling()
	{
		if (sbVert == null)
		{
			return;
		}
		SpriteFont resource = Skin.Layers[0].Text.Font.Resource;
		int lineSpacing = resource.LineSpacing;
		EventedList<ConsoleMessage> filteredBuffer = GetFilteredBuffer(filter);
		int num = filteredBuffer.Count;
		int num2 = (int)Math.Ceiling((float)ClientArea.ClientHeight / (float)lineSpacing);
		int num3 = 0;
		for (int i = 0; i < num; i++)
		{
			string text = filteredBuffer[i].Text;
			string text2 = "";
			ConsoleChannel consoleChannel = channels[filteredBuffer[i].Channel];
			if ((messageFormat & ConsoleMessageFormats.ChannelName) == ConsoleMessageFormats.ChannelName)
			{
				text2 += $"[{channels[filteredBuffer[i].Channel].Name}]";
			}
			if ((messageFormat & ConsoleMessageFormats.TimeStamp) == ConsoleMessageFormats.TimeStamp)
			{
				text2 = $"[{filteredBuffer[i].Time.ToLongTimeString()}]" + text2;
			}
			if (text2 != "")
			{
				text = text2 + ": " + text;
			}
			num3++;
			List<string> list = TextBox.WrapText(text, ClientWidth, resource);
			num3 += list.Count;
		}
		sbVert.Range = ((num == 0) ? 1 : num3);
		sbVert.PageSize = ((num == 0) ? 1 : num2);
		sbVert.Value = sbVert.Range;
	}

	private void sbVert_ValueChanged(object sender, EventArgs e)
	{
		ClientArea.Invalidate();
	}

	protected override void OnResize(ResizeEventArgs e)
	{
		CalcScrolling();
		base.OnResize(e);
	}

	private EventedList<ConsoleMessage> GetFilteredBuffer(List<byte> filter)
	{
		EventedList<ConsoleMessage> eventedList = new EventedList<ConsoleMessage>();
		if (filter.Count > 0)
		{
			for (int i = 0; i < buffer.Count; i++)
			{
				if (filter.Contains(buffer[i].Channel))
				{
					eventedList.Add(buffer[i]);
				}
			}
			return eventedList;
		}
		return buffer;
	}
}
