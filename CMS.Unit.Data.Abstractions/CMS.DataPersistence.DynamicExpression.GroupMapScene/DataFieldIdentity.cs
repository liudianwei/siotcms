using System;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public readonly struct DataFieldIdentity(string key, int? method, int? mergeType) : IEquatable<DataFieldIdentity>
{
	public readonly string Key = key;

	public readonly int? Method = method;

	public readonly int? MergeType = mergeType;

	public override bool Equals(object obj)
	{
		if (obj is DataFieldIdentity other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Key, Method, MergeType);
	}

	public bool Equals(DataFieldIdentity other)
	{
		if (other.Key == Key && other.Method == Method)
		{
			return other.MergeType == MergeType;
		}
		return false;
	}

	public static bool operator ==(DataFieldIdentity a, DataFieldIdentity b)
	{
		return a.Equals(b);
	}

	public static bool operator !=(DataFieldIdentity a, DataFieldIdentity b)
	{
		return !a.Equals(b);
	}

	public override string ToString()
	{
		return $"{{Key:{Key}, Method:{Method}, MergeType:{MergeType}}}";
	}
}
