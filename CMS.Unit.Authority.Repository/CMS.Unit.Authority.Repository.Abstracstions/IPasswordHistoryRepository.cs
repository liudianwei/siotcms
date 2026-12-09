using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.RuntimeDb.Models.Entities;

namespace CMS.Unit.Authority.Repository.Abstracstions;

public interface IPasswordHistoryRepository : IRepository<PasswordHistory>
{
	Task<List<PasswordHistory>> GetLatestListAsync(Guid userId, int count);

	Task DeleteByUserAsync(Guid userId);
}
