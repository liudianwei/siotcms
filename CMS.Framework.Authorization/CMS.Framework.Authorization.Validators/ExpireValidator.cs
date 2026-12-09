using System;
using Ao.Lang.Runtime;
using CMS.Framework.Authorization.Enums;
using SYC.Authorization.Models;

namespace CMS.Framework.Authorization.Validators;

public class ExpireValidator : IValidator
{
	private readonly LanguageManager _languageManager;

	public ExpireValidator(LanguageManager languageManager)
	{
		_languageManager = languageManager;
	}

	public bool Validate(CMSv2LicenseInfo licenseInfo, AuthorizationType authorizationType, ref AuthorizationStatus authorizationStatus, ref IneffectiveType ineffectiveType, ref string errorMsg)
	{
		if (!licenseInfo.IsPermanent && DateTime.Now > licenseInfo.ExpiredTime.Date.AddDays(1.0))
		{
			authorizationStatus = AuthorizationStatus.Terminal;
			errorMsg = _languageManager.Root["CmsV2Authorization:Expired", Array.Empty<object>()];
			return false;
		}
		return true;
	}
}
