using System;
using System.Collections.Generic;
using System.Text;
using CMS.DBDynamicAccess.Abstractions.Helpers;
using CMS.DBDynamicAccess.Abstractions.Models;
using CMS.Framework.Exceptions;
using CMS.Unit.Connection.Models.Entities;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Connection.Services.DatabaseConverter;

public abstract class BaseDatabaseConverter : IDatabaseConverter
{
	protected readonly ILogger<BaseDatabaseConverter> Logger;

	protected BaseDatabaseConverter(ILogger<BaseDatabaseConverter> logger)
	{
		Logger = logger;
	}

	public virtual void ConvertInsertValues(List<DBTableField> fields, IDictionary<string, object?> values)
	{
		throw new NotImplementedException();
	}

	public void ConvertEntityValues(List<DBTableField> fields, IDictionary<string, object?> values)
	{
		foreach (DBTableField field in fields)
		{
			if (values.TryGetValue(field.FieldName, out object value))
			{
				object value2 = ConvertEntityValue(field, value);
				values[field.FieldName] = value2;
			}
		}
	}

	protected virtual object? ConvertEntityValue(DBTableField field, object? value)
	{
		if (value == null)
		{
			return null;
		}
		string text = value.ToString();
		try
		{
			Type clrType = DbTypeConverter.GetClrType(field.FieldType, GetDatabaseType());
			if (clrType == typeof(byte) || clrType == typeof(byte?))
			{
				text = TryParseNumber(text);
				return byte.Parse(text);
			}
			if (clrType == typeof(short) || clrType == typeof(short?))
			{
				text = TryParseNumber(text);
				return short.Parse(text);
			}
			if (clrType == typeof(int) || clrType == typeof(int?))
			{
				text = TryParseNumber(text);
				return int.Parse(text);
			}
			if (clrType == typeof(long) || clrType == typeof(long?))
			{
				text = TryParseNumber(text);
				return long.Parse(text);
			}
			if (clrType == typeof(float) || clrType == typeof(float?))
			{
				text = TryParseNumber(text);
				return float.Parse(text);
			}
			if (clrType == typeof(double) || clrType == typeof(double?))
			{
				text = TryParseNumber(text);
				return double.Parse(text);
			}
			if (clrType == typeof(decimal) || clrType == typeof(decimal?))
			{
				text = TryParseNumber(text);
				return decimal.Parse(text);
			}
			if (clrType == typeof(bool) || clrType == typeof(bool?))
			{
				return bool.Parse(text);
			}
			if (clrType == typeof(byte[]) || clrType == typeof(byte?[]))
			{
				return Encoding.UTF8.GetBytes(text);
			}
			if (clrType == typeof(DateTime) || clrType == typeof(DateTime?))
			{
				if (string.IsNullOrWhiteSpace(text))
				{
					return null;
				}
				return DateTime.Parse(text);
			}
			if (clrType == typeof(DateTimeOffset) || clrType == typeof(DateTimeOffset?))
			{
				DateTime dateTime = DateTime.Parse(text);
				if (dateTime.Kind != DateTimeKind.Utc)
				{
					dateTime = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
				}
				return new DateTimeOffset(dateTime, TimeSpan.Zero);
			}
			if (clrType == typeof(TimeSpan) || clrType == typeof(TimeSpan?))
			{
				return TimeSpan.Parse(text);
			}
			return text;
		}
		catch (Exception exception)
		{
			Logger.LogError(exception, "类型转换错误");
			throw new CMSArgumentException("将 " + text + " 转换为指定类型时出错");
		}
	}

	protected abstract DynamicAccessDatabaseType GetDatabaseType();

	protected virtual string TryParseNumber(string str)
	{
		if (string.IsNullOrWhiteSpace(str))
		{
			return "0";
		}
		if (str == "true")
		{
			return "1";
		}
		if (str == "false")
		{
			return "0";
		}
		return str;
	}
}
