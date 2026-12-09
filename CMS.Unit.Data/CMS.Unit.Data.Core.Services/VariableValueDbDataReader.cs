using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using CMS.Unit.RuntimeValue.Models;

namespace CMS.Unit.Data.Core.Services;

public class VariableValueDbDataReader : DbDataReader
{
	private int current = -1;

	public IReadOnlyDictionary<string, IVariableValue> Table { get; }

	public override object this[int ordinal] => Table[GetName(ordinal)]?.Value;

	public override object this[string name] => Table[name]?.Value;

	public override int Depth => current;

	public override int FieldCount => Table.Count;

	public override bool HasRows => Table.Count > 0;

	public override bool IsClosed => false;

	public override int RecordsAffected => 0;

	public VariableValueDbDataReader(IReadOnlyDictionary<string, IVariableValue> table)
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
		return new IReadOnlyDictionary<string, IVariableValue>[1] { Table }.GetEnumerator();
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
		if (ordinal == -1)
		{
			return string.Empty;
		}
		return Table.ElementAt(ordinal).Key;
	}

	public override int GetOrdinal(string name)
	{
		return (from x in Table.Select((KeyValuePair<string, IVariableValue> x, int index) => new
			{
				Key = x.Key,
				Index = index
			})
			where x.Key == name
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
		for (int k = 0; k < num; k++)
		{
			values[k] = this[k];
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
		if (current >= 0)
		{
			return false;
		}
		current++;
		return true;
	}
}
