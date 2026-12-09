using System;
using System.Threading.Tasks;
using CMS.Unit.Authority.Models;
using CMS.Unit.Log.Models;

namespace CMS.Unit.Authority.Services.Abstractions;

public interface IRoleClaimService
{
	Task<ClaimKeyDTO> GetRoleClaims(Guid id);

	Task<ModuleLogAddDTO?> UpdateRoleClaims(Guid id, ClaimKeyDTO claim);

	Task<ClaimKeyDTO> GetOrganizationRoleClaims(Guid id);

	Task<ClaimKeyDTO> GetUserRoleClaims(Guid id);
}
