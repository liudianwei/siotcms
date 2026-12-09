namespace CMS.Supervisor.Models;

public enum ServerStartOptionsCheckResult
{
	Success,
	PortInUse,
	DbConnectFailed,
	UsedProjectNotExist,
	UsedProjectNotAllowed,
	UsedProjectVersionNotMatch
}
