using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.RuntimeDb.Models.Entities;

namespace CMS.Unit.Authority.Repository.Abstracstions;

public interface IOrganizationClaimRepository : IRepository<OrganizationClaim>
{
	Task DeleteByOrganizationIdAsync(Guid orgId);

	Task DeleteByOrganizationIdsAsync(IEnumerable<Guid> orgIds);

	Task<IEnumerable<OrganizationClaim>> GetByOrganizationIdAsync(Guid orgId);

	Task<IEnumerable<OrganizationClaim>> GetByOrganizationIdsAndClaimTypesAsync(IEnumerable<Guid> orgIds, IEnumerable<string> claimTypes);
}
