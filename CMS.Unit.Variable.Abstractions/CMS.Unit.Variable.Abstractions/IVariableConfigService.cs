using System.Threading.Tasks;
using CMS.Framework.Variable;
using CMS.Unit.Variable.Models;
using CMS.Unit.Variable.Models.Entities;

namespace CMS.Unit.Variable.Abstractions;

public interface IVariableConfigService
{
	Task UpdateTreeSort(VarTunnelSortItem[] sortItems);

	Task<VarTunnel> AddTunnelAsync(VarTunnel tunnel);

	Task<VarGroup> AddGroupAsync(VarGroup group);

	Task<VarTag> AddTagAsync(VarTag tag);

	Task<VarTag[]> AddTagsAsync(VarTag[] tags);

	Task DeleteTunnelAsync(int id);

	Task DeleteGroupAsync(int id);

	Task DeleteTagAsync(int id);

	Task DeleteTagsAsync(int[] ids);

	Task<VarTunnel> UpdateTunnelAsync(VarTunnel device);

	Task<VarGroup> UpdateGroupAsync(VarGroup group);

	Task<VarTag> UpdateTagAsync(VarTag tag);

	Task<VarTag[]> UpdateTagsAsync(VarTag[] tags);

	Task<VarInterval[]> AddIntervalsAsync(VarInterval[] intervals);

	Task<VarInterval[]> UpdateIntervalsAsync(VarInterval[] intervals);

	Task CombineIntervalsAsync(int targetId, params int[] sourceIds);

	Task DeleteIntervalsAsync(int[] ids, bool force = false);

	Task ClearAsync();

	Task<VarRefType> AddVarRefTypeAsync(VarRefType type, int? copyFrom = null);

	Task<VarRefType> UpdateVarRefTypeAsync(VarRefType type);

	Task DeleteVarRefTypeAsync(int id);

	Task SaveVarRefTypeContentAsync(int id, VariableRefTypeContent content);
}
