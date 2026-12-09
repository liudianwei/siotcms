using System.Reflection;

namespace CMS.HotPlug.Core.Models;

public class DirectoryHotPlugInfo : HotPlugInfo
{
	public string? DirectoryPath { get; set; }

	public DirectoryHotPlugInfo(HotPlugInfo hotPlugInfo, string? directoryPath)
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
		DirectoryPath = directoryPath;
	}
}
