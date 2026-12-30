using System.Collections.Generic;
using Game.GUI.Controls;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class SpawnCharacterUI : Window
{
	private Vector3 mPosition;

	private RaceClassDef mRaceClassDef;

	private string mMaterialID;

	public SpawnCharacterUI(Manager manager, Vector3 position)
		: base(manager)
	{
		mPosition = position;
		mRaceClassDef = null;
		BuildMenu();
		GnomanEmpire.Instance.GuiManager.Add(this);
	}

	private void BuildMenu()
	{
		Init();
		Text = "DEBUG - Spawn Character";
		MinimumHeight = 250;
		MinimumWidth = 450;
		Width = 450;
		Height = 250;
		Resizable = false;
		RaisedPanel raisedPanel = new RaisedPanel(Manager);
		raisedPanel.Init();
		raisedPanel.Left = raisedPanel.Margins.Left;
		raisedPanel.Top = raisedPanel.Margins.Top;
		raisedPanel.Width = ClientWidth - raisedPanel.Left - raisedPanel.Margins.Right;
		raisedPanel.Height = ClientHeight - raisedPanel.Top - raisedPanel.Margins.Bottom;
		raisedPanel.AutoScroll = true;
		raisedPanel.Anchor = Anchors.All;
		Add(raisedPanel);
		Manager manager = GnomanEmpire.Instance.GuiManager.Manager;
		Label label = new Label(Manager);
		label.Init();
		label.Left = label.Margins.Left;
		label.Top = label.Margins.Top;
		label.Width = 100;
		label.Text = "Faction:";
		raisedPanel.Add(label);
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Dictionary<string, FactionDef> factionDefs = gameDefs.FactionDefs;
		ComboBox factionBox = new ComboBox(Manager);
		factionBox.Init();
		factionBox.Margins = new Margins(2);
		factionBox.ReadOnly = true;
		factionBox.Width = 300;
		factionBox.MaxItems = 11;
		factionBox.Top = label.Top;
		factionBox.Left = label.Left + label.Width + label.Margins.Right + factionBox.Margins.Left;
		List<string> indexToFactionID = new List<string>();
		foreach (KeyValuePair<string, FactionDef> item in factionDefs)
		{
			indexToFactionID.Add(item.Key);
			factionBox.Items.Add(item.Key.ToString());
		}
		raisedPanel.Add(factionBox);
		Label label2 = new Label(Manager);
		label2.Init();
		label2.Left = label2.Margins.Left;
		label2.Top = label.Top + label.Height + label.Margins.Bottom + label2.Margins.Top;
		label2.Width = 100;
		label2.Text = "Squad:";
		raisedPanel.Add(label2);
		ComboBox squadBox = new ComboBox(Manager);
		squadBox.Init();
		squadBox.Margins = new Margins(2);
		squadBox.ReadOnly = true;
		squadBox.Width = 300;
		squadBox.MaxItems = 11;
		squadBox.Top = label2.Top;
		squadBox.Left = label2.Left + label2.Width + label2.Margins.Right + squadBox.Margins.Left;
		raisedPanel.Add(squadBox);
		Label label3 = new Label(Manager);
		label3.Init();
		label3.Left = label3.Margins.Left;
		label3.Top = label2.Top + label2.Height + label2.Margins.Bottom + label3.Margins.Top;
		label3.Width = 100;
		label3.Text = "Class:";
		raisedPanel.Add(label3);
		ComboBox classBox = new ComboBox(Manager);
		classBox.Init();
		classBox.Margins = new Margins(2);
		classBox.ReadOnly = true;
		classBox.Width = 300;
		classBox.MaxItems = 11;
		classBox.Top = label3.Top;
		classBox.Left = label3.Left + label3.Width + label3.Margins.Right + classBox.Margins.Left;
		raisedPanel.Add(classBox);
		factionBox.ItemIndexChanged += delegate
		{
			classBox.Items.Clear();
			if (factionBox.ItemIndex != -1)
			{
				int num = 0;
				squadBox.Items.Clear();
				FactionDef factionDef3 = factionDefs[indexToFactionID[factionBox.ItemIndex]];
				foreach (SquadDef squad in factionDef3.Squads)
				{
					squadBox.Items.Add($"Squad {++num}");
				}
				squadBox.ItemIndex = 0;
			}
		};
		squadBox.ItemIndexChanged += delegate
		{
			if (factionBox.ItemIndex != -1 && squadBox.ItemIndex != -1)
			{
				classBox.Items.Clear();
				FactionDef factionDef2 = factionDefs[indexToFactionID[factionBox.ItemIndex]];
				SquadDef squadDef2 = factionDef2.Squads[squadBox.ItemIndex];
				foreach (RaceClassDef @class in squadDef2.Classes)
				{
					classBox.Items.Add($"{gameDefs.RaceDef(@class.RaceID).Name} {@class.Name}");
				}
				classBox.ItemIndex = 0;
			}
		};
		classBox.ItemIndexChanged += delegate
		{
			if (classBox.ItemIndex != -1 && squadBox.ItemIndex != -1 && factionBox.ItemIndex != -1)
			{
				mRaceClassDef = GetRaceClass(indexToFactionID[factionBox.ItemIndex], squadBox.ItemIndex, classBox.ItemIndex);
			}
		};
		factionBox.ItemIndex = 0;
		Label label4 = new Label(Manager);
		label4.Init();
		label4.Left = label4.Margins.Left;
		label4.Top = label3.Top + label3.Height + label3.Margins.Bottom + label4.Margins.Top;
		label4.Width = 100;
		label4.Text = "Material:";
		raisedPanel.Add(label4);
		ComboBox materialBox = new ComboBox(Manager);
		materialBox.Init();
		materialBox.ToolTip.Text = "Only required for templatized races, ie golems/automatons";
		materialBox.Margins = new Margins(2);
		materialBox.ReadOnly = true;
		materialBox.Width = 300;
		materialBox.MaxItems = 11;
		materialBox.Top = label4.Top;
		materialBox.Left = label4.Left + label4.Width + label4.Margins.Right + materialBox.Margins.Left;
		List<string> indexToMaterial = new List<string>();
		Dictionary<string, MaterialProperty> materials = gameDefs.Materials;
		foreach (KeyValuePair<string, MaterialProperty> item2 in materials)
		{
			indexToMaterial.Add(item2.Key);
			MaterialProperty value = item2.Value;
			string groupName = value.Name;
			if (groupName == "" && value.GroupName != null)
			{
				groupName = value.GroupName;
			}
			materialBox.Items.Add(new ListItem(groupName, "MaterialID: " + item2.Key));
		}
		materialBox.ItemIndexChanged += delegate
		{
			if (materialBox.ItemIndex > -1 && materialBox.ItemIndex < indexToMaterial.Count)
			{
				mMaterialID = indexToMaterial[materialBox.ItemIndex];
			}
		};
		raisedPanel.Add(materialBox);
		materialBox.ItemIndex = 0;
		Button button = new Button(Manager);
		button.Init();
		button.Width = 100;
		button.Left = materialBox.Left + materialBox.Width - button.Width;
		button.Top = materialBox.Top + materialBox.Height + materialBox.Margins.Bottom + button.Margins.Top;
		button.Text = "Spawn";
		button.Click += delegate
		{
			AIDirector aIDirector = GnomanEmpire.Instance.World.AIDirector;
			FactionDef factionDef = factionDefs[indexToFactionID[factionBox.ItemIndex]];
			Fortress fortress = GnomanEmpire.Instance.Fortress;
			foreach (KeyValuePair<uint, Faction> faction2 in aIDirector.Factions)
			{
				if (faction2.Value.FactionDef == factionDef)
				{
					SquadDef squadDef = factionDef.Squads[squadBox.ItemIndex];
					if (squadDef.Type == SquadType.Golem)
					{
						List<Item> parts = new List<Item>();
						string[] templateMaterialIDs = new string[1] { mMaterialID };
						RaceClassDef raceClassDef = mRaceClassDef;
						raceClassDef.TemplateMaterialIDs = templateMaterialIDs;
						faction2.Value.SpawnGolem(mPosition, raceClassDef, parts);
					}
					else if (squadDef.Type == SquadType.Automaton)
					{
						aIDirector.CreateAutomaton(mPosition, mMaterialID, mRaceClassDef.Name, faction2.Value);
					}
					else
					{
						faction2.Value.SpawnMember(mPosition, mRaceClassDef);
					}
					return;
				}
			}
			Faction faction = new Faction(factionDef);
			faction.SetFactionRelation(Faction.PlayerFactionID, -1f);
			aIDirector.PlayerFaction.SetFactionRelation(faction.ID, -1f);
			aIDirector.AddFaction(faction);
			faction.SpawnMember(mPosition, mRaceClassDef);
		};
		raisedPanel.Add(button);
		GnomanEmpire.Instance.GuiManager.Add(this);
	}

	private RaceClassDef GetRaceClass(string factionID, int squadIndex, int classIndex)
	{
		Dictionary<string, FactionDef> factionDefs = GnomanEmpire.Instance.GameDefs.FactionDefs;
		FactionDef factionDef = factionDefs[factionID];
		return factionDef.Squads[squadIndex].Classes[classIndex];
	}
}
