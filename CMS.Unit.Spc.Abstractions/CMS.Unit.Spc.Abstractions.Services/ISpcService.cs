using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Data.Abstractions.DataSetProviders;
using CMS.Unit.Spc.Models.Dtos;

namespace CMS.Unit.Spc.Abstractions.Services;

public interface ISpcService
{
	Task<CapabilityHistogramDto> AnalyzeCapabilityHistogramAsync(SpcRequest request);

	Task<ControlChartDto> AnalyzeControlChartAsync(SpcRequest request);

	Task<XyAxisDto> AnalyzeRunChartAsync(SpcRequest request);

	Task<XyAxisDto> AnalyzeSampleDistributionAsync(SpcRequest request);

	Task<NormalProbabilityDto> AnalyzeNormalProbabilityAsync(SpcRequest request);

	Task<CapabilityIntervalDto> AnalyzeCapabilityIntervalAsync(SpcRequest request);

	Task<IDictionary<string, IntervalChartItemDto>> AnalyzeIntervalChartAsync(GetProviderDataRequest request);
}
