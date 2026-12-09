using System;
using System.Diagnostics.CodeAnalysis;

namespace CMS.DataPersistence.SQL.Sqlkata;

internal readonly struct DynamicRowKey(object?[] keys) : IEquatable<DynamicRowKey>
{
	public readonly object?[] Keys = keys ?? throw new ArgumentNullException("keys");

	public override int GetHashCode()
	{
		HashCode hashCode = default;
		for (int i = 0; i < Keys.Length; i++)
		{
			hashCode.Add(Keys[i]);
		}
		return hashCode.ToHashCode();
	}

	public override bool Equals([NotNullWhen(true)] object? obj)
	{
		if (obj is DynamicRowKey other)
		{
			return Equals(other);
		}
		return false;
	}

	public bool Equals(DynamicRowKey other)
	{
		return other.Keys.AsSpan().SequenceEqual(Keys, null);
	}
}
