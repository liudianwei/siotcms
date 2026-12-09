using System;
using System.IO;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Ao.Lang.Runtime;
using CMS.Framework.Authorization.Enums;
using CMS.Framework.Authorization.Models.DTOs;
using CMS.Framework.Authorization.Utils;
using CMS.Supervisor.Api.Models;
using CMS.Supervisor.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;
using Net.Codecrete.QrCodeGenerator;

namespace CMS.Supervisor.Api;

public static class AuthApi
{
	public static IEndpointRouteBuilder MapAuthApi(this IEndpointRouteBuilder app)
	{
		RouteGroupBuilder endpoints = app.MapGroup("/auth").WithTags("Auth").RequireAuthorization();
		endpoints.MapGet("/info", new Func<Ok<AuthInfoDto>>(GetAuthInfo));
		endpoints.MapGet("/info/qrcode", new Func<PhysicalFileHttpResult>(GetAuthQrCode));
		endpoints.MapGet("/slm", new Func<Task<Ok<SlmInfoDto>>>(GetSlmInfo));
		endpoints.MapPost("/license/key", new Func<string, Task<Results<Ok<string>, BadRequest<ErrorResponse>>>>(ActivateLicenseKey));
		endpoints.MapPost("/license/hardware", new Func<Results<Ok<string>, BadRequest<ErrorResponse>>>(ActivateLicenseHardware));
		endpoints.MapPost("/license/file", new Func<IFormFile, Results<Ok<string>, BadRequest<ErrorResponse>>>(ActivateLicenseFile)).DisableAntiforgery();
		endpoints.MapPost("/update/online", new Func<Task<Results<Ok<string>, BadRequest<ErrorResponse>>>>(UpdateLicense));
		endpoints.MapPost("/update/file", new Func<IFormFile, Results<Ok<string>, BadRequest<ErrorResponse>>>(UpdateLicenseFile)).DisableAntiforgery();
		endpoints.MapDelete("/license", new Func<Task<Results<Ok<string>, BadRequest<ErrorResponse>>>>(DeleteLicense));
		return app;
	}

	/// <summary>
	/// 获取授权信息
	/// </summary>
	/// <returns></returns>
	public static Ok<AuthInfoDto> GetAuthInfo()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Invalid comparison between Unknown and I4
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Invalid comparison between Unknown and I4
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		AuthInfoDto authInfoDto = new AuthInfoDto();
		if (ApiService.AuthInfoService != null)
		{
			authInfoDto.Sn = MachineId.Value();
			authInfoDto.Status = GetAuthStatusText(ApiService.AuthInfoService.Status);
			authInfoDto.LicenseType = (AuthorizationType)(((int)ApiService.AuthInfoService.Status != 0) ? ((int)ApiService.AuthInfoService.Type) : 0);
			authInfoDto.LicenseId = ApiService.AuthInfoService.SerialNumber;
			authInfoDto.ExpireDate = GetAuthExpireTimeText(ApiService.AuthInfoService.Status, ApiService.AuthInfoService.IsPermanent, ApiService.AuthInfoService.OriginalExpiredTime);
			if ((int)ApiService.AuthInfoService.Status == 4)
			{
				authInfoDto.StatusTips = LanguageManager.Instance.Root["IneffectiveType:PendingUpdated", Array.Empty<object>()];
			}
			if ((int)ApiService.AuthInfoService.Status == 3)
			{
				authInfoDto.StatusTips = GetFailReasonText(ApiService.AuthInfoService.IneffectiveType);
			}
		}
		return TypedResults.Ok(authInfoDto);
	}

	private static string GetFailReasonText(IneffectiveType status)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected I4, but got Unknown
		return ((int)status - 1) switch
		{
			0 => LanguageManager.Instance.Root["IneffectiveType:DongleFailure", Array.Empty<object>()], 
			1 => LanguageManager.Instance.Root["IneffectiveType:SnMismatch", Array.Empty<object>()], 
			2 => LanguageManager.Instance.Root["IneffectiveType:OsLimited", Array.Empty<object>()], 
			_ => string.Empty, 
		};
	}

	private static string GetAuthStatusText(AuthorizationStatus authStatus)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected I4, but got Unknown
		return (int)authStatus switch
		{
			0 => LanguageManager.Instance.Root["Auth:AuthStatus:Inactivated", Array.Empty<object>()], 
			1 => LanguageManager.Instance.Root["Auth:AuthStatus:Activated", Array.Empty<object>()], 
			3 => LanguageManager.Instance.Root["Auth:AuthStatus:Ineffective", Array.Empty<object>()], 
			2 => LanguageManager.Instance.Root["Auth:AuthStatus:Expired", Array.Empty<object>()], 
			4 => LanguageManager.Instance.Root["Auth:AuthStatus:PendingUpdated", Array.Empty<object>()], 
			_ => string.Empty, 
		};
	}

	private static string GetAuthExpireTimeText(AuthorizationStatus authStatus, bool isPermanent, DateTime authExpireTime)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)authStatus != 1)
		{
			if ((int)authStatus == 2)
			{
				return authExpireTime.ToString("yyyy-MM-dd");
			}
			return string.Empty;
		}
		if (isPermanent)
		{
			return LanguageManager.Instance.Root["Auth:AuthStatus:Perpetual", Array.Empty<object>()];
		}
		return authExpireTime.ToString("yyyy-MM-dd");
	}

	/// <summary>
	/// 获取授权二维码
	/// </summary>
	/// <returns></returns>
	public static PhysicalFileHttpResult GetAuthQrCode()
	{
		string contents = QrCode.EncodeText(JsonSerializer.Serialize(new
		{
			codeType = "data_collect",
			edgeType = "CMS2",
			serialNumber = MachineId.Value()
		}), QrCode.Ecc.Medium).ToSvgString(4);
		File.WriteAllText(Path.Combine(AppConsts.DataFolderPath, "qrcode.svg"), contents, Encoding.UTF8);
		return TypedResults.PhysicalFile(Path.Combine(AppConsts.DataFolderPath, "qrcode.svg"), "image/svg+xml");
	}

	/// <summary>
	/// 获取SLM对接信息
	/// </summary>
	/// <returns></returns>
	public static async Task<Ok<SlmInfoDto>> GetSlmInfo()
	{
		SlmInfoDto info = new SlmInfoDto();
		if (ApiService.AppData == null)
		{
			return TypedResults.Ok(info);
		}
		ServerStartOptions options = AppDataRepositoryExtensions.GetServerStartOptions(ApiService.AppData);
		if (string.IsNullOrWhiteSpace(options.CloudIotDevice.CloudDeviceId) && ApiService.AuthService != null)
		{
			(bool, string, DataCollectInfoData) value = await ApiService.AuthService.GetDataCollectInfoAsync();
			if (value.Item1 && value.Item3 != null)
			{
				options.CloudIotDevice = new CloudIotDevice
				{
					ServerName = value.Item3.IotdaHost,
					Port = value.Item3.IotdaPort,
					CloudDeviceId = value.Item3.IotDeviceId,
					OriginalSecret = value.Item3.OriSecKey
				};
				AppDataRepositoryExtensions.SaveServerStartOptions(ApiService.AppData, options);
			}
			else
			{
				File.WriteAllText(Path.Combine(AppConsts.DataFolderPath, "slm.txt"), JsonSerializer.Serialize(value));
			}
		}
		info.AccessId = options.CloudIotDevice.CloudDeviceId;
		info.SecretKey = options.CloudIotDevice.OriginalSecret;
		return TypedResults.Ok(info);
	}

	/// <summary>
	/// 密钥授权
	/// </summary>
	/// <param name="licenseKey">授权密钥</param>
	/// <returns></returns>
	public static async Task<Results<Ok<string>, BadRequest<ErrorResponse>>> ActivateLicenseKey(string licenseKey)
	{
		if (ApiService.AuthService != null)
		{
			(bool, string) tuple = await ApiService.AuthService.AuthorizeBySecretKeyAsync(licenseKey);
			return tuple.Item1 ? ((Results<Ok<string>, BadRequest<ErrorResponse>>)TypedResults.Ok(tuple.Item2)) : ((Results<Ok<string>, BadRequest<ErrorResponse>>)TypedResults.BadRequest(ErrorResponse.BadRequest(tuple.Item2)));
		}
		return TypedResults.Ok("");
	}

	/// <summary>
	/// 在线更新授权
	/// </summary>
	/// <returns></returns>
	public static async Task<Results<Ok<string>, BadRequest<ErrorResponse>>> UpdateLicense()
	{
		if (ApiService.AuthService != null && ApiService.AuthInfoService != null)
		{
			(bool, string) tuple;
			if ((int)ApiService.AuthInfoService.Type == 1)
			{
				tuple = await ApiService.AuthService.UpdateAuthorizeBySecretKeyAsync();
			}
			else
			{
				if ((int)ApiService.AuthInfoService.Type != 2)
				{
					return TypedResults.BadRequest(ErrorResponse.BadRequest("未支持"));
				}
				tuple = await ApiService.AuthService.UpdateAuthorizeByDongleAsync();
			}
			return tuple.Item1 ? ((Results<Ok<string>, BadRequest<ErrorResponse>>)TypedResults.Ok(tuple.Item2)) : ((Results<Ok<string>, BadRequest<ErrorResponse>>)TypedResults.BadRequest(ErrorResponse.BadRequest(tuple.Item2)));
		}
		return TypedResults.Ok("");
	}

	/// <summary>
	/// 硬件授权
	/// </summary>
	/// <returns></returns>
	public static Results<Ok<string>, BadRequest<ErrorResponse>> ActivateLicenseHardware()
	{
		if (ApiService.AuthService != null)
		{
			(bool, string) tuple = ApiService.AuthService.AuthorizeByDongle();
			if (!tuple.Item1)
			{
				return TypedResults.BadRequest(ErrorResponse.BadRequest(tuple.Item2));
			}
			return TypedResults.Ok(tuple.Item2);
		}
		return TypedResults.Ok("");
	}

	/// <summary>
	/// 文件授权
	/// </summary>
	/// <param name="licenseFile">授权文件</param>
	/// <returns></returns>
	public static Results<Ok<string>, BadRequest<ErrorResponse>> ActivateLicenseFile(IFormFile licenseFile)
	{
		if (Path.GetExtension(licenseFile.FileName) != ".lic")
		{
			return TypedResults.BadRequest(new ErrorResponse
			{
				Code = HttpStatusCode.BadRequest,
				Msg = "文件类型无效"
			});
		}
		string text = Path.Combine(AppContext.BaseDirectory, "temps");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		string text2 = Path.Combine(text, licenseFile.FileName);
		if (File.Exists(text2))
		{
			File.Delete(text2);
		}
		using (FileStream fileStream = File.OpenWrite(text2))
		{
			licenseFile.CopyTo(fileStream);
			fileStream.Close();
		}
		if (ApiService.AuthService != null)
		{
			(bool, string) tuple = ApiService.AuthService.AuthorizeByFileLicense(text2);
			if (!tuple.Item1)
			{
				return TypedResults.BadRequest(ErrorResponse.BadRequest(tuple.Item2));
			}
			return TypedResults.Ok(tuple.Item2);
		}
		return TypedResults.Ok("");
	}

	/// <summary>
	/// 文件更新授权
	/// </summary>
	/// <param name="licenseFile">授权文件</param>
	/// <returns></returns>
	public static Results<Ok<string>, BadRequest<ErrorResponse>> UpdateLicenseFile(IFormFile licenseFile)
	{
		if (Path.GetExtension(licenseFile.FileName) != ".lic")
		{
			return TypedResults.BadRequest(new ErrorResponse
			{
				Code = HttpStatusCode.BadRequest,
				Msg = "文件类型无效"
			});
		}
		string text = Path.Combine(AppContext.BaseDirectory, "temps");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		string text2 = Path.Combine(text, licenseFile.FileName);
		if (File.Exists(text2))
		{
			File.Delete(text2);
		}
		using (FileStream fileStream = File.OpenWrite(text2))
		{
			licenseFile.CopyTo(fileStream);
			fileStream.Close();
		}
		if (ApiService.AuthService != null)
		{
			(bool, string) tuple = ApiService.AuthService.UpdateAuthorizeByFileLicense(text2);
			if (!tuple.Item1)
			{
				return TypedResults.BadRequest(ErrorResponse.BadRequest(tuple.Item2));
			}
			return TypedResults.Ok(tuple.Item2);
		}
		return TypedResults.Ok("");
	}

	/// <summary>
	/// 解除授权
	/// </summary>
	/// <returns></returns>
	public static async Task<Results<Ok<string>, BadRequest<ErrorResponse>>> DeleteLicense()
	{
		if (ApiService.AuthService != null)
		{
			(bool, string) tuple = await ApiService.AuthService.ReleaseAsync();
			return tuple.Item1 ? ((Results<Ok<string>, BadRequest<ErrorResponse>>)TypedResults.Ok(tuple.Item2)) : ((Results<Ok<string>, BadRequest<ErrorResponse>>)TypedResults.BadRequest(ErrorResponse.BadRequest(tuple.Item2)));
		}
		return TypedResults.Ok("");
	}
}
