using CMS.DataPersistence.DynamicExpression.GroupMapScene;

namespace CMS.Unit.Data.Abstractions.DataSetProviders;

public class GetProviderDataRequest : GetDataRequest
{
	public string? ProviderKey { get; set; }
}
