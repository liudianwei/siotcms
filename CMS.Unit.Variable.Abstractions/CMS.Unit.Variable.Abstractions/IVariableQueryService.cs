using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.Variable;
using CMS.Unit.Variable.Models;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.Variable.Models.Filter;

namespace CMS.Unit.Variable.Abstractions;

public interface IVariableQueryService
{
	Task<VarTunnel?> FindTunnelAsync(int id);

	Task<VarTunnel[]> FindTunnelListAsync(int? parentId = null, int? skip = null, int? take = null);

	Task<VarGroup?> FindGroupAsync(int id);

	Task<VarGroup[]> FindGroupListAsync(int? tunnelId = null, int? skip = null, int? take = null);

	Task<VarTag?> FindTagAsync(int id);

	Task<VarTag?> FindTagBySortAsync(int sort);

	Task<List<VarTag>?> FindTagByNamesAsync(List<string> names);

	Task<VarTag[]> FindTagListAsync(int? tunnelId = null, int? groupId = null, int? skip = null, int? take = null);

	Task<VarTag[]> FindTagListAsync(VariableType variableType);

	Task<VarInterval[]> FindIntervalsAsync(int tunnelId);

	Task<int[]> FindIntervalsSummaryAsync(bool onlyEnable = false);

	Task<int> GetTagCountAsync();

	Task<object[]> GetTunnelTreeAsync(VarFilterTreeQuery query);

	Task<VarTag[]> GetTunnelTagsAsync(VarTunnel tunnel, VarGroup? group, VarFilterQuery query);

	Task<(VarTag[] Tags, int Total)> GetTunnelTagsPagedAsync(VarTunnel tunnel, VarGroup? group, VarFilterTagPagedQuery query, bool onlyConfiguredHistory = false);

	Task<bool> CheckTagNameExistAsync(string tagName);

	Task<VarRefTypeTreeItem[]> GetVarRefTypeTreeAsync(bool full);

	Task<VariableRefTypeContent?> GetVarRefTypeContentAsync(int id);

	Task<int[]> GetSubTunnelIdsAsync(int parentTunnelId);
}
