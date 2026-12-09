using System;
using System.IO;
using System.Linq;

namespace CMS.Data.Stressing;

public class DataEntity : IDisposable
{
	public const string SingleFileName = "____single____";

	public string Name { get; }

	public string DatabaseName { get; }

	public string TableName { get; }

	public Stream StructStream { get; }

	public Stream DataStream { get; }

	public bool HasStructStream
	{
		get
		{
			if (StructStream != null)
			{
				return StructStream.CanRead;
			}
			return false;
		}
	}

	public bool HasDataStream
	{
		get
		{
			if (DataStream != null)
			{
				return DataStream.CanRead;
			}
			return false;
		}
	}

	public string StructFileName => Name + ".struct.sql";

	public string DataFileName => Name + ".data.sql";

	public bool IsSingleFile => Name == "____single____";

	public DataEntity(string name, string databaseName, string tableName, Stream structStream, Stream dataStream)
	{
		DatabaseName = databaseName;
		TableName = tableName;
		Name = name;
		char[] invalids = Path.GetInvalidFileNameChars();
		if (name.Any((char x) => Enumerable.Contains(invalids, x)))
		{
			throw new ArgumentException("名字不能包含字符" + string.Join(", ", invalids));
		}
		StructStream = structStream;
		DataStream = dataStream;
		TableName = tableName;
		DatabaseName = databaseName;
	}

	public void Dispose()
	{
		StructStream.Dispose();
		DataStream.Dispose();
	}
}
