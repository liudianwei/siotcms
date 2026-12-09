using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.MultipleLanguage.Models;
using CMS.Unit.MultipleLanguage.Models.Enums;

namespace CMS.Unit.MultipleLanguage.Abstractions;

public interface IGroupService
{
	Task<List<Group>> GetGroupChildrenAsync(long id);

	Task ReorderAsync(long parentId, long? exceptChildId = null, int? insertedNum = null);

	Task<Group> AddGroupAsync(long parentId, string name, int sort);

	Task EditGroupAsync(long id, string name);

	Task DeleteGroupAsync(long id);

	Task Sort(NodeType nodeType, long id, int sort, long? parentId = null);
}
