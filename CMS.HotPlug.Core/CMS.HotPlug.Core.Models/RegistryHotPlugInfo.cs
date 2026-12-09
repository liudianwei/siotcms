using System;
using System.Reflection;
using CMS.HotPlug.Core.Enum;

namespace CMS.HotPlug.Core.Models;

public class RegistryHotPlugInfo : HotPlugInfo
{
	public HotPlugStatus? HotPlugStatus { get; set; }

	public string? HotPlugStatusMsg { get; set; }

	public RegisterStatus? RegisterStatus { get; set; }

	public DateTime? LastRegisterDateTime { get; set; }

	public RegistryHotPlugInfo()
	{
	}

	public RegistryHotPlugInfo(HotPlugInfo hotPlugInfo, HotPlugStatus? hotPlugStatus, RegisterStatus? registerStatus, string? hotPlugStatusMsg, DateTime? lastRegisterDateTime)
	{
		PropertyInfo[] properties = hotPlugInfo.GetType().GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			object value = propertyInfo.GetValue(hotPlugInfo);
			PropertyInfo property = GetType().GetProperty(propertyInfo.Name, propertyInfo.PropertyType);
			if (property != null && property.CanWrite)
			{
				property.SetValue(this, value);
			}
		}
		HotPlugStatus = hotPlugStatus;
		RegisterStatus = registerStatus;
		HotPlugStatusMsg = hotPlugStatusMsg;
		LastRegisterDateTime = lastRegisterDateTime;
	}
}
