using System;
using CMS.Unit.Connection.Models.Enums.Apis;

namespace CMS.Unit.Connection.Services.Apis;

public static class DataTypeHelper
{
	public static DataType Parse(string dataType)
	{
		if (string.IsNullOrWhiteSpace(dataType))
		{
			throw new ArgumentException("不支持的数据类型 " + dataType + ".");
		}
		return dataType.ToLower() switch
		{
			"int" => DataType.Int, 
			"float" => DataType.Float, 
			"string" => DataType.String, 
			"boolean" => DataType.Boolean, 
			"array" => DataType.Array, 
			"object" => DataType.Object, 
			_ => throw new ArgumentException("不支持的数据类型 " + dataType + "."), 
		};
	}

	public static bool IsSupportGlobalParameter(string dataType)
	{
		if (string.IsNullOrWhiteSpace(dataType))
		{
			return false;
		}
		return dataType.ToLower() switch
		{
			"int" => true, 
			"float" => true, 
			"string" => true, 
			"boolean" => true, 
			_ => false, 
		};
	}

	public static bool IsComplexType(this DataType dataType)
	{
		if (dataType != DataType.Array)
		{
			return dataType == DataType.Object;
		}
		return true;
	}
}
