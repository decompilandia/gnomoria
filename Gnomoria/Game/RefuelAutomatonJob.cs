using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class RefuelAutomatonJob : Job
{
	private Automaton mAutomaton;

	public Automaton Automaton => mAutomaton;

	public override Vector3 Position => (mAutomaton == null) ? base.Position : mAutomaton.Position;

	public RefuelAutomatonJob(Vector3 position, Automaton automaton)
		: base(JobType.RefuelAutomaton, position, adjacent: true, 1f, null, setInCell: false)
	{
		mAutomaton = automaton;
	}

	public RefuelAutomatonJob(BinaryReader reader)
		: base(reader)
	{
		mAutomaton = GnomanEmpire.Instance.EntityManager.Entity(reader.ReadUInt32()) as Automaton;
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(mPosition);
		if (cell.ProposedJob == this)
		{
			cell.ProposedJob = null;
		}
	}

	public bool ValidAutomaton()
	{
		return mAutomaton != null && mAutomaton.IsValid();
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mAutomaton.ID);
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		foreach (Item claimedComponent in base.ClaimedComponents)
		{
			claimedComponent.Cell().RemoveObject(claimedComponent);
			fortress.RemoveItem(claimedComponent);
			mAutomaton.AddFuel(claimedComponent);
		}
	}
}
