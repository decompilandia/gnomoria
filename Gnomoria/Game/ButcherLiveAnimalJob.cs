using System;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class ButcherLiveAnimalJob : Job
{
	public ButcherLiveAnimalJob(Vector3 position, Character animal, float difficulty, ButcherJobData data)
		: base(JobType.ButcherLiveAnimal, position, adjacent: false, difficulty, data)
	{
		mAttributeUsed = CharacterAttributeType.Fitness;
		mRequiredCharacter = animal;
	}

	public ButcherLiveAnimalJob(BinaryReader reader)
		: base(reader)
	{
		mData = new ButcherJobData(reader);
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		mData.Serialize(writer);
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
	}

	public override void Claim(Character character)
	{
		base.Claim(character);
		if (mRequiredCharacter != null)
		{
			mRequiredCharacter.Claim(character);
			return;
		}
		RemoveJob();
		mClaimedBy = null;
	}

	public override void Cancel()
	{
		base.Cancel();
		ButcherJobData data = GetData();
		if (data != null)
		{
			ButcherShop butcherShop = GnomanEmpire.Instance.EntityManager.Entity(data.WorkshopID) as ButcherShop;
			butcherShop.CancelingButcherLiveAnimalJob(this);
		}
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		ButcherJobData data = GetData();
		if (data == null)
		{
			Console.WriteLine("CraftItemJobData is missing it's JobData");
			return;
		}
		mRequiredCharacter.LeavePasture();
		BodyPartItem bodyPart = mRequiredCharacter.Killed();
		character.IncreaseAttribute(CharacterAttributeType.Fitness, 0.3f * mDifficulty);
		IncreaseSkills(character);
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		ButcherShop butcherShop = entityManager.Entity(data.WorkshopID) as ButcherShop;
		butcherShop.JobComplete(this, bodyPart);
	}

	private ButcherJobData GetData()
	{
		return base.Data as ButcherJobData;
	}
}
