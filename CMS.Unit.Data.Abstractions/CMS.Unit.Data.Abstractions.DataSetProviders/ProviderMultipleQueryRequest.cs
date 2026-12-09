using CMS.DataPersistence.DynamicExpression.GroupMapScene;

namespace CMS.Unit.Data.Abstractions.DataSetProviders;

public class ProviderMultipleQueryRequest : MultipleQueryRequest
{
	public string? ProviderKey { get; set; }
}
