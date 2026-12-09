using System;

namespace SYC.Tool.Quartz;

public class QuartzJobIdentity
{
	public string Identity { get; }

	public string Group { get; }

	public QuartzJobIdentity(string identity)
		: this(identity, "DEFAULT")
	{
	}

	public QuartzJobIdentity(string identity, string group)
	{
		Identity = identity ?? throw new ArgumentNullException("identity");
		Group = group ?? throw new ArgumentNullException("group");
	}

	public override string ToString()
	{
		return "{Identity: " + Identity + ", Group: " + Group + "}";
	}
}
