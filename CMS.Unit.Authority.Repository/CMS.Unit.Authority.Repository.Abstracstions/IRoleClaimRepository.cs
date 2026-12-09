using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.RuntimeDb.Models.Entities;

namespace CMS.Unit.Authority.Repository.Abstracstions;

public interface IRoleClaimRepository : IRepository<CMSRoleClaim>
{
	Task DeleteByRoleIdAsync(Guid id);

	Task<IEnumerable<CMSRoleClaim>> GetByRoleIdAsync(Guid id);

	Task<IEnumerable<CMSRoleClaim>> GetByRoleIdAsync(IEnumerable<Guid> ids);

	Task<IEnumerable<CMSRoleClaim>> GetByRoleIdsAndClaimTypesAsync(IEnumerable<Guid> roleIds, IEnumerable<string> claimTypes);

	Task<IEnumerable<CMSRoleClaim>> GetByOtherRoleAsync(Guid id);

	Task UpdateAsync(IEnumerable<CMSRoleClaim> addList, IEnumerable<CMSRoleClaim> deleteList);
}
