using System;

namespace Game.Common;

public class GameProperty<T> : IEquatable<GameProperty<T>>
{
	private T mValue;

	public T Value
	{
		get
		{
			return mValue;
		}
		set
		{
			SetValue(value);
		}
	}

	public event EventHandler<GamePropertyEventArgs<T>> Changed;

	public GameProperty(T value)
	{
		mValue = value;
	}

	public bool Equals(T other)
	{
		if (other == null)
		{
			return false;
		}
		if (GetType() != other.GetType())
		{
			return false;
		}
		return Value.Equals(other);
	}

	public bool Equals(GameProperty<T> other)
	{
		if (other == null)
		{
			return false;
		}
		if (GetType() != other.GetType())
		{
			return false;
		}
		return Value.Equals(other);
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		GameProperty<T> other = obj as GameProperty<T>;
		return Equals(other);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public static bool operator ==(GameProperty<T> a, GameProperty<T> b)
	{
		return a.Equals(b);
	}

	public static bool operator !=(GameProperty<T> a, GameProperty<T> b)
	{
		return !(a == b);
	}

	public static implicit operator T(GameProperty<T> property)
	{
		return property.Value;
	}

	private void SetValue(T value)
	{
		bool flag = !value.Equals(Value) && this.Changed != null;
		mValue = value;
		if (flag)
		{
			this.Changed(this, new GamePropertyEventArgs<T>(value));
		}
	}
}
