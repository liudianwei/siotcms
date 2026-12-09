using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CMS.HotPlug.Core.Models;

namespace CMS.HotPlug.Manager.Models;

public class HotPlugInstallResult : HotPlugInfo
{
	public IEnumerable<HotPlugDetailInstallResult>? ResultDetails { get; set; }

	public bool AllSucceed => ResultDetails?.All((HotPlugDetailInstallResult o) => o.IsSucceed) ?? true;

	public HotPlugInstallResult(HotPlugInfo hotPlugInfo, IEnumerable<HotPlugDetailInstallResult>? resultDetails)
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
