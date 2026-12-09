using System;
using Ao.Lang.Runtime;
using CMS.Framework.Authorization.Enums;
using CMS.Framework.Authorization.Utils;
using SYC.Authorization.Models;
using SYC.SuperDog;

namespace CMS.Framework.Authorization.Validators;

public class SerialNumberValidator : IValidator
{
	private readonly LanguageManager _languageManager;

	public SerialNumberValidator(LanguageManager languageManager)
	{
		_languageManager = languageManager;
	}

	public bool Validate(CMSv2LicenseInfo licenseInfo, AuthorizationType authorizationType, ref AuthorizationStatus authorizationStatus, ref IneffectiveType ineffectiveType, ref string errorMsg)
	{
		bool result = true;
		switch (authorizationType)
		{
		case AuthorizationType.Dongle:
			if (!licenseInfo.SerialNumber.Equals(EncryptedDog.GetEncryptedDogContent()?.SN))
			{
				authorizationStatus = AuthorizationStatus.Ineffective;
				ineffectiveType = IneffectiveType.SnMismatch;
				errorMsg = _languageManager.Root["CmsV2Authorization:DongleSNMismatch", Array.Empty<object>()];
				result = false;
			}
			break;
		case AuthorizationType.SecretKey:
		case AuthorizationType.FileLicense:
			if (licenseInfo.SerialNumber == null || !licenseInfo.SerialNumber.Equals(MachineId.Value()))
			{
				authorizationStatus = AuthorizationStatus.Ineffective;
				ineffectiveType = IneffectiveType.SnMismatch;
				errorMsg = ((authorizationType == AuthorizationType.FileLicense) ? _languageManager.Root["CmsV2Authorization:FileSNMismatch", Array.Empty<object>()] : _languageManager.Root["CmsV2Authorization:SecretKeyOccupied", Array.Empty<object>()]);
				result = false;
			}
			break;
		}
		return result;
	}
}
