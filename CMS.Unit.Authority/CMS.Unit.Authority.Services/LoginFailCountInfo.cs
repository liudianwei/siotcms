using System;

namespace CMS.Unit.Authority.Services;

internal class LoginFailCountInfo
{
	public int Count { get; set; }

	public DateTime LastTime { get; set; }
}
