using System.Collections.Generic;
using System.Linq;

namespace CMS.Framework.Variable.Protocol;

public class ProtocalAddressConfigContext
{
	public List<UIElementFilter> Filters { get; } = new List<UIElementFilter>();

	public void UpdateFilter(string key, string value, bool addIfNotexist = false)
	{
		if (addIfNotexist)
		{
			if (!Filters.Any((UIElementFilter e) => e.Key == key))
			{
				Filters.Add(new UIElementFilter
				{
					Key = key,
					Value = value
				});
			}
			return;
		}
		UIElementFilter[] array = Filters.ToArray();
		foreach (UIElementFilter uIElementFilter in array)
		{
			if (uIElementFilter.Key == key)
			{
				int num2 = Filters.IndexOf(uIElementFilter);
				Filters.RemoveRange(num2, Filters.Count - num2);
				break;
			}
		}
		Filters.Add(new UIElementFilter
		{
			Key = key,
			Value = value
		});
	}
}
