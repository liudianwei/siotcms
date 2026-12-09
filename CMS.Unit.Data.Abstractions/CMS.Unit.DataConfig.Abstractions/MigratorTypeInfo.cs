using System;
using System.Collections.Generic;
using System.Linq;
using Ao.Stock;
using CMS.DataPersistence;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Models.Enums;

namespace CMS.Unit.DataConfig.Abstractions;

public class MigratorTypeInfo
{
	public Dictionary<string, string> IdNameMap { get; }

	public List<MigratorFieldInfo> Fields { get; }

	public MigratorTypeInfo(List<MigratorFieldInfo> fields)
	{
		Fields = fields;
		IdNameMap = (from x in fields
			group x by x.Id).ToDictionary((IGrouping<string, MigratorFieldInfo> x) => x.Key, (IGrouping<string, MigratorFieldInfo> x) => x.First().Name);
	}

	public MigratorFieldInfo? GetField(string name)
	{
		if (name == "记录时间")
		{
			return new MigratorFieldInfo
			{
				Type = FieldType.日期,
				Id = "记录时间",
				Name = name,
				HandleType = HandleType.Unknow
			};
		}
		return Fields.FirstOrDefault((MigratorFieldInfo x) => x.Name == name);
	}

	public FieldType GetFieldTypeOrUnknow(string name)
	{
		return GetField(name)?.Type ?? FieldType.Unknow;
	}

	public HandleType GetHandleTypeOrUnknow(string name)
	{
		return GetField(name)?.HandleType ?? HandleType.Unknow;
	}

	private string ConvertInt(int value)
	{
		if (value <= 9)
		{
			return "0" + value;
		}
		return value.ToString();
	}

	public string FormatTime(string name, DateTime time)
	{
		MigratorFieldInfo field = GetField(name);
		if (field == null)
		{
			return DateTimeToStringHelper.ToFullString(time);
		}
		return field.HandleType switch
		{
			HandleType.按年 => time.Year.ToString(), 
			HandleType.按月 => $"{time.Year}-{ConvertInt(time.Month)}", 
			HandleType.按日 => $"{time.Year}-{ConvertInt(time.Month)}-{ConvertInt(time.Day)}", 
			HandleType.按时 => $"{time.Year}-{ConvertInt(time.Month)}-{ConvertInt(time.Day)} {ConvertInt(time.Hour)}", 
			HandleType.按分 => $"{time.Year}-{ConvertInt(time.Month)}-{ConvertInt(time.Day)} {ConvertInt(time.Hour)}:{ConvertInt(time.Minute)}", 
			HandleType.按周 => $"{time.Year}-{ConvertInt(FieldSettings.GetWeak(time))}", 
			HandleType.按季 => $"{time.Year}-{ConvertInt(FieldSettings.GetQuarter(time))}", 
			_ => DateTimeToStringHelper.ToFullString(time), 
		};
	}

	public Type? GetFieldType(string name)
	{
		MigratorFieldInfo field = GetField(name);
		if (field == null)
		{
			return null;
		}
		if (field.Type == FieldType.日期)
		{
			return typeof(DateTime);
		}
		if (field.Type == FieldType.文本)
		{
			return typeof(string);
		}
		if (field.Type == FieldType.数值)
		{
			return typeof(decimal);
		}
		return null;
	}
}
