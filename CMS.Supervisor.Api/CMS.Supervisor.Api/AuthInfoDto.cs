using System;
using System.Runtime.CompilerServices;
using CMS.Framework.Authorization.Enums;

namespace CMS.Supervisor.Api;

public class AuthInfoDto
{
	public string Sn { get; set; } = Guid.NewGuid().ToString();

	public string LicenseId { get; set; } = Guid.NewGuid().ToString();

	public AuthorizationType LicenseType
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public string Status { get; set; } = string.Empty;

	public string StatusTips { get; set; } = string.Empty;

	public string ExpireDate { get; set; } = string.Empty;
}
