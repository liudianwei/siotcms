using System;
using CMS.Unit.Alarm.Models;

namespace CMS.Plugin.DataEvent.Hubs;

public readonly struct AlarmEventIdentity(AlarmTriggerState state, string variableName) : IEquatable<AlarmEventIdentity>
{
	public readonly AlarmTriggerState State = state;

	public readonly string VariableName = variableName;

	public bool Equals(AlarmEventIdentity other)
	{
		if (other.State == State)
		{
			return other.VariableName == VariableName;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(State, VariableName);
	}

	public override bool Equals(object? obj)
	{
		if (obj is AlarmEventIdentity)
		{
			return Equals((AlarmEventIdentity)obj);
		}
		return false;
	}

	public static bool operator ==(AlarmEventIdentity left, AlarmEventIdentity right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(AlarmEventIdentity left, AlarmEventIdentity right)
	{
		return !(left == right);
	}
}
