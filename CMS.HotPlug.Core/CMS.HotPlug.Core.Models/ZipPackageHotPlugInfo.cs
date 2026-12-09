using System.Reflection;

namespace CMS.HotPlug.Core.Models;

public class ZipPackageHotPlugInfo : HotPlugInfo
{
	public string? CompressionPath { get; set; }

	public ZipPackageHotPlugInfo(HotPlugInfo hotPlugInfo, string? compressionPath)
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
		CompressionPath = compressionPath;
	}
}
