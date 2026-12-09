using CMS.Supervisor.Models;

namespace CMS.Supervisor.Api;

public class InfoDto
{
	public ClientInfoDto Client { get; set; }

	public ProjectInfo Project { get; set; }

	public StorageInfoDto Storage { get; set; }
}
