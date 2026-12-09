using System;
using System.Diagnostics.CodeAnalysis;

namespace CMS.Unit.DataEvent;

public readonly struct EventIdentity(string user, string id) : IEquatable<EventIdentity>
{
	public string User { get; } = user;

	public string Id { get; } = id;

	public override int GetHashCode()
	{
		return HashCode.Combine(User, Id);
	}

	public override string ToString()
	{
		return $"{{User:{User}, Id:{Id}}}";
	}

	public override bool Equals([NotNullWhen(true)] object? obj)
	{
		if (obj is EventIdentity other)
		{
			return Equals(other);
		}
		return false;
	}

	public bool Equals(EventIdentity other)
	{
		if (other.User == User)
		{
			return other.Id == Id;
		}
		return false;
	}

	public static bool operator ==(EventIdentity left, EventIdentity right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EventIdentity left, EventIdentity right)
	{
		return !(left == right);
	}
}
