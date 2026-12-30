using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Game.GUI.Controls;

public class ListBox : Control
{
	private List<object> items = new List<object>();

	private ScrollBar sbVert = null;

	private ClipBox pane = null;

	private int itemIndex = -1;

	private bool hotTrack = false;

	private int itemsCount = 0;

	private bool hideSelection = true;

	private long tooltipTimer = 0L;

	public virtual List<object> Items
	{
		get
		{
			return items;
		}
		internal set
		{
			items = value;
		}
	}

	public virtual bool HotTrack
	{
		get
		{
			return hotTrack;
		}
		set
		{
			if (hotTrack != value)
			{
				hotTrack = value;
				if (!Suspended)
				{
					OnHotTrackChanged(new EventArgs());
				}
			}
		}
	}

	public virtual int ItemIndex
	{
		get
		{
			return itemIndex;
		}
		set
		{
			if (value >= 0 && value < items.Count)
			{
				if (value != itemIndex)
				{
					ToolTipOut();
					if (Items[value] is ListItem listItem && listItem.ToolTipText != "")
					{
						ToolTip.Text = listItem.ToolTipText;
						ToolTipOver();
					}
				}
				itemIndex = value;
			}
			else
			{
				ToolTipOut();
				itemIndex = -1;
			}
			ScrollTo(itemIndex);
			if (!Suspended)
			{
				OnItemIndexChanged(new EventArgs());
			}
		}
	}

	public virtual bool HideSelection
	{
		get
		{
			return hideSelection;
		}
		set
		{
			if (hideSelection != value)
			{
				hideSelection = value;
				Invalidate();
				if (!Suspended)
				{
					OnHideSelectionChanged(new EventArgs());
				}
			}
		}
	}

	public override bool Visible
	{
		get
		{
			return base.Visible;
		}
		set
		{
			base.Visible = value;
			if (!Visible)
			{
				ToolTipOut();
			}
		}
	}

	public event EventHandler HotTrackChanged;

	public event EventHandler ItemIndexChanged;

	public event EventHandler HideSelectionChanged;

	public ListBox(Manager manager)
		: base(manager)
	{
		Width = 64;
		Height = 64;
		MinimumHeight = 16;
		sbVert = new ScrollBar(Manager, Orientation.Vertical);
		sbVert.Init();
		sbVert.Parent = this;
		sbVert.Left = Left + Width - sbVert.Width - Skin.Layers["Control"].ContentMargins.Right;
		sbVert.Top = Top + Skin.Layers["Control"].ContentMargins.Top;
		sbVert.Height = Height - Skin.Layers["Control"].ContentMargins.Vertical;
		sbVert.Anchor = Anchors.Vertical | Anchors.Right;
		sbVert.PageSize = 25;
		sbVert.Range = 1;
		sbVert.PageSize = 1;
		sbVert.StepSize = 10;
		pane = new ClipBox(manager);
		pane.Init();
		pane.Parent = this;
		pane.Top = Skin.Layers["Control"].ContentMargins.Top;
		pane.Left = Skin.Layers["Control"].ContentMargins.Left;
		pane.Width = Width - sbVert.Width - Skin.Layers["Control"].ContentMargins.Horizontal - 1;
		pane.Height = Height - Skin.Layers["Control"].ContentMargins.Vertical;
		pane.Anchor = Anchors.All;
		pane.Passive = true;
		pane.CanFocus = false;
		pane.Draw += DrawPane;
		CanFocus = true;
		Passive = false;
	}

	public override void Init()
	{
		base.Init();
	}

	public virtual void AutoHeight(int maxItems)
	{
		if (items != null && items.Count <= maxItems)
		{
			sbVert.Visible = false;
			pane.Width = Width - Skin.Layers["Control"].ContentMargins.Horizontal - 1;
		}
		else
		{
			pane.Width = Width - sbVert.Width - Skin.Layers["Control"].ContentMargins.Horizontal - 1;
			sbVert.Visible = true;
		}
		SkinText skinText = Skin.Layers["Control"].Text;
		if (items != null && items.Count > 0)
		{
			int num = (int)skinText.Font.Resource.MeasureString(items[0].ToString()).Y;
			Height = num * maxItems + Skin.Layers["Control"].ContentMargins.Vertical;
		}
		else
		{
			Height = 32;
		}
	}

	protected override void DrawControl(Renderer renderer, Rectangle rect, GameTime gameTime)
	{
		sbVert.Invalidate();
		pane.Invalidate();
		base.DrawControl(renderer, rect, gameTime);
	}

	private void DrawPane(object sender, DrawEventArgs e)
	{
		if (items == null || items.Count <= 0)
		{
			return;
		}
		SkinText skinText = Skin.Layers["Control"].Text;
		SkinLayer layer = Skin.Layers["ListBox.Selection"];
		int num = (int)skinText.Font.Resource.MeasureString(items[0].ToString()).Y;
		int num2 = sbVert.Value / 10;
		int num3 = sbVert.PageSize / 10;
		int num4 = (int)((float)(sbVert.Value % 10) / 10f * (float)num);
		int num5 = items.Count;
		int num6 = itemIndex;
		for (int i = num2; i <= num2 + num3 + 1; i++)
		{
			if (i < num5)
			{
				e.Renderer.DrawString(this, Skin.Layers["Control"], items[i].ToString(), new Rectangle(e.Rectangle.Left, e.Rectangle.Top - num4 + (i - num2) * num, e.Rectangle.Width, num), margins: false);
			}
		}
		if (num6 >= 0 && num6 < num5 && (Focused || !hideSelection))
		{
			int num7 = -num4 + (num6 - num2) * num;
			if (num7 > -num && num7 < (num3 + 1) * num)
			{
				e.Renderer.DrawLayer(this, layer, new Rectangle(e.Rectangle.Left, e.Rectangle.Top + num7, e.Rectangle.Width, num));
				e.Renderer.DrawString(this, layer, items[num6].ToString(), new Rectangle(e.Rectangle.Left, e.Rectangle.Top + num7, e.Rectangle.Width, num), margins: false);
			}
		}
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		base.OnMouseDown(e);
		if (e.Button == MouseButton.Left || e.Button == MouseButton.Right)
		{
			TrackItem(e.Position.X, e.Position.Y);
		}
	}

	private void TrackItem(int x, int y)
	{
		if (items != null && items.Count > 0 && pane.ControlRect.Contains(new Point(x, y)))
		{
			SkinText skinText = Skin.Layers["Control"].Text;
			int num = (int)skinText.Font.Resource.MeasureString(items[0].ToString()).Y;
			int num2 = (int)((float)(sbVert.Value % 10) / 10f * (float)num);
			y -= Skin.Layers["Control"].ContentMargins.Top;
			int num3 = (int)Math.Floor((float)sbVert.Value / 10f + (float)y / (float)num);
			if (num3 >= 0 && num3 < Items.Count && num3 >= (int)Math.Floor((float)sbVert.Value / 10f) && num3 < (int)Math.Ceiling((float)(sbVert.Value + sbVert.PageSize) / 10f))
			{
				ItemIndex = num3;
			}
			Focused = true;
		}
		else
		{
			ToolTipOut();
		}
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		base.OnMouseMove(e);
		if (hotTrack)
		{
			TrackItem(e.Position.X, e.Position.Y);
		}
	}

	protected override void OnMouseOut(MouseEventArgs e)
	{
		base.OnMouseOut(e);
		ToolTipOut();
	}

	protected override void OnKeyPress(KeyEventArgs e)
	{
		if (e.Key == Keys.Down)
		{
			e.Handled = true;
			itemIndex += sbVert.StepSize / 10;
		}
		else if (e.Key == Keys.Up)
		{
			e.Handled = true;
			itemIndex -= sbVert.StepSize / 10;
		}
		else if (e.Key == Keys.PageDown)
		{
			e.Handled = true;
			itemIndex += sbVert.PageSize / 10;
		}
		else if (e.Key == Keys.PageUp)
		{
			e.Handled = true;
			itemIndex -= sbVert.PageSize / 10;
		}
		else if (e.Key == Keys.Home)
		{
			e.Handled = true;
			itemIndex = 0;
		}
		else if (e.Key == Keys.End)
		{
			e.Handled = true;
			itemIndex = items.Count - 1;
		}
		if (itemIndex < 0)
		{
			itemIndex = 0;
		}
		else if (itemIndex >= Items.Count)
		{
			itemIndex = Items.Count - 1;
		}
		ItemIndex = itemIndex;
		base.OnKeyPress(e);
	}

	protected override void OnMouseWheel(MouseEventArgs e)
	{
		base.OnMouseWheel(e);
		if (sbVert != null)
		{
			sbVert.SendMessage(Message.MouseWheel, e);
		}
	}

	protected override void OnGamePadPress(GamePadEventArgs e)
	{
		if (e.Button == GamePadActions.Down)
		{
			e.Handled = true;
			itemIndex += sbVert.StepSize / 10;
		}
		else if (e.Button == GamePadActions.Up)
		{
			e.Handled = true;
			itemIndex -= sbVert.StepSize / 10;
		}
		if (itemIndex < 0)
		{
			itemIndex = 0;
		}
		else if (itemIndex >= Items.Count)
		{
			itemIndex = Items.Count - 1;
		}
		ItemIndex = itemIndex;
		base.OnGamePadPress(e);
	}

	private void ItemsChanged()
	{
		if (items != null && items.Count > 0)
		{
			SkinText skinText = Skin.Layers["Control"].Text;
			int num = (int)skinText.Font.Resource.MeasureString(items[0].ToString()).Y;
			int num2 = Height - Skin.Layers["Control"].ContentMargins.Vertical;
			sbVert.Range = items.Count * 10;
			sbVert.PageSize = (int)Math.Floor((float)num2 * 10f / (float)num);
			sbVert.Visible = num * items.Count > ClientHeight;
			Invalidate();
		}
		else if (items == null || items.Count <= 0)
		{
			sbVert.Range = 1;
			sbVert.PageSize = 1;
			sbVert.Visible = false;
			Invalidate();
		}
	}

	protected override void OnResize(ResizeEventArgs e)
	{
		base.OnResize(e);
		ItemsChanged();
	}

	public virtual void ScrollTo(int index)
	{
		ItemsChanged();
		if (index * 10 < sbVert.Value)
		{
			sbVert.Value = index * 10;
		}
		else if (index >= (int)Math.Floor(((float)sbVert.Value + (float)sbVert.PageSize) / 10f))
		{
			sbVert.Value = (index + 1) * 10 - sbVert.PageSize;
		}
	}

	protected internal override void Update(GameTime gameTime)
	{
		base.Update(gameTime);
		ToolTipUpdate();
		if (Visible && items != null && items.Count != itemsCount)
		{
			itemsCount = items.Count;
			ItemsChanged();
		}
	}

	protected virtual void OnItemIndexChanged(EventArgs e)
	{
		if (this.ItemIndexChanged != null)
		{
			this.ItemIndexChanged(this, e);
		}
	}

	protected virtual void OnHotTrackChanged(EventArgs e)
	{
		if (this.HotTrackChanged != null)
		{
			this.HotTrackChanged(this, e);
		}
	}

	protected virtual void OnHideSelectionChanged(EventArgs e)
	{
		if (this.HideSelectionChanged != null)
		{
			this.HideSelectionChanged(this, e);
		}
	}

	private void ToolTipUpdate()
	{
		if (Manager.ToolTipsEnabled && ToolTip != null && tooltipTimer > 0 && TimeSpan.FromTicks(DateTime.Now.Ticks).TotalMilliseconds - (double)tooltipTimer >= (double)Manager.ToolTipDelay)
		{
			tooltipTimer = 0L;
			ToolTip.Visible = true;
			Manager.Add(ToolTip);
		}
	}

	private void ToolTipOver()
	{
		if (Manager.ToolTipsEnabled && ToolTip != null && tooltipTimer == 0)
		{
			TimeSpan timeSpan = new TimeSpan(DateTime.Now.Ticks);
			tooltipTimer = (long)timeSpan.TotalMilliseconds;
		}
	}

	private void ToolTipOut()
	{
		tooltipTimer = 0L;
		if (Manager.ToolTipsEnabled && ToolTip != null)
		{
			ToolTip.Visible = false;
			Manager.Remove(ToolTip);
			ToolTip.Dispose();
			ToolTip = null;
		}
	}
}
