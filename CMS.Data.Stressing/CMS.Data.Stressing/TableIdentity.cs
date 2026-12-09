namespace CMS.Data.Stressing;

public readonly record struct TableIdentity
{
	public string DatabaseName { get; }

	public string TableName { get; }

	public BackupMode BackupMode { get; }

	public TableIdentity(string tableName)
	{
		this = default;
		TableName = tableName;
	}

	public TableIdentity(string databaseName, string tableName)
		: this(databaseName, tableName, BackupMode.Full)
	{
	}

	public TableIdentity(string databaseName, string tableName, BackupMode backupMode)
	{
		DatabaseName = databaseName;
		TableName = tableName;
		BackupMode = backupMode;
	}
}
