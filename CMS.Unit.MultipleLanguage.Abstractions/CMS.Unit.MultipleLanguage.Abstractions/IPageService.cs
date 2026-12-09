using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.MultipleLanguage.Models;

namespace CMS.Unit.MultipleLanguage.Abstractions;

public interface IPageService
{
	Task<List<Page>> GetPagesByGroupIdAsync(long groupId);

	Task<Page> AddPageAsync(long groupId, string name, int sort);

	Task EditPageAsync(long id, string name);

	Task DeletePageAsync(long id);
}
