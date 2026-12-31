#if ANDROID
using System;
using System.Collections.Generic;
using Game.GUI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game.GUI.Controls;

/// <summary>
/// Android portrait helpers. Logical units come from Manager.TargetWidth/Height
/// (1080x2125 at density 420 dpi with UIScale 3.62 gives ~299x588 logical px;
/// 32 logical px are calibrated to 7 mm). All helpers are compiled out of the
/// desktop build, so the desktop scale=1 layout is untouched.
/// </summary>
public static class MobileLayout
{
	public const int Pad = 6;

	public const int FieldHeight = 34;

	public const int ButtonHeight = 38;

	private const int ContentPad = 4;

	private const int RowGap = 5;

	private const int TouchHeight = 38;

	private const int InputHeight = 36;

	private const int SmallHeight = 22;

	public static bool IsPortrait(Manager manager)
	{
		return manager.TargetHeight >= manager.TargetWidth;
	}

	public static IEnumerable<Control> Children(Control parent)
	{
		if (parent is ClipControl clip && clip.ClientArea != null)
		{
			return clip.ClientArea.Controls;
		}
		return parent.Controls;
	}

	private static int ContentWidth(Control parent)
	{
		if (parent is ClipControl clip && clip.ClientArea != null)
		{
			return clip.ClientWidth;
		}
		return parent.Width;
	}

	/// <summary>
	/// Full-width, vertically scrollable settings form: every direct child is
	/// placed on its own row, labels above their fields, with touch-sized rows.
	/// </summary>
	public static void StackSettings(Panel panel, bool hideBack)
	{
		int pad = Pad;
		int gap = 6;
		int width = Math.Max(80, panel.ClientWidth - pad * 2);
		int y = pad;
		List<Control> kids = new List<Control>(Children(panel));
		foreach (Control control in kids)
		{
			if (!control.Visible)
			{
				continue;
			}
			if (hideBack && control is Button backButton
				&& string.Equals(backButton.Text, "Back", StringComparison.OrdinalIgnoreCase))
			{
				backButton.Visible = false;
				continue;
			}
			int height = control.Height;
			if (control is Label)
			{
				height = Math.Max(height, 24);
			}
			else if (control is TrackBar)
			{
				height = Math.Max(height, 28);
			}
			else
			{
				height = Math.Max(height, FieldHeight);
			}
			control.Anchor = Anchors.Top | Anchors.Left;
			control.Left = pad;
			control.Top = y;
			control.Width = width;
			control.Height = height;
			y += height + gap;
		}
		panel.RefreshScrolling();
	}

	public static void HideBackButtons(Control parent)
	{
		foreach (Control control in new List<Control>(Children(parent)))
		{
			if (control is Button button
				&& string.Equals(button.Text, "Back", StringComparison.OrdinalIgnoreCase))
			{
				button.Visible = false;
			}
			else if (control is Panel)
			{
				HideBackButtons(control);
			}
		}
	}

	/// <summary>
	/// Clamp fixed-width desktop content to the available portrait width so a
	/// window never develops a horizontal scrollbar; vertical scroll remains.
	/// </summary>
	public static void FitChildren(Control parent, int depth = 0)
	{
		if (depth > 3)
		{
			return;
		}
		int width = ContentWidth(parent);
		if (width <= 0)
		{
			return;
		}
		foreach (Control control in new List<Control>(Children(parent)))
		{
			if (!control.Visible)
			{
				continue;
			}
			if (control.Left < 0)
			{
				control.Left = 0;
			}
			int maxWidth = width - control.Left - 2;
			if (maxWidth < 40)
			{
				control.Left = 0;
				maxWidth = width - 2;
			}
			if (control.Width > maxWidth)
			{
				control.Width = maxWidth;
			}
			if (control is Panel)
			{
				FitChildren(control, depth + 1);
			}
		}
		if (parent is Container container)
		{
			container.RefreshScrolling();
		}
	}

	/// <summary>
	/// Generic portrait reflow for content panels: containers become full-width
	/// blocks, same-row controls stay together when they fit, labels move above
	/// wide input fields, button groups wrap, and everything else becomes a
	/// full-width touch row. Idempotent, so it is safe on resize/activate.
	/// </summary>
	public static void Reflow(Panel panel)
	{
		if (panel == null)
		{
			return;
		}
		int width = panel.ClientWidth;
		if (width <= 0)
		{
			width = panel.Width;
		}
		if (width <= 0)
		{
			return;
		}
		LayoutPanel(panel, width, root: true);
		panel.RefreshScrolling();
	}

	private static void LayoutPanel(Panel panel, int availableWidth, bool root)
	{
		int chromeV = Math.Max(0, panel.Height - panel.ClientHeight);
		if (!root)
		{
			panel.Anchor = Anchors.Top | Anchors.Left;
			panel.Width = availableWidth;
		}
		int width = panel.ClientWidth;
		if (width <= 8)
		{
			width = availableWidth;
		}
		int bottom = LayoutChildren(panel, ContentPad, ContentPad, Math.Max(20, width - ContentPad * 2));
		if (!root)
		{
			int newHeight = bottom + ContentPad + chromeV;
			panel.Height = Math.Max(1, newHeight);
		}
		panel.RefreshScrolling();
	}

	private static int LayoutChildren(Control parent, int left, int top, int width)
	{
		List<Control> kids = new List<Control>();
		foreach (Control control in Children(parent))
		{
			if (control.Visible)
			{
				kids.Add(control);
			}
		}
		int y = top;
		int i = 0;
		while (i < kids.Count)
		{
			Control first = kids[i];
			if (IsAtomicPanel(first))
			{
				PlaceAtomicPanel(first, left, y, width);
				y += first.Height + RowGap;
				i++;
				continue;
			}
			if (first is Panel nested)
			{
				nested.Left = left;
				nested.Top = y;
				LayoutPanel(nested, width, root: false);
				y += nested.Height + RowGap;
				i++;
				continue;
			}
			int rowStart = i;
			int rowTop = first.Top;
			int j = i + 1;
			while (j < kids.Count)
			{
				Control next = kids[j];
				if (next is Panel)
				{
					break;
				}
				if (Math.Abs(next.Top - rowTop) > 6)
				{
					break;
				}
				j++;
			}
			int rowHeight = PlaceRow(kids, rowStart, j, left, y, width);
			y += rowHeight + RowGap;
			i = j;
		}
		return y > top ? y - RowGap : top;
	}

	private static bool IsAtomicPanel(Control control)
	{
		if (!(control is Panel))
		{
			return false;
		}
		return control is TreeView
			|| control is TradeItemUI
			|| control is GnomeProfessionStatus
			|| control is ActionPanel
			|| control is HUD
			|| control is TouchOverlay
			|| control is NotificationUI
			|| control is NotificationsUI;
	}

	private static void PlaceAtomicPanel(Control control, int left, int top, int width)
	{
		control.Anchor = Anchors.Top | Anchors.Left;
		control.Left = left;
		control.Top = top;
		control.Width = width;
		if (control is TreeView)
		{
			control.Height = Math.Max(20, control.Height);
			return;
		}
		if (control is TradeItemUI)
		{
			control.Height = Math.Max(28, control.Height);
			foreach (Control child in Children(control))
			{
				child.Anchor = Anchors.Top | Anchors.Left;
				child.Top = 0;
				child.Height = control.Height;
			}
			return;
		}
		if (control is GnomeProfessionStatus)
		{
			control.Height = Math.Max(36, control.Height);
			return;
		}
		control.Height = Math.Max(20, control.Height);
	}

	private static int PlaceRow(List<Control> kids, int start, int end, int left, int top, int width)
	{
		int count = end - start;
		if (count == 1)
		{
			Control only = kids[start];
			int h = ApplyWidth(only, width);
			Place(only, left, top, width, h);
			return h;
		}
		bool hasInput = false;
		bool hasBigLabel = false;
		for (int k = start; k < end; k++)
		{
			Control c = kids[k];
			if (IsInput(c))
			{
				hasInput = true;
			}
			if (c is Label && (c is MultilineLabel || DesiredWidth(c, width) > 36))
			{
				hasBigLabel = true;
			}
		}
		if (hasInput && hasBigLabel)
		{
			int y = top;
			int lastBottom = top;
			for (int k = start; k < end; k++)
			{
				Control c = kids[k];
				int h = ApplyWidth(c, width);
				Place(c, left, y, width, h);
				y += h + 3;
				lastBottom = y - 3;
			}
			return lastBottom - top;
		}
		bool allButtons = true;
		for (int k = start; k < end; k++)
		{
			if (!(kids[k] is ButtonBase))
			{
				allButtons = false;
				break;
			}
		}
		if (allButtons && count >= 4)
		{
			int columns = 2;
			int gap = 4;
			int cellWidth = Math.Max(40, (width - gap * (columns - 1)) / columns);
			int rows = (count + columns - 1) / columns;
			int rowStep = 40;
			int maxHeight = 0;
			for (int k = 0; k < count; k++)
			{
				Control c = kids[start + k];
				int col = k % columns;
				int row = k / columns;
				int h = Math.Max(TouchHeight, c.Height);
				Place(c, left + col * (cellWidth + gap), top + row * rowStep, cellWidth, h);
				if (h > rowStep)
				{
					rowStep = h + 4;
				}
				int bottom = row * rowStep + h;
				if (row == rows - 1)
				{
					maxHeight = Math.Max(maxHeight, bottom);
				}
			}
			return maxHeight;
		}
		int[] desired = new int[count];
		int[] mins = new int[count];
		int sumDesired = 0;
		int sumMin = 0;
		int fixedTiny = 0;
		int inputCount = 0;
		for (int k = 0; k < count; k++)
		{
			Control c = kids[start + k];
			int d = DesiredWidth(c, width);
			desired[k] = d;
			int m = c is Label ? Math.Min(d, 20) : (c is ButtonBase ? Math.Min(d, 56) : 30);
			if (hasInput && c is Label && d <= 36)
			{
				m = d;
				fixedTiny += d;
			}
			else if (IsInput(c))
			{
				m = Math.Min(d, 72);
				inputCount++;
			}
			mins[k] = m;
			sumDesired += d;
			sumMin += m;
		}
		int[] widths = new int[count];
		if (hasInput && !hasBigLabel)
		{
			int remaining = Math.Max(60, width - fixedTiny);
			int each = inputCount > 0 ? remaining / inputCount : remaining;
			for (int k = 0; k < count; k++)
			{
				Control c = kids[start + k];
				if (c is Label && desired[k] <= 36)
				{
					widths[k] = Math.Min(desired[k], width);
				}
				else if (IsInput(c))
				{
					widths[k] = Math.Max(40, each);
				}
				else
				{
					widths[k] = Math.Min(desired[k], 40);
				}
			}
		}
		else if (sumDesired <= width)
		{
			int extra = width - sumDesired;
			int flexCount = 0;
			for (int k = 0; k < count; k++)
			{
				if (kids[start + k] is ButtonBase)
				{
					flexCount++;
				}
			}
			for (int k = 0; k < count; k++)
			{
				widths[k] = desired[k];
				if (flexCount > 0 && kids[start + k] is ButtonBase)
				{
					widths[k] += extra / flexCount;
				}
				else if (flexCount == 0 && sumDesired > 0)
				{
					widths[k] += extra * desired[k] / sumDesired;
				}
			}
		}
		else if (sumMin <= width)
		{
			int spare = width - sumMin;
			int desiredRange = Math.Max(1, sumDesired - sumMin);
			for (int k = 0; k < count; k++)
			{
				widths[k] = mins[k] + spare * (desired[k] - mins[k]) / desiredRange;
			}
		}
		else
		{
			int y = top;
			int lastBottom = top;
			for (int k = start; k < end; k++)
			{
				Control c = kids[k];
				int h = ApplyWidth(c, width);
				Place(c, left, y, width, h);
				y += h + 3;
				lastBottom = y - 3;
			}
			return lastBottom - top;
		}
		int[] heights = new int[count];
		int rowH = 0;
		for (int k = 0; k < count; k++)
		{
			Control c = kids[start + k];
			int w = Math.Max(20, Math.Min(width, widths[k]));
			widths[k] = w;
			heights[k] = ApplyWidth(c, w);
			if (heights[k] > rowH)
			{
				rowH = heights[k];
			}
		}
		int x = left;
		for (int k = 0; k < count; k++)
		{
			Control c = kids[start + k];
			int h = heights[k];
			int yOff = (rowH - h) / 2;
			Place(c, x, top + yOff, widths[k], h);
			x += widths[k];
		}
		return rowH;
	}

	private static void Place(Control control, int left, int top, int width, int height)
	{
		control.Anchor = Anchors.Top | Anchors.Left;
		control.Left = left;
		control.Top = top;
		if (control is MultilineLabel)
		{
			control.Width = Math.Max(20, width);
			control.Height = Math.Max(24, ((MultilineLabel)control).FullHeight);
		}
		else
		{
			control.Width = Math.Max(1, width);
			control.Height = Math.Max(1, height);
		}
	}

	private static int ApplyWidth(Control control, int width)
	{
		if (control is MultilineLabel multiline)
		{
			control.Width = Math.Max(20, width);
			return Math.Max(24, multiline.FullHeight);
		}
		control.Width = Math.Max(1, width);
		if (control is Label)
		{
			int h = control.Height;
			if (h <= 0)
			{
				h = 24;
			}
			return Math.Max(20, Math.Min(28, h));
		}
		if (control is TextBox)
		{
			return Math.Max(InputHeight, Math.Min(44, control.Height));
		}
		if (control is TrackBar)
		{
			return Math.Max(30, Math.Min(44, control.Height));
		}
		if (control is ListBox)
		{
			return Math.Max(90, Math.Min(170, control.Height));
		}
		if (control is ButtonBase)
		{
			return Math.Max(TouchHeight, Math.Min(44, control.Height));
		}
		return Math.Max(SmallHeight, control.Height);
	}

	private static bool IsInput(Control control)
	{
		return control is TextBox || control is TrackBar;
	}

	private static int DesiredWidth(Control control, int maxWidth)
	{
		if (control is Label && !(control is MultilineLabel))
		{
			if (string.IsNullOrEmpty(control.Text))
			{
				return 4;
			}
			int measured = MeasureText(control);
			if (measured > 0)
			{
				return Math.Min(maxWidth, measured + 8);
			}
			return Math.Min(maxWidth, Math.Max(20, control.Width));
		}
		if (control is ButtonBase)
		{
			int measured = MeasureText(control);
			if (measured > 0)
			{
				int padding = control is CheckBox || control is RadioButton ? 34 : 24;
				return Math.Min(maxWidth, Math.Max(control is CheckBox || control is RadioButton ? 64 : 72, measured + padding));
			}
			return Math.Min(maxWidth, Math.Max(56, control.Width));
		}
		if (IsInput(control))
		{
			return Math.Min(maxWidth, Math.Max(120, control.Width));
		}
		if (control is ListBox)
		{
			return maxWidth;
		}
		return Math.Min(maxWidth, Math.Max(40, control.Width));
	}

	private static int MeasureText(Control control)
	{
		if (string.IsNullOrEmpty(control.Text) || control.Skin == null)
		{
			return 0;
		}
		try
		{
			if (control.Skin.Layers.Count == 0)
			{
				return 0;
			}
			SkinLayer layer = control.Skin.Layers[0];
			if (layer == null || layer.Text == null || layer.Text.Font == null || layer.Text.Font.Resource == null)
			{
				return 0;
			}
			return (int)Math.Ceiling(layer.Text.Font.Resource.MeasureString(control.Text).X);
		}
		catch
		{
			return 0;
		}
	}

	/// <summary>Full-width centered window sheet with vertical scrolling.</summary>
	public static void PrepareWindow(Window window)
	{
		if (window == null)
		{
			return;
		}
		Manager manager = window.Manager;
		if (manager == null || manager.TargetWidth <= 0 || manager.TargetHeight <= 0)
		{
			return;
		}
		window.MinimumWidth = Math.Min(80, manager.TargetWidth);
		window.MinimumHeight = Math.Min(60, manager.TargetHeight);
		window.HorizontalScrollBarEnabled = false;
		window.AutoScroll = true;
		window.Resizable = false;
		window.Movable = false;
		int maxWidth = Math.Max(120, manager.TargetWidth - 4);
		int maxHeight = Math.Max(120, manager.TargetHeight - 8);
		if (window is TabbedWindow)
		{
			window.Width = maxWidth;
			window.Height = maxHeight;
			window.Left = (manager.TargetWidth - window.Width) / 2;
			window.Top = 4;
			TabControl tab = FindTabControl(window);
			if (tab != null)
			{
				tab.RefreshMobileLayout();
				foreach (TabPage page in tab.TabPages)
				{
					page.Anchor = Anchors.Top | Anchors.Left;
					page.Left = 0;
					page.Top = 0;
					page.Width = Math.Max(20, tab.ClientWidth);
					page.Height = Math.Max(20, tab.ClientHeight);
					foreach (Control child in new List<Control>(page.Controls))
					{
						if (child is Panel panel)
						{
							panel.Left = 0;
							panel.Top = 0;
							panel.Width = Math.Max(40, page.Width - panel.Margins.Horizontal);
							Reflow(panel);
						}
					}
				}
			}
			window.RefreshScrolling();
			return;
		}
		if (window.Width > maxWidth)
		{
			window.Width = maxWidth;
		}
		int chromeV = Math.Max(0, window.Height - window.ClientHeight);
		int neededClient = LayoutChildren(window, ContentPad, ContentPad, Math.Max(20, window.ClientWidth - ContentPad * 2));
		int desiredHeight = neededClient + ContentPad + chromeV;
		desiredHeight = Math.Max(desiredHeight, Math.Min(100, maxHeight));
		if (desiredHeight > maxHeight)
		{
			desiredHeight = maxHeight;
		}
		window.Height = desiredHeight;
		window.Left = (manager.TargetWidth - window.Width) / 2;
		window.Top = Math.Max(2, (manager.TargetHeight - window.Height) / 2);
		window.RefreshScrolling();
	}

	private static TabControl FindTabControl(Control parent)
	{
		if (parent is TabControl tab)
		{
			return tab;
		}
		foreach (Control child in Children(parent))
		{
			TabControl found = FindTabControl(child);
			if (found != null)
			{
				return found;
			}
		}
		return null;
	}

	/// <summary>Stack a small modal menu's buttons into big portrait rows.</summary>
	public static void StackButtons(Panel panel, int width, int height, int gap)
	{
		int y = 0;
		foreach (Control control in new List<Control>(Children(panel)))
		{
			if (!(control is Button) || !control.Visible)
			{
				continue;
			}
			control.Anchor = Anchors.Top | Anchors.Left;
			control.Left = 0;
			control.Top = y;
			control.Width = width;
			control.Height = height;
			y += height + gap;
		}
		panel.Width = width;
		panel.Height = Math.Max(0, y - gap);
	}
}
#endif
