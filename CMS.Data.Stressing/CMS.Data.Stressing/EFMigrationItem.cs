namespace CMS.Data.Stressing;

public record EFMigrationItem
{
	public string MigrationId { get; set; }

	public string ProductVersion { get; set; }

	public EFMigrationItem()
	{
	}

	public EFMigrationItem(string migrationId, string productVersion)
	{
		MigrationId = migrationId;
		ProductVersion = productVersion;
	}
}
