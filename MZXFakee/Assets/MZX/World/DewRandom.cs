using System;
using System.Threading;
using UnityEngine;

namespace MZXFake.World
{
public class DewRandom
{
	public static DewRandom instance = new DewRandom(GetRandomSeed());

	public uint s0;

	public uint s1;

	public uint s2;

	public uint s3;

	public uint initialSeed;

	private static int s_counter = 0;

	public override string ToString()
	{
		return $"DewRandom({initialSeed}, {s0}, {s1}, {s2}, {s3})";
	}

	public static uint GetRandomSeed()
	{
		return (uint)(++s_counter ^ Environment.TickCount ^ Thread.CurrentThread.ManagedThreadId ^ (int)DateTime.UtcNow.Ticks);
	}

	public DewRandom(uint seed)
	{
		SetSeed(seed);
	}

	public void SetSeed(uint seed)
	{
		initialSeed = seed;
		s0 = SplitMix32(ref seed);
		s1 = SplitMix32(ref seed);
		s2 = SplitMix32(ref seed);
		s3 = SplitMix32(ref seed);
	}

	private static uint SplitMix32(ref uint x)
	{
		uint num = (x += 2654435769u);
		int num2 = (int)(num ^ (num >> 16)) * -2048144789;
		int num3 = (num2 ^ (int)((uint)num2 >> 13)) * -1028477387;
		return (uint)(num3 ^ (int)((uint)num3 >> 16));
	}

	private static uint Rotl(uint x, int k)
	{
		return (x << k) | (x >> 32 - k);
	}

	public uint NextUInt32()
	{
		uint result = Rotl(s1 * 5, 7) * 9;
		uint t = s1 << 9;
		s2 ^= s0;
		s3 ^= s1;
		s1 ^= s2;
		s0 ^= s3;
		s2 ^= t;
		s3 = Rotl(s3, 11);
		return result;
	}

	public float NextFloat()
	{
		return (float)(NextUInt32() >> 8) * 5.9604645E-08f;
	}

	public double NextDouble()
	{
		long num = NextUInt32() >> 5;
		ulong b = NextUInt32() >> 6;
		return ((double)(ulong)num * 67108864.0 + (double)b) / 9007199254740992.0;
	}

	public float NextFloat(float min, float max)
	{
		return min + (max - min) * NextFloat();
	}

	public Vector2 InsideUnitCircle()
	{
		float angle = NextFloat() * MathF.PI * 2f;
		float radius = Mathf.Sqrt(NextFloat());
		return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
	}

	public Vector3 InsideUnitSphere()
	{
		Vector3 p;
		do
		{
			float x = NextFloat(-1f, 1f);
			float y = NextFloat(-1f, 1f);
			float z = NextFloat(-1f, 1f);
			p = new Vector3(x, y, z);
		}
		while (!(p.sqrMagnitude <= 1f));
		return p;
	}

	public Vector3 OnUnitSphere()
	{
		float z = NextFloat(-1f, 1f);
		float theta = NextFloat() * 2f * MathF.PI;
		float num = Mathf.Sqrt(1f - z * z);
		float x = num * Mathf.Cos(theta);
		float y = num * Mathf.Sin(theta);
		return new Vector3(x, y, z);
	}

	public Quaternion Rotation()
	{
		return Quaternion.Euler(NextFloat(0f, 360f), NextFloat(0f, 360f), NextFloat(0f, 360f));
	}

	public Quaternion RotationUniform()
	{
		float u1 = NextFloat();
		float u2 = NextFloat();
		float u3 = NextFloat();
		float sqrt1 = Mathf.Sqrt(1f - u1);
		float sqrt2 = Mathf.Sqrt(u1);
		float f = MathF.PI * 2f * u2;
		float theta2 = MathF.PI * 2f * u3;
		float x = Mathf.Sin(f) * sqrt1;
		float y = Mathf.Cos(f) * sqrt1;
		float z = Mathf.Sin(theta2) * sqrt2;
		float w = Mathf.Cos(theta2) * sqrt2;
		return new Quaternion(x, y, z, w);
	}

	public Color ColorHSV(float hueMin = 0f, float hueMax = 1f, float satMin = 0f, float satMax = 1f, float valMin = 0f, float valMax = 1f, float alphaMin = 1f, float alphaMax = 1f)
	{
		float h = NextFloat(hueMin, hueMax);
		float s = NextFloat(satMin, satMax);
		float v = NextFloat(valMin, valMax);
		float a = NextFloat(alphaMin, alphaMax);
		return Color.HSVToRGB(h, s, v, hdr: true) * new Color(1f, 1f, 1f, a);
	}

	public float Range(float min, float max)
	{
		return NextFloat(min, max);
	}

	public int Range(int minInclusive, int maxExclusive)
	{
		if (minInclusive >= maxExclusive)
		{
			return minInclusive;
		}
		uint range = (uint)(maxExclusive - minInclusive);
		if (range <= int.MaxValue)
		{
			uint limit = uint.MaxValue - uint.MaxValue % range;
			uint rand;
			do
			{
				rand = NextUInt32();
			}
			while (rand >= limit);
			return (int)(minInclusive + rand % range);
		}
		ulong fullRange = range;
		ulong scaled = (((ulong)NextUInt32() << 32) | NextUInt32()) * fullRange >> 32;
		return minInclusive + (int)scaled;
	}

	public float Value()
	{
		return Range(0f, 1f);
	}
}

}
