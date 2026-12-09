using System;
using System.Diagnostics.CodeAnalysis;

namespace CMS.DataPersistence.SQL;

public readonly struct MigratorField(string id, string name) : IEquatable<MigratorField>
{
	public string Id { get; } = id ?? throw new ArgumentNullException("id");

	public string Name { get; } = name ?? throw new ArgumentNullException("name");

	public override int GetHashCode()
	{
		return HashCode.Combine(Id, Name);
	}

	public override bool Equals([NotNullWhen(true)] object? obj)
	{
		if (obj is MigratorField other)
		{
			return Equals(other);
		}
		return false;
	}

	public bool Equals(MigratorField other)
	{
		if (other.Id == Id)
		{
			return other.Name == Name;
		}
		return false;
	}

	public override string ToString()
	{
		return $"{{Id:{Id}, Name:{Name}}}";
	}

	public static bool operator ==(MigratorField left, MigratorField right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(MigratorField left, MigratorField right)
	{
		return !(left == right);
	}
}
