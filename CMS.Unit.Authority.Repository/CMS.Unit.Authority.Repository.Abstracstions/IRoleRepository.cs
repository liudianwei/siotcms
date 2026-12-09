using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.RuntimeDb.Models.Entities;

namespace CMS.Unit.Authority.Repository.Abstracstions;

public interface IRoleRepository : IRepository<CMSRole>
{
	Task<bool> ExistIdAsync(Guid id);

	Task<bool> ExistNameAsync(string name);

	Task<bool> ExistNameAsync(string name, Guid id);

	Task<int> GetMaxSortAsync(Guid? orgId = null);

	Task UpdateAsync(CMSRole model, DateTime updateTime);

	Task<IEnumerable<CMSRole>> GetByOrganizationAsync(Guid orgId);

	Task<IEnumerable<CMSRole>> GetByOrganizationsAsync(IEnumerable<Guid> orgIds);
}
