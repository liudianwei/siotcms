using System;
using Ao.Lang.Runtime;
using CMS.Framework.Authorization.Enums;
using SYC.Authorization.Models;
using SYC.SuperDog;

namespace CMS.Framework.Authorization.Validators;

public class EncryptedDogValidator : IValidator
{
	private readonly LanguageManager _languageManager;

	public EncryptedDogValidator(LanguageManager languageManager)
	{
		_languageManager = languageManager;
	}

	public bool Validate(CMSv2LicenseInfo licenseInfo, AuthorizationType authorizationType, ref AuthorizationStatus authorizationStatus, ref IneffectiveType ineffectiveType, ref string errorMsg)
	{
		if (authorizationType == AuthorizationType.Dongle && !EncryptedDog.CheckEncryptedDogStatus())
		{
			authorizationStatus = AuthorizationStatus.Ineffective;
			ineffectiveType = IneffectiveType.DongleFailure;
			errorMsg = _languageManager.Root["CmsV2Authorization:NoHardware", Array.Empty<object>()];
			return false;
		}
		return true;
	}
}
