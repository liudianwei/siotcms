using System;

namespace CMS.Units.UserBehaviorAnalysis.Abstractions;

public class Common
{
	public string? LogType { get; set; }

	public string? ApplicationCode { get; set; }

	public string? ApplicationVersion { get; set; }

	public DateTime? RemoteTime { get; set; }

	public DateTime? LogTime { get; set; }

	public string? OS { get; set; }

	public string? MachineCode { get; set; }

	public string? SN { get; set; }

	public string? AuthState { get; set; }

	public string? ProjectID { get; set; }
}
