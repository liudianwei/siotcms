using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.MultipleLanguage.Models;

namespace CMS.Unit.MultipleLanguage.Repository.Abstractions;

public interface IGroupRepository : IRepository<Group>
{
	Task<List<Group>> FindChildrenAsync(long parentId);
}
