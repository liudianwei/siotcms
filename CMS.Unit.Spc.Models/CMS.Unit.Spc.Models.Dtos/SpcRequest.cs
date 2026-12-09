using CMS.Unit.Data.Abstractions.DataSetProviders;

namespace CMS.Unit.Spc.Models.Dtos;

public class SpcRequest : GetProviderDataRequest
{
	public SpcParameters Spc { get; set; }

	public OutputVariables OutputVariables { get; set; }

	public int? SampleNumber { get; set; }

	public string? SortField { get; set; }
}
