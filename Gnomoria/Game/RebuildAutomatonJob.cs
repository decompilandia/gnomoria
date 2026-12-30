using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class RebuildAutomatonJob : CraftItemJob
{
	private AutomatonCore mAutomatonCore;

	public RebuildAutomatonJob(Vector3 position, Vector3 componentPosition, AutomatonCore core, float difficulty, string skillID, int requiredSkill, CraftItemJobData data)
		: base(position, componentPosition, difficulty, skillID, requiredSkill, data)
	{
		mAutomatonCore = core;
		mType = JobType.RebuildAutomaton;
	}

	public RebuildAutomatonJob(BinaryReader reader)
		: base(reader)
	{
		mAutomatonCore = GnomanEmpire.Instance.EntityManager.Entity(reader.ReadUInt32()) as AutomatonCore;
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mAutomatonCore.ID);
	}

	protected override void ClaimAllComponents()
	{
		base.ClaimAllComponents();
		mAutomatonCore.Claim(base.ClaimedBy);
		AutomatonSettings automatonSettings = GnomanEmpire.Instance.GameDefs.AutomatonSettings;
		GolemSettings golemSettings = GnomanEmpire.Instance.GameDefs.GolemSettings;
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(mPosition);
		if (!(cell.EmbeddedWall is Workshop workshop))
		{
			return;
		}
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(workshop.WorkshopID);
		CraftableItem[] craftableItems = workshopDef.CraftableItems;
		foreach (CraftableItem craftableItem in craftableItems)
		{
			if (!(craftableItem.ItemID == automatonSettings.AutomatonItemID))
			{
				continue;
			}
			uint num = 0u;
			ItemComponent[] components = craftableItem.Components;
			foreach (ItemComponent itemComponent in components)
			{
				if (itemComponent.ItemID == golemSettings.CoreItemID)
				{
					mClaimedComponents.Insert((int)num, mAutomatonCore);
					break;
				}
				num += itemComponent.Quantity;
			}
			break;
		}
	}
}
