#if ANDROID
using System;
using System.Collections.Generic;
using System.Text;
using Game.Common;
using Game.GUI.Controls;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game.GUI.Mobile;

public abstract class MobilePage
{
	protected MobileUI UI;

	protected MobileCanvas C;

	protected Rectangle Body;

	protected float Top;

	protected float Used;

	public string Title;

	public bool ShowBack = true;

	public bool FullBleed;

	protected const int Pad = 8;

	protected const int Gap = 6;

	protected const int RowH = 50;

	protected const int SectionH = 30;

	public abstract string Key { get; }

	public MobilePage(MobileUI ui, string title)
	{
		UI = ui;
		Title = title;
	}

	public virtual void OnEnter()
	{
	}

	public virtual bool OnBack()
	{
		return true;
	}

	public void Draw(MobileCanvas canvas, Rectangle body, float scroll)
	{
		C = canvas;
		Body = body;
		Top = body.Top + Pad - scroll;
		Used = 0f;
		DrawContent(body);
	}

	protected float Y => Top + Used;

	protected Rectangle NextRow(int height, int gap = Gap)
	{
		Rectangle rect = new Rectangle(Body.Left, (int)(Top + Used), Body.Width, height);
		Used += height + gap;
		return rect;
	}

	protected void Spacer(int height)
	{
		Used += height;
	}

	public float ContentHeight => Used + Pad;

	protected void Section(string title)
	{
		Rectangle rect = NextRow(SectionH, 2);
		C.SectionHeader(rect, title);
	}

	protected void InfoRow(string label, string value, int icon = -1)
	{
		Rectangle rect = NextRow(RowH);
		C.ListRow(rect, label, null, value, icon, null, chevron: false);
	}

	protected void ParagraphRow(string text, Color? color = null)
	{
		float width = Body.Width - 24;
		float height = C.ParagraphHeight(text, width, 1f);
		int rowH = (int)Math.Ceiling(height) + 20;
		Rectangle rect = NextRow(rowH);
		C.Round(rect, MobileColors.Row, large: false);
		C.Paragraph(text, new Rectangle(rect.Left + 12, rect.Top + 10, (int)width, rowH), 1f, color ?? MobileColors.TextSecondary);
	}

	protected void EmptyRow(string text)
	{
		Rectangle rect = NextRow(46);
		C.TextIn(text, rect, 1f, MobileColors.TextSecondary, 1);
	}

	protected void ToggleRow(string label, bool value, Action<bool> onChange)
	{
		Rectangle rect = NextRow(54);
		C.Round(rect, MobileColors.Row, large: false);
		C.TextIn(label, new Rectangle(rect.Left + 14, rect.Top, rect.Width - 100, rect.Height), 1.05f, MobileColors.Text);
		Rectangle toggle = new Rectangle(rect.Right - 66, rect.Top + (rect.Height - 28) / 2, 50, 28);
		C.Toggle(toggle, value);
		C.Hit(rect, delegate
		{
			onChange(!value);
		});
	}

	protected void StepperRow(string label, string value, Action onMinus, Action onPlus, bool enabled = true)
	{
		Rectangle rect = NextRow(54);
		C.Round(rect, MobileColors.Row, large: false);
		int controlsWidth = 44 + 78 + 44 + 8;
		C.TextIn(label, new Rectangle(rect.Left + 14, rect.Top, rect.Width - controlsWidth - 18, rect.Height), 1.05f, enabled ? MobileColors.Text : MobileColors.TextDim);
		Rectangle minus = new Rectangle(rect.Right - controlsWidth + 2, rect.Top + 5, 44, 44);
		Rectangle valueRect = new Rectangle(minus.Right + 2, rect.Top + 5, 74, 44);
		Rectangle plus = new Rectangle(valueRect.Right + 2, rect.Top + 5, 44, 44);
		C.Round(minus, enabled ? MobileColors.IconBg : MobileColors.Panel, large: false);
		C.Round(plus, enabled ? MobileColors.IconBg : MobileColors.Panel, large: false);
		C.DrawGlyph(MobileGlyphs.Minus, new Rectangle(minus.Left + 12, minus.Top + 12, 20, 20), enabled ? MobileColors.Accent : MobileColors.TextDim);
		C.DrawGlyph(MobileGlyphs.Plus, new Rectangle(plus.Left + 12, plus.Top + 12, 20, 20), enabled ? MobileColors.Accent : MobileColors.TextDim);
		C.TextIn(value, valueRect, 1.05f, enabled ? MobileColors.Text : MobileColors.TextDim, 1);
		if (enabled)
		{
			C.Hit(minus, onMinus);
			C.Hit(plus, onPlus);
		}
	}

	protected void PickerRow(string label, string value, Action onClick)
	{
		Rectangle rect = NextRow(RowH);
		C.ListRow(rect, label, null, value, -1, onClick, chevron: true);
	}

	protected void ButtonRow(string label, Action onClick, bool accent = false, int glyph = -1)
	{
		Rectangle rect = NextRow(56);
		C.Round(rect, accent ? MobileColors.Accent : MobileColors.Row, large: false);
		Color color = accent ? new Color(24, 18, 10, 255) : MobileColors.Text;
		if (glyph >= 0)
		{
			C.DrawGlyph(glyph, new Rectangle(rect.Left + 16, rect.Top + (rect.Height - 20) / 2, 20, 20), color);
		}
		C.TextIn(label, new Rectangle(rect.Left + (glyph >= 0 ? 46 : 14), rect.Top, rect.Width - (glyph >= 0 ? 60 : 28), rect.Height), 1.12f, color, glyph >= 0 ? 0 : 1);
		C.Hit(rect, onClick);
	}

	protected abstract void DrawContent(Rectangle body);
}

public sealed class MainMenuPage : MobilePage
{
	public override string Key => "main";

	public MainMenuPage(MobileUI ui)
		: base(ui, "Gnomoria")
	{
		ShowBack = false;
		FullBleed = true;
	}

	protected override void DrawContent(Rectangle body)
	{
		float width = Math.Min(body.Width, 420);
		float x = (body.Width - width) * 0.5f;
		float y = Top + Math.Max(20f, body.Height * 0.08f);
		Texture2D logo = UI.LogoTexture;
		if (logo != null)
		{
			float logoW = Math.Min(width - 24, 340f);
			float logoH = logoW * logo.Height / Math.Max(1, logo.Width);
			if (logoH > body.Height * 0.24f)
			{
				logoH = body.Height * 0.24f;
				logoW = logoH * logo.Width / Math.Max(1, logo.Height);
			}
			Rectangle logoRect = new Rectangle((int)(body.Left + (body.Width - logoW) * 0.5f), (int)y, (int)logoW, (int)logoH);
			C.Image(logo, logoRect, Color.White);
			y += logoH + 24f;
		}
		else
		{
			C.TextIn("GNOMORIA", new Rectangle((int)x, (int)y, (int)width, 46), 1.7f, MobileColors.Accent, 1);
			y += 62f;
		}
		C.TextIn("A kingdom beneath the mountain", new Rectangle((int)x, (int)y, (int)width, 24), 0.95f, MobileColors.TextSecondary, 1);
		y += 40f;
		GnomanEmpire game = GnomanEmpire.Instance;
		List<MenuButton> buttons = new List<MenuButton>();
		buttons.Add(new MenuButton("New Game", delegate { UI.PushPage(new NewGamePage(UI)); }, true, MobileGlyphs.Plus));
		if (game.ShowLoadButton())
		{
			buttons.Add(new MenuButton("Load Game", delegate { UI.PushPage(new LoadPage(UI, fallen: false)); }, false, MobileGlyphs.Save));
		}
		if (game.ShowFallenWorldButton())
		{
			buttons.Add(new MenuButton("Fallen Kingdoms", delegate { UI.PushPage(new LoadPage(UI, fallen: true)); }, false, MobileGlyphs.Events));
		}
		buttons.Add(new MenuButton("Options", delegate { UI.PushPage(new OptionsPage(UI)); }, false, MobileGlyphs.Workshop));
		buttons.Add(new MenuButton("Exit", delegate { game.Exit(); }, false, MobileGlyphs.Close));
		float h = buttons.Count > 0 ? 56f : 0f;
		if (body.Height < 380f)
		{
			h = 48f;
		}
		foreach (MenuButton button in buttons)
		{
			Rectangle rect = new Rectangle((int)x, (int)y, (int)width, (int)h);
			C.Round(rect, button.Primary ? MobileColors.Accent : MobileColors.Row, large: false);
			Color textColor = button.Primary ? new Color(24, 18, 10, 255) : MobileColors.Text;
			C.DrawGlyph(button.Glyph, new Rectangle(rect.Left + 18, rect.Top + (rect.Height - 20) / 2, 20, 20), button.Primary ? new Color(24, 18, 10, 255) : MobileColors.Accent);
			C.TextIn(button.Label, new Rectangle(rect.Left + 48, rect.Top, rect.Width - 68, rect.Height), 1.2f, textColor, 0);
			C.Hit(rect, button.Action);
			y += h + 10f;
		}
		y += 8f;
		C.TextIn("v" + UI.VersionString, new Rectangle((int)x, (int)y, (int)width, 22), 0.92f, MobileColors.TextSecondary, 2);
		y += 22f;
		Used = y - Top + 8f;
	}

	private sealed class MenuButton
	{
		public string Label;

		public Action Action;

		public bool Primary;

		public int Glyph;

		public MenuButton(string label, Action action, bool primary, int glyph)
		{
			Label = label;
			Action = action;
			Primary = primary;
			Glyph = glyph;
		}
	}
}

public sealed class NewGamePage : MobilePage
{
	private readonly CreateWorldOptions mOptions;

	private string mName;

	private int mSizeIndex = 2;

	private int mDiffIndex = 2;

	private static readonly string[] SizeNames = new string[5] { "Tiny", "Small", "Standard", "Large", "Huge" };

	private static readonly int[] SizeValues = new int[5] { 64, 96, 128, 160, 192 };

	private static readonly string[] DiffNames = new string[5] { "Peaceful", "Easy", "Normal", "Hard", "Sudden Death" };

	private static readonly GameMode[] DiffModes = new GameMode[5]
	{
		GameMode.Peaceful,
		GameMode.Easy,
		GameMode.Normal,
		GameMode.Hard,
		GameMode.SuddenDeath
	};

	public override string Key => "newgame";

	public NewGamePage(MobileUI ui)
		: base(ui, "New Kingdom")
	{
		mOptions = new CreateWorldOptions();
		GameDefs defs = GnomanEmpire.Instance.GameDefs;
		string language = "";
		List<FactionDef> factions = defs.GetPlayerFactions();
		if (factions.Count > 0)
		{
			language = factions[0].LanguageID;
		}
		mName = defs.LanguageSettings.RandomFactionName(language);
		mOptions.KingdomName = mName;
		mOptions.SizeX = SizeValues[mSizeIndex];
		mOptions.SizeY = SizeValues[mSizeIndex];
		mOptions.DifficultySettings.SetDifficulty(DiffModes[mDiffIndex]);
	}

	public override void OnEnter()
	{
		if (string.IsNullOrEmpty(mName))
		{
			GameDefs defs = GnomanEmpire.Instance.GameDefs;
			string language = "";
			List<FactionDef> factions = defs.GetPlayerFactions();
			if (factions.Count > 0)
			{
				language = factions[0].LanguageID;
			}
			mName = defs.LanguageSettings.RandomFactionName(language);
		}
	}

	private void Randomize()
	{
		GameDefs defs = GnomanEmpire.Instance.GameDefs;
		string language = "";
		List<FactionDef> factions = defs.GetPlayerFactions();
		if (factions.Count > 0)
		{
			language = factions[0].LanguageID;
		}
		mName = defs.LanguageSettings.RandomFactionName(language);
		mOptions.KingdomName = mName;
	}

	protected override void DrawContent(Rectangle body)
	{
		Section("Kingdom");
		PickerRow("Kingdom Name", mName, delegate
		{
			if (MobileUI.TextInputHandler == null)
			{
				return;
			}
			MobileUI.TextInputHandler(mName, delegate(string value)
			{
				if (!string.IsNullOrEmpty(value))
				{
					mName = value;
					mOptions.KingdomName = value;
				}
			});
		});
		ButtonRow("Randomize Name", Randomize, accent: false, glyph: MobileGlyphs.Play);
		Section("World");
		PickerRow("Kingdom Size", SizeNames[mSizeIndex], delegate
		{
			UI.OpenPicker("Kingdom Size", SizeNames, mSizeIndex, delegate(int index)
			{
				mSizeIndex = index;
				mOptions.SizeX = SizeValues[index];
				mOptions.SizeY = SizeValues[index];
			});
		});
		PickerRow("Difficulty", DiffNames[mDiffIndex], delegate
		{
			UI.OpenPicker("Difficulty", DiffNames, mDiffIndex, delegate(int index)
			{
				mDiffIndex = index;
				mOptions.DifficultySettings.SetDifficulty(DiffModes[index]);
			});
		});
		InfoRow("Map Area", SizeValues[mSizeIndex] + " x " + SizeValues[mSizeIndex] + " tiles");
		Spacer(14);
		ButtonRow("Generate Kingdom", delegate
		{
			mOptions.KingdomName = string.IsNullOrEmpty(mName) ? "Gnomoria" : mName;
			UI.StartNewGame(mOptions);
		}, accent: true, glyph: MobileGlyphs.Check);
	}
}

public sealed class LoadPage : MobilePage
{
	private readonly bool mFallen;

	public override string Key => mFallen ? "load:fallen" : "load";

	public LoadPage(MobileUI ui, bool fallen)
		: base(ui, fallen ? "Fallen Kingdoms" : "Load Game")
	{
		mFallen = fallen;
	}

	protected override void DrawContent(Rectangle body)
	{
		Dictionary<string, GameSaveHeader> files = GnomanEmpire.Instance.SaveFileHeaders(mFallen);
		List<KeyValuePair<string, GameSaveHeader>> list = new List<KeyValuePair<string, GameSaveHeader>>(files);
		list.Sort(delegate(KeyValuePair<string, GameSaveHeader> a, KeyValuePair<string, GameSaveHeader> b)
		{
			return b.Value.LastPlayed.CompareTo(a.Value.LastPlayed);
		});
		if (list.Count == 0)
		{
			Spacer(24);
			EmptyRow("No saved kingdoms");
			return;
		}
		Section(mFallen ? "Old Kingdoms" : "Saved Kingdoms");
		foreach (KeyValuePair<string, GameSaveHeader> item in list)
		{
			GameSaveHeader header = item.Value;
			string fileName = item.Key;
			string subtitle = "Day " + header.Day + "  ·  " + header.LastPlayed.ToString("dd MMM yyyy HH:mm");
			Rectangle rect = NextRow(58);
			C.ListRow(rect, header.FactionName, subtitle, null, MobileGlyphs.Save, delegate
			{
				UI.LoadGame(fileName, mFallen);
			}, chevron: true);
		}
	}
}

public sealed class OptionsPage : MobilePage
{
	public override string Key => "options";

	public OptionsPage(MobileUI ui)
		: base(ui, "Options")
	{
	}

	private static void ApplyGameplay()
	{
		GnomanEmpire.Instance.Settings.ApplyGameplayChanges();
	}

	protected override void DrawContent(Rectangle body)
	{
		GameSettings settings = GnomanEmpire.Instance.Settings;
		Section("Gameplay");
		ToggleRow("Auto-save", settings.AutoSave, delegate(bool value)
		{
			settings.AutoSaveOnDay = value ? 3u : 0u;
			ApplyGameplay();
		});
		uint days = settings.AutoSaveOnDay;
		StepperRow("Auto-save every", days + " days", delegate
		{
			if (settings.AutoSave)
			{
				settings.AutoSaveOnDay = Math.Max(1u, days - 1u);
				ApplyGameplay();
			}
		}, delegate
		{
			if (settings.AutoSave)
			{
				settings.AutoSaveOnDay = Math.Min(12u, days + 1u);
				ApplyGameplay();
			}
		}, enabled: settings.AutoSave);
		ToggleRow("Pause on enemy spotted", settings.PauseOnEnemySpotted, delegate(bool value)
		{
			settings.PauseOnEnemySpotted = value;
			ApplyGameplay();
		});
		ToggleRow("Pause on gnomads", settings.PauseOnGnomads, delegate(bool value)
		{
			settings.PauseOnGnomads = value;
			ApplyGameplay();
		});
		ToggleRow("Pause on merchants", settings.PauseOnMerchants, delegate(bool value)
		{
			settings.PauseOnMerchants = value;
			ApplyGameplay();
		});
		ToggleRow("Auto-generate jobs", settings.AutoGenerateJobs, delegate(bool value)
		{
			settings.AutoGenerateJobs = value;
			ApplyGameplay();
		});
		int maxSpeed = (int)settings.MaxTimeScale;
		StepperRow("Max game speed", maxSpeed + "x", delegate
		{
			settings.MaxTimeScale = (uint)Math.Max(2, maxSpeed - 1);
			ApplyGameplay();
		}, delegate
		{
			settings.MaxTimeScale = (uint)Math.Min(8, maxSpeed + 1);
			ApplyGameplay();
		});
		Section("Audio");
		int music = (int)Math.Round(settings.MusicVolume * 100f);
		StepperRow("Music volume", music + "%", delegate
		{
			settings.MusicVolume = MathHelper.Clamp((music - 10) / 100f, 0f, 1f);
			GnomanEmpire.Instance.Settings.ApplyAudioChanges();
		}, delegate
		{
			settings.MusicVolume = MathHelper.Clamp((music + 10) / 100f, 0f, 1f);
			GnomanEmpire.Instance.Settings.ApplyAudioChanges();
		});
		int sfx = (int)Math.Round(settings.SFXVolume * 100f);
		StepperRow("Sound volume", sfx + "%", delegate
		{
			settings.SFXVolume = MathHelper.Clamp((sfx - 10) / 100f, 0f, 1f);
			GnomanEmpire.Instance.Settings.ApplyAudioChanges();
		}, delegate
		{
			settings.SFXVolume = MathHelper.Clamp((sfx + 10) / 100f, 0f, 1f);
			GnomanEmpire.Instance.Settings.ApplyAudioChanges();
		});
		Section("Interface");
		ToggleRow("Show stockpiles", settings.ShowStockpiles, delegate(bool value)
		{
			settings.ShowStockpiles = value;
			ApplyGameplay();
		});
		ToggleRow("Show farms", settings.ShowFarms, delegate(bool value)
		{
			settings.ShowFarms = value;
			ApplyGameplay();
		});
		ToggleRow("Show pastures", settings.ShowPastures, delegate(bool value)
		{
			settings.ShowPastures = value;
			ApplyGameplay();
		});
	}
}

public sealed class PausePage : MobilePage
{
	public override string Key => "pause";

	private bool mConfirmExit;

	public PausePage(MobileUI ui)
		: base(ui, "Paused")
	{
	}

	protected override void DrawContent(Rectangle body)
	{
		GnomanEmpire game = GnomanEmpire.Instance;
		Region region = game.Region;
		Section("Kingdom");
		InfoRow("Date", region != null ? region.DayOfSeasonString() + " · " + region.YearString() : "-");
		InfoRow("Time", region != null ? region.TimeString() : "-");
		Section("Game");
		ButtonRow("Resume", delegate
		{
			UI.PopPage();
		}, accent: true, glyph: MobileGlyphs.Play);
		ButtonRow("Save Game", delegate
		{
			UI.SaveGame();
		}, accent: false, glyph: MobileGlyphs.Save);
		ButtonRow("Options", delegate
		{
			UI.PushPage(new OptionsPage(UI), pauseGame: false);
		}, accent: false, glyph: MobileGlyphs.Workshop);
		Spacer(8);
		if (!mConfirmExit)
		{
			ButtonRow("Save and Exit to Title", delegate
			{
				mConfirmExit = true;
			}, accent: false, glyph: MobileGlyphs.Home);
		}
		else
		{
			Section("Confirm");
			ParagraphRow("Exit to the main menu? The kingdom will be saved first.", MobileColors.TextSecondary);
			ButtonRow("Yes, save and exit", delegate
			{
				UI.SaveAndExitToMenu();
			}, accent: true, glyph: MobileGlyphs.Check);
			ButtonRow("Cancel", delegate
			{
				mConfirmExit = false;
			}, accent: false, glyph: MobileGlyphs.Close);
		}
	}
}

public sealed class KingdomPage : MobilePage
{
	public override string Key => "kingdom";

	public KingdomPage(MobileUI ui)
		: base(ui, "Kingdom")
	{
	}

	protected override void DrawContent(Rectangle body)
	{
		GnomanEmpire game = GnomanEmpire.Instance;
		Fortress fortress = game.Fortress;
		Faction faction = game.World.AIDirector.PlayerFaction;
		Section("Kingdom");
		InfoRow("Name", faction.Name, MobileGlyphs.Kingdom);
		InfoRow("World Seed", game.Map.WorldSeed.ToString());
		string difficulty = game.World.DifficultySettings.DifficultyString();
		if (game.World.DifficultySettings.DayChanged != uint.MaxValue)
		{
			difficulty += " (Day " + game.World.DifficultySettings.DayChanged + ")";
		}
		InfoRow("Difficulty", difficulty);
		Section("People");
		int population = faction.Members.Count;
		Rectangle popRow = NextRow(RowH);
		C.ListRow(popRow, "Population", null, population.ToString(), MobileGlyphs.Population, delegate
		{
			UI.PushPage(new PopulationPage(UI));
		}, chevron: true);
		int idle = 0;
		int injured = 0;
		foreach (KeyValuePair<uint, Character> member in faction.Members)
		{
			if (member.Value.Job == null && !member.Value.Body.IsSleeping)
			{
				idle++;
			}
			if (!member.Value.IsHealthy())
			{
				injured++;
			}
		}
		InfoRow("Idle gnomes", idle.ToString());
		InfoRow("Injured gnomes", injured.ToString());
		InfoRow("Deceased", faction.DeceasedMembers.Count.ToString());
		Section("Holdings");
		InfoRow("Workshops", fortress.Workshops.Count.ToString(), MobileGlyphs.Workshop);
		InfoRow("Farms", fortress.FarmManager.Farms.Count.ToString());
		InfoRow("Pastures", fortress.PastureManager.Pastures.Count.ToString());
		InfoRow("Stock worth", fortress.StockWealth.ToString());
		InfoRow("Construction worth", fortress.ConstructionWealth.ToString());
		InfoRow("Total worth", fortress.TotalWealth.ToString(), MobileGlyphs.Stocks);
		List<Workshop> workshops = fortress.Workshops;
		if (workshops.Count > 0)
		{
			Section("Workshops");
			foreach (Workshop workshop in workshops)
			{
				Workshop w = workshop;
				Rectangle rect = NextRow(RowH);
				string subtitle = w.Suspended ? "Suspended" : (w.Worker != null ? w.Worker.Name() : "No worker");
				C.ListRow(rect, w.Name(), subtitle, null, MobileGlyphs.Workshop, delegate
				{
					UI.PushPage(new WorkshopPage(UI, w));
				}, chevron: true);
			}
		}
	}
}

public sealed class StocksPage : MobilePage
{
	public override string Key => "stocks";

	public StocksPage(MobileUI ui)
		: base(ui, "Stocks")
	{
	}

	private static int CountFor(HashSet<string> ids)
	{
		StockManager stock = GnomanEmpire.Instance.Fortress.StockManager;
		GameDefs defs = GnomanEmpire.Instance.GameDefs;
		int total = 0;
		foreach (string itemID in ids)
		{
			if (defs.ItemSettings.IsResourcePile(itemID) || defs.ItemSettings.IsTransportContainer(itemID))
			{
				continue;
			}
			Dictionary<string, List<Item>> byMaterial = stock.ItemsByItemID(itemID);
			if (byMaterial == null)
			{
				continue;
			}
			foreach (KeyValuePair<string, List<Item>> kv in byMaterial)
			{
				total += kv.Value.Count;
			}
		}
		return total;
	}

	protected override void DrawContent(Rectangle body)
	{
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		StockManager stock = fortress.StockManager;
		ItemSettings items = GnomanEmpire.Instance.GameDefs.ItemSettings;
		Section("Tracked Groups");
		List<TrackedItemGroup> groups = stock.TrackedItemGroups;
		if (groups.Count == 0)
		{
			EmptyRow("No tracked groups");
		}
		foreach (TrackedItemGroup group in groups)
		{
			TrackedItemGroup g = group;
			int count = g.ItemCount.Value;
			Rectangle rect = NextRow(56);
			C.ListRow(rect, g.Name.Value, null, count.ToString(), MobileGlyphs.Stocks, delegate
			{
				UI.PushPage(new StockGroupPage(UI, g));
			}, chevron: true);
		}
		Section("Totals");
		AddCategory("Food", items.Food);
		AddCategory("Drink", items.Drinks);
		AddCategory("Weapons", items.Weapons);
		AddCategory("Armor", items.Armor);
		AddCategory("Furniture", items.Furniture);
		HashSet<string> storage = new HashSet<string>();
		foreach (string key in items.StorageIDs.Keys)
		{
			storage.Add(key);
		}
		AddCategory("Storage Containers", storage);
	}

	private void AddCategory(string label, HashSet<string> ids)
	{
		int count = CountFor(ids);
		HashSet<string> captured = new HashSet<string>(ids);
		Rectangle rect = NextRow(56);
		C.ListRow(rect, label, null, count.ToString(), MobileGlyphs.Stocks, delegate
		{
			UI.PushPage(new StockCategoryPage(UI, label, captured));
		}, chevron: true);
	}
}

public sealed class StockGroupPage : MobilePage
{
	private readonly TrackedItemGroup mGroup;

	public override string Key => "stockgroup:" + mGroup.GetHashCode();

	public StockGroupPage(MobileUI ui, TrackedItemGroup group)
		: base(ui, group.Name.Value)
	{
		mGroup = group;
	}

	protected override void DrawContent(Rectangle body)
	{
		StockManager stock = GnomanEmpire.Instance.Fortress.StockManager;
		Section("Tracked Group");
		InfoRow("Group", mGroup.Name.Value);
		InfoRow("Total items", mGroup.ItemCount.Value.ToString());
		Section("Items");
		List<string> ids = new List<string>(mGroup.AllowedItems.AllowedItems);
		ids.Sort(StringComparer.OrdinalIgnoreCase);
		int shown = 0;
		foreach (string itemID in ids)
		{
			Dictionary<string, List<Item>> byMaterial = stock.ItemsByItemID(itemID);
			if (byMaterial == null)
			{
				continue;
			}
			int count = 0;
			foreach (KeyValuePair<string, List<Item>> kv in byMaterial)
			{
				count += kv.Value.Count;
			}
			if (count <= 0)
			{
				continue;
			}
			string id = itemID;
			Rectangle rect = NextRow(52);
			C.ListRow(rect, Item.GroupName(id), null, count.ToString(), MobileGlyphs.Stocks, delegate
			{
				UI.OpenStockItemSheet(id);
			}, chevron: true);
			shown++;
		}
		if (shown == 0)
		{
			EmptyRow("Nothing in stock");
		}
	}
}

public sealed class StockCategoryPage : MobilePage
{
	private readonly string mLabel;

	private readonly HashSet<string> mIds;

	public override string Key => "stockcat:" + mLabel;

	public StockCategoryPage(MobileUI ui, string label, HashSet<string> ids)
		: base(ui, label)
	{
		mLabel = label;
		mIds = ids;
	}

	protected override void DrawContent(Rectangle body)
	{
		StockManager stock = GnomanEmpire.Instance.Fortress.StockManager;
		GameDefs defs = GnomanEmpire.Instance.GameDefs;
		Section(mLabel);
		List<string> ids = new List<string>(mIds);
		ids.Sort(StringComparer.OrdinalIgnoreCase);
		int shown = 0;
		foreach (string itemID in ids)
		{
			if (defs.ItemSettings.IsResourcePile(itemID) || defs.ItemSettings.IsTransportContainer(itemID))
			{
				continue;
			}
			Dictionary<string, List<Item>> byMaterial = stock.ItemsByItemID(itemID);
			if (byMaterial == null)
			{
				continue;
			}
			int count = 0;
			foreach (KeyValuePair<string, List<Item>> kv in byMaterial)
			{
				count += kv.Value.Count;
			}
			if (count <= 0)
			{
				continue;
			}
			string id = itemID;
			Rectangle rect = NextRow(52);
			C.ListRow(rect, Item.GroupName(id), null, count.ToString(), MobileGlyphs.Stocks, delegate
			{
				UI.OpenStockItemSheet(id);
			}, chevron: true);
			shown++;
		}
		if (shown == 0)
		{
			EmptyRow("Nothing in stock");
		}
	}
}

public sealed class PopulationPage : MobilePage
{
	public override string Key => "population";

	public PopulationPage(MobileUI ui)
		: base(ui, "Population")
	{
	}

	protected override void DrawContent(Rectangle body)
	{
		Faction faction = GnomanEmpire.Instance.World.AIDirector.PlayerFaction;
		int idle = 0;
		int injured = 0;
		foreach (KeyValuePair<uint, Character> member in faction.Members)
		{
			if (member.Value.Job == null && !member.Value.Body.IsSleeping)
			{
				idle++;
			}
			if (!member.Value.IsHealthy())
			{
				injured++;
			}
		}
		InfoRow("Population", faction.Members.Count.ToString(), MobileGlyphs.Population);
		InfoRow("Idle", idle.ToString());
		InfoRow("Injured", injured.ToString());
		InfoRow("Deceased", faction.DeceasedMembers.Count.ToString());
		Section("Gnomes");
		List<Character> members = new List<Character>();
		foreach (KeyValuePair<uint, Character> member2 in faction.Members)
		{
			if (member2.Value != null)
			{
				members.Add(member2.Value);
			}
		}
		members.Sort(delegate(Character a, Character b)
		{
			return string.Compare(a.Name(), b.Name(), StringComparison.OrdinalIgnoreCase);
		});
		foreach (Character character in members)
		{
			Character c = character;
			string subtitle;
			if (c.Job != null)
			{
				subtitle = c.Job.JobActionName();
			}
			else if (c.Body.IsSleeping)
			{
				subtitle = "Sleeping";
			}
			else
			{
				subtitle = "Idle";
			}
			Rectangle rect = NextRow(56);
			C.ListRow(rect, c.NameAndTitle(), subtitle, null, MobileGlyphs.Character, delegate
			{
				UI.PushPage(new CharacterPage(UI, c));
			}, chevron: true);
		}
	}
}

public sealed class CharacterPage : MobilePage
{
	private readonly Character mCharacter;

	public override string Key => "character:" + mCharacter.ID;

	public CharacterPage(MobileUI ui, Character character)
		: base(ui, character.Name())
	{
		mCharacter = character;
	}

	private static string HealthText(Character c)
	{
		if (c.Body.IsSuffocating)
		{
			return "Suffocating";
		}
		if (c.Body.IsBleeding)
		{
			return "Bleeding";
		}
		if (c.Body.IsDyingOfThirst)
		{
			return "Dying of Thirst";
		}
		if (c.Body.IsStarving)
		{
			return "Starving";
		}
		if (c.Body.IsExhausted)
		{
			return "Exhausted";
		}
		if (c.Mind.IsUpset)
		{
			return "Upset";
		}
		if (c.Body.IsThirsty)
		{
			return "Thirsty";
		}
		if (c.Body.IsHungry)
		{
			return "Hungry";
		}
		if (c.Body.IsTired)
		{
			return "Tired";
		}
		if (c.Mind.IsUnhappy)
		{
			return "Unhappy";
		}
		return "Good";
	}

	protected override void DrawContent(Rectangle body)
	{
		Character c = mCharacter;
		Section("Overview");
		InfoRow("Name", c.Name(), MobileGlyphs.Character);
		InfoRow("Race", c.RaceDef.Name);
		InfoRow("Gender", c.History.Gender.ToString());
		InfoRow("Health", HealthText(c));
		InfoRow("Profession", string.IsNullOrEmpty(c.Title()) ? "None" : c.Title());
		if (c.FactionID == Faction.PlayerFactionID)
		{
			InfoRow("Status", c.StatusText());
		}
		if (c.FactionID == Faction.PlayerFactionID)
		{
			Section("Assignment");
			List<Profession> professions = GnomanEmpire.Instance.Fortress.Professions;
			int profIndex = professions.IndexOf(c.Mind.Profession);
			string profLabel = string.IsNullOrEmpty(c.Title()) ? "None" : c.Title();
			StepperRow("Profession", profLabel, delegate
			{
				int next = (profIndex <= 0) ? (professions.Count - 1) : (profIndex - 1);
				if (professions.Count > 0)
				{
					c.Mind.Profession = professions[Math.Max(0, next)];
				}
			}, delegate
			{
				int next = (profIndex < 0 || profIndex >= professions.Count - 1) ? 0 : (profIndex + 1);
				if (professions.Count > 0)
				{
					c.Mind.Profession = professions[next];
				}
			}, enabled: professions.Count > 0);
			Military military = GnomanEmpire.Instance.Fortress.Military;
			List<Squad> squads = military.Squads;
			int squadIndex = -1;
			if (c.Squad != null)
			{
				squadIndex = squads.IndexOf(c.Squad);
			}
			string squadLabel = c.Squad != null ? c.Squad.Name : "None";
			int totalChoices = squads.Count + 1;
			StepperRow("Squad", squadLabel, delegate
			{
				int current = squadIndex + 1;
				int next = (current - 1 + totalChoices) % totalChoices;
				AssignSquad(c, squads, next);
			}, delegate
			{
				int current = squadIndex + 1;
				int next = (current + 1) % totalChoices;
				AssignSquad(c, squads, next);
			});
		}
		Section("Actions");
		if (!c.IsOffMap)
		{
			ButtonRow("Center Camera", delegate
			{
				GnomanEmpire.Instance.Camera.MoveTo(c.Position);
				UI.PopPage();
			}, accent: false, glyph: MobileGlyphs.Center);
			ButtonRow("Follow Gnome", delegate
			{
				GnomanEmpire.Instance.Camera.FollowTarget = c;
				UI.PopPage();
			}, accent: false, glyph: MobileGlyphs.Play);
		}
	}

	private static void AssignSquad(Character c, List<Squad> squads, int index)
	{
		if (index <= 0)
		{
			c.LeaveSquad();
			return;
		}
		int squadIndex = index - 1;
		if (squadIndex >= 0 && squadIndex < squads.Count)
		{
			c.JoinSquad(squads[squadIndex]);
		}
	}
}

public sealed class MilitaryPage : MobilePage
{
	public override string Key => "military";

	public MilitaryPage(MobileUI ui)
		: base(ui, "Military")
	{
	}

	protected override void DrawContent(Rectangle body)
	{
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		Faction faction = GnomanEmpire.Instance.World.AIDirector.PlayerFaction;
		Military military = fortress.Military;
		int soldiers = 0;
		foreach (KeyValuePair<uint, Character> member in faction.Members)
		{
			if (member.Value.Squad != null)
			{
				soldiers++;
			}
		}
		InfoRow("Squads", military.Squads.Count.ToString(), MobileGlyphs.Military);
		InfoRow("Soldiers", soldiers.ToString(), MobileGlyphs.Character);
		InfoRow("Guard Stations", military.GuardStations.Count.ToString());
		InfoRow("Patrol Routes", military.PatrolRoutes.Count.ToString());
		Section("Squads");
		List<Squad> squads = military.Squads;
		if (squads.Count == 0)
		{
			EmptyRow("No squads yet");
		}
		for (int i = 0; i < squads.Count; i++)
		{
			Squad squad = squads[i];
			int index = i;
			int count = 0;
			foreach (Character member2 in squad.Members)
			{
				if (member2 != null)
				{
					count++;
				}
			}
			Rectangle rect = NextRow(56);
			C.ListRow(rect, squad.Name, count + " / " + squad.Members.Length + " members", null, MobileGlyphs.Military, delegate
			{
				UI.PushPage(new SquadPage(UI, squad, index));
			}, chevron: true);
		}
		ButtonRow("Form New Squad", delegate
		{
			string name = GnomanEmpire.Instance.GameDefs.LanguageSettings.RandomSquadName(faction.FactionDef.LanguageID);
			military.AddSquad(new Squad(name));
		}, accent: true, glyph: MobileGlyphs.Plus);
	}

	public override bool OnBack()
	{
		return true;
	}
}

public sealed class SquadPage : MobilePage
{
	private readonly Squad mSquad;

	private readonly int mIndex;

	public override string Key => "squad:" + mIndex;

	public SquadPage(MobileUI ui, Squad squad, int index)
		: base(ui, squad.Name)
	{
		mSquad = squad;
		mIndex = index;
	}

	protected override void DrawContent(Rectangle body)
	{
		Section("Squad");
		InfoRow("Name", mSquad.Name, MobileGlyphs.Military);
		Section("Members");
		Character[] members = mSquad.Members;
		for (int i = 0; i < members.Length; i++)
		{
			Character c = members[i];
			Rectangle rect = NextRow(54);
			if (c != null)
			{
				Character captured = c;
				C.ListRow(rect, c.NameAndTitle(), "Position " + (i + 1), null, MobileGlyphs.Character, delegate
				{
					UI.PushPage(new CharacterPage(UI, captured));
				}, chevron: true);
			}
			else
			{
				C.ListRow(rect, "Empty position " + (i + 1), "Assign from a gnome's page", null, -1, null, chevron: false);
			}
		}
		Spacer(8);
		ButtonRow("Disband Squad", delegate
		{
			GnomanEmpire.Instance.Fortress.Military.RemoveSquad(mIndex);
			UI.PopPage();
		}, accent: false, glyph: MobileGlyphs.Close);
	}
}

public sealed class EventsPage : MobilePage
{
	public override string Key => "events";

	public EventsPage(MobileUI ui)
		: base(ui, "Events")
	{
	}

	protected override void DrawContent(Rectangle body)
	{
		Section("Recent Events");
		List<Notification> list = new List<Notification>();
		foreach (Notification notification in GnomanEmpire.Instance.World.NotificationManager.RecentNotifications)
		{
			list.Add(notification);
		}
		if (list.Count == 0)
		{
			EmptyRow("No events yet");
			return;
		}
		for (int i = list.Count - 1; i >= 0; i--)
		{
			Notification n = list[i];
			Rectangle rect = NextRow(58);
			C.Round(rect, MobileColors.Row, large: false);
			Rectangle iconRect = new Rectangle(rect.Left + 8, rect.Top + (rect.Height - 28) / 2, 28, 28);
			C.Round(iconRect, MobileColors.IconBg, large: false);
			C.DrawGlyph(MobileGlyphs.Events, new Rectangle(iconRect.Left + 5, iconRect.Top + 5, 18, 18), MobileColors.Accent);
			C.TextIn(n.Message, new Rectangle(rect.Left + 44, rect.Top, rect.Width - 56, rect.Height), 1.02f, MobileColors.Text);
			if (n.HasPosition)
			{
				Vector3 pos = n.Position;
				C.Hit(rect, delegate
				{
					GnomanEmpire.Instance.Camera.MoveTo(pos);
				});
			}
		}
	}
}

public sealed class HelpPage : MobilePage
{
	public override string Key => "help";

	public HelpPage(MobileUI ui)
		: base(ui, "Help")
	{
	}

	protected override void DrawContent(Rectangle body)
	{
		HelpTopic[] topics = GnomanEmpire.Instance.EntityManager.HelpTopics;
		if (topics == null || topics.Length == 0)
		{
			EmptyRow("No help topics");
			return;
		}
		Section("Topics");
		DrawTopics(topics, 0);
	}

	private void DrawTopics(HelpTopic[] topics, int depth)
	{
		foreach (HelpTopic topic in topics)
		{
			if (topic == null)
			{
				continue;
			}
			if (topic.Topics != null && topic.Topics.Length > 0)
			{
				Rectangle header = NextRow(44, 2);
				int indent = depth * 14;
				C.TextIn(topic.Title, new Rectangle(header.Left + 12 + indent, header.Top, header.Width - 24 - indent, header.Height), 1.0f, MobileColors.Accent);
				DrawTopics(topic.Topics, depth + 1);
			}
			else
			{
				HelpTopic captured = topic;
				Rectangle rect = NextRow(50);
				int indent = depth * 14;
				C.Round(rect, MobileColors.Row, large: false);
				C.TextIn(topic.Title, new Rectangle(rect.Left + 14 + indent, rect.Top, rect.Width - 40 - indent, rect.Height), 1.02f, MobileColors.Text);
				C.DrawGlyph(MobileGlyphs.ChevronRight, new Rectangle(rect.Right - 22, rect.Top + (rect.Height - 16) / 2, 16, 16), MobileColors.TextSecondary);
				C.Hit(rect, delegate
				{
					UI.PushPage(new HelpTopicPage(UI, captured));
				});
			}
		}
	}
}

public sealed class HelpTopicPage : MobilePage
{
	private readonly HelpTopic mTopic;

	public override string Key => "helptopic:" + mTopic.Title;

	public HelpTopicPage(MobileUI ui, HelpTopic topic)
		: base(ui, topic.Title)
	{
		mTopic = topic;
	}

	protected override void DrawContent(Rectangle body)
	{
		Section(mTopic.Title);
		if (mTopic.BodyItems == null || mTopic.BodyItems.Length == 0)
		{
			EmptyRow("No content");
			return;
		}
		foreach (HelpBodyItem item in mTopic.BodyItems)
		{
			if (item.Type == HelpBodyItemType.Text)
			{
				ParagraphRow(item.Body, MobileColors.Text);
			}
		}
	}
}

public sealed class WorkshopPage : MobilePage
{
	private readonly Workshop mWorkshop;

	public override string Key => "workshop:" + mWorkshop.ID;

	public WorkshopPage(MobileUI ui, Workshop workshop)
		: base(ui, workshop.Name())
	{
		mWorkshop = workshop;
	}

	protected override void DrawContent(Rectangle body)
	{
		Workshop w = mWorkshop;
		GameDefs defs = GnomanEmpire.Instance.GameDefs;
		WorkshopDef def = defs.WorkshopDef(w.WorkshopID);
		Section("Workshop");
		InfoRow("Name", w.Name(), MobileGlyphs.Workshop);
		string status = w.Suspended ? "Suspended" : (w.Worker != null ? "Worked by " + w.Worker.Name() : "Idle");
		InfoRow("Status", status);
		ToggleRow("Suspended", w.Suspended, delegate(bool value)
		{
			w.Suspended = value;
		});
		ToggleRow("Accept generated jobs", w.AcceptGeneratedJobs, delegate(bool value)
		{
			w.AcceptGeneratedJobs = value;
		});
		int priority = w.Priority;
		StepperRow("Priority", priority.ToString(), delegate
		{
			w.Priority = Math.Max(1, priority - 1);
		}, delegate
		{
			w.Priority = Math.Min(10, priority + 1);
		});
		if (def != null && def.CraftableItems != null && def.CraftableItems.Length > 0)
		{
			Section("Craft");
			foreach (CraftableItem craftable in def.CraftableItems)
			{
				CraftableItem c = craftable;
				if (c.BlueprintID != null && c.BlueprintID != "BLUEPRINTID_NONE" && !GnomanEmpire.Instance.Fortress.BlueprintManager.UnlockedBlueprint(c.BlueprintID))
				{
					continue;
				}
				string label = Item.GroupName(c.ItemID);
				string skillName = "";
				try
				{
					skillName = defs.SkillDef(c.SkillUsed).Name;
				}
				catch
				{
				}
				string subtitle = string.IsNullOrEmpty(skillName) ? "" : ("Requires " + skillName + " " + c.RequiredSkillLevel);
				Rectangle rect = NextRow(56);
				C.ListRow(rect, label, subtitle, null, MobileGlyphs.Workshop, delegate
				{
					string materialID = "MATERIALID_NONE";
					if (c.Components != null && c.Components.Length > 0 && c.Components[0] != null && c.Components[0].AllowedMaterials.Count > 0)
					{
						materialID = c.Components[0].AllowedMaterials[0];
					}
					w.CraftItem(c, materialID);
					UI.Toast("Queued " + Item.GroupName(c.ItemID));
				}, chevron: false);
			}
		}
		Section("Queue");
		List<WorkshopJob> queue = w.JobQueue;
		if (queue.Count == 0)
		{
			EmptyRow("Nothing queued");
		}
		else
		{
			for (int i = 0; i < queue.Count; i++)
			{
				WorkshopJob job = queue[i];
				string label = JobName(job);
				string subtitle = (i == 0 ? "Next" : "Waiting") + (job.Repeat ? " · Repeat" : "");
				Rectangle rect = NextRow(54);
				C.ListRow(rect, label, subtitle, null, MobileGlyphs.Workshop, null, chevron: false);
			}
		}
	}

	private static string JobName(WorkshopJob job)
	{
		try
		{
			if (job.CraftableItem.ConversionMaterial != "MATERIALID_NONE")
			{
				return Item.Name(job.CraftableItem.ItemID, job.CraftableItem.ConversionMaterial);
			}
			if (job.MaterialIDs != null && job.MaterialIDs.Count > 0 && job.MaterialIDs[0] != "MATERIALID_NONE")
			{
				return Item.Name(job.CraftableItem.ItemID, job.MaterialIDs[0]);
			}
			return Item.GroupName(job.CraftableItem.ItemID);
		}
		catch
		{
			return Item.GroupName(job.CraftableItem.ItemID);
		}
	}
}
#endif
