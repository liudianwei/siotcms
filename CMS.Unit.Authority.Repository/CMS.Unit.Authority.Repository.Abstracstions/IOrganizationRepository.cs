using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.RuntimeDb.Models.Entities;

namespace CMS.Unit.Authority.Repository.Abstracstions;

public interface IOrganizationRepository : IRepository<Organization>
{
	Task<bool> ExistIdAsync(Guid id);

	Task<bool> ExistNameAsync(string name, Guid parentId);

	Task<bool> ExistNameAsync(string name, Guid parentId, Guid id);

	Task<int> GetMaxSortAsync(Guid parentId);

	Task UpdateAsync(Organization model, DateTime updateTime);

	Task DeleteAsync(IList<Organization> models);

	Task UpdateParentIdAsync(Guid id, Guid parentId);
}
