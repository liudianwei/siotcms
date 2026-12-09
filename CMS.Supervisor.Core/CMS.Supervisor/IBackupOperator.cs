using CMS.Supervisor.Models;

namespace CMS.Supervisor;

public interface IBackupOperator
{
	ProjectInfo? GetCurrentProject();

	void ShowToast(string title, string content);

	string? BackupAll();
}
