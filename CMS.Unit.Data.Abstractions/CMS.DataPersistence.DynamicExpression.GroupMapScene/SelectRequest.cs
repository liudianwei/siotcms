using System.Collections.Generic;
using System.Linq;
using Ao.Stock.Querying;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public class SelectRequest
{
	public string DataSetId { get; set; }

	public string Alias { get; set; }

	public List<string> Fields { get; set; }

	public List<string> AliasFields { get; set; }

	public List<ForeginKeyRequest> ForeignKeys { get; set; }

	public int? Limit { get; set; }

	public string SelectString(IMethodWrapper wrapper)
	{
		List<string> list = (from x in Fields
			where !string.IsNullOrWhiteSpace(x)
			select (!(x == "数据ID")) ? x : "_id").ToList();
		if (list.Count == 0)
		{
			return "1";
		}
		string quto = wrapper.Quto(Alias);
		List<string> values = list.Select((string x, int i) => $"{quto}.{wrapper.Quto(x)} AS {wrapper.Quto(AliasFields[i])}").ToList();
		return string.Join(",", values);
	}
}
