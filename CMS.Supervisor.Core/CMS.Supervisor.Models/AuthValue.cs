namespace CMS.Supervisor.Models;

public class AuthValue
{
	public static readonly AuthValue None = new AuthValue
	{
		Module = 0uL,
		VarLimit = 500uL,
		DeviceLimit = 12uL
	};

	public static readonly AuthValue Zero = new AuthValue
	{
		Module = 0uL,
		DeviceLimit = 0uL,
		VarLimit = 0uL
	};

	public ulong Module { get; init; }

	public ulong? VarLimit { get; init; }

	public ulong? DeviceLimit { get; init; }
}
