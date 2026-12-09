using System.Data;

namespace CMS.DataPersistence;

public static class RowDataReaderExtensions
{
	public static object?[] GetRowArray(this IDataReader reader)
	{
		object[] array = new object[reader.FieldCount];
		for (int i = 0; i < reader.FieldCount; i++)
		{
			array[i] = reader[i];
		}
		return array;
	}

	public static string?[] GetNames(this IDataReader reader)
	{
		string[] array = new string[reader.FieldCount];
		for (int i = 0; i < reader.FieldCount; i++)
		{
			array[i] = reader.GetName(i);
		}
		return array;
	}
}
