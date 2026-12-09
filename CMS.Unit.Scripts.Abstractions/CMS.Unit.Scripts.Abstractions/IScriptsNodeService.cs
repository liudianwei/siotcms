using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Scripts.Models;
using CMS.Unit.Scripts.Models.Entities;

namespace CMS.Unit.Scripts.Abstractions;

public interface IScriptsNodeService
{
	Task<long> CreateNodeAsync(ScriptsNode node);

	Task DeleteNodeAsync(long id);

	Task<ScriptsNode?> FindNodeAsync(long id);

	Task<ScriptsNode?> FindNodeAsync(string name);

	Task<ScriptsNodeTreeItem[]> GetTreeAsync(long? rootId);

	Task<ScriptsNode[]> GetSubsAsync(long? rootId);

	Task<bool> UpdateSortAsync(long nodeId, ScriptsNodeSortItem sortItem);

	Task<ScriptsNode[]> SearchNodeAsync(string? keyword);

	Task<long> UpdateNodeAsync(ScriptsNode node);

	Task<ScriptsNode?> SetHomeAsync(long id);

	Task<ScriptsNode?> GetHomeAsync();

	bool HasNode(string name);

	List<string> GetStartWithNames(string name);
}
