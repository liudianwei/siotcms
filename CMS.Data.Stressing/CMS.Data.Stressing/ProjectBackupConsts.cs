using System.IO;

namespace CMS.Data.Stressing;

internal static class ProjectBackupConsts
{
	public const string BackupFolderName = "data";

	public const string PartialBackupFolderName = "partial_data";

	public const string BackupDesignFileName = "data.design";

	public const string BackupTableStructFileExtensions = ".struct.sql";

	public const string BackupTableDataFileExtensions = ".data.sql";

	public const string BackupTableMapsEntityFileName = "tablemaps";

	public const string StructFolderName = ".struct";

	public const string DataFolderName = ".data";

	public static string GetDataName(string database, string tableName)
	{
		return database + "_" + tableName;
	}

	public static string GetStructFileName(string database, string tableName)
	{
		return database + "." + tableName + ".struct.sql";
	}

	public static string GetDataFileName(string database, string tableName)
	{
		return database + "." + tableName + ".data.sql";
	}

	public static string ConfigPathToStructPath(string path)
	{
		string text = Path.Combine(Path.GetDirectoryName(path), ".struct");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	public static string ConfigPathToDataPath(string path)
	{
		string text = Path.Combine(Path.GetDirectoryName(path), ".data");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}
}
