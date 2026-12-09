using System.Collections.Generic;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public class WebQueryMulityResultItem : Dictionary<string, object>
{
	public const string SubsName = "subs";

	public Dictionary<string, QueryMulityResultItem> Subs
	{
		get
		{
			if (TryGetValue("subs", out object value) && value is Dictionary<string, QueryMulityResultItem> result)
			{
				return result;
			}
			return (Dictionary<string, QueryMulityResultItem>)(base["subs"] = new Dictionary<string, QueryMulityResultItem>());
		}
		set
		{
			base["subs"] = value;
		}
	}

	public WebQueryMulityResultItem()
	{
	}

	public WebQueryMulityResultItem(IDictionary<string, object> dictionary)
		: base(dictionary)
	{
	}
}
