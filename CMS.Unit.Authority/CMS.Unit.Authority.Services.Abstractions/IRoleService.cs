using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Authority.Models;
using CMS.Unit.Log.Models;

namespace CMS.Unit.Authority.Services.Abstractions;

public interface IRoleService
{
	Task<RoleGetDTO?> GetRole(Guid id);

	Task<IEnumerable<RoleGetDTO>> GetAllRoles();

	Task<IEnumerable<RoleGetDTO>> GetRoles(Guid? orgId, string? keyword);

	Task<IEnumerable<RoleGetDTO>> PrepareForOrganization(Guid? orgId);

	Task<(Guid, ModuleLogAddDTO)> AddRole(RoleUpdateDTO role);

	Task<ModuleLogAddDTO?> UpdateRole(Guid id, RoleUpdateDTO role);

	Task<ModuleLogAddDTO> DeleteRole(Guid id);

	Task<bool> IsExceedNewOrganizationLimit(Guid id, Guid? newOrganizationId);
}
