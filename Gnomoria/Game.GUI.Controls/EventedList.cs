using System;
using System.Collections.Generic;

namespace Game.GUI.Controls;

public class EventedList<T> : List<T>
{
	public event EventHandler ItemAdded;

	public event EventHandler ItemRemoved;

	public EventedList()
	{
	}

	public EventedList(int capacity)
		: base(capacity)
	{
	}

	public EventedList(IEnumerable<T> collection)
		: base(collection)
	{
	}

	public new void Add(T item)
	{
		int count = base.Count;
		base.Add(item);
		if (this.ItemAdded != null && count != base.Count)
		{
			this.ItemAdded(this, new EventArgs());
		}
	}

	public new void Remove(T obj)
	{
		int count = base.Count;
		base.Remove(obj);
		if (this.ItemRemoved != null && count != base.Count)
		{
			this.ItemRemoved(this, new EventArgs());
		}
	}

	public new void Clear()
	{
		int count = base.Count;
		base.Clear();
		if (this.ItemRemoved != null && count != base.Count)
		{
			this.ItemRemoved(this, new EventArgs());
		}
	}

	public new void AddRange(IEnumerable<T> collection)
	{
		int count = base.Count;
		base.AddRange(collection);
		if (this.ItemAdded != null && count != base.Count)
		{
			this.ItemAdded(this, new EventArgs());
		}
	}

	public new void Insert(int index, T item)
	{
		int count = base.Count;
		base.Insert(index, item);
		if (this.ItemAdded != null && count != base.Count)
		{
			this.ItemAdded(this, new EventArgs());
		}
	}

	public new void InsertRange(int index, IEnumerable<T> collection)
	{
		int count = base.Count;
		base.InsertRange(index, collection);
		if (this.ItemAdded != null && count != base.Count)
		{
			this.ItemAdded(this, new EventArgs());
		}
	}

	public new int RemoveAll(Predicate<T> match)
	{
		int count = base.Count;
		int result = base.RemoveAll(match);
		if (this.ItemRemoved != null && count != base.Count)
		{
			this.ItemRemoved(this, new EventArgs());
		}
		return result;
	}

	public new void RemoveAt(int index)
	{
		int count = base.Count;
		base.RemoveAt(index);
		if (this.ItemRemoved != null && count != base.Count)
		{
			this.ItemRemoved(this, new EventArgs());
		}
	}

	public new void RemoveRange(int index, int count)
	{
		int count2 = base.Count;
		base.RemoveRange(index, count);
		if (this.ItemRemoved != null && count2 != base.Count)
		{
			this.ItemRemoved(this, new EventArgs());
		}
	}
}
