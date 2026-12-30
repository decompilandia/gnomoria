using System;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class ProspectJob : Job
{
	protected Vector3 mComponentPosition;

	public override Vector3 ComponentPosition => mComponentPosition;

	public ProspectJob(Vector3 position, Vector3 componentPosition, float difficulty, string skillID, int requiredSkill, CraftItemJobData data)
		: base(JobType.Prospect, position, adjacent: false, difficulty, data)
	{
		mSkillUsed = skillID;
		mRequiredSkillLevel = requiredSkill;
		mComponentPosition = componentPosition;
		mAttributeUsed = data.CraftableItem.AttributeUsed[0];
	}

	public ProspectJob(BinaryReader reader)
		: base(reader)
	{
		mData = new CraftItemJobData(reader);
		mComponentPosition = new Vector3(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		mData.Serialize(writer);
		writer.Write((int)mComponentPosition.X);
		writer.Write((int)mComponentPosition.Y);
		writer.Write((int)mComponentPosition.Z);
	}

	public override bool Progress(Character character, float dt)
	{
		CraftItemJobData data = GetData();
		if (data == null)
		{
			return false;
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Workshop workshop = entityManager.Entity(data.WorkshopID) as Workshop;
		return base.Progress(character, dt * workshop.Efficiency());
	}

	public override bool IsSuspended()
	{
		CraftItemJobData data = GetData();
		if (data == null)
		{
			return false;
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		return !(entityManager.Entity(data.WorkshopID) is Workshop workshop) || workshop.IsCluttered() || base.IsSuspended();
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		CraftItemJobData data = GetData();
		if (data == null)
		{
			Console.WriteLine("CraftItemJobData is missing it's JobData");
			return;
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(ComponentPosition);
		string materialID = "";
		if (!AreComponentsGathered())
		{
			return;
		}
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		foreach (Item claimedComponent in base.ClaimedComponents)
		{
			materialID = claimedComponent.MaterialID;
			cell.RemoveObject(claimedComponent);
			claimedComponent.Destroy();
		}
		Prospector prospector = entityManager.Entity(data.WorkshopID) as Prospector;
		string prospectedID = "ITEMID_NONE";
		string prospectedMaterial = "MATERIALID_NONE";
		Prospect(materialID, out prospectedID, out prospectedMaterial, character.SkillLevel(mSkillUsed));
		if (prospectedID != "ITEMID_NONE")
		{
			fortress.CreateItem(new Item(prospector.NewItemPos(), prospectedID, prospectedMaterial));
		}
		CharacterAttributeType[] attributeUsed = data.CraftableItem.AttributeUsed;
		foreach (CharacterAttributeType attribute in attributeUsed)
		{
			character.IncreaseAttribute(attribute, 0.9f * mDifficulty);
		}
		character.IncreaseSkill(mSkillUsed, 0.9f * mDifficulty);
		prospector.JobComplete(this);
	}

	private void Prospect(string materialID, out string prospectedID, out string prospectedMaterial, int skill)
	{
		prospectedID = "ITEMID_NONE";
		prospectedMaterial = "MATERIALID_NONE";
		ProspectForSilica(skill);
		double num = GnomanEmpire.Instance.Rand.NextDouble();
		float amount = Math.Min((float)skill / 100f, 1f);
		float num2 = 0.5f + MathHelper.Lerp(0f, 1f, amount) * 0.4f;
		if (!(num < (double)num2))
		{
			GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
			prospectedID = gameDefs.ProspectorSettings.MetalSliverItemID;
			MaterialProperty materialProperty = gameDefs.MaterialDef(materialID);
			Prospector.Prospect(materialProperty.Type, out prospectedMaterial);
		}
	}

	private void ProspectForSilica(int skill)
	{
		if (Prospector.ProspectForSilica(skill))
		{
			CraftItemJobData data = GetData();
			Prospector prospector = GnomanEmpire.Instance.EntityManager.Entity(data.WorkshopID) as Prospector;
			ProspectorSettings prospectorSettings = GnomanEmpire.Instance.GameDefs.ProspectorSettings;
			Fortress fortress = GnomanEmpire.Instance.Fortress;
			fortress.CreateItem(new Item(prospector.NewItemPos(), prospectorSettings.SilicaItemID, prospectorSettings.SilicaMaterialID));
		}
	}

	private CraftItemJobData GetData()
	{
		return base.Data as CraftItemJobData;
	}
}
