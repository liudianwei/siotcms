using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Trend.Models;

namespace CMS.Unit.Trend.Abstractions;

public interface ICurveService : IBaseService<Curve, CurveDto, CurveCreateDto, CurveUpdateDto>
{
	Task<IEnumerable<CurveDto>> GetByGroupIdAsync(int id);

	Task<IEnumerable<CurveDto>> GetByGroupIdsAsync(IEnumerable<int> groupIds);

	Task MoveAsync(CurveMoveDto dto);

	Task<bool> IsNameExistsAsync(string name);
}
