using System;
using System.Collections.Generic;

namespace Game.GUI.Controls;

public class SkinList<T> : List<T>
{
	public T this[string index]
	{
		get
		{
			for (int i = 0; i < base.Count; i++)
			{
				SkinBase skinBase = (SkinBase)(object)base[i];
				if (skinBase.Name.ToLower() == index.ToLower())
				{
					return base[i];
				}
			}
			return default(T);
		}
		set
		{
			for (int i = 0; i < base.Count; i++)
			{
				SkinBase skinBase = (SkinBase)(object)base[i];
				if (skinBase.Name.ToLower() == index.ToLower())
				{
					base[i] = value;
				}
			}
		}
	}

	public SkinList()
	{
	}

	public SkinList(SkinList<T> source)
	{
		for (int i = 0; i < source.Count; i++)
		{
			Type[] array = new Type[1] { typeof(T) };
			object[] parameters = new object[1] { source[i] };
			Add((T)array[0].GetConstructor(array).Invoke(parameters));
		}
	}
}
