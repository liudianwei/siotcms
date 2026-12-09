using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;

namespace CMS.TimeSeries;

public class VariableDbDataReader : DbDataReader
{
	private int current = -1;

	private IList<VariableInsertItem> currentRecord;

	public IList<IList<VariableInsertItem>> Table { get; }

	public IReadOnlyList<VariableInsertItem> CurrentRecord => (IReadOnlyList<VariableInsertItem>)currentRecord;

	public override object this[int ordinal] => currentRecord[ordinal].Value;

	public override object this[string name]
	{
		get
		{
			if (string.Equals("Time", name, StringComparison.OrdinalIgnoreCase))
			{
				return currentRecord[0].Time;
			}
			return currentRecord.First((VariableInsertItem x) => x.Variable == name).Value;
		}
	}

	public override int Depth => current;

	public override int FieldCount => currentRecord.Count;

	public override bool HasRows => Table.Count > 0;

	public override bool IsClosed => false;

	public override int RecordsAffected => 0;

	public VariableDbDataReader(IList<IList<VariableInsertItem>> table)
	{
		Table = table;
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
		return GetFieldType(ordinal)?.Name ?? string.Empty;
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
		return currentRecord.GetEnumerator();
	}

	public override Type GetFieldType(int ordinal)
	{
		return this[ordinal].GetType();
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
		return Convert.ToInt64(this[ordinal]);
	}

	public override string GetName(int ordinal)
	{
		return currentRecord[ordinal].Variable;
	}

	public override int GetOrdinal(string name)
	{
		return (from x in currentRecord.Select((VariableInsertItem x, int i) => new
			{
				Variable = x.Variable,
				Index = i
			})
			where x.Variable == name
			select x).FirstOrDefault()?.Index ?? (-1);
	}

	public override string GetString(int ordinal)
	{
		return this[ordinal]?.ToString() ?? string.Empty;
	}

	public override object GetValue(int ordinal)
	{
		return this[ordinal];
	}

	public override int GetValues(object[] values)
	{
		int num = Math.Min(values.Length, FieldCount);
		for (int i = 0; i < num; i++)
		{
			values[i] = this[i];
		}
		return num;
	}

	public override bool IsDBNull(int ordinal)
	{
		return this[ordinal] == null;
	}

	public override bool NextResult()
	{
		return false;
	}

	public override bool Read()
	{
		if (current >= Table.Count - 1)
		{
			return false;
		}
		current++;
		currentRecord = Table[current];
		return true;
	}
}
