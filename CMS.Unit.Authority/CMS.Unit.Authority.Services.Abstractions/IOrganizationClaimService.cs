using System;
using System.Threading.Tasks;
using CMS.Unit.Authority.Models;
using CMS.Unit.Log.Models;
using CMS.Unit.View.Models;

namespace CMS.Unit.Authority.Services.Abstractions;

public interface IOrganizationClaimService
{
	Task<AuthPermissionCollection[]> PrepareOrganizationClaims(Guid? orgId);

	Task<ClaimKeyDTO> GetOrganizationClaims(Guid orgId);

	Task<ModuleLogAddDTO?> UpdateOrganizationClaims(Guid orgId, ClaimKeyDTO claim);
}
