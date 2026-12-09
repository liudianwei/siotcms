using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.RuntimeDb.Models.Entities;

namespace CMS.Unit.Authority.Repository.Abstracstions;

public interface IUserRepository : IRepository<CMSUser>
{
	Task<int> GetMaxSortAsync();

	Task<CMSUser> AddOnlyAsync(CMSUser model);

	Task UpdateAsync(CMSUser model, DateTime updateTime);

	Task<bool> ExistIdAsync(Guid id);

	Task<bool> ExistUsernameAsync(string username);

	Task<bool> ExistUsernameAsync(string username, Guid id);

	Task ResetPasswordAsync(Guid id, string token, string password);

	Task ResetPasswordAsync(CMSUser user, string token, string password);

	Task<IEnumerable<CMSUser>> GetByOrganizationAsync(Guid orgId);

	Task<IEnumerable<CMSUser>> GetByOrganizationsAsync(IEnumerable<Guid> orgIds);
}
