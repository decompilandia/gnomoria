using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace LibNoise.Xna;

public struct Gradient
{
	private List<KeyValuePair<double, Color>> m_data;

	private bool m_inverted;

	private static Gradient _empty;

	private static Gradient _terrain;

	private static Gradient _grayscale;

	public Color this[double position]
	{
		get
		{
			int num = 0;
			for (num = 0; num < m_data.Count && !(position < m_data[num].Key); num++)
			{
			}
			int num2 = (int)MathHelper.Clamp(num - 1, 0f, m_data.Count - 1);
			int num3 = (int)MathHelper.Clamp(num, 0f, m_data.Count - 1);
			if (num2 == num3)
			{
				return m_data[num3].Value;
			}
			double key = m_data[num2].Key;
			double key2 = m_data[num3].Key;
			double num4 = (position - key) / (key2 - key);
			if (m_inverted)
			{
				num4 = 1.0 - num4;
				double num5 = key;
				key = key2;
				key2 = num5;
			}
			return Color.Lerp(m_data[num2].Value, m_data[num3].Value, (float)num4);
		}
		set
		{
			for (int i = 0; i < m_data.Count; i++)
			{
				if (m_data[i].Key == position)
				{
					m_data.RemoveAt(i);
					break;
				}
			}
			m_data.Add(new KeyValuePair<double, Color>(position, value));
			m_data.Sort((KeyValuePair<double, Color> lhs, KeyValuePair<double, Color> rhs) => lhs.Key.CompareTo(rhs.Key));
		}
	}

	public bool IsInverted
	{
		get
		{
			return m_inverted;
		}
		set
		{
			m_inverted = value;
		}
	}

	public static Gradient Empty => _empty;

	public static Gradient Grayscale => _grayscale;

	public static Gradient Terrain => _terrain;

	static Gradient()
	{
		_terrain.m_data = new List<KeyValuePair<double, Color>>();
		_terrain.m_data.Add(new KeyValuePair<double, Color>(-1.0, new Color(0, 0, 128)));
		_terrain.m_data.Add(new KeyValuePair<double, Color>(-0.2, new Color(32, 64, 128)));
		_terrain.m_data.Add(new KeyValuePair<double, Color>(-0.04, new Color(64, 96, 192)));
		_terrain.m_data.Add(new KeyValuePair<double, Color>(-0.02, new Color(192, 192, 128)));
		_terrain.m_data.Add(new KeyValuePair<double, Color>(0.0, new Color(0, 192, 0)));
		_terrain.m_data.Add(new KeyValuePair<double, Color>(0.25, new Color(192, 192, 0)));
		_terrain.m_data.Add(new KeyValuePair<double, Color>(0.5, new Color(160, 96, 64)));
		_terrain.m_data.Add(new KeyValuePair<double, Color>(0.75, new Color(128, 255, 255)));
		_terrain.m_data.Add(new KeyValuePair<double, Color>(1.0, new Color(255, 255, 255)));
		_terrain.m_inverted = false;
		_grayscale.m_data = new List<KeyValuePair<double, Color>>();
		_grayscale.m_data.Add(new KeyValuePair<double, Color>(-1.0, Color.Black));
		_grayscale.m_data.Add(new KeyValuePair<double, Color>(1.0, Color.White));
		_grayscale.m_inverted = false;
		_empty.m_data = new List<KeyValuePair<double, Color>>();
		_empty.m_data.Add(new KeyValuePair<double, Color>(-1.0, Color.Transparent));
		_empty.m_data.Add(new KeyValuePair<double, Color>(1.0, Color.Transparent));
		_empty.m_inverted = false;
	}

	public Gradient(Color color)
	{
		m_data = new List<KeyValuePair<double, Color>>();
		m_data.Add(new KeyValuePair<double, Color>(-1.0, color));
		m_data.Add(new KeyValuePair<double, Color>(1.0, color));
		m_inverted = false;
	}

	public Gradient(Color start, Color end)
	{
		m_data = new List<KeyValuePair<double, Color>>();
		m_data.Add(new KeyValuePair<double, Color>(-1.0, start));
		m_data.Add(new KeyValuePair<double, Color>(1.0, end));
		m_inverted = false;
	}

	public void Clear()
	{
		m_data.Clear();
		m_data.Add(new KeyValuePair<double, Color>(0.0, Color.Transparent));
		m_data.Add(new KeyValuePair<double, Color>(1.0, Color.Transparent));
	}

	public void Invert()
	{
		throw new NotImplementedException();
	}
}
