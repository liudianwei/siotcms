using System;
using System.Runtime.InteropServices;
using Ao.Lang.Runtime;
using CMS.Framework.Authorization.Enums;
using SYC.Authorization.Models;

namespace CMS.Framework.Authorization.Validators;

public class OperatingSystemValidator : IValidator
{
	private readonly LanguageManager _languageManager;

	public OperatingSystemValidator(LanguageManager languageManager)
	{
		_languageManager = languageManager;
	}

	public bool Validate(CMSv2LicenseInfo licenseInfo, AuthorizationType authorizationType, ref AuthorizationStatus authorizationStatus, ref IneffectiveType ineffectiveType, ref string errorMsg)
	{
		switch (licenseInfo.SystemLimit)
		{
		case OSTypes.Windows:
			if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
			{
				return true;
			}
			authorizationStatus = AuthorizationStatus.Ineffective;
			ineffectiveType = IneffectiveType.OsLimited;
			errorMsg = _languageManager.Root["CmsV2Authorization:UnauthorizedOSType", Array.Empty<object>()];
			return false;
		case OSTypes.Linux:
			if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
			{
				return true;
			}
			authorizationStatus = AuthorizationStatus.Ineffective;
			ineffectiveType = IneffectiveType.OsLimited;
			errorMsg = _languageManager.Root["CmsV2Authorization:UnauthorizedOSType", Array.Empty<object>()];
			return false;
		case OSTypes.All:
			return true;
		default:
			authorizationStatus = AuthorizationStatus.Ineffective;
			ineffectiveType = IneffectiveType.OsLimited;
			errorMsg = _languageManager.Root["CmsV2Authorization:UnknownOSType", Array.Empty<object>()];
			return false;
		}
	}
}
