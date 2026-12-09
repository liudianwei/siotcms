using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Trend.Abstractions.CurveAnalysis;
using CMS.Unit.Trend.Models;

namespace CMS.Unit.Trend.Abstractions.Abstractions;

public interface ICurveAnalysisService : IBaseService<CMS.Unit.Trend.Models.CurveAnalysis, CurveAnalysisDto, CurveAnalysisCreateDto, CurveAnalysisUpdateDto>
{
	Task<IEnumerable<CurveAnalysisDto>> GetListByCurveAsync(int curveId);

	Task CopyAsync(CurveAnalysisCopyDto dto);
}
