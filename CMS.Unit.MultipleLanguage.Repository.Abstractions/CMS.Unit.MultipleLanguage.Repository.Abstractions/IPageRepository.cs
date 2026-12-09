using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.MultipleLanguage.Models;

namespace CMS.Unit.MultipleLanguage.Repository.Abstractions;

public interface IPageRepository : IRepository<Page>
{
	Task<List<Page>> GetPagesByGroupId(long groupId);
}
