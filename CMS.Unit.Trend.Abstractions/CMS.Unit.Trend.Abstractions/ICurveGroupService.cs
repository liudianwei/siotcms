using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Trend.Models;

namespace CMS.Unit.Trend.Abstractions;

public interface ICurveGroupService : IBaseService<CurveGroup, CurveGroupDto, CurveGroupCreateDto, CurveGroupUpdateDto>
{
	Task<IEnumerable<CurveGroupDto>> GetListAsync(string? keyword);

	Task<CurveGroupDto?> CopyAsync(int curveGroupId);

	Task SaveAsync(CurveGroupCompleteDto dto);

	Task SyncAsync(CurveSyncDto dto);

	Task SortAsync(CurveGroupSortDto dto);
}
