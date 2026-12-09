using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.View.Models;
using CMS.Unit.View.Models.Entities;

namespace CMS.Unit.View.Abstractions;

public interface IViewNodeService
{
	Task<long> CreateNodeAsync(ViewNode node);

	Task DeleteNodeAsync(long id);

	Task<ViewNode?> FindNodeAsync(long id);

	Task<ViewNodeTreeItem[]> GetTreeAsync(long? rootId);

	Task<ViewNode[]> GetSubsAsync(long? rootId);

	Task<bool> UpdateSortAsync(long nodeId, ViewNodeSortItem sortItem);

	Task<ViewNode[]> SearchNodeAsync(string? keyword);

	Task<long> UpdateNodeAsync(ViewNode node);

	Task<ViewNode?> SetHomeAsync(long id);

	Task<ViewNode?> GetHomeAsync();

	bool HasNode(string name);

	List<string> GetStartWithNames(string name);
}
