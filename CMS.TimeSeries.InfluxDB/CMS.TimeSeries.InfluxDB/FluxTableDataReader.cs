using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using InfluxDB.Client.Core.Flux.Domain;
using NodaTime;

namespace CMS.TimeSeries.InfluxDB;

public class FluxTableDataReader : DbDataReader
{
	private static readonly HashSet<string> ignoreColumns = new HashSet<string> { "_measurement", "_field", "_value", "_start", "_stop", "_time", "isnull", "variable" };

	private int index;

	private FluxRecord current;

	private readonly Dictionary<FluxRecord, FluxTable>? tableMapping;

	private bool replaceVariable;

	private IDictionary<string, string>? replaceMap;

	public IList<FluxRecord> Records { get; }

	private FluxTable? CurrentTable
	{
		get
		{
			Dictionary<FluxRecord, FluxTable>? dictionary = tableMapping;
			if (dictionary == null || !dictionary.TryGetValue(current, out FluxTable value))
			{
				return null;
			}
			return value;
		}
	}

	public bool ReplaceVariable
	{
		get
		{
			return replaceVariable;
		}
		set
		{
			replaceVariable = value;
		}
	}

	public IDictionary<string, string>? ReplaceMap
	{
		get
		{
			return replaceMap;
		}
		set
		{
			replaceMap = value;
		}
	}

	public override object this[int ordinal]
	{
		get
		{
			if (ordinal == int.MaxValue)
			{
				return null;
			}
			FluxTable currentTable = CurrentTable;
			if (currentTable != null && !ignoreColumns.Contains(currentTable.Columns[ordinal].Label) && current.Values.TryGetValue("isnull", out var value) && value != null && value?.ToString() == "1")
			{
				return null;
			}
			object obj = current.GetValueByIndex(ordinal);
			if (replaceVariable && currentTable != null && currentTable.Columns[ordinal].Label == "variable" && replaceMap != null && replaceMap.TryGetValue(obj.ToString(), out string value2))
			{
				obj = value2;
			}
			if (obj is Instant instant)
			{
				return instant.ToDateTimeUtc().ToLocalTime();
			}
			return obj;
		}
	}

	public override object this[string name]
	{
		get
		{
			object obj = current.GetValueByKey(name);
			if (replaceVariable && name == "variable" && replaceMap != null && replaceMap.TryGetValue(obj.ToString(), out string value))
			{
				obj = value;
			}
			if (obj is Instant instant)
			{
				return instant.ToDateTimeUtc().ToLocalTime();
			}
			return obj;
		}
	}

	public override int Depth => index;

	public override int FieldCount => current?.Row.Count ?? 0;

	public override bool HasRows => Records.Count > 0;

	public override bool IsClosed => false;

	public override int RecordsAffected => 0;

	public FluxTableDataReader(List<FluxTable> tables)
		: this(tables.SelectMany((FluxTable x) => x.Records).ToList())
	{
		tableMapping = new Dictionary<FluxRecord, FluxTable>();
		foreach (FluxTable table in tables)
		{
			foreach (FluxRecord record in table.Records)
			{
				tableMapping[record] = table;
			}
		}
	}

	public FluxTableDataReader(IList<FluxRecord> records)
	{
		Records = records;
		index = -1;
	}

	public override bool GetBoolean(int ordinal)
	{
		return Convert.ToBoolean(this[ordinal]);
	}

	public override byte GetByte(int ordinal)
	{
		return Convert.ToByte(this[ordinal]);
	}

	public override long GetBytes(int ordinal, long dataOffset, byte[]? buffer, int bufferOffset, int length)
	{
		throw new NotImplementedException();
	}

	public override char GetChar(int ordinal)
	{
		return Convert.ToChar(this[ordinal]);
	}

	public override long GetChars(int ordinal, long dataOffset, char[]? buffer, int bufferOffset, int length)
	{
		throw new NotImplementedException();
	}

	public override string GetDataTypeName(int ordinal)
	{
		return this[ordinal]?.GetType().FullName;
	}

	public override DateTime GetDateTime(int ordinal)
	{
		return Convert.ToDateTime(this[ordinal]);
	}

	public override decimal GetDecimal(int ordinal)
	{
		return Convert.ToDecimal(this[ordinal]);
	}

	public override double GetDouble(int ordinal)
	{
		return Convert.ToDouble(this[ordinal]);
	}

	public override IEnumerator GetEnumerator()
	{
		return current.Values.GetEnumerator();
	}

	public override Type GetFieldType(int ordinal)
	{
		return this[ordinal]?.GetType();
	}

	public override float GetFloat(int ordinal)
	{
		return Convert.ToSingle(this[ordinal]);
	}

	public override Guid GetGuid(int ordinal)
	{
		return Guid.Parse(this[ordinal]?.ToString());
	}

	public override short GetInt16(int ordinal)
	{
		return Convert.ToInt16(this[ordinal]);
	}

	public override int GetInt32(int ordinal)
	{
		return Convert.ToInt32(this[ordinal]);
	}

	public override long GetInt64(int ordinal)
	{
		try
		{
			return Convert.ToInt64(this[ordinal]);
		}
		catch (Exception)
		{
			return 0L;
		}
	}

	public override string GetName(int ordinal)
	{
		return current.Values.ElementAt(ordinal).Key;
	}

	public override int GetOrdinal(string name)
	{
		return (from x in current.Values.Select((KeyValuePair<string, object> x, int i) => new
			{
				Key = x.Key,
				Index = i
			})
			where x.Key == name
			select x).FirstOrDefault()?.Index ?? int.MaxValue;
	}

	public override string GetString(int ordinal)
	{
		return Convert.ToString(this[ordinal]);
	}

	public override object GetValue(int ordinal)
	{
		return this[ordinal];
	}

	public override int GetValues(object[] values)
	{
		int num = Math.Min(values.Length, current.Row.Count);
		current.Row.CopyTo(values, num);
		return num;
	}

	public override bool IsDBNull(int ordinal)
	{
		return current.Row[ordinal] == null;
	}

	public override bool NextResult()
	{
		return false;
	}

	public override bool Read()
	{
		if (Records.Count == 0)
		{
			return false;
		}
		index++;
		if (index >= Records.Count)
		{
			return false;
		}
		current = Records[index];
		return true;
	}
}
