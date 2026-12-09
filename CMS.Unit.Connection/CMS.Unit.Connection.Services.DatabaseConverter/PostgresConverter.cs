using System;
using System.Collections.Generic;
using System.Text;
using CMS.DBDynamicAccess.Abstractions.Helpers;
using CMS.DBDynamicAccess.Abstractions.Models;
using CMS.Framework.Exceptions;
using CMS.Unit.Connection.Models.Entities;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Connection.Services.DatabaseConverter;

public class PostgresConverter : BaseDatabaseConverter
{
	public PostgresConverter(ILogger<BaseDatabaseConverter> logger)
		: base(logger)
	{
	}

	public override void ConvertInsertValues(List<DBTableField> fields, IDictionary<string, object?> values)
	{
		foreach (DBTableField field in fields)
		{
			if (!values.ContainsKey(field.FieldName))
			{
				continue;
			}
			object obj = values[field.FieldName];
			if (obj == null)
			{
				continue;
			}
			string text = obj.ToString();
			if (field.FieldType == "bool" || field.FieldType == "boolean")
			{
				try
				{
					values[field.FieldName] = bool.Parse(text);
				}
				catch (Exception)
				{
					long num = long.Parse(text);
					values[field.FieldName] = num != 0;
				}
			}
			else if (field.FieldType == "bit")
			{
				bool flag = Convert.ToBoolean(obj);
				values[field.FieldName] = (flag ? '1' : '0');
			}
			else if (field.FieldType == "smallint" || field.FieldType == "integer" || field.FieldType == "bigint" || field.FieldType == "smallserial" || field.FieldType == "serial" || field.FieldType == "bigserial")
			{
				values[field.FieldName] = long.Parse(text);
			}
			else if (field.FieldType == "decimal" || field.FieldType == "numeric" || field.FieldType == "real" || field.FieldType == "double precision" || field.FieldType == "money")
			{
				values[field.FieldName] = decimal.Parse(text);
			}
			else if (field.FieldType == "date" || field.FieldType == "time" || field.FieldType == "timetz" || field.FieldType == "time with time zone" || field.FieldType == "time without time zone" || field.FieldType == "timestamp" || field.FieldType == "time_stamp" || field.FieldType == "timestamptz" || field.FieldType == "timestamp with time zone" || field.FieldType == "timestamp without time zone")
			{
				values[field.FieldName] = DateTime.Parse(text);
			}
		}
	}

	protected override DynamicAccessDatabaseType GetDatabaseType()
	{
		return DynamicAccessDatabaseType.PostgreSql;
	}

	protected override object? ConvertEntityValue(DBTableField field, object? value)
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
				DateTime dateTime = DateTime.Parse(text);
				if (dateTime.Kind != DateTimeKind.Utc)
				{
					dateTime = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
				}
				return dateTime;
			}
			if (clrType == typeof(DateTimeOffset) || clrType == typeof(DateTimeOffset?))
			{
				DateTime dateTime2 = DateTime.Parse(text);
				if (dateTime2.Kind != DateTimeKind.Utc)
				{
					dateTime2 = DateTime.SpecifyKind(dateTime2, DateTimeKind.Utc);
				}
				return new DateTimeOffset(dateTime2, TimeSpan.Zero);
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
}
