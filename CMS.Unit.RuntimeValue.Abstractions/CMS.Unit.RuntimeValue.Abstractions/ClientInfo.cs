using System;

namespace CMS.Unit.RuntimeValue.Abstractions;

public class ClientInfo
{
	public string Id { get; }

	public string Type { get; }

	public string? IP { get; internal set; }

	public string? LoginUser { get; internal set; }

	public string? LoginUserName { get; internal set; }

	public string? LoginUserRole { get; internal set; }

	public string? LoginUserPhoneNumber { get; internal set; }

	public string? LoginUserEmail { get; internal set; }

	public string? LoginUserCardNumber { get; internal set; }

	public DateTime? LastLoginTime { get; internal set; }

	public ClientInfo(string id, string type)
	{
		Id = id;
		Type = type;
	}
}
