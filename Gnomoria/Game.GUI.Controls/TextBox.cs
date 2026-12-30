using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SDL2;

namespace Game.GUI.Controls;

public class TextBox : ClipControl
{
	private struct Selection
	{
		private int start;

		private int end;

		public int Start
		{
			get
			{
				if (start > end && start != -1 && end != -1)
				{
					return end;
				}
				return start;
			}
			set
			{
				start = value;
			}
		}

		public int End
		{
			get
			{
				if (end < start && start != -1 && end != -1)
				{
					return start;
				}
				return end;
			}
			set
			{
				end = value;
			}
		}

		public bool IsEmpty => Start == -1 && End == -1;

		public int Length => (!IsEmpty) ? (End - Start) : 0;

		public Selection(int start, int end)
		{
			this.start = start;
			this.end = end;
		}

		public void Clear()
		{
			Start = -1;
			End = -1;
		}
	}

	private const string skTextBox = "TextBox";

	private const string lrTextBox = "Control";

	private const string lrCursor = "Cursor";

	private const string crDefault = "Default";

	private const string crText = "Text";

	private bool showCursor = false;

	private double flashTime = 0.0;

	private int posx = 0;

	private int posy = 0;

	private char passwordChar = '•';

	private TextBoxMode mode = TextBoxMode.Normal;

	private string shownText = "";

	private bool readOnly = false;

	private bool drawBorders = true;

	private Selection selection = new Selection(-1, -1);

	private bool caretVisible = true;

	private ScrollBar horz = null;

	private ScrollBar vert = null;

	private List<string> lines = new List<string>();

	private int linesDrawn = 0;

	private int charsDrawn = 0;

	private SpriteFont font = null;

	private bool wordWrap = false;

	private ScrollBars scrollBars = ScrollBars.Both;

	private string Separator = "\n";

	private string text = "";

	private string buffer = "";

	private bool autoSelection = true;

	private int PosX
	{
		get
		{
			return posx;
		}
		set
		{
			posx = value;
			if (posx < 0)
			{
				posx = 0;
			}
			if (posx > Lines[PosY].Length)
			{
				posx = Lines[PosY].Length;
			}
		}
	}

	private int PosY
	{
		get
		{
			return posy;
		}
		set
		{
			posy = value;
			if (posy < 0)
			{
				posy = 0;
			}
			if (posy > Lines.Count - 1)
			{
				posy = Lines.Count - 1;
			}
			PosX = PosX;
		}
	}

	private int Pos
	{
		get
		{
			return GetPos(PosX, PosY);
		}
		set
		{
			PosY = GetPosY(value);
			PosX = GetPosX(value);
		}
	}

	public virtual ScrollBars ScrollBars
	{
		get
		{
			return scrollBars;
		}
		set
		{
			scrollBars = value;
			SetupBars();
		}
	}

	public virtual char PasswordChar
	{
		get
		{
			return passwordChar;
		}
		set
		{
			passwordChar = value;
			if (ClientArea != null)
			{
				ClientArea.Invalidate();
			}
		}
	}

	public virtual bool CaretVisible
	{
		get
		{
			return caretVisible;
		}
		set
		{
			caretVisible = value;
		}
	}

	public virtual TextBoxMode Mode
	{
		get
		{
			return mode;
		}
		set
		{
			if (value != TextBoxMode.Multiline)
			{
				Text = Text.Replace(Separator, "");
			}
			mode = value;
			selection.Clear();
			if (ClientArea != null)
			{
				ClientArea.Invalidate();
			}
			SetupBars();
		}
	}

	public virtual bool ReadOnly
	{
		get
		{
			return readOnly;
		}
		set
		{
			readOnly = value;
		}
	}

	public virtual bool DrawBorders
	{
		get
		{
			return drawBorders;
		}
		set
		{
			drawBorders = value;
			if (ClientArea != null)
			{
				ClientArea.Invalidate();
			}
		}
	}

	public virtual int CursorPosition
	{
		get
		{
			return Pos;
		}
		set
		{
			Pos = value;
		}
	}

	public virtual string SelectedText
	{
		get
		{
			if (selection.IsEmpty)
			{
				return "";
			}
			return Text.Substring(selection.Start, selection.Length);
		}
	}

	public virtual int SelectionStart
	{
		get
		{
			if (selection.IsEmpty)
			{
				return Pos;
			}
			return selection.Start;
		}
		set
		{
			Pos = value;
			if (Pos < 0)
			{
				Pos = 0;
			}
			if (Pos > Text.Length)
			{
				Pos = Text.Length;
			}
			selection.Start = Pos;
			if (selection.End == -1)
			{
				selection.End = Pos;
			}
			ClientArea.Invalidate();
		}
	}

	public virtual bool AutoSelection
	{
		get
		{
			return autoSelection;
		}
		set
		{
			autoSelection = value;
		}
	}

	public virtual int SelectionLength
	{
		get
		{
			return selection.Length;
		}
		set
		{
			if (value == 0)
			{
				selection.End = selection.Start;
			}
			else if (selection.IsEmpty)
			{
				selection.Start = 0;
				selection.End = value;
			}
			else if (!selection.IsEmpty)
			{
				selection.End = selection.Start + value;
			}
			if (!selection.IsEmpty)
			{
				if (selection.Start < 0)
				{
					selection.Start = 0;
				}
				if (selection.Start > Text.Length)
				{
					selection.Start = Text.Length;
				}
				if (selection.End < 0)
				{
					selection.End = 0;
				}
				if (selection.End > Text.Length)
				{
					selection.End = Text.Length;
				}
			}
			ClientArea.Invalidate();
		}
	}

	private List<string> Lines
	{
		get
		{
			return lines;
		}
		set
		{
			lines = value;
		}
	}

	public override string Text
	{
		get
		{
			return text;
		}
		set
		{
			if (mode != TextBoxMode.Multiline && value != null)
			{
				value = value.Replace(Separator, "");
			}
			text = value;
			if (!Suspended)
			{
				OnTextChanged(new EventArgs());
			}
			lines = SplitLines(text);
			if (ClientArea != null)
			{
				ClientArea.Invalidate();
			}
			SetupBars();
			ProcessScrolling();
		}
	}

	public TextBox(Manager manager)
		: base(manager)
	{
		CheckLayer(Skin, "Cursor");
		SetDefaultSize(128, 20);
		Lines.Add("");
		ClientArea.Draw += ClientArea_Draw;
		vert = new ScrollBar(manager, Orientation.Vertical);
		horz = new ScrollBar(manager, Orientation.Horizontal);
	}

	public override void Init()
	{
		base.Init();
		vert.Init();
		vert.Range = 1;
		vert.PageSize = 1;
		vert.Value = 0;
		vert.Anchor = Anchors.Vertical | Anchors.Right;
		vert.ValueChanged += sb_ValueChanged;
		horz.Init();
		horz.Range = ClientArea.Width;
		horz.PageSize = ClientArea.Width;
		horz.Value = 0;
		horz.Anchor = Anchors.Horizontal | Anchors.Bottom;
		horz.ValueChanged += sb_ValueChanged;
		horz.Visible = false;
		vert.Visible = false;
		Add(vert, client: false);
		Add(horz, client: false);
	}

	protected internal override void InitSkin()
	{
		base.InitSkin();
		Skin = new SkinControl(Manager.Skin.Controls["TextBox"]);
		base.Cursor = Manager.Skin.Cursors["Text"].Resource;
		font = ((Skin.Layers["Control"].Text != null) ? Skin.Layers["Control"].Text.Font.Resource : null);
	}

	protected override void DrawControl(Renderer renderer, Rectangle rect, GameTime gameTime)
	{
		if (drawBorders)
		{
			base.DrawControl(renderer, rect, gameTime);
		}
	}

	private int GetFitChars(string text, int width)
	{
		int result = text.Length;
		int num = 0;
		for (int i = 0; i < text.Length; i++)
		{
			num = (int)font.MeasureString(text.Substring(0, i)).X;
			if (num > width)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	private void DeterminePages()
	{
		if (ClientArea != null)
		{
			int lineSpacing = font.LineSpacing;
			linesDrawn = ClientArea.Height / lineSpacing;
			if (linesDrawn > Lines.Count)
			{
				linesDrawn = Lines.Count;
			}
			charsDrawn = ClientArea.Width - 1;
		}
	}

	private string GetMaxLine()
	{
		int num = 0;
		int index = 0;
		for (int i = 0; i < Lines.Count; i++)
		{
			if (Lines[i].Length > num)
			{
				num = Lines[i].Length;
				index = i;
			}
		}
		return (Lines.Count > 0) ? Lines[index] : "";
	}

	private void ClientArea_Draw(object sender, DrawEventArgs e)
	{
		SkinLayer skinLayer = Skin.Layers["Control"];
		Color color = Skin.Layers["Control"].Text.Colors.Enabled;
		switch (ControlState)
		{
		case ControlState.Hovered:
			color = (color = skinLayer.Text.Colors.Hovered);
			break;
		case ControlState.Pressed:
			color = skinLayer.Text.Colors.Pressed;
			break;
		case ControlState.Focused:
			color = skinLayer.Text.Colors.Focused;
			break;
		case ControlState.Disabled:
			color = skinLayer.Text.Colors.Disabled;
			break;
		}
		SkinLayer skinLayer2 = Skin.Layers["Cursor"];
		Alignment alignment = ((mode == TextBoxMode.Multiline) ? Alignment.TopLeft : Alignment.MiddleLeft);
		Renderer renderer = e.Renderer;
		Rectangle rectangle = e.Rectangle;
		bool flag = !selection.IsEmpty;
		string text = "";
		font = ((Skin.Layers["Control"].Text != null) ? Skin.Layers["Control"].Text.Font.Resource : null);
		if (Text == null || font == null)
		{
			return;
		}
		DeterminePages();
		if (mode == TextBoxMode.Multiline)
		{
			shownText = Text;
			text = Lines[PosY];
		}
		else if (mode == TextBoxMode.Password)
		{
			shownText = "";
			for (int i = 0; i < Text.Length; i++)
			{
				shownText += passwordChar;
			}
			text = shownText;
		}
		else
		{
			shownText = Text;
			text = Lines[PosY];
		}
		if (TextColor != Control.UndefinedColor)
		{
			color = TextColor;
		}
		if (mode != TextBoxMode.Multiline)
		{
			linesDrawn = 0;
			vert.Value = 0;
		}
		if (flag)
		{
			DrawSelection(e.Renderer, rectangle);
		}
		int lineSpacing = font.LineSpacing;
		if (showCursor && caretVisible)
		{
			Vector2 vector = Vector2.Zero;
			if (PosX > 0 && PosX <= text.Length)
			{
				vector = font.MeasureString(text.Substring(0, PosX));
			}
			if (vector.Y == 0f)
			{
				vector = font.MeasureString(" ");
				vector.X = 0f;
			}
			int num = rectangle.Height - font.LineSpacing;
			Rectangle rect = new Rectangle(rectangle.Left - horz.Value + (int)vector.X, rectangle.Top + num / 2, skinLayer2.Width, font.LineSpacing);
			if (mode == TextBoxMode.Multiline)
			{
				rect = new Rectangle(rectangle.Left + (int)vector.X - horz.Value, rectangle.Top + (PosY - vert.Value) * font.LineSpacing, skinLayer2.Width, font.LineSpacing);
			}
			skinLayer2.Alignment = alignment;
			renderer.DrawLayer(skinLayer2, rect, color, 0);
		}
		for (int i = 0; i < linesDrawn + 1; i++)
		{
			int num2 = i + vert.Value;
			if (num2 >= Lines.Count || num2 < 0)
			{
				break;
			}
			if (Lines[num2] != "")
			{
				if (mode == TextBoxMode.Multiline)
				{
					renderer.DrawString(font, Lines[num2], rectangle.Left - horz.Value, rectangle.Top + i * lineSpacing, color);
				}
				else
				{
					renderer.DrawString(rect: new Rectangle(rectangle.Left - horz.Value, rectangle.Top, rectangle.Width, rectangle.Height), font: font, text: shownText, color: color, alignment: alignment, ellipsis: false);
				}
			}
		}
	}

	private int GetStringWidth(string text, int count)
	{
		if (count > text.Length)
		{
			count = text.Length;
		}
		return (int)font.MeasureString(text.Substring(0, count)).X;
	}

	private void ProcessScrolling()
	{
		if (vert != null && horz != null)
		{
			vert.PageSize = linesDrawn;
			horz.PageSize = charsDrawn;
			if (horz.PageSize > horz.Range)
			{
				horz.PageSize = horz.Range;
			}
			if (PosY >= vert.Value + vert.PageSize)
			{
				vert.Value = PosY + 1 - vert.PageSize;
			}
			else if (PosY < vert.Value)
			{
				vert.Value = PosY;
			}
			if (GetStringWidth(Lines[PosY], PosX) >= horz.Value + horz.PageSize)
			{
				horz.Value = GetStringWidth(Lines[PosY], PosX) + 1 - horz.PageSize;
			}
			else if (GetStringWidth(Lines[PosY], PosX) < horz.Value)
			{
				horz.Value = GetStringWidth(Lines[PosY], PosX) - horz.PageSize;
			}
		}
	}

	private void DrawSelection(Renderer renderer, Rectangle rect)
	{
		if (selection.IsEmpty)
		{
			return;
		}
		int start = selection.Start;
		int end = selection.End;
		int posY = GetPosY(start);
		int posY2 = GetPosY(end);
		int posX = GetPosX(start);
		int posX2 = GetPosX(end);
		int lineSpacing = font.LineSpacing;
		int num = posY;
		int num2 = posY2;
		if (num < vert.Value)
		{
			num = vert.Value;
		}
		if (num2 > vert.Value + linesDrawn)
		{
			num2 = vert.Value + linesDrawn;
		}
		for (int i = num; i <= num2; i++)
		{
			Rectangle empty = Rectangle.Empty;
			if (mode == TextBoxMode.Normal)
			{
				int num3 = ClientArea.Height - font.LineSpacing;
				empty = new Rectangle(rect.Left - horz.Value + (int)font.MeasureString(Lines[i].Substring(0, posX)).X, rect.Top + num3 / 2, (int)font.MeasureString(Lines[i].Substring(0, posX2)).X - (int)font.MeasureString(Lines[i].Substring(0, posX)).X, lineSpacing);
			}
			else
			{
				empty = ((posY != posY2) ? ((i != posY) ? ((i != posY2) ? new Rectangle(rect.Left - horz.Value, rect.Top + (i - vert.Value) * lineSpacing, (int)font.MeasureString(Lines[i]).X, lineSpacing) : new Rectangle(rect.Left - horz.Value, rect.Top + (i - vert.Value) * lineSpacing, (int)font.MeasureString(Lines[i].Substring(0, posX2)).X, lineSpacing)) : new Rectangle(rect.Left - horz.Value + (int)font.MeasureString(Lines[i].Substring(0, posX)).X, rect.Top + (i - vert.Value) * lineSpacing, (int)font.MeasureString(Lines[i]).X - (int)font.MeasureString(Lines[i].Substring(0, posX)).X, lineSpacing)) : new Rectangle(rect.Left - horz.Value + (int)font.MeasureString(Lines[i].Substring(0, posX)).X, rect.Top + (i - vert.Value) * lineSpacing, (int)font.MeasureString(Lines[i].Substring(0, posX2)).X - (int)font.MeasureString(Lines[i].Substring(0, posX)).X, lineSpacing));
			}
			renderer.Draw(Manager.Skin.Images["Control"].Resource, empty, Color.FromNonPremultiplied(160, 160, 160, 128));
		}
	}

	protected internal override void Update(GameTime gameTime)
	{
		base.Update(gameTime);
		bool flag = showCursor;
		showCursor = Focused;
		if (Focused)
		{
			flashTime += gameTime.ElapsedGameTime.TotalSeconds;
			showCursor = flashTime < 0.5;
			if (flashTime > 1.0)
			{
				flashTime = 0.0;
			}
		}
		if (flag != showCursor)
		{
			ClientArea.Invalidate();
		}
	}

	private int FindPrevWord(string text)
	{
		bool flag = false;
		int num = Pos - 1;
		if (num < 0)
		{
			num = 0;
		}
		if (num >= text.Length)
		{
			num = text.Length - 1;
		}
		for (int num2 = num; num2 >= 0; num2--)
		{
			if (char.IsLetterOrDigit(text[num2]))
			{
				flag = true;
			}
			else if (flag && !char.IsLetterOrDigit(text[num2]))
			{
				return num2 + 1;
			}
		}
		return 0;
	}

	private int FindNextWord(string text)
	{
		bool flag = false;
		for (int i = Pos; i < text.Length - 1; i++)
		{
			if (!char.IsLetterOrDigit(text[i]))
			{
				flag = true;
			}
			else if (flag && char.IsLetterOrDigit(text[i]))
			{
				return i;
			}
		}
		return text.Length;
	}

	private int GetPosY(int pos)
	{
		if (pos >= Text.Length)
		{
			return Lines.Count - 1;
		}
		int num = pos;
		for (int i = 0; i < Lines.Count; i++)
		{
			num -= Lines[i].Length + Separator.Length;
			if (num < 0)
			{
				num = num + Lines[i].Length + Separator.Length;
				return i;
			}
		}
		return 0;
	}

	private int GetPosX(int pos)
	{
		if (pos >= Text.Length)
		{
			return Lines[Lines.Count - 1].Length;
		}
		int num = pos;
		for (int i = 0; i < Lines.Count; i++)
		{
			num -= Lines[i].Length + Separator.Length;
			if (num < 0)
			{
				return num + Lines[i].Length + Separator.Length;
			}
		}
		return 0;
	}

	private int GetPos(int x, int y)
	{
		int num = 0;
		for (int i = 0; i < y; i++)
		{
			num += Lines[i].Length + Separator.Length;
		}
		return num + x;
	}

	private int CharAtPos(Point pos)
	{
		int x = pos.X;
		int y = pos.Y;
		int x2 = 0;
		int num = 0;
		if (mode == TextBoxMode.Multiline)
		{
			num = vert.Value + (y - ClientTop) / font.LineSpacing;
			if (num < 0)
			{
				num = 0;
			}
			if (num >= Lines.Count)
			{
				num = Lines.Count - 1;
			}
		}
		else
		{
			num = 0;
		}
		string text = ((mode == TextBoxMode.Multiline) ? Lines[num] : shownText);
		if (text != null && text != "")
		{
			for (int i = 1; i <= Lines[num].Length; i++)
			{
				Vector2 vector = font.MeasureString(text.Substring(0, i)) - font.MeasureString(text[i - 1].ToString()) / 3f;
				if (x <= ClientLeft + (int)vector.X - horz.Value)
				{
					x2 = i - 1;
					break;
				}
			}
			if ((float)x > (float)(ClientLeft + (int)font.MeasureString(text).X - horz.Value) - font.MeasureString(text[text.Length - 1].ToString()).X / 3f)
			{
				x2 = text.Length;
			}
		}
		return GetPos(x2, num);
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		base.OnMouseDown(e);
		flashTime = 0.0;
		Pos = CharAtPos(e.Position);
		selection.Clear();
		if (e.Button == MouseButton.Left && caretVisible && mode != TextBoxMode.Password)
		{
			selection.Start = Pos;
			selection.End = Pos;
		}
		ClientArea.Invalidate();
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		base.OnMouseMove(e);
		if (e.Button == MouseButton.Left && !selection.IsEmpty && mode != TextBoxMode.Password && selection.Length < Text.Length)
		{
			int pos = CharAtPos(e.Position);
			selection.End = CharAtPos(e.Position);
			Pos = pos;
			ClientArea.Invalidate();
			ProcessScrolling();
		}
	}

	protected override void OnMouseUp(MouseEventArgs e)
	{
		base.OnMouseUp(e);
		if (e.Button == MouseButton.Left && !selection.IsEmpty && mode != TextBoxMode.Password && selection.Length == 0)
		{
			selection.Clear();
		}
	}

	protected override void OnKeyPress(KeyEventArgs e)
	{
		flashTime = 0.0;
		_ = Manager.UseGuide;
		bool flag = 0 == 0;
		if (!e.Handled)
		{
			if (e.Key == Keys.A && e.Control && mode != TextBoxMode.Password)
			{
				SelectAll();
			}
			if (e.Key == Keys.Up)
			{
				e.Handled = true;
				if (e.Shift && selection.IsEmpty && mode != TextBoxMode.Password)
				{
					selection.Start = Pos;
				}
				if (!e.Control)
				{
					PosY--;
				}
			}
			else if (e.Key == Keys.Down)
			{
				e.Handled = true;
				if (e.Shift && selection.IsEmpty && mode != TextBoxMode.Password)
				{
					selection.Start = Pos;
				}
				if (!e.Control)
				{
					PosY++;
				}
			}
			else if (e.Key == Keys.Back && !readOnly)
			{
				e.Handled = true;
				if (!selection.IsEmpty)
				{
					Text = Text.Remove(selection.Start, selection.Length);
					Pos = selection.Start;
				}
				else if (Text.Length > 0 && Pos > 0)
				{
					Pos--;
					Text = Text.Remove(Pos, 1);
				}
				selection.Clear();
			}
			else if (e.Key == Keys.Delete && !readOnly)
			{
				e.Handled = true;
				if (!selection.IsEmpty)
				{
					Text = Text.Remove(selection.Start, selection.Length);
					Pos = selection.Start;
				}
				else if (Pos < Text.Length)
				{
					Text = Text.Remove(Pos, 1);
				}
				selection.Clear();
			}
			else if (e.Key == Keys.Left)
			{
				e.Handled = true;
				if (e.Shift && selection.IsEmpty && mode != TextBoxMode.Password)
				{
					selection.Start = Pos;
				}
				if (!e.Control)
				{
					Pos--;
				}
				if (e.Control)
				{
					Pos = FindPrevWord(shownText);
				}
			}
			else if (e.Key == Keys.Right)
			{
				e.Handled = true;
				if (e.Shift && selection.IsEmpty && mode != TextBoxMode.Password)
				{
					selection.Start = Pos;
				}
				if (!e.Control)
				{
					Pos++;
				}
				if (e.Control)
				{
					Pos = FindNextWord(shownText);
				}
			}
			else if (e.Key == Keys.Home)
			{
				e.Handled = true;
				if (e.Shift && selection.IsEmpty && mode != TextBoxMode.Password)
				{
					selection.Start = Pos;
				}
				if (!e.Control)
				{
					PosX = 0;
				}
				if (e.Control)
				{
					Pos = 0;
				}
			}
			else if (e.Key == Keys.End)
			{
				e.Handled = true;
				if (e.Shift && selection.IsEmpty && mode != TextBoxMode.Password)
				{
					selection.Start = Pos;
				}
				if (!e.Control)
				{
					PosX = Lines[PosY].Length;
				}
				if (e.Control)
				{
					Pos = Text.Length;
				}
			}
			else if (e.Key == Keys.PageUp)
			{
				e.Handled = true;
				if (e.Shift && selection.IsEmpty && mode != TextBoxMode.Password)
				{
					selection.Start = Pos;
				}
				if (!e.Control)
				{
					PosY -= linesDrawn;
				}
			}
			else if (e.Key == Keys.PageDown)
			{
				e.Handled = true;
				if (e.Shift && selection.IsEmpty && mode != TextBoxMode.Password)
				{
					selection.Start = Pos;
				}
				if (!e.Control)
				{
					PosY += linesDrawn;
				}
			}
			else if (e.Key == Keys.Enter && mode == TextBoxMode.Multiline && !readOnly)
			{
				e.Handled = true;
				Text = Text.Insert(Pos, Separator);
				PosX = 0;
				PosY++;
			}
			else if (e.Key != Keys.Tab && !readOnly && !e.Control)
			{
				string key = Manager.KeyboardLayout.GetKey(e);
				if (selection.IsEmpty)
				{
					Text = Text.Insert(Pos, key);
					if (key != "")
					{
						PosX++;
					}
				}
				else
				{
					if (Text.Length > 0)
					{
						Text = Text.Remove(selection.Start, selection.Length);
						Text = Text.Insert(selection.Start, key);
						Pos = selection.Start + 1;
					}
					selection.Clear();
				}
			}
			if (e.Shift && !selection.IsEmpty)
			{
				selection.End = Pos;
			}
			if (e.Control && e.Key == Keys.C && mode != TextBoxMode.Password)
			{
				SDL.SDL_SetClipboardText("");
				if (mode != TextBoxMode.Password && !selection.IsEmpty)
				{
					SDL.SDL_SetClipboardText(Text.Substring(selection.Start, selection.Length).Replace("\n", Environment.NewLine));
				}
			}
			else if (e.Control && e.Key == Keys.V && !readOnly && mode != TextBoxMode.Password)
			{
				string text = SDL.SDL_GetClipboardText().Replace(Environment.NewLine, "\n");
				if (selection.IsEmpty)
				{
					Text = Text.Insert(Pos, text);
					Pos += text.Length;
				}
				else
				{
					Text = Text.Remove(selection.Start, selection.Length);
					Text = Text.Insert(selection.Start, text);
					PosX = selection.Start + text.Length;
					selection.Clear();
				}
			}
			if ((!e.Shift && !e.Control) || Text.Length <= 0)
			{
				selection.Clear();
			}
			if (e.Control && e.Key == Keys.Down)
			{
				e.Handled = true;
				HandleGuide(PlayerIndex.One);
			}
			flashTime = 0.0;
			if (ClientArea != null)
			{
				ClientArea.Invalidate();
			}
			DeterminePages();
			ProcessScrolling();
		}
		base.OnKeyPress(e);
	}

	protected override void OnGamePadDown(GamePadEventArgs e)
	{
		_ = Manager.UseGuide;
		bool flag = 0 == 0;
		if (!e.Handled && e.Button == GamePadActions.Click)
		{
			e.Handled = true;
			HandleGuide(e.PlayerIndex);
		}
		base.OnGamePadDown(e);
	}

	private void HandleGuide(PlayerIndex pi)
	{
	}

	private void GetText(IAsyncResult result)
	{
	}

	private void SetupBars()
	{
		DeterminePages();
		if (vert != null)
		{
			vert.Range = Lines.Count;
		}
		if (horz != null)
		{
			horz.Range = (int)font.MeasureString(GetMaxLine()).X;
			if (horz.Range == 0)
			{
				horz.Range = ClientArea.Width;
			}
		}
		if (vert != null)
		{
			vert.Left = Width - 16 - 2;
			vert.Top = 2;
			vert.Height = Height - 4 - 16;
			if (Height < 50 || (scrollBars != ScrollBars.Both && scrollBars != ScrollBars.Vertical))
			{
				vert.Visible = false;
			}
			else if ((scrollBars == ScrollBars.Vertical || scrollBars == ScrollBars.Both) && mode == TextBoxMode.Multiline)
			{
				vert.Visible = true;
			}
		}
		if (horz != null)
		{
			horz.Left = 2;
			horz.Top = Height - 16 - 2;
			horz.Width = Width - 4 - 16;
			if (Width < 50 || wordWrap || (scrollBars != ScrollBars.Both && scrollBars != ScrollBars.Horizontal))
			{
				horz.Visible = false;
			}
			else if ((scrollBars == ScrollBars.Horizontal || scrollBars == ScrollBars.Both) && mode == TextBoxMode.Multiline && !wordWrap)
			{
				horz.Visible = true;
			}
		}
		AdjustMargins();
		if (vert != null)
		{
			vert.PageSize = linesDrawn;
		}
		if (horz != null)
		{
			horz.PageSize = charsDrawn;
		}
	}

	protected override void AdjustMargins()
	{
		if (horz != null && !horz.Visible)
		{
			vert.Height = Height - 4;
			ClientMargins = new Margins(ClientMargins.Left, ClientMargins.Top, ClientMargins.Right, Skin.ClientMargins.Bottom);
		}
		else
		{
			ClientMargins = new Margins(ClientMargins.Left, ClientMargins.Top, ClientMargins.Right, 18 + Skin.ClientMargins.Bottom);
		}
		if (vert != null && !vert.Visible)
		{
			horz.Width = Width - 4;
			ClientMargins = new Margins(ClientMargins.Left, ClientMargins.Top, Skin.ClientMargins.Right, ClientMargins.Bottom);
		}
		else
		{
			ClientMargins = new Margins(ClientMargins.Left, ClientMargins.Top, 18 + Skin.ClientMargins.Right, ClientMargins.Bottom);
		}
		base.AdjustMargins();
	}

	protected override void OnResize(ResizeEventArgs e)
	{
		base.OnResize(e);
		selection.Clear();
		SetupBars();
	}

	private string WrapWords(string text, int size)
	{
		string text2 = "";
		string text3 = "";
		string[] array = text.Replace("\v", "").Split(" ".ToCharArray());
		for (int i = 0; i < array.Length; i++)
		{
			if (font.MeasureString(text3 + array[i]).X > (float)size)
			{
				text2 = text2 + text3 + "\v";
				text3 = array[i] + " ";
			}
			else
			{
				text3 = text3 + array[i] + " ";
			}
		}
		text2 += text3;
		return text2.Remove(text2.Length - 1, 1);
	}

	public virtual void SelectAll()
	{
		selection.Start = 0;
		selection.End = Text.Length;
	}

	private List<string> SplitLines(string text)
	{
		if (buffer != text)
		{
			buffer = text;
			List<string> list = new List<string>();
			string[] collection = text.Split(Separator[0]);
			list.Clear();
			list.AddRange(collection);
			if (posy < 0)
			{
				posy = 0;
			}
			if (posy > list.Count - 1)
			{
				posy = list.Count - 1;
			}
			if (posx < 0)
			{
				posx = 0;
			}
			if (posx > list[PosY].Length)
			{
				posx = list[PosY].Length;
			}
			return list;
		}
		return lines;
	}

	private void sb_ValueChanged(object sender, EventArgs e)
	{
		ClientArea.Invalidate();
	}

	protected override void OnFocusLost(EventArgs e)
	{
		selection.Clear();
		ClientArea.Invalidate();
		base.OnFocusLost(e);
	}

	protected override void OnFocusGained(EventArgs e)
	{
		if (!readOnly && autoSelection)
		{
			SelectAll();
			ClientArea.Invalidate();
		}
		base.OnFocusGained(e);
	}

	public static List<string> WrapText(string text, double pixels, SpriteFont font)
	{
		string[] array = text.Split(new string[1] { " " }, StringSplitOptions.RemoveEmptyEntries);
		List<string> list = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		double num = 0.0;
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			string value = text2 + " ";
			Vector2 vector = font.MeasureString(value);
			if (num + (double)vector.X > pixels)
			{
				list.Add(stringBuilder.ToString());
				stringBuilder.Clear();
				num = 0.0;
			}
			stringBuilder.Append(value);
			num += (double)vector.X;
		}
		list.Add(stringBuilder.ToString());
		return list;
	}
}
