using System.Collections.Generic;
using CMS.Supervisor.RemoteServices.Dtos;

namespace CMS.Supervisor.Models.OnlineUpdate;

public class UpdateInfoDto
{
	public string VersionInfo { get; set; } = string.Empty;

	public string UpdateType { get; set; } = string.Empty;

	public string UpdateContent { get; set; } = string.Empty;

	public List<OnlineUpdateResDto> UpdateItems { get; set; } = new List<OnlineUpdateResDto>();
}
