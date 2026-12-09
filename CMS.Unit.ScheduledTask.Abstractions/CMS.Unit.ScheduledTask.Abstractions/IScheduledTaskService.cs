using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.ScheduledTask.Models.Dtos;

namespace CMS.Unit.ScheduledTask.Abstractions;

public interface IScheduledTaskService
{
	Task<TreeNodeDto> CreateEmptyAsync(CreateEmptyNodeDto dto);

	Task<TreeNodeDto> CopyAsync(Guid sourceId);

	Task<IList<TreeNodeDto>> ImportAsync(IList<ScheduledTaskDto> dtos);

	Task DeleteManyAsync(IList<Guid> ids);

	Task<TreeNodeDto> RenameAsync(Guid id, string name);

	Task UpdateConfigAsync(UpdateConfigDto dto);

	Task<TreeNodeDto> UpdateEnabledAsync(Guid id, bool enabled);

	Task<TreeNodeDto> UpdateSortAsync(UpdateSortDto dto);

	Task UpdateSortsAsync(IList<UpdateSortDto> dtos);

	Task<TreeNodeDto> MoveAsync(MoveDto dto);

	Task<IList<TreeNodeDto>> GetTreeAsync();

	Task<ScheduledTaskDto> GetAsync(Guid id);

	Task<IList<ScheduledTaskDto>> GetListAsync(IList<Guid> ids);

	Task ExecuteQuitingTasksAsync();
}
