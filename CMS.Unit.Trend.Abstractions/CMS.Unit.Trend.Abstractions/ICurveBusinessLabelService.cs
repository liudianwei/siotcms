using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Trend.Models;

namespace CMS.Unit.Trend.Abstractions;

public interface ICurveBusinessLabelService : IBaseService<CurveBusinessLabel, CurveBusinessLabelDto, CurveBusinessLabelCreateDto, CurveBusinessLabelUpdateDto>
{
	Task<IEnumerable<CurveBusinessLabelDto>> GetByGroupIdAsync(int id);

	Task<IEnumerable<CurveBusinessLabelDto>> GetByGroupIdsAsync(IEnumerable<int> groupIds);
}
