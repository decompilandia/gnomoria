using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class FarmAnimalJob : Job
{
	public FarmAnimalJob(Vector3 position, Character animal, float difficulty)
		: base(JobType.FarmAnimal, position, adjacent: false, difficulty)
	{
		mAttributeUsed = CharacterAttributeType.Charm;
		mRequiredCharacter = animal;
	}

	public FarmAnimalJob(BinaryReader reader)
		: base(reader)
	{
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
	}

	public override void Cancel()
	{
		base.Cancel();
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		if (cell.HasDesignation())
		{
			cell.ProposedJob = null;
		}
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

	public override void Complete(Character character)
	{
		base.Complete(character);
		if ((character.Position - mRequiredCharacter.Position).LengthSquared() <= 2f)
		{
			mRequiredCharacter.MoveTo(character.Position);
		}
		if (character.Position != mRequiredCharacter.Position)
		{
			return;
		}
		List<Item> farmedItems = new List<Item>();
		mRequiredCharacter.Body.FarmItems(ref farmedItems);
		foreach (Item item in farmedItems)
		{
			item.Position = mRequiredCharacter.Position;
			item.CrafterHistory = mRequiredCharacter.History;
			GnomanEmpire.Instance.Fortress.CreateItem(item);
		}
		character.IncreaseAttribute(CharacterAttributeType.Charm, 0.3f * mDifficulty);
		IncreaseSkills(character);
	}
}
