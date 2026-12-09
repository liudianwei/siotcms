namespace CMS.Supervisor;

public class BackupModel
{
	public bool Enable { get; set; }

	public string BackupPath { get; set; }

	public TimerBackup Backup { get; set; } = new TimerBackup();

	public int KeepFile { get; set; } = 5;

	public bool FailRetry { get; set; } = true;

	public int RetryMinutes { get; set; } = 30;

	public int RetryCount { get; set; } = 5;

	public string LogPath { get; set; }

	public BackupModel Clone()
	{
		return new BackupModel
		{
			Enable = Enable,
			BackupPath = BackupPath,
			Backup = Backup.Clone(),
			KeepFile = KeepFile,
			FailRetry = FailRetry,
			RetryMinutes = RetryMinutes,
			RetryCount = RetryCount,
			LogPath = LogPath
		};
	}
}
