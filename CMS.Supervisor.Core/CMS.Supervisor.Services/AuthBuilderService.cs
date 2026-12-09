using System.Text.Json;
using CMS.Framework.Authorization;
using CMS.Framework.Authorization.Enums;
using CMS.Framework.Authorization.Utils;
using CMS.Supervisor.Models;

namespace CMS.Supervisor.Services;

public class AuthBuilderService
{
	private readonly IAuthorizationInfoService _authorizationInfoService;

	private string _sn = MachineId.Value();

	public AuthBuilderService(IAuthorizationInfoService authorizationInfoService)
	{
		_authorizationInfoService = authorizationInfoService;
	}

	public void UpdateAuthInfo(SlmAuthStatus slmAuthStatus)
	{
		JsonSerializer.Serialize(new
		{
			serialNumber = _sn,
			manufacturer = _authorizationInfoService.Manufacturer,
			isPermanent = _authorizationInfoService.IsPermanent,
			expiredTime = _authorizationInfoService.OriginalExpiredTime.ToString("yyyy-MM-dd"),
			moduleAuth = 0,
			pointAuth = _authorizationInfoService.TagLimit,
			deviceAuth = _authorizationInfoService.TunnelLimit,
			authStatus = slmAuthStatus.ToString()
		}, new JsonSerializerOptions
		{
			PropertyNameCaseInsensitive = true
		});
	}

	public void AuthSdkCallback(nint handle, int events, nint data, uint len, nint context)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		AuthorizationStatus status = _authorizationInfoService.Status;
		if ((int)status != 1)
		{
			if ((int)status == 2)
			{
				UpdateAuthInfo(SlmAuthStatus.expired);
			}
			else
			{
				UpdateAuthInfo(SlmAuthStatus.not_auth);
			}
		}
		else
		{
			UpdateAuthInfo(SlmAuthStatus.normal);
		}
	}
}
