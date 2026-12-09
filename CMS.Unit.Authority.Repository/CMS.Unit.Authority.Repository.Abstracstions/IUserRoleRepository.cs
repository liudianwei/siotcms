using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.RuntimeDb.Models.Entities;

namespace CMS.Unit.Authority.Repository.Abstracstions;

public interface IUserRoleRepository : IRepository<CMSUserRole>
{
	Task<IEnumerable<CMSUserRole>> GetByUserIdAsync(Guid id);

	Task UpdateAsync(IEnumerable<CMSUserRole> addList, IEnumerable<CMSUserRole> deleteList);

	Task DeleleByUserIdAsync(Guid id);

	Task DeleleByRoleIdAsync(Guid id);

	Task AddAsync(IEnumerable<CMSUserRole> list);
}
