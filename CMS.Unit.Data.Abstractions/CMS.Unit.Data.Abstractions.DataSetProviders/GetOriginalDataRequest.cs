namespace CMS.Unit.Data.Abstractions.DataSetProviders;

public class GetOriginalDataRequest
{
	public string? ProviderKey { get; set; }

	public string DataSetId { get; set; }

	public int? Limit { get; set; }
}
