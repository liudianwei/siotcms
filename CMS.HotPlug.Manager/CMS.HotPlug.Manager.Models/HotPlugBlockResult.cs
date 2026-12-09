using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CMS.HotPlug.Core.Models;

namespace CMS.HotPlug.Manager.Models;

public class HotPlugBlockResult : HotPlugInfo
{
	public IEnumerable<HotPlugDetailBlockResult>? ResultDetails { get; set; }

	public bool AllSucceed => ResultDetails?.All((HotPlugDetailBlockResult o) => o.IsSucceed) ?? true;

	public HotPlugBlockResult(HotPlugInfo hotPlugInfo, IEnumerable<HotPlugDetailBlockResult>? resultDetails)
	{
		PropertyInfo[] properties = ((object)hotPlugInfo).GetType().GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			object value = propertyInfo.GetValue(hotPlugInfo);
			PropertyInfo property = ((object)this).GetType().GetProperty(propertyInfo.Name, propertyInfo.PropertyType);
			if (property != null && property.CanWrite)
			{
				property.SetValue(this, value);
			}
		}
		ResultDetails = resultDetails;
	}
}
