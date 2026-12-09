using System.Reflection;
using System.Runtime.CompilerServices;
using CMS.HotPlug.Core.Enum;

namespace CMS.HotPlug.Manager;

public class HotPlugManagerOptions
{
	public string? PackagePath { get; set; }

	public string? AppPath { get; set; }

	public PackageType PackageType
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		protected set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public HotPlugManagerOptions(PackageType packageType, HotPlugManagerOptions? options = null)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (options != null)
		{
			PropertyInfo[] properties = options.GetType().GetProperties();
			foreach (PropertyInfo propertyInfo in properties)
			{
				object value = propertyInfo.GetValue(options);
				PropertyInfo property = GetType().GetProperty(propertyInfo.Name, propertyInfo.PropertyType);
				if (property != null && property.CanWrite)
				{
					property.SetValue(this, value);
				}
			}
		}
		PackageType = packageType;
	}
}
