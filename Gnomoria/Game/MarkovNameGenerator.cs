using System;
using System.Collections.Generic;

namespace Game;

public class MarkovNameGenerator
{
	private const char ENDTOKEN = ';';

	private Dictionary<string, List<char>> mChains;

	private List<string> mStartingSets;

	private List<string> _samples = new List<string>();

	private Random mRand;

	private int mOrder;

	private int mMinLength;

	private int mMaxLength;

	public MarkovNameGenerator(List<string> sampleNames, int order, int minLength, int maxLength)
	{
		mChains = new Dictionary<string, List<char>>();
		mStartingSets = new List<string>();
		mRand = new Random(GnomanEmpire.Instance.Rand.Next());
		mOrder = order;
		mMinLength = minLength;
		mMaxLength = maxLength;
		BuildChains(sampleNames);
	}

	public void AddNames(List<string> names)
	{
		BuildChains(names);
	}

	private void BuildChains(List<string> sampleNames)
	{
		foreach (string sampleName in sampleNames)
		{
			if (sampleName.Length >= mMinLength && sampleName.Length >= mOrder)
			{
				string item = sampleName.Substring(0, mOrder);
				mStartingSets.Add(item);
				for (int i = 0; i < sampleName.Length - mOrder; i++)
				{
					string key = sampleName.Substring(i, mOrder);
					AddLetter(key, sampleName[i + mOrder]);
				}
				AddLetter(sampleName.Substring(sampleName.Length - mOrder, mOrder), ';');
			}
		}
	}

	private void AddLetter(string key, char letter)
	{
		if (mChains.TryGetValue(key, out var value))
		{
			value.Add(letter);
			return;
		}
		value = new List<char>();
		value.Add(letter);
		mChains[key] = value;
	}

	public string Name()
	{
		string text = "";
		while (text.Length < mMinLength)
		{
			text = GetRandomStart();
			int num = 50;
			while (text.Length < num)
			{
				string token = text.Substring(text.Length - mOrder, mOrder);
				char letter = GetLetter(token, text.Length >= mMaxLength);
				if (letter == ';')
				{
					break;
				}
				text += letter;
			}
		}
		text = text.Substring(0, 1).ToUpper() + text.Substring(1);
		string[] array = text.Split(' ');
		string text2 = "";
		for (int i = 0; i < array.Length; i++)
		{
			if (!(array[i] == ""))
			{
				if (array[i].Length == 1)
				{
					array[i] = array[i].ToUpper();
				}
				else
				{
					array[i] = array[i].Substring(0, 1) + array[i].Substring(1).ToLower();
				}
				if (text2 != "")
				{
					text2 += " ";
				}
				text2 += array[i];
			}
		}
		if (text2.Length > 0)
		{
			text = text2;
		}
		return text;
	}

	private string GetRandomStart()
	{
		if (mStartingSets.Count == 0)
		{
			return "";
		}
		return mStartingSets[mRand.Next(mStartingSets.Count)];
	}

	private char GetLetter(string token, bool tryToEnd)
	{
		if (mChains.TryGetValue(token, out var value))
		{
			if (tryToEnd && value.Contains(';'))
			{
				return ';';
			}
			return value[mRand.Next(value.Count)];
		}
		return ';';
	}
}
