using System;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Ao.Lang.Runtime;
using CMS.Framework.Authorization.Enums;
using CMS.Framework.Authorization.Models;
using CMS.Framework.Authorization.Models.DTOs;
using CMS.Framework.Authorization.Utils;
using SYC.SuperDog;

namespace CMS.Framework.Authorization.Implementations;

public sealed class AuthorizationService : IAuthorizationService
{
	private readonly IAuthorizationInfoService _authorizationInfoService;

	private readonly SlmGrantService _slmGrantService;

	private readonly LanguageManager _languageManager;

	public AuthorizationService(IAuthorizationInfoService authorizationInfoService, SlmGrantService slmGrantService, LanguageManager languageManager)
	{
		_authorizationInfoService = authorizationInfoService;
		_slmGrantService = slmGrantService;
		_languageManager = languageManager;
	}

	public async Task<(bool, string?, DataCollectInfoData?)> GetDataCollectInfoAsync()
	{
		string serialNumber = MachineId.Value();
		try
		{
			SlmResponseDTO<DataCollectInfoData> slmResponseDTO = await _slmGrantService.GetForDataCollectInfoAsync(serialNumber);
			if (slmResponseDTO.Code != 0)
			{
				return (true, $"{slmResponseDTO.Code}, {slmResponseDTO.Msg ?? slmResponseDTO.ErrorMsg}", null);
			}
			return (true, slmResponseDTO.Msg, slmResponseDTO.Data);
		}
		catch (Exception ex)
		{
			return (false, ex.Message, null);
		}
	}

	public async Task<(bool, string?)> AuthorizeBySecretKeyAsync(string secretKey)
	{
		bool isPost = false;
		string sn = MachineId.Value();
		try
		{
			if (_authorizationInfoService.Status != AuthorizationStatus.Inactive)
			{
				return (false, _languageManager.Root["CmsV2Authorization:AuthRepeat", Array.Empty<object>()]);
			}
			if (!(await _slmGrantService.TestNetworkAsync()))
			{
				return (false, _languageManager.Root["CmsV2Authorization:NoConnectionForSecretKeyAuth", Array.Empty<object>()]);
			}
			isPost = true;
			SlmCheckResponseDTO<SecretKeyLicenseData, SecretKeyLicenseDataChecklist> slmCheckResponseDTO = await _slmGrantService.PostForSecretKeyLicenseAsync(secretKey, sn, isUpdate: false);
			(AuthorizeResult, string) tuple = slmCheckResponseDTO.Check(new SecretKeyLicenseDataChecklist(secretKey, sn));
			if (tuple.Item1 == AuthorizeResult.Success)
			{
				(bool, string?) authResult = Authorize(slmCheckResponseDTO.Data?.LicenseCode ?? string.Empty, AuthorizationType.SecretKey, secretKey);
				(AuthorizeResult, string) tuple2 = (await _slmGrantService.PostGrantResultAsync(slmCheckResponseDTO.Data?.BizId, (!authResult.Item1) ? 1 : 0, authResult.Item2 ?? string.Empty, sn)).Check();
				if (!authResult.Item1)
				{
					return authResult;
				}
				if (tuple2.Item1 != AuthorizeResult.Success)
				{
					return (false, tuple2.Item2);
				}
				return authResult;
			}
			return (false, GetAuthrizeResultMsg(tuple.Item1, tuple.Item2 ?? string.Empty));
		}
		catch (Exception ex)
		{
			if (isPost)
			{
				try
				{
					await _slmGrantService.PostForSecretKeyLicenseReleaseAsync(secretKey, sn);
				}
				catch
				{
				}
			}
			RevokeFromLocalLicense();
			_authorizationInfoService.Authorize(null, force: true);
			return (false, ex.Message);
		}
	}

	public (bool, string?) AuthorizeByDongle()
	{
		try
		{
			if (_authorizationInfoService.Status != AuthorizationStatus.Inactive)
			{
				return (false, _languageManager.Root["CmsV2Authorization:AuthRepeat", Array.Empty<object>()]);
			}
			if (!EncryptedDog.CheckEncryptedDogStatus())
			{
				return (false, _languageManager.Root["CmsV2Authorization:NoHardware", Array.Empty<object>()]);
			}
			return Authorize(null, AuthorizationType.Dongle, null, EncryptedDog.GetEncryptedDogContent()?.SN);
		}
		catch (Exception ex)
		{
			return (false, ex.Message);
		}
	}

	public (bool, string?) AuthorizeByFileLicense(string fileFullName)
	{
		try
		{
			if (_authorizationInfoService.Status != AuthorizationStatus.Inactive)
			{
				return (false, _languageManager.Root["CmsV2Authorization:AuthRepeat", Array.Empty<object>()]);
			}
			if (!File.Exists(fileFullName))
			{
				return (false, _languageManager.Root["CmsV2Authorization:FileNotExist", Array.Empty<object>()]);
			}
			string licenseContent = File.ReadAllText(fileFullName, Encoding.UTF8);
			return Authorize(licenseContent, AuthorizationType.FileLicense);
		}
		catch (Exception ex)
		{
			return (false, ex.Message);
		}
	}

	public async Task<(bool, string?)> UpdateAuthorizeBySecretKeyAsync()
	{
		_ = 2;
		try
		{
			if (_authorizationInfoService.Type == AuthorizationType.None)
			{
				return (false, _languageManager.Root["CmsV2Authorization:UnableUpdate", Array.Empty<object>()]);
			}
			if (_authorizationInfoService.Type != AuthorizationType.SecretKey)
			{
				return (false, _languageManager.Root["CmsV2Authorization:OnlineSupportedOnly", Array.Empty<object>()]);
			}
			if (!(await _slmGrantService.TestNetworkAsync()))
			{
				return (false, _languageManager.Root["CmsV2Authorization:NoConnectionForSecretKeyUpdate", Array.Empty<object>()]);
			}
			string sn = MachineId.Value();
			SlmCheckResponseDTO<SecretKeyLicenseData, SecretKeyLicenseDataChecklist> slmCheckResponseDTO = await _slmGrantService.PostForSecretKeyLicenseAsync(_authorizationInfoService.SecretKey ?? string.Empty, sn, isUpdate: true);
			(AuthorizeResult, string) tuple = slmCheckResponseDTO.Check(new SecretKeyLicenseDataChecklist(_authorizationInfoService.SecretKey ?? string.Empty, sn));
			if (tuple.Item1 != AuthorizeResult.Success)
			{
				return (false, GetAuthrizeResultMsg(tuple.Item1, tuple.Item2 ?? string.Empty));
			}
			(bool, string?) authResult = UpdateAuthorization(slmCheckResponseDTO.Data?.LicenseCode ?? string.Empty);
			await _slmGrantService.PostGrantResultAsync(slmCheckResponseDTO.Data?.BizId, (!authResult.Item1) ? 1 : 0, authResult.Item2 ?? string.Empty, sn);
			return authResult;
		}
		catch (Exception ex)
		{
			return (false, ex.Message);
		}
	}

	public async Task<(bool, string?)> UpdateAuthorizeByDongleAsync()
	{
		_ = 2;
		try
		{
			if (_authorizationInfoService.Type == AuthorizationType.None)
			{
				return (false, _languageManager.Root["CmsV2Authorization:UnableUpdate", Array.Empty<object>()]);
			}
			if (_authorizationInfoService.Type != AuthorizationType.Dongle)
			{
				return (false, _languageManager.Root["CmsV2Authorization:SupportDongleOnly", Array.Empty<object>()]);
			}
			if (!EncryptedDog.CheckEncryptedDogStatus())
			{
				return (false, _languageManager.Root["CmsV2Authorization:NoHardware", Array.Empty<object>()]);
			}
			string sn = MachineId.Value();
			string dongleSn = EncryptedDog.GetEncryptedDogContent()?.SN ?? string.Empty;
			if (!_authorizationInfoService.SerialNumber.Equals(dongleSn))
			{
				return (false, _languageManager.Root["CmsV2Authorization:DongleSNMismatch", Array.Empty<object>()]);
			}
			if (!(await _slmGrantService.TestNetworkAsync()))
			{
				return (false, _languageManager.Root["CmsV2Authorization:NoConnectionForHardwareUpdate", Array.Empty<object>()]);
			}
			SlmCheckResponseDTO<DongleLicenseData, DongleLicenseDataChecklist> slmCheckResponseDTO = await _slmGrantService.PostForDongleLicenseAsync(dongleSn, sn);
			(AuthorizeResult, string) tuple = slmCheckResponseDTO.Check(new DongleLicenseDataChecklist(dongleSn));
			if (tuple.Item1 != AuthorizeResult.Success)
			{
				return (false, GetAuthrizeResultMsg(tuple.Item1, tuple.Item2 ?? string.Empty));
			}
			(bool, string?) authResult = UpdateAuthorization(slmCheckResponseDTO.Data?.LicenseCode ?? string.Empty);
			await _slmGrantService.PostGrantResultAsync(slmCheckResponseDTO.Data?.BizId, (!authResult.Item1) ? 1 : 0, authResult.Item2 ?? string.Empty, sn);
			return authResult;
		}
		catch (Exception ex)
		{
			return (false, ex.Message);
		}
	}

	public (bool, string?) UpdateAuthorizeByFileLicense(string fileFullName)
	{
		try
		{
			if (_authorizationInfoService.Type == AuthorizationType.SecretKey)
			{
				return (false, _languageManager.Root["CmsV2Authorization:FileUpdateNotSupported", Array.Empty<object>()]);
			}
			if (_authorizationInfoService.Type == AuthorizationType.None)
			{
				return (false, _languageManager.Root["CmsV2Authorization:UnableUpdate", Array.Empty<object>()]);
			}
			if (_authorizationInfoService.Type == AuthorizationType.Dongle)
			{
				if (!EncryptedDog.CheckEncryptedDogStatus())
				{
					return (false, _languageManager.Root["CmsV2Authorization:NoHardware", Array.Empty<object>()]);
				}
				string value = EncryptedDog.GetEncryptedDogContent()?.SN ?? string.Empty;
				if (!_authorizationInfoService.SerialNumber.Equals(value))
				{
					return (false, _languageManager.Root["CmsV2Authorization:DongleSNMismatch", Array.Empty<object>()]);
				}
			}
			if (!File.Exists(fileFullName))
			{
				return (false, _languageManager.Root["CmsV2Authorization:FileNotExist", Array.Empty<object>()]);
			}
			string licenseContent = File.ReadAllText(fileFullName, Encoding.UTF8);
			return UpdateAuthorization(licenseContent);
		}
		catch (Exception ex)
		{
			return (false, ex.Message);
		}
	}

	public async Task<(bool, string?)> ReleaseAsync()
	{
		_ = 2;
		try
		{
			if (_authorizationInfoService.Type == AuthorizationType.SecretKey)
			{
				if (!(await _slmGrantService.TestNetworkAsync()))
				{
					return (false, _languageManager.Root["CmsV2Authorization:NoConnectionForSecretKeyRelease", Array.Empty<object>()]);
				}
				string sn = MachineId.Value();
				(AuthorizeResult, string) tuple = (await _slmGrantService.PostForSecretKeyLicenseReleaseAsync(_authorizationInfoService.SecretKey ?? string.Empty, _authorizationInfoService.SerialNumber)).Check();
				if (tuple.Item1 != AuthorizeResult.Success)
				{
					return (false, GetAuthrizeResultMsg(tuple.Item1, tuple.Item2 ?? string.Empty));
				}
				RevokeFromLocalLicense();
				_authorizationInfoService.Authorize(null, force: true);
				await _slmGrantService.PostGrantResultAsync(string.Empty, 0, string.Empty, sn);
			}
			else
			{
				RevokeFromLocalLicense();
				_authorizationInfoService.Authorize(null, force: true);
			}
			return (true, _languageManager.Root["CmsV2Authorization:ReleaseAuthSucceed", Array.Empty<object>()]);
		}
		catch (Exception ex)
		{
			return (false, ex.Message);
		}
	}

	private (bool, string?) Authorize(string licenseContent, AuthorizationType authorizationType, string? secretKey = null, string? dongleSn = null)
	{
		(bool, string) result = _authorizationInfoService.Authorize(new LocalLicense
		{
			AuthorizationType = authorizationType,
			SecretKey = secretKey,
			LicenseContent = licenseContent,
			DongleSn = dongleSn
		});
		if (result.Item1)
		{
			WriteToLocalLicense(licenseContent, authorizationType, secretKey, dongleSn);
			result.Item2 = _languageManager.Root["CmsV2Authorization:AuthSucceed", Array.Empty<object>()];
		}
		return result;
	}

	private (bool, string?) UpdateAuthorization(string licenseContent)
	{
		(bool, string) result = Authorize(licenseContent, _authorizationInfoService.Type, (_authorizationInfoService.Type == AuthorizationType.SecretKey) ? _authorizationInfoService.SecretKey : null);
		if (!result.Item1)
		{
			return result;
		}
		return (result.Item1, _languageManager.Root["CmsV2Authorization:UpdateAuthSucceed", Array.Empty<object>()]);
	}

	private void RevokeFromLocalLicense()
	{
		if (File.Exists(AuthorizationConsts.AuthLicenseFilePath))
		{
			File.Delete(AuthorizationConsts.AuthLicenseFilePath);
		}
	}

	private void WriteToLocalLicense(string licenseContent, AuthorizationType authorizationType, string? secretKey = null, string? dongleSn = null)
	{
		string s = JsonSerializer.Serialize(new LocalLicense
		{
			LicenseContent = licenseContent,
			SecretKey = secretKey,
			AuthorizationType = authorizationType,
			DongleSn = dongleSn
		}, new JsonSerializerOptions
		{
			PropertyNameCaseInsensitive = true
		});
		if (!Directory.Exists(AuthorizationConsts.DataFolderPath))
		{
			Directory.CreateDirectory(AuthorizationConsts.DataFolderPath);
		}
		using FileStream fileStream = File.Open(AuthorizationConsts.AuthLicenseFilePath, FileMode.Create, FileAccess.ReadWrite);
		fileStream.Write(Encoding.UTF8.GetBytes(s), 0, Encoding.UTF8.GetByteCount(s));
		fileStream.Flush();
	}

	private string GetAuthrizeResultMsg(AuthorizeResult authorizeResult, string defaultMsg = "")
	{
		return authorizeResult switch
		{
			AuthorizeResult.InvalidKey => _languageManager.Root["CmsV2Authorization:InvalidSecretKey", Array.Empty<object>()], 
			AuthorizeResult.SecretKeyOccupied => _languageManager.Root["CmsV2Authorization:SecretKeyOccupied", Array.Empty<object>()], 
			_ => defaultMsg, 
		};
	}
}
