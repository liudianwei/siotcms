namespace CMS.Unit.RuntimeValue.Abstractions;

public record SessionIdentity(SessionType Type, int? TunnelId = null, int? GroupId = null, long? ViewId = null)
{
	public override string ToString()
	{
		return $"{Type}<{TunnelId}:{GroupId}:{ViewId}>";
	}
}
