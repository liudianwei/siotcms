using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CMS.Unit.Connection.Models.Enums;

namespace CMS.Unit.Connection.Utils;

public static class SqlHelper
{
	public static ReadOnlyCollection<char> QUOTE = new ReadOnlyCollection<char>(new List<char> { '\'', '`', '"' });

	public static ReadOnlyDictionary<char, char> QUOTEPAIRS = new ReadOnlyDictionary<char, char>(new Dictionary<char, char> { { '[', ']' } });

	public static int IndexOfKeyWord(this string str, string keyWord, StringComparison comparisonType, Func<ReadOnlyCollection<char>, List<char>>? AppointQuote = null, Func<ReadOnlyDictionary<char, char>, Dictionary<char, char>>? AppointQuotePairs = null)
	{
		if (string.IsNullOrEmpty(str) || string.IsNullOrEmpty(keyWord) || !str.Contains(keyWord, comparisonType))
		{
			return -1;
		}
		ReadOnlyCollection<char> readOnlyCollection = ((AppointQuote == null) ? QUOTE : new ReadOnlyCollection<char>(AppointQuote(QUOTE)));
		ReadOnlyDictionary<char, char> readOnlyDictionary = ((AppointQuotePairs == null) ? QUOTEPAIRS : new ReadOnlyDictionary<char, char>(AppointQuotePairs(QUOTEPAIRS)));
		bool flag = false;
		char obj = '\0';
		List<int> list = new List<int>();
		foreach (int item in Enumerable.Range(0, str.Length))
		{
			if (flag)
			{
				list.Add(item);
				if (str[item].Equals(obj))
				{
					flag = false;
				}
			}
			else if (readOnlyCollection.Contains(str[item]))
			{
				flag = true;
				obj = str[item];
				list.Add(item);
			}
			else if (readOnlyDictionary.Keys.Contains(str[item]))
			{
				flag = true;
				obj = readOnlyDictionary[str[item]];
				list.Add(item);
			}
		}
		int num = -keyWord.Length;
		do
		{
			num = str.IndexOf(keyWord, num + keyWord.Length, comparisonType);
		}
		while (num >= 0 && list.Contains(num));
		if (num <= -1)
		{
			return -1;
		}
		return num;
	}

	public static int LastIndexOfKeyWord(this string str, string keyWord, StringComparison comparisonType, Func<ReadOnlyCollection<char>, List<char>>? AppointQuote = null, Func<ReadOnlyDictionary<char, char>, Dictionary<char, char>>? AppointQuotePairs = null)
	{
		if (string.IsNullOrEmpty(str) || string.IsNullOrEmpty(keyWord) || !str.Contains(keyWord, comparisonType))
		{
			return -1;
		}
		ReadOnlyCollection<char> readOnlyCollection = ((AppointQuote == null) ? QUOTE : new ReadOnlyCollection<char>(AppointQuote(QUOTE)));
		ReadOnlyDictionary<char, char> readOnlyDictionary = ((AppointQuotePairs == null) ? QUOTEPAIRS : new ReadOnlyDictionary<char, char>(AppointQuotePairs(QUOTEPAIRS)));
		bool flag = false;
		char obj = '\0';
		List<int> list = new List<int>();
		foreach (int item in Enumerable.Range(0, str.Length))
		{
			if (flag)
			{
				list.Add(item);
				if (str[item].Equals(obj))
				{
					flag = false;
				}
			}
			else if (readOnlyCollection.Contains(str[item]))
			{
				flag = true;
				obj = str[item];
				list.Add(item);
			}
			else if (readOnlyDictionary.Keys.Contains(str[item]))
			{
				flag = true;
				obj = readOnlyDictionary[str[item]];
				list.Add(item);
			}
		}
		int num = str.Length - 1;
		do
		{
			num = str.LastIndexOf(keyWord, num, num + 1, comparisonType);
		}
		while (num >= 0 && list.Contains(num));
		if (num <= -1)
		{
			return -1;
		}
		return num;
	}

	public static FieldType ToFieldType(string databaseType)
	{
		return databaseType switch
		{
			"bool" => FieldType.数值, 
			"bit" => FieldType.数值, 
			"tinyint" => FieldType.数值, 
			"int" => FieldType.数值, 
			"bigint" => FieldType.数值, 
			"float" => FieldType.数值, 
			"double" => FieldType.数值, 
			"decimal" => FieldType.数值, 
			"string" => FieldType.文本, 
			"varchar" => FieldType.文本, 
			"varchar2" => FieldType.文本, 
			"enum" => FieldType.文本, 
			"json" => FieldType.文本, 
			"text" => FieldType.文本, 
			"mediumtext" => FieldType.文本, 
			"longtext" => FieldType.文本, 
			"char" => FieldType.文本, 
			"binary" => FieldType.文本, 
			"varbinary" => FieldType.文本, 
			"blob" => FieldType.文本, 
			"mediumblob" => FieldType.文本, 
			"longblob" => FieldType.文本, 
			"date" => FieldType.日期, 
			"time" => FieldType.日期, 
			"datetime" => FieldType.日期, 
			"timestamp" => FieldType.日期, 
			"year" => FieldType.日期, 
			"boolean" => FieldType.数值, 
			"smallint" => FieldType.数值, 
			"integer" => FieldType.数值, 
			"real" => FieldType.数值, 
			"double precision" => FieldType.数值, 
			"numeric" => FieldType.数值, 
			"money" => FieldType.数值, 
			"character" => FieldType.文本, 
			"character varying" => FieldType.文本, 
			"bytea" => FieldType.文本, 
			"interval" => FieldType.数值, 
			"point" => FieldType.文本, 
			"line" => FieldType.文本, 
			"lseg" => FieldType.文本, 
			"box" => FieldType.文本, 
			"path" => FieldType.文本, 
			"polygon" => FieldType.文本, 
			"circle" => FieldType.文本, 
			"cidr" => FieldType.文本, 
			"inet" => FieldType.文本, 
			"macaddr" => FieldType.文本, 
			"macaddr8" => FieldType.文本, 
			"bit varying" => FieldType.数值, 
			"uuid" => FieldType.文本, 
			"xml" => FieldType.文本, 
			"jsonb" => FieldType.文本, 
			"jsonpath" => FieldType.文本, 
			"timetz" => FieldType.日期, 
			"time with time zone" => FieldType.日期, 
			"time without time zone" => FieldType.日期, 
			"time_stamp" => FieldType.日期, 
			"timestamp with time zone" => FieldType.日期, 
			"timestamp without time zone" => FieldType.日期, 
			"timestamptz" => FieldType.日期, 
			"datetime2" => FieldType.日期, 
			"datetimeoffset" => FieldType.日期, 
			"smalldatetime" => FieldType.日期, 
			"smallmoney" => FieldType.数值, 
			"nchar" => FieldType.文本, 
			"ntext" => FieldType.文本, 
			"nvarchar" => FieldType.文本, 
			"image" => FieldType.文本, 
			"hierarchyid" => FieldType.文本, 
			"geography" => FieldType.文本, 
			"geometry" => FieldType.文本, 
			"sql_variant" => FieldType.文本, 
			"uniqueidentifier" => FieldType.文本, 
			_ => FieldType.Unknow, 
		};
	}
}
