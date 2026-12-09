using CMS.Framework.Authorization.Enums;
using SYC.Authorization.Models;

namespace CMS.Framework.Authorization.Validators;

public interface IValidator
{
	bool Validate(CMSv2LicenseInfo licenseInfo, AuthorizationType authorizationType, ref AuthorizationStatus authorizationStatus, ref IneffectiveType ineffectiveType, ref string errorMsg);
}
