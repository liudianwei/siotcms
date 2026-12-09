using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CMS.HotPlug.Core.Enum;
using CMS.HotPlug.Core.Models;

namespace CMS.HotPlug.Manager.Models;

public class HotPlugInvalidateResult : HotPlugInfo
{
	public RegisterStatus? PrevRegisterStatus { get; set; }

	public IEnumerable<HotPlugDetailInvalidateResult>? ResultDetails { get; set; }

	public bool AllSucceed => ResultDetails?.All((HotPlugDetailInvalidateResult o) => o.IsSucceed) ?? true;

	public HotPlugInvalidateResult(HotPlugInfo hotPlugInfo, RegisterStatus? prevRegisterStatus, IEnumerable<HotPlugDetailInvalidateResult>? resultDetails)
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
		PrevRegisterStatus = prevRegisterStatus;
		ResultDetails = resultDetails;
	}
}
