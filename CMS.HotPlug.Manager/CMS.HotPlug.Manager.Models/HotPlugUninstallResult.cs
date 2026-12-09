using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CMS.HotPlug.Core.Models;

namespace CMS.HotPlug.Manager.Models;

public class HotPlugUninstallResult : HotPlugInfo
{
	public IEnumerable<HotPlugDetailUninstallResult>? ResultDetails { get; set; }

	public bool AllSucceed => ResultDetails?.All((HotPlugDetailUninstallResult o) => o.IsSucceed) ?? true;

	public HotPlugUninstallResult(HotPlugInfo hotPlugInfo, IEnumerable<HotPlugDetailUninstallResult>? resultDetails)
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
