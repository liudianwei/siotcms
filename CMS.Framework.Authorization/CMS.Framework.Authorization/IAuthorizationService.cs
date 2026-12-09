using System.Threading.Tasks;
using CMS.Framework.Authorization.Models.DTOs;

namespace CMS.Framework.Authorization;

public interface IAuthorizationService
{
	Task<(bool, string?)> AuthorizeBySecretKeyAsync(string secretKey);

	(bool, string?) AuthorizeByDongle();

	(bool, string?) AuthorizeByFileLicense(string fileFullName);

	Task<(bool, string?)> UpdateAuthorizeBySecretKeyAsync();

	Task<(bool, string?)> UpdateAuthorizeByDongleAsync();

	(bool, string?) UpdateAuthorizeByFileLicense(string fileFullName);

	Task<(bool, string?)> ReleaseAsync();

	Task<(bool, string?, DataCollectInfoData?)> GetDataCollectInfoAsync();
}
