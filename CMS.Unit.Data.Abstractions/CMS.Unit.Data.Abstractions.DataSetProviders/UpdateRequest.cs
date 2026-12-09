using System.Collections.Generic;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;

namespace CMS.Unit.Data.Abstractions.DataSetProviders;

public class UpdateRequest
{
	public GetDataRequest Request { get; set; }

	public IDictionary<string, string?> Updates { get; set; }
}
