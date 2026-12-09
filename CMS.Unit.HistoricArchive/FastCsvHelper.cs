using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using ValueBuffer;

internal static class FastCsvHelper
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static DbType GetDbType(object input)
	{
		if (input is string)
		{
			return DbType.String;
		}
		if (input is DateTime)
		{
			return DbType.DateTime;
		}
		if (input is decimal)
		{
			return DbType.Decimal;
		}
		if (input is DateTime)
		{
			return DbType.DateTime;
		}
		if (input is long)
		{
			return DbType.Int64;
		}
		return DbType.Object;
	}

	public static int Write(TextWriter writer, IDataReader reader, bool withHead = true, params string[] ignoreHeaders)
	{
		if (!reader.Read())
		{
			return 0;
		}
		int num = 0;
		int fieldCount = reader.FieldCount;
		int num2 = fieldCount - 1;
		if (withHead)
		{
			for (int i = 0; i < fieldCount; i++)
			{
				string name = reader.GetName(i);
				if (!Enumerable.Contains(ignoreHeaders, name))
				{
					writer.Write('"');
					writer.Write(name);
					writer.Write('"');
					if (i != fieldCount - 1)
					{
						writer.Write(',');
					}
				}
			}
			writer.WriteLine();
		}
		ReadOnlySpan<char> buffer = "NULL";
		char[] array = new char[19];
		Span<char> buffer2 = array;
		char[] array2 = new char[64];
		do
		{
			for (int j = 0; j < fieldCount; j++)
			{
				string name2 = reader.GetName(j);
				if (Enumerable.Contains(ignoreHeaders, name2))
				{
					continue;
				}
				if (reader[j] == null || reader.IsDBNull(j))
				{
					writer.Write(buffer);
					goto IL_01d8;
				}
				DbType dbType = GetDbType(reader[j]);
				int num3;
				if (dbType != DbType.String)
				{
					num3 = ((dbType == DbType.DateTime) ? 1 : 0);
					if (num3 == 0)
					{
						goto IL_00f8;
					}
				}
				else
				{
					num3 = 1;
				}
				writer.Write('"');
				goto IL_00f8;
				IL_00f8:
				switch (dbType)
				{
				case DbType.String:
					writer.Write(reader.GetString(j));
					break;
				case DbType.DateTime:
				{
					DateTime dt = reader.GetDateTime(j);
					DateTimeToStringHelper.ToFullString(ref dt, ref buffer2);
					writer.Write(array, 0, 19);
					break;
				}
				case DbType.Decimal:
				{
					decimal value = reader.GetDecimal(j);
					if (value.TryFormat(array2, out var charsWritten2))
					{
						writer.Write(array2, 0, charsWritten2);
					}
					else
					{
						writer.Write(value);
					}
					break;
				}
				case DbType.Int64:
				{
					long @int = reader.GetInt64(j);
					if (@int.TryFormat(array2, out var charsWritten))
					{
						writer.Write(array2, 0, charsWritten);
					}
					else
					{
						writer.Write(@int);
					}
					break;
				}
				default:
					writer.Write(reader[j]);
					break;
				}
				if (num3 != 0)
				{
					writer.Write('"');
				}
				goto IL_01d8;
				IL_01d8:
				if (num2 != j)
				{
					writer.Write(',');
				}
			}
			writer.WriteLine();
			num++;
		}
		while (reader.Read());
		return num;
	}
}
