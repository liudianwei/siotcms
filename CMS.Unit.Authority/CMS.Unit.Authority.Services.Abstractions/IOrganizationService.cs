using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Authority.Models;
using CMS.Unit.Log.Models;

namespace CMS.Unit.Authority.Services.Abstractions;

public interface IOrganizationService
{
	Task<OrganizationGetDTO> GetOrganizationsTree();

	Task<OrganizationGetDTO?> GetOrganizationPartTree(Guid? orgId);

	Task<bool> IsDescendantOrganization(Guid? orgId, Guid? potentialAncestorId);

	Task<IEnumerable<OrganizationGetDTO>> GetAllOrganizations();

	Task<OrganizationGetDTO?> GetOrganizationById(Guid id);

	Task<(Guid, ModuleLogAddDTO)> AddOrganization(OrganizationUpdateDTO organization);

	Task<ModuleLogAddDTO?> UpdateOrganization(Guid id, OrganizationUpdateDTO organization);

	Task<ModuleLogAddDTO> DeleteOrganization(Guid id);

	Task MoveOrganization(Guid id, Guid destinationId);
}
