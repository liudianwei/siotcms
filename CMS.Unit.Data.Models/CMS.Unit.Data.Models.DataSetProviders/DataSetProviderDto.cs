using System.Collections.Generic;
using CMS.Unit.DataConfig.Models.Enums;

namespace CMS.Unit.Data.Models.DataSetProviders;

public class DataSetProviderDto
{
	public string Id { get; set; }

	public string Name { get; set; }

	public IEnumerable<ProviderOperationType> Operations { get; set; }
}
