using System.Collections;
using System.Collections.Generic;

namespace Game.BehaviorTree;

public abstract class CompositeNode<T> : Node<T>, IEnumerable where T : Character
{
	protected List<Node<T>> mChildren;

	public CompositeNode()
	{
		mChildren = new List<Node<T>>();
	}

	public void AddNode(Node<T> child)
	{
		mChildren.Add(child);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		foreach (Node<T> mChild in mChildren)
		{
			yield return mChild;
		}
	}
}
