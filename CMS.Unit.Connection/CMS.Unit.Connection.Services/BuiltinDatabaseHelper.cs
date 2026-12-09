using System;
using System.ComponentModel;
using System.Linq;
using CMS.Unit.Connection.Models.Enums;

namespace CMS.Unit.Connection.Services;

public static class BuiltinDatabaseHelper
{
	public static string[] GetConnectionNames()
	{
		return (from Enum e in Enum.GetValues(typeof(BuiltinDatabase))
			select ((DescriptionAttribute)Attribute.GetCustomAttribute(e.GetType().GetField(e.ToString()), typeof(DescriptionAttribute)))?.Description ?? e.ToString()).ToArray();
	}

	public static string? GetDatabaseName(string connectionName)
	{
		foreach (BuiltinDatabase item in Enum.GetValues(typeof(BuiltinDatabase)).Cast<BuiltinDatabase>())
		{
			if (((DescriptionAttribute)Attribute.GetCustomAttribute(item.GetType().GetField(item.ToString()), typeof(DescriptionAttribute)))?.Description == connectionName)
			{
				return item.ToString().ToLower();
			}
		}
		return null;
	}

	public static bool IsBuiltinDatabase(string connectionName)
	{
		return GetDatabaseName(connectionName) != null;
	}
}
